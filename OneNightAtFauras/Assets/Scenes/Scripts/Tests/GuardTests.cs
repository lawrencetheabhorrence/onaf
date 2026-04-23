using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class GuardTests
{
    [UnitySetUp]
    public IEnumerator SetUp()
    {
        var op = SceneManager.LoadSceneAsync("MainRoom");
        yield return op;
        
        var mainroom = SceneManager.GetSceneByName("MainRoom");
        SceneManager.SetActiveScene(mainroom);
    }

    private bool myApproximate(float a, float b, float tolerance)
    {
        return (Mathf.Abs(a - b) < tolerance);
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator GuardSpawnsWithinBoundDelays()
    {
        // get set min and max delay
        var GuardManager = GameObject.Find("GuardManager");
        GuardAI GuardScript = GuardManager.GetComponent<GuardAI>();
        float minDelay = GuardScript.minSpawnDelay;
        float maxDelay = GuardScript.maxSpawnDelay;
        
        var timeElapsed = 0f;
        
        // go to laptop
        var laptopButton = GameObject.Find("Access Laptop").GetComponent<Button>();
        laptopButton.onClick.Invoke();
        yield return null;

        var cameraGuardManager = GameObject.Find("CameraGuardManager");
        var cameraGuardScript = cameraGuardManager.GetComponent<GuardCamIndicator>();
        var guardLeft = cameraGuardScript.guardCameraLeft;
        var guardRight = cameraGuardScript.guardCameraRight;

        while (!(guardLeft.activeInHierarchy || guardRight.activeInHierarchy))
        {
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        
        Assert.That(myApproximate(timeElapsed, minDelay, 0.5f) || minDelay < timeElapsed, Is.True, "Guard entered too early. Time elapsed: " + timeElapsed);
        Assert.That(myApproximate(timeElapsed, minDelay, 0.5f) || maxDelay > timeElapsed, Is.True, "Guard entered too late. Time elapsed: " + timeElapsed);
    }

    [UnityTest]
    public IEnumerator GuardStaysInCameraForGivenTime()
    {
        var GuardManager = GameObject.Find("GuardManager");
        GuardAI GuardScript = GuardManager.GetComponent<GuardAI>();
        yield return new WaitUntil(() => GuardScript.currentState == GuardAI.GuardState.OnCamera);
        float cameraTime = GuardScript.timeOnCamera;

        
        // go to laptop
        var laptopButton = GameObject.Find("Access Laptop").GetComponent<Button>();
        laptopButton.onClick.Invoke();
        yield return null;
        
        var cameraGuardManager = GameObject.Find("CameraGuardManager");
        var guardCamScript = cameraGuardManager.GetComponent<GuardCamIndicator>();
        var guardLeft = guardCamScript.guardCameraLeft;
        var guardRight = guardCamScript.guardCameraRight;
        var isLeft = GuardScript.isLeftDoor;
        Assert.That((isLeft && guardLeft.activeInHierarchy) || (!isLeft && guardRight.activeInHierarchy), Is.True, "Guard is not in camera");
        
        var backToOfficeButton = GameObject.Find("GoBack Button").GetComponent<Button>();
        backToOfficeButton.onClick.Invoke();
        yield return null;
        
        var guardRoomRight = GuardScript.guardSpriteRight;
        var guardRoomLeft = GuardScript.guardSpriteLeft;
        
        var timeElapsed = 0f;

        while (GuardScript.currentState == GuardAI.GuardState.OnCamera)
        {
            Assert.That((isLeft && guardRoomLeft.activeInHierarchy) || (!isLeft && guardRoomRight.activeInHierarchy), Is.False, "Guard is too early. Right: " + guardRoomRight.activeInHierarchy + ". Left: " + guardRoomLeft.activeInHierarchy);
            timeElapsed += Time.deltaTime;
            yield return null;
        } 
        
        Assert.That(myApproximate(timeElapsed, cameraTime, 0.5f), "Guard is not at camera for correct amount of time. Time elapsed: " + timeElapsed + ". Camera time:  " + cameraTime);
        Assert.That(GuardScript.currentState == GuardAI.GuardState.AtDoor, "Guard is not at the door. Current state: "  + GuardScript.currentState);

        Assert.That((isLeft && guardRoomLeft.activeInHierarchy) || (!isLeft && guardRoomRight.activeInHierarchy), Is.True, "Guard sprite is not visible. Right: " + guardRoomRight.activeInHierarchy + ". Left: " + guardRoomLeft.activeInHierarchy);
    }

    [UnityTest]
    public IEnumerator GameOverWhenNotHiding()
    {
        var GuardManager = GameObject.Find("GuardManager");
        GuardAI GuardScript = GuardManager.GetComponent<GuardAI>();
        yield return new WaitUntil(() => GuardScript.currentState == GuardAI.GuardState.AtDoor);
        // give some time for it to load
        yield return new WaitForSeconds(5f);
        Scene currentScene =  SceneManager.GetActiveScene();
        Assert.That(currentScene.name == "GameOver", "Not yet game over. Current Scene: " + currentScene.name);
    }

    [UnityTest]
    public IEnumerator NoGameOverWhenHiding()
    {
        var GuardManager = GameObject.Find("GuardManager");
        GuardAI GuardScript = GuardManager.GetComponent<GuardAI>();
        yield return new WaitUntil(() => GuardScript.currentState == GuardAI.GuardState.OnCamera);
        Button hideButton = GuardScript.isLeftDoor ? GameObject.Find("Left Hide Button").GetComponent<Button>() : GameObject.Find("Right Hide Button").GetComponent<Button>();
        hideButton.onClick.Invoke();
        yield return null;
        yield return new WaitUntil(() => GuardScript.currentState == GuardAI.GuardState.AtDoor);
        var timeElapsed = 0f;
        while (GuardScript.currentState == GuardAI.GuardState.AtDoor)
        {
            timeElapsed += Time.deltaTime;
        }
        
        Assert.That(GuardScript.currentState == GuardAI.GuardState.Inactive, "Guard is in wrong state. Current state: " + GuardScript.currentState);
        Assert.That(myApproximate(timeElapsed, GuardScript.timeAtDoor, 0.5f), "Waiting time for guard at door is wrong. Time elapsed: " + timeElapsed, ". Correct time: " + GuardScript.timeAtDoor);
    }

    [UnityTest]
    public IEnumerator GameOverWhenHidingAtWrongSide()
    {
        
        var GuardManager = GameObject.Find("GuardManager");
        GuardAI GuardScript = GuardManager.GetComponent<GuardAI>();
        yield return new WaitUntil(() => GuardScript.currentState == GuardAI.GuardState.OnCamera);
        Button hideButton = !GuardScript.isLeftDoor ? GameObject.Find("Left Hide Button").GetComponent<Button>() : GameObject.Find("Right Hide Button").GetComponent<Button>();
        hideButton.onClick.Invoke();
        yield return null;
        yield return new WaitUntil(() => GuardScript.currentState == GuardAI.GuardState.AtDoor);
        // give some time for it to load
        yield return new WaitForSeconds(5f);
        Scene currentScene =  SceneManager.GetActiveScene();
        Assert.That(currentScene.name == "GameOver", "Not yet game over. Current Scene: " + currentScene.name);
    }
}
