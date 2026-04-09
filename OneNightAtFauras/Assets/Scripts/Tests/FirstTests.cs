using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class FirstTests
{

    [SetUp]
    public void FirstTestsSetUp()
    {
        SceneManager.LoadScene("Laptop", LoadSceneMode.Single);
        Scene loadedScene = SceneManager.GetSceneByName("Laptop");
        SceneManager.SetActiveScene(loadedScene);
    }
    // A Test behaves as an ordinary method
    [Test]
    public void CheckCurrentSceneIsLaptop()
    {
        Scene curScene = SceneManager.GetActiveScene(); 
        Debug.Log(curScene.name);
        GameObject[] obs = curScene.GetRootGameObjects();
        foreach (GameObject obj in obs)
        {
            Debug.Log(obj.name);
        }
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator FirstTestsWithEnumeratorPasses()
    {
        // Use the Assert class to test conditions.
        // Use yield to skip a frame.
        yield return null;
    }
}
