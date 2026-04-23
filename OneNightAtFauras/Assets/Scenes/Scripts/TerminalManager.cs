using System;
using System.Collections;
using System.Collections.Generic;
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
    // public ProgressBar taskProgressBar;
    // public TMP_Text popupText;      // Text inside popup
    // public GameObject popupWindow;
    [Header("Progress Bar")]
    public GameObject progressBarPrefab; // drag prefab here
    public Transform uiParent;           // where it spawns (Canvas)

    public TaskManager taskManager;
    public TaskRunner taskRunner;

    public TextAsset fileJSON;

    List<string> commandHistory = new List<string>();
    int historyIndex = -1;
    string SavePath => Application.persistentDataPath + "/files_save.json";

    [SerializeField] private AudioClip newLineSoundClip;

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
        public FileNode parent;
        public FileNode[] children;

        public FileNode(string name, string type = "file")
        {
            this.name = name;
            this.type = type;
        }

        public FileNode GetSubFolder(string name)
        {
            return Array.Find(this.children, f => ((f.name.ToLower() == name.ToLower()) && (f.type == "folder")));
        }

        public FileNode FindFileNode(string[] pathParts)
        {
            Debug.Log("Searching in node: " + this.name + "; search term is " + pathParts[0]);
            FileNode foundChild = null;
            if (pathParts.Length < 1)
            {
                Debug.Log("invalid path given to FindFileNode");
                return foundChild;
            }

            foundChild = Array.Find(this.children, f => (f.name.ToLower() == pathParts[0].ToLower()));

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

    // Function for checking if valid encryption/decryption
    FileNode GetFileNode(string fileName)
{
    FileNode foundFile = null;
    FileNode searchParent = fileName[0] == '/' ? root : currentFolder;
    string fileNameStripped = fileName;

    if (fileName == "./") return currentFolder;

    if (fileName.StartsWith("./") && fileName.Length > 2)
        fileNameStripped = fileName[2..];

    if (fileName[0] == '/')
        fileNameStripped = fileName[1..];

    foundFile = searchParent.FindFileNode(fileNameStripped);

    return foundFile;
}

    void Start()
    {
        BuildFileSystem();
        currentFolder = root;

        inputTxt.onSubmit.AddListener(HandleCommand);

        Print("---Console Ready---");
        PrintPrompt();
    }

    void Update()
    {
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
        // // parsed from JSON
        // FileNode rootParsed = JsonUtility.FromJson<FileNode>(fileJSON.text);
        // assignParentsToChildNodes(rootParsed);
        // root = rootParsed;
        // currentFolder = rootParsed;
        if (System.IO.File.Exists(SavePath))
        {
            // Load saved file
            string json = System.IO.File.ReadAllText(SavePath);
            root = JsonUtility.FromJson<FileNode>(json);
        }
        else
        {
            // Load template (first time only)
            root = JsonUtility.FromJson<FileNode>(fileJSON.text);
        }

        assignParentsToChildNodes(root);
        currentFolder = root;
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
                if (parts.Length == 2)
                {
                    string fileName = parts[1];

                    // Ensures file exists.
                    FileNode file = GetFileNode(fileName);
                    if (file == null)
                    {
                        Print("File not found");
                        break;
                    }
                    // Ensures file is meant to be decrypted.
                    Task foundTask = taskManager.searchTask("encrypt", file.name);
                    if (foundTask == null)
                    {
                        Print("This file is not part of any encrypt task");
                        break;
                    }

                    TaskFunction("Encrypt", 0.05f, () =>
                    {
                        SetFileEncryption(fileName, true);
                        Print("File " + fileName + " encrypted");
                    });
                }
                else
                {
                    TaskFunction("Encrypt", 0.05f, () =>
                    {
                        currentFolder.encrypted = true;
                        Print("Current folder encrypted");
                    });
                }
                break;

            case "decrypt":
                if (parts.Length == 2)
                {
                    string fileName = parts[1];

                    // Ensures file exists.
                    FileNode file = GetFileNode(fileName);
                    if (file == null)
                    {
                        Print("File not found");
                        break;
                    }
                    // Ensures file is meant to be decrypted.
                    Task foundTask = taskManager.searchTask("decrypt", file.name);
                    if (foundTask == null)
                    {
                        Print("This file is not part of any decrypt task");
                        break;
                    }

                    TaskFunction("Decrypt", 0.05f, () =>
                    {
                        SetFileEncryption(fileName, false);
                        Print("File " + fileName + " decrypted");
                    });
                }
                else
                {
                    TaskFunction("Decrypt", 0.05f, () =>
                    {
                        currentFolder.encrypted = false;
                        Print("Current folder decrypted");
                    });
                }
                break;

            // case "transfer":
            //     if (parts.Length < 2)
            //     {
            //         TaskFunction("Transfer", 0.025f);
            //     }
            //     else
            //     {

            //     }
            //     break;

            default:
                Print("Unknown command");
                break;
        }

        SoundManager.instance.PlaySoundClip(newLineSoundClip, transform, 1f);
        PrintPrompt();
    }

    void TaskFunction(string taskOperation, float fillUpSpeed, System.Action onComplete)
    {
        // StartCoroutine(TaskRoutine(taskOperation, fillUpSpeed, onComplete));
        // TaskRunner.Instance.RunTask(fillUpSpeed, onComplete);

        // SPAWN UI FIRST
        GameObject instance = Instantiate(progressBarPrefab, uiParent);

        ProgressBar pb = instance.GetComponent<ProgressBar>();

        TMP_Text text = pb.ProgressBarText;
        text.text = taskOperation + "ing file...";

        // start visual animation
        pb.StartProgress(fillUpSpeed);

        // ⚙ run actual logic in background
        TaskRunner.Instance.RunTask(fillUpSpeed, () =>
        {
            onComplete?.Invoke();

            // optional: close UI after logic completes
            if (instance != null)
                Destroy(instance, 1.5f);
        });
    }

    IEnumerator TaskRoutine(string taskOperation, float fillUpSpeed, System.Action onComplete)
    {
        // Create new instance
        GameObject instance = Instantiate(progressBarPrefab, uiParent);

        ProgressBar pb = instance.GetComponent<ProgressBar>();

        // Get text from prefab
        TMP_Text text = pb.ProgressBarText;
        text.text = taskOperation + "ing file...";

        // Start progress
        pb.StartProgress(fillUpSpeed);

        // Wait until finished
        // yield return new WaitUntil(() => pb.finished);
        yield return new WaitForSeconds(10f);

        // Execute action AFTER progress
        onComplete?.Invoke();

        // Wait a bit before destroying (so user sees "finished")
        yield return new WaitForSeconds(2f);

        Destroy(instance); // CLEANUP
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
        if (currentFolder.children.Length == 0)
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
