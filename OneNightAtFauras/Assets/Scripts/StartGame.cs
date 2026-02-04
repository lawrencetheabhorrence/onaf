using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    // Starts the 12AM Transition into the Game from MainMenu.
    public void Start12AM()
    {
        SceneManager.LoadScene("12AM");
    }
}
