using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Body : MonoBehaviour
{
    Snake head;
    Food food;
    // Start is called before the first frame update
    void Start()
    {
        head = FindObjectOfType<Snake>();
        food = FindObjectOfType<Food>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Food"))
        {
            head.Grow(food.amount);
            food.IncreaseAmount();
            food.Respawn();
        }
    }
}
