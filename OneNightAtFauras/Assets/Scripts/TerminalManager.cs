using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static TaskManager;
using static UnityEngine.InputSystem.HID.HID;

public class TerminalManager : MonoBehaviour
{
    // Headers for Inspector assignment
    [Header("UI")]
    public TMP_InputField inputTxt;
    public TMP_Text outputTxt;
    public ScrollRect scrollRect;
    public ProgressBar taskProgressBar;
    public TMP_Text popupText;      // Text inside popup
    public GameObject popupWindow;

    public TaskManager taskManager;

    public TextAsset fileJSON;

    private Action waitingAction = null;

    List<string> commandHistory = new List<string>();
    int historyIndex = -1;

    class Folder
    {
        public string folderName;
        public Folder parent;
        public List<Folder> subFolders = new List<Folder>();

        public Folder(string name, Folder parentFolder = null)
        {
            folderName = name;
            parent = parentFolder;
        }

        public Folder GetSubFolder(string name)
        {
            return subFolders.Find(f => f.folderName.ToLower() == name.ToLower());
        }
    }

    [System.Serializable]
    public class FileNode
    {
        public string name;
        public string type;
        public bool encrypted = false;
        [SerializeReference]
        public List<FileNode> children;
        [SerializeReference]
        public FileNode parent;

        public FileNode(string name, string type = "file")
        {
            this.name = name;
            this.type = type;
            this.children = new List<FileNode>();
            this.parent = null;
        }

        public FileNode GetSubFolder(string name)
        {
            return children.Find( f => ((string.Equals(f.name.ToLower(), name.ToLower(),
                StringComparison.Ordinal)) && (f.type == "folder")));
        }

        public FileNode FindFileNode(string[] pathParts)
        {
            Debug.Log("Searching in node: " + name + "; search term is " + pathParts[0]);
            FileNode foundChild = null;
            if (pathParts.Length < 1)
            {
                Debug.Log("invalid path given to FindFileNode");
                return foundChild;
            }

            foundChild = children.Find(f => (f.name.ToLower() == pathParts[0].ToLower()));

            if (pathParts.Length == 1)
            {
                return foundChild;
            }

            return foundChild.FindFileNode(pathParts[1..]);
        }

        public FileNode FindFileNode(string name)
        {
            string[] pathParts = name.Split("/");
            return this.FindFileNode(pathParts);
        }
    }


    FileNode root;
    FileNode currentFolder;

    void Start()
    {
        BuildFileSystem();
        currentFolder = root;

        inputTxt.onSubmit.AddListener(HandleCommand);
        taskProgressBar.finishedEvent.AddListener(() =>
        {
            if (waitingAction != null) waitingAction.Invoke();
        });

        Print("---Console Ready---");
        PrintPrompt();
    }

    void Update()
    {
        inputTxt.enabled = taskProgressBar.finished;
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (commandHistory.Count == 0) return;

            historyIndex--;
            if (historyIndex < 0) historyIndex = 0;

            inputTxt.text = commandHistory[historyIndex];
            inputTxt.caretPosition = inputTxt.text.Length;
        }

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            if (commandHistory.Count == 0) return;

            historyIndex++;
            if (historyIndex >= commandHistory.Count)
            {
                historyIndex = commandHistory.Count;
                inputTxt.text = "";
                return;
            }

            inputTxt.text = commandHistory[historyIndex];
            inputTxt.caretPosition = inputTxt.text.Length;
        }
    }

    void assignParentsToChildNodes(FileNode parent)
    {
        Debug.Log("Parent: " + parent.name);
        foreach (FileNode childNode in parent.children)
        {
            childNode.parent = parent;
            assignParentsToChildNodes(childNode);
        }
    }

    void BuildFileSystem()
    {
        // parsed from JSON
        FileNode rootParsed = JsonUtility.FromJson<FileNode>(fileJSON.text);
        assignParentsToChildNodes(rootParsed);
        root = rootParsed;
        currentFolder = rootParsed;
    }

    void EncryptFiles(string[] parts)
    {
        if (parts.Length == 1)
        {
            SetFileEncryption(parts[0], true);
            Print("File " + parts[0] + " encrypted");
        }
        else
        {
            currentFolder.encrypted = true;
            Print("Current folder encrypted");
        }
    }

    void DecryptFiles(string[] parts)
    {
        
        if (parts.Length == 2)
        {
            SetFileEncryption(parts[1], false);
        }
        else
        {
            currentFolder.encrypted = false;
            Print("Current folder decrypted");
        }
    }

    void RunCommand(string input)
    {
        string[] parts = input.Split(' ');
        string command = parts[0].ToLower();

        switch (command)
        {
            case "cd":
                if (parts.Length < 2)
                {
                    Print("Usage: cd foldername");
                }
                else
                {
                    ChangeDirectory(parts[1]);
                }
                break;

            case "ls":
                ListFolders();
                break;

            case "cls":
            case "clear":
                ClearConsole();
                break;

            case "encrypt":
                if (!taskProgressBar.finished)
                {
                    Debug.Log("Cannot encrypt while encrypt/decrypt in progress");
                } else
                {
                    TaskFunction("Encrypt", 0.05f);
                    waitingAction = () => { EncryptFiles(parts); };
                }
                
                break;

            case "decrypt":
                // should add a timer here
                if (!taskProgressBar.finished)
                {
                    Debug.Log("Cannot decrypt while encrypt/decrypt in progress");
                }
                else
                {
                    TaskFunction("Decrypt", 0.05f);
                    // will be executed when done
                    waitingAction = () => { DecryptFiles(parts); };
                }
                break;

            case "transfer":
                if (parts.Length < 2)
                {
                    TaskFunction("Transfer", 0.025f);
                }
                else
                {

                }
                break;

            default:
                Print("Unknown command");
                break;
        }

        PrintPrompt();
    }

    void TaskFunction(string taskOperation, float fillUpSpeed)
    {

        popupText.text = taskOperation + "ing file...";
        popupWindow.SetActive(true);
        taskProgressBar.StartProgress(fillUpSpeed);
    }

    void ChangeDirectory(string folderName)
    {
        if (folderName == "..")
        {
            if (currentFolder.parent != null)
                currentFolder = currentFolder.parent;
            return;
        }

        FileNode target = currentFolder.GetSubFolder(folderName);

        if (target != null)
        {
            currentFolder = target;
        }
        else
        {
            Print("Directory not found");
        }
    }

    void ListFolders()
    {
        if (currentFolder.children.Count == 0)
        {
            Print("(empty)");
            return;
        }

        foreach (FileNode f in currentFolder.children)
        {
            Print(f.name);
        }
    }

    void ClearConsole()
    {
        outputTxt.text = "";
    }

    void SetFileEncryption(string fileName, bool encrypted)
    {
        // I WILL FIX THIS IF ELSE HELL LATER
        FileNode foundFile = null;
        FileNode searchParent = fileName[0] == '/' ? root : currentFolder;
        string fileNameStripped = fileName;
        if (fileName == "./") { foundFile = currentFolder; }
        if (fileName.StartsWith("./") && fileName.Length > 2) { fileNameStripped = fileName[2..]; }
        if (fileName[0] == '/') { fileNameStripped = fileName[1..]; }

        if (foundFile == null)
        {
            foundFile = searchParent.FindFileNode(fileNameStripped);
        }

        Debug.Log("foundFile " + foundFile.name);
        foundFile.encrypted = encrypted;

        // find task with file name of file
        Task foundTask = taskManager.searchTask(encrypted ? "encrypt" : "decrypt", foundFile.name);

        taskManager.completeTask(foundTask);

        Debug.Log("found file " + foundFile.name + "and encrypted is " + foundFile.encrypted);
    }

    void HandleCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            PrintPrompt();
            return;
        }

        Print(GetCurrentPath() + " > " + input);

        commandHistory.Add(input);
        historyIndex = commandHistory.Count;

        RunCommand(input);

        inputTxt.text = "";
        inputTxt.ActivateInputField();
    }

    string GetCurrentPath()
    {
        FileNode temp = currentFolder;
        string path = "";

        while (temp != null)
        {
            path = "/" + temp.name + path;
            temp = temp.parent;
        }

        return path;
    }

    void PrintPrompt()
    {
        Print(GetCurrentPath() + " >");
    }

    void Print(string message)
    {
        outputTxt.text += "\n" + message;

        Canvas.ForceUpdateCanvases();

        // scrollRect.verticalNormalizedPosition = 0f;
    }
}
