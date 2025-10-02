using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TimerScript : MonoBehaviour
{
    public static int timeValue;
    Text time;
    // Start is called before the first frame update
    void Start()
    {
        timeValue = 121;
        time = GetComponent<Text>();
        
        InvokeRepeating("UpdateTimer", 0, 1);
        InvokeRepeating("GameOver", 120, 1);
    }

    // Update is called once per frame
    void UpdateTimer()
    {
        timeValue -= 1;
        time.text = "Time    " + timeValue.ToString();
    }

    void GameOver()
    {
        SceneManager.LoadScene(2);
    }
}
