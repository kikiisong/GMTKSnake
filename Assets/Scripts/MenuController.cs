using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public Button startBtn;
    public Button exitBtn;

    public AudioSource audio_effect;
    public AudioClip exitSound;
    public AudioClip clickSound;

    public TMP_Text introText;
    public Color blinkStartColor;
    public Color blinkEndColor;
    public float blinkSpeed;

    // Start is called before the first frame update
    void Start()
    {
        exitBtn.onClick.AddListener(exitGame);
        startBtn.onClick.AddListener(startGame);
    }

    void startGame()
    {
        audio_effect.clip = clickSound;
        audio_effect.Play();
        StartCoroutine("StartAfterTime");
    }

    IEnumerator StartAfterTime()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("GameMain");
    }

    void exitGame()
    {
        audio_effect.clip = exitSound;
        audio_effect.Play();
        StartCoroutine("CloseAfterTime");
    }

    IEnumerator CloseAfterTime()
    {
        yield return new WaitForSeconds(1);
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        introText.color = Color.Lerp(blinkStartColor, blinkEndColor, Mathf.PingPong(Time.time * blinkSpeed, 1));
    }
}
