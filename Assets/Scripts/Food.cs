using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Food : MonoBehaviour
{
    public int x_max;
    public int x_min;
    public int y_max;
    public int y_min;
    private Snake snake;
    public int amount;
    public int difference;
    public TMP_Text amountText;

    private void Awake()
    {
    }

    private void Start()
    {

    }

    public void InitFood()
    {
        snake = FindObjectOfType<Snake>();
        Respawn();
    }

    public void DecreaseAmount()
    {
        if(amount > 1)
        {
            amount -= difference;
        }
        if(amount < 1)
        {
            amount = 1;
        }
        amountText.text = amount.ToString();
    }

    public void IncreaseAmount()
    {
       
        amount += difference;
       
        amountText.text = amount.ToString();
    }

    public void Respawn()
    { 
        // Pick a random position inside the bounds
        // Round the values to ensure it aligns with the grid
        int x = Mathf.RoundToInt(Random.Range(x_min, x_max));
        int y = Mathf.RoundToInt(Random.Range(y_min, y_max));

        // Prevent the food from spawning on the snake
        while (snake.Occupies(x, y))
            {
                x = Mathf.RoundToInt(Random.Range(x_min, x_max));
                y = Mathf.RoundToInt(Random.Range(y_min, y_max));
            }

        Debug.Log("new food pos: " + x + ", " + y);
        transform.position = new Vector2(x+1/2f, y+1/2f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Respawn();
    }

}
