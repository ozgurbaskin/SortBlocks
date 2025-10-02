using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PointScript : MonoBehaviour
{
    public static int pointValue;
    Text point;
    // Start is called before the first frame update
    void Start()
    {
        pointValue = 0;
        point = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        point.text = "Score  " + pointValue.ToString();
        if(pointValue > PlayerPrefs.GetInt("HighScore",0))
        {
            PlayerPrefs.SetInt("HighScore",pointValue);
            HigScoreScript.highScore.text = "Highscore " + pointValue.ToString();
        }
    }
}
