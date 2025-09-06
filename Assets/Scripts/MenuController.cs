using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public InputField inputField;

    public void StartGame()
    {
        if(inputField.text.Trim().Length > 0)
        {
            GameController.playerName = inputField.text;
        }
		RestartGame();
	}

	public void RestartGame()
	{
		SceneManager.LoadScene("Main");
	}

	public void ExitGame()
    {
        Application.Quit();
    }
}
