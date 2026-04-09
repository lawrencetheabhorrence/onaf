using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class LaptopTests
{
    [UnitySetUp]
    public IEnumerator SetUp()
    {
        // https://stackoverflow.com/questions/79866489/how-to-wait-until-a-scene-is-loaded
        // load scene asynchronously so we can wait for it
        var op = SceneManager.LoadSceneAsync("Scenes/Laptop", LoadSceneMode.Additive);
        yield return op;
        
        Scene scene = SceneManager.GetSceneByName("Scenes/Laptop");
        SceneManager.SetActiveScene(scene);
    }
    // A Test behaves as an ordinary method
    [Test]
    public void CheckIfButtonsAreVisible()
    {
        GameObject goBack = GameObject.Find("GoBack Button");
        GameObject terminalButton = GameObject.Find("Terminal Button");
        GameObject cameraButton = GameObject.Find("Camera Button");
        
        Assert.IsTrue(SceneManager.GetActiveScene().name == "Laptop");
        Assert.IsNotNull(goBack);
        Assert.IsTrue(goBack.activeSelf);
        Assert.IsNotNull(terminalButton);
        Assert.IsTrue(terminalButton.activeSelf);
        Assert.IsNotNull(cameraButton);
        Assert.IsTrue(cameraButton.activeSelf);
        // Use the Assert class to test conditions
    }

    [Test]
    public void AllScreensInScene()
    {
        GameObject laptopScreen = GameObject.Find("Canvas/Screen/LaptopScreen");
        Assert.IsNotNull(laptopScreen, "LaptopScreen not found");
        GameObject terminalScreen = GameObject.Find("Canvas/Screen/TerminalScreen");
        Assert.IsNotNull(terminalScreen, "Terminal Screen not found");
        GameObject cameraScreen = GameObject.Find("Canvas/Screen/CameraScreen");
        Assert.IsNotNull(cameraScreen, "Camera Screen not found");
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator TerminalButtonGoesToTerminal()
    {
        //terminal should not be activated when on load
        GameObject terminalView = GameObject.Find("Canvas/Screen/TerminalScreen");
        Assert.IsNotNull(terminalView, "Terminal View not found");
        Assert.IsFalse(terminalView.activeSelf, "Terminal View is still active");
        
        // press terminal button
        Button terminalButton = GameObject.Find("Terminal Button").GetComponent<Button>();
        Assert.IsNotNull(terminalButton, "Terminal Button not found");
        terminalButton.onClick.Invoke();
        yield return null;

        // is terminal active?
        Assert.IsTrue(terminalView.activeSelf, "Terminal View is inactive");
    }

    [UnityTest]
    public IEnumerator CameraButtonGoesToCameraScreen()
    {
        
        //terminal should not be activated when on load
        GameObject cameraView = GameObject.Find("Canvas/Screen/CameraScreen");
        Assert.IsNotNull(cameraView, "Camera View not found");
        Assert.IsFalse(cameraView.activeSelf, "Camera View is still active");
        
        // press terminal button
        Button cameraButton = GameObject.Find("Camera Button").GetComponent<Button>();
        Assert.IsNotNull(cameraButton, "Camera Button not found");
        cameraButton.onClick.Invoke();
        yield return null;

        // is terminal active?
        Assert.IsTrue(cameraView.activeSelf, "Camera View is inactive");
    }

    [UnityTest]
    public IEnumerator GoBackButtonGoesToOffice()
    {
        Button goBack = GameObject.Find("GoBack Button").GetComponent<Button>();
        goBack.onClick.Invoke();
        yield return null;
        
        Scene scene =  SceneManager.GetActiveScene();
        Assert.IsFalse(scene.name == "Laptop", "Still inside Laptop");
        Assert.IsTrue(scene.name == "MainRoom", "Not inside the office");
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Scene scene = SceneManager.GetActiveScene();
        yield return SceneManager.UnloadSceneAsync(scene);
    }
}
