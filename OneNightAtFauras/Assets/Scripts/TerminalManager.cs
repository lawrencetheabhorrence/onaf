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
}
