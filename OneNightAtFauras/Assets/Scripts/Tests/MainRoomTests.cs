using System.Collections;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class MainRoomTests : InputTestFixture
{
    static bool checkIfInViewport(GameObject gameObject)
    {
        var viewportPos = Camera.main.WorldToViewportPoint(gameObject.transform.position);
        return (viewportPos.x >= 0 && viewportPos.x <= 1) && (viewportPos.y >= 0 && viewportPos.y <= 1);
    }
    
    [UnitySetUp]
    public IEnumerator SetUp()
    {
        var op = SceneManager.LoadSceneAsync("MainRoom");
        yield return op;
        
        var mainroom = SceneManager.GetSceneByName("MainRoom");
        SceneManager.SetActiveScene(mainroom);
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest, Order(1)]
    public IEnumerator PanLeftHideButtonVisible()
    {
        var backdrop = GameObject.Find("Backdrop");
        Assert.IsNotNull(backdrop, "Backdrop not found");
        var mouse = InputSystem.AddDevice<Mouse>();
        Set(mouse.position, new Vector2(0, Screen.height / 2));
        Transform lastPosition = backdrop.transform;
        // keep panning until we stop
        while (true)
        {
            yield return new WaitForSeconds(1);
            Transform latestPosition = backdrop.transform;
            if (latestPosition.position == lastPosition.position) break;
            lastPosition = latestPosition;
        }
        // Use the Assert class to test conditions.
        GameObject leftButton = GameObject.Find("Backdrop/Left/Canvas/Left Hide Button");
        var isButtonVisible = checkIfInViewport(leftButton);
        Assert.IsTrue(isButtonVisible, "Left Hide Button is not visible");
        InputSystem.RemoveDevice(mouse);
    }

    [UnityTest, Order(2)]
    public IEnumerator HideLeft()
    {
        Button hideLeftButton = GameObject.Find("Backdrop/Left/Canvas/Left Hide Button").GetComponent<Button>();
        Assert.NotNull(hideLeftButton, "Hide Left Button not found");
        hideLeftButton.onClick.Invoke();
        yield return new WaitForSeconds(2);

        GameObject unHideLeftButton = GameObject.Find("Backdrop/Left Hide View/Canvas/Left Unhide Button");
        Assert.IsTrue(checkIfInViewport(unHideLeftButton), "Unhide Left Button not in view");
    }
    
    [UnityTest, Order(3)]
    public IEnumerator UnhideLeft()
    {
        // set initial position
        GameObject backdrop = GameObject.Find("Backdrop");
        backdrop.transform.position = new Vector3(-15, 90, 0);
        
        GameObject unhideLeft =  GameObject.Find("Backdrop/Left Hide View/Canvas/Left Unhide Button");
        Button unhideLeftButton = unhideLeft.GetComponent<Button>();
        Assert.NotNull(unhideLeftButton, "Unhide Left Button not found");
        Assert.IsTrue(unhideLeftButton.isActiveAndEnabled, "Unhide Left Button is inactive or disabled");
        Assert.IsTrue(checkIfInViewport(unhideLeft), "Unhide Left Button not in view");
        unhideLeftButton.onClick.Invoke();
        yield return new WaitForSeconds(2);
        
        GameObject hideLeftButton = GameObject.Find("Backdrop/Left/Canvas/Left Hide Button");
        Assert.IsTrue(checkIfInViewport(hideLeftButton), "Hide Left Button not in view");
    }
    
    [UnityTest, Order(4)]
    public IEnumerator PanRightHideButtonVisible()
    {
        var backdrop = GameObject.Find("Backdrop");
        Assert.IsNotNull(backdrop, "Backdrop not found");
        var mouse = InputSystem.AddDevice<Mouse>();
        Set(mouse.position, new Vector2(Screen.width, Screen.height / 2));
        Transform lastPosition = backdrop.transform;
        // keep panning until we stop
        while (true)
        {
            yield return new WaitForSeconds(1);
            Transform latestPosition = backdrop.transform;
            if (latestPosition.position == lastPosition.position) break;
            lastPosition = latestPosition;
        }
        // Use the Assert class to test conditions.
        GameObject rightButton = GameObject.Find("Backdrop/Right/Canvas/Right Hide Button");
        var isButtonVisible = checkIfInViewport(rightButton);
        Assert.IsTrue(isButtonVisible, "Right Hide Button is not visible");
        InputSystem.RemoveDevice(mouse);
    }
    
    [UnityTest, Order(5)]
    public IEnumerator HideRight()
    {
        Button hideRightButton = GameObject.Find("Backdrop/Right/Canvas/Right Hide Button").GetComponent<Button>();
        Assert.NotNull(hideRightButton, "Hide Right Button not found");
        hideRightButton.onClick.Invoke();
        yield return new WaitForSeconds(2);

        GameObject unHideRightButton = GameObject.Find("Backdrop/Right Hide View/Canvas/Right Unhide Button");
        checkIfInViewport(unHideRightButton);
    }

    
    [UnityTest, Order(6)]
    public IEnumerator UnhideRight()
    {
        // set initial position
        GameObject backdrop = GameObject.Find("Backdrop");
        backdrop.transform.position = new Vector3(-200, 90, 0);
        
        GameObject unhideRight =  GameObject.Find("Backdrop/Right Hide View/Canvas/Right Unhide Button");
        Button unhideRightButton = unhideRight.GetComponent<Button>();
        Assert.NotNull(unhideRightButton, "Unhide Right Button not found");
        Assert.IsTrue(unhideRightButton.isActiveAndEnabled, "Unhide Right Button is inactive or disabled");
        Assert.IsTrue(checkIfInViewport(unhideRight), "Unhide Right Button not in view");
        unhideRightButton.onClick.Invoke();
        yield return new WaitForSeconds(2);
        
        GameObject hideRightButton = GameObject.Find("Backdrop/Right/Canvas/Right Hide Button");
        Assert.IsTrue(checkIfInViewport(hideRightButton), "Hide Right Button not in view");
    }
}
