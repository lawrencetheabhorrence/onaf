using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TerminalManager : MonoBehaviour
{
    // Headers for Inspector assignment
    [Header("UI")]
    public TMP_InputField inputTxt;
    public TMP_Text outputTxt;
    public ScrollRect scrollRect;

    public TextAsset fileJSON;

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
    public class FileNode {
        public string name;
        public string type;
        public FileNode[] children;
        public FileNode parent;

        public FileNode(string name, string type="file") {
            this.name = name;
            this.type=type;
        }
    }

    Folder root;
    Folder currentFolder;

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

    void assignParentsToChildNodes(FileNode parent) {
        Debug.Log("Parent: " + parent.name);
        foreach (FileNode childNode in parent.children) {
            childNode.parent = parent;
            assignParentsToChildNodes(childNode);
        }
    }

    void BuildFileSystem()
    {
        root = new Folder("Root");

        Folder documents = new Folder("Documents", root);
        Folder downloads = new Folder("Downloads", root);
        Folder games = new Folder("Games", root);

        root.subFolders.Add(documents);
        root.subFolders.Add(downloads);
        root.subFolders.Add(games);

        Folder notes = new Folder("Notes", documents);
        documents.subFolders.Add(notes);

        // parsed from JSON
        FileNode rootParsed = JsonUtility.FromJson<FileNode>(fileJSON.text);
        assignParentsToChildNodes(rootParsed);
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

            default:
                Print("Unknown command");
                break;
        }

        PrintPrompt();
    }

    void ChangeDirectory(string folderName)
    {
        if (folderName == "..")
        {
            if (currentFolder.parent != null)
                currentFolder = currentFolder.parent;
            return;
        }

        Folder target = currentFolder.GetSubFolder(folderName);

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
        if (currentFolder.subFolders.Count == 0)
        {
            Print("(empty)");
            return;
        }

        foreach (Folder f in currentFolder.subFolders)
        {
            Print(f.folderName);
        }
    }

    void ClearConsole()
    {
        outputTxt.text = "";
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
        Folder temp = currentFolder;
        string path = "";

        while (temp != null)
        {
            path = "/" + temp.folderName + path;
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

        scrollRect.verticalNormalizedPosition = 0f;
    }
}
