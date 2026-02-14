using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int width = 16; // The width of the floor grid
    public int height = 10; // The height of the floor grid
    //public int tilesize = 1;

    public float moveSpeed = 0.2f;
    public Vector2 direction = Vector2.right;

    //length of snake body
    public int bodyLength = 0;

    //Game Objects
    Floor floor;
    Food food;
    Snake snake;

    //prefabs
    public GameObject wallPrefab; // Prefab for the wall

    public Button menuBtn;
    public Button exitBtn;
    public AudioSource audio_effect;
    public AudioClip exitSound;
    public AudioClip clickSound;

    // Start is called before the first frame update
    void Start()
    {       
        floor = FindObjectOfType<Floor>();
        floor.GenerateFloor(width,height);
        GenerateWalls();
        snake = FindObjectOfType<Snake>();
        snake.InitSnake();
        food = FindObjectOfType<Food>();
        food.InitFood();

        exitBtn.onClick.AddListener(exitGame);
        menuBtn.onClick.AddListener(goToMenu);
    }
    void goToMenu()
    {
        audio_effect.clip = clickSound;
        audio_effect.Play();
        StartCoroutine("MenuAfterTime");
    }

    IEnumerator MenuAfterTime()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("StartMenu");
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

    private void GenerateWalls()
    {

        // Generate top and bottom walls
        for (int x = -width/2-1; x < width/2+1; x++)
        {
            Vector3 topWallPosition = new Vector3(x+1 / 2.0f, -height/2-1/2.0f, 0);
            Vector3 bottomWallPosition = new Vector3(x+ 1 / 2.0f, height/2+1/2.0f, 0);

            Instantiate(wallPrefab, topWallPosition, Quaternion.identity, transform);
            Instantiate(wallPrefab, bottomWallPosition, Quaternion.identity, transform);
        }

        // Generate left and right walls
        for (int y = -height/2; y < height/2+1; y++)
        {
            Vector3 leftWallPosition = new Vector3(-width/2- 1 / 2.0f, y- 1 / 2.0f, 0);
            Vector3 rightWallPosition = new Vector3(width/2+1 / 2.0f, y- 1 / 2.0f, 0);

            Instantiate(wallPrefab, leftWallPosition, Quaternion.identity, transform);
            Instantiate(wallPrefab, rightWallPosition, Quaternion.identity, transform);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    
}
