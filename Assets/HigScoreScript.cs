using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HigScoreScript : MonoBehaviour
{
    public static Text highScore;
    public static int highScoreValue;
    // Start is called before the first frame update
    void Start()
    {
        highScore = GetComponent<Text>();
        highScore.text = "Highscore " + PlayerPrefs.GetInt("HighScore",0).ToString();
    }
}
