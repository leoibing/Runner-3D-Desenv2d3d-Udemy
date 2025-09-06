using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    public Text score;
    public Text scoreBackground;

    void Start()
    {

    }

    void Update()
    {
        if (score != null)
        {
            score.text = "SCORE: " + GameController.score.ToString();
            scoreBackground.text = "SCORE: " + GameController.score.ToString();

        }
    }
}
