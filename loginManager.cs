using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField usernameInput;   // Renamed from emailInput
    public TMP_InputField passwordInput;
    public GameObject errorText;   // TMP object for error

    public string correctUsername = "sean";   // Updated username
    public string correctPassword = "1234";

    public string sceneToLoad = "SampleScene";

    public void TryLogin()
    {
        if (usernameInput.text == correctUsername && passwordInput.text == correctPassword)
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            errorText.SetActive(true);
        }
    }
}
