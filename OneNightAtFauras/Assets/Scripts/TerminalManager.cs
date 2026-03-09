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
    }

    void HandleCommand(string input)
    {

    }

    void PrintPrompt()
    {

    }

    void Print(string message)
    {
        outputTxt.text += "\n" + message;

        Canvas.ForceUpdateCanvases();

        scrollRect.verticalNormalizedPosition = 0f;
    }
}
