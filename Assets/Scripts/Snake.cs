using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Snake : MonoBehaviour
{
    public Transform segmentPrefab;
    public Vector2Int direction = Vector2Int.right;
    //public float speed = 20f;
    //public float speedMultiplier = 1f;
    public float movePerSecond;
    public int initialSize = 2;
    public Material bodyMat;

    //0 if game over
    private int moveSpeed = 1;

    public int segmentThreshold;
    public int bodyToRemove;
    public int bodyRemoveDifference;
    public int bodyRemoveWaitSeconds;
    public int nowRemoving;

    public bool timerOn;
    public Color blinkStartColor;
    public Color blinkEndColor;
    public float blinkSpeed;

    Food food;

    public TMP_Text lengthText;
    public GameObject inGameUI;
    public GameObject ResultUI;
    public TMP_Text ResultScore;
    public TMP_Text rmvAmountText;
    public TMP_Text timeText;
    public float timeElapsed;

    [Header("BGM")]
    public AudioSource audio_main;
    public AudioClip slowBGM;
    public AudioClip fastBGM;
    public AudioClip ResultBGM;
    public int fastestThreshold;
    public AudioClip fastestBGM;
    [Header("Sound Effect")]
    public AudioSource audio_effect;
    public AudioClip collectSound;
    public AudioClip hitSound;
    public AudioClip removeEffect;

    private readonly List<Transform> segments = new List<Transform>();
    //private Vector2Int input;
    //private float nextUpdate;

    private void Start()
    {

    }

    private void Update()
    {
        HandleInput();
        UpdateTime();
        /*if (timerOn)
        {
            for (int i = 0; i < nowRemoving; i++)
            {
                Transform currBody = segments[segments.Count - 1 - i];
                currBody.gameObject.GetComponent<Renderer>().material.color = Color.Lerp(blinkStartColor, blinkEndColor, Mathf.PingPong(Time.time * blinkSpeed, 1));
            }
        }*/
    }

    void UpdateTime()
    {
        timeElapsed += Time.deltaTime;
        int seconds = ((int)timeElapsed % 60);
        int minutes = ((int)timeElapsed / 60);
        timeText.text = string.Format("{0:00} : {1:00}", minutes, seconds);
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (direction != Vector2Int.down)
                direction = Vector2Int.up;
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (direction != Vector2Int.up)
                direction = Vector2Int.down;
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (direction != Vector2Int.right)
                direction = Vector2Int.left;
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (direction != Vector2Int.right)
                direction = Vector2Int.right;
        }
    }

    private void FixedUpdate()
    {
        if (moveSpeed > 0)
        {
            // Set each segment's position to be the same as the one it follows. We
            // must do this in reverse order so the position is set to the previous
            // position, otherwise they will all be stacked on top of each other.
            for (int i = segments.Count - 1; i > 0; i--)
            {
                segments[i].position = segments[i - 1].position;
            }

            // Move the snake in the direction it is facing
            // Round the values to ensure it aligns to the grid
            float x = transform.position.x + direction.x;
            float y = transform.position.y + direction.y;
            transform.position = new Vector2(x, y);
        }
    }

    public void SwitchBGM()
    {
        if (segments.Count <= segmentThreshold && audio_main.clip != slowBGM)
        {
            audio_main.clip = slowBGM;
            audio_main.Play();
        }
        else if (segments.Count > segmentThreshold && segments.Count <= fastestThreshold && audio_main.clip != fastBGM)
        {
            audio_main.clip = fastBGM;
            audio_main.Play();
        }
        else if (segments.Count > fastestThreshold && audio_main.clip != fastestBGM)
        {
            audio_main.clip = fastestBGM;
            audio_main.Play();
        }
    }

    public void Grow(int amount)
    {
        audio_effect.clip = collectSound;
        audio_effect.Play();

        if (timerOn)
        {
            timerOn = false;
            StopCoroutine("BodyGoneCountdown");
            rmvAmountText.text = bodyToRemove.ToString();
            for (int i = 0; i < nowRemoving; i++)
            {
                Transform currBody = segments[segments.Count - 1 - i];
                currBody.gameObject.GetComponent<Renderer>().material = bodyMat;
                //currBody.gameObject.GetComponent<Renderer>().material.color = blinkStartColor;
            }
        }

        for (int i = 0; i < amount; i++)
        {
            Transform segment = Instantiate(segmentPrefab);
            segment.position = segments[segments.Count - 1].position;
            segments.Add(segment);
        }
        lengthText.text = segments.Count.ToString();
        SwitchBGM();


        if (segments.Count > segmentThreshold)
        {
            //Start timer
            StartCoroutine("BodyGoneCountdown", bodyToRemove);
        }
    }

    private IEnumerator BodyGoneCountdown(int numToRemove)
    {
        timerOn = true;
        nowRemoving = numToRemove;
        rmvAmountText.text = numToRemove.ToString();
        yield return new WaitForSeconds(bodyRemoveWaitSeconds/5.0f);
        ChangeColor(numToRemove);
        yield return new WaitForSeconds(bodyRemoveWaitSeconds/5.0f);
        ChangeColor(numToRemove);
        yield return new WaitForSeconds(bodyRemoveWaitSeconds/5.0f);
        ChangeColor(numToRemove);
        yield return new WaitForSeconds(bodyRemoveWaitSeconds/5.0f);
        ChangeColor(numToRemove);
        yield return new WaitForSeconds(bodyRemoveWaitSeconds / 5.0f);
        Debug.Log("Removing " + numToRemove + " from " + segments.Count);
        RemoveBody(numToRemove);
        food.DecreaseAmount();
        if (segments.Count > segmentThreshold)
        {
            StartCoroutine("BodyGoneCountdown", numToRemove + bodyRemoveDifference);
        }
    }

    private void ChangeColor(int numToRemove)
    {
        for (int i = 0; i < numToRemove; i++)
        {
            Transform currBody = segments[segments.Count - 1-i];
            Color currColor = currBody.gameObject.GetComponent<Renderer>().material.color;
            currBody.gameObject.GetComponent<Renderer>().material.color = new Color(currColor.r, currColor.g, currColor.b, currColor.a - 1 / 5f);
        }
    }

    private void RemoveBody(int numToRemove)
    {
        audio_effect.clip = removeEffect;
        audio_effect.Play();
        for (int i = 0; i < numToRemove; i++)
        {
            Transform currBody = segments[segments.Count - 1];
            segments.RemoveAt(segments.Count - 1);
            Destroy(currBody.gameObject);
        }
        timerOn = false;
        lengthText.text = segments.Count.ToString();
        SwitchBGM();
    }

    public void InitSnake()
    {
        Time.fixedDeltaTime = movePerSecond;
        direction = Vector2Int.right;

        // Start at 1 to skip destroying the head
        for (int i = 1; i < segments.Count; i++)
        {
            Destroy(segments[i].gameObject);
        }

        //add this as the head
        segments.Add(transform);

        // -1 since the head is already in the list
        for (int i = 0; i < initialSize - 1; i++)
        {
            Grow(1);
        }
        bodyMat = segments[1].gameObject.GetComponent<Renderer>().material;
        food = FindObjectOfType<Food>();
    }

    public bool Occupies(int x, int y)
    {
        Debug.Log("position: " + Mathf.FloorToInt(transform.position.x) + ", " + Mathf.FloorToInt(transform.position.y));
        foreach (Transform segment in segments)
        {
            if (Mathf.FloorToInt(segment.position.x) == x &&
                Mathf.FloorToInt(segment.position.y) == y)
            {
                return true;
            }
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Collided");
        if (other.gameObject.CompareTag("Food"))
        {
            Grow(food.amount);
            food.IncreaseAmount();
            food.Respawn();

        }
        else if (other.gameObject.CompareTag("Wall") || other.gameObject.CompareTag("Body"))
        {
            GameOver();
            Debug.Log("GameOver");
        }
    }

    private void GameOver()
    {
        audio_main.Stop();
        audio_effect.clip = hitSound;
        audio_effect.Play();
        moveSpeed = 0;
        if (timerOn)
        {
            StopCoroutine("BodyGoneCountdown");
        }
        StartCoroutine("ShowResult");

    }

    private IEnumerator ShowResult()
    {
        yield return new WaitForSeconds(2);
        audio_main.clip = ResultBGM;
        audio_main.Play();

        inGameUI.SetActive(false);
        ResultScore.text = segments.Count.ToString();
        ResultUI.SetActive(true);
    }
}
