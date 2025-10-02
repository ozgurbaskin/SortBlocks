using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPoint : MonoBehaviour
{
    Text point;
    AudioClip gameOverClip;
    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        point = GetComponent<Text>();
        point.text = PointScript.pointValue.ToString();

        audioSource = GetComponent<AudioSource>();
        gameOverClip = Resources.Load<AudioClip>("Sounds/gameOver");
        audioSource.PlayOneShot(gameOverClip);

    }
}
