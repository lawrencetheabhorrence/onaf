using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class MainMenuTests
{
    [UnitySetUp]
    public IEnumerator SetUp()
    {
        var op = SceneManager.LoadSceneAsync("Scenes/MainMenu", LoadSceneMode.Additive);
        yield return op;
        
        var mainmenu = SceneManager.GetSceneByName("MainMenu");
        SceneManager.SetActiveScene(mainmenu);
    }

    [UnityTest]
    public IEnumerator StartButtonLoadingSequence()
    {
        Button startButton = GameObject.Find("Canvas/Button").GetComponent<Button>();
        startButton.onClick.Invoke();
        yield return null;
        
        Assert.That(SceneManager.GetActiveScene().name == "12AM", "Does not go to 12AM Scene. Current Scene is: " + SceneManager.GetActiveScene().name);
        // wait 4 seconds + 1 frame
        yield return new WaitForSeconds(4f);
        yield return null;
        Assert.That(SceneManager.GetActiveScene().name == "MainRoom", "Does not go to MainRoom Scene. Current Scene is: " + SceneManager.GetActiveScene().name);
    }
    
    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Scene scene = SceneManager.GetActiveScene();
        yield return SceneManager.UnloadSceneAsync(scene);
    }
}