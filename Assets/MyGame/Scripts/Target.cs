using NUnit.Framework;
using Unity.Collections;
using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.AI;


public class Target : MonoBehaviour
{
    public GameManager gameManager;
    public int pointValue;
    public GameObject explosionSprite;

    private Vector2 game2DPosition;
    private Rigidbody2D rb;
    


    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 3f);

        rb = gameObject.GetComponent<Rigidbody2D>();
   
        float randomX = gameObject.transform.position.x;
        float randomY = gameObject.transform.position.y;

        rb.linearVelocity = new Vector2(randomX, randomY);
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        float randomX = gameObject.transform.position.x;
        float randomY = gameObject.transform.position.y;
        rb.linearVelocity = new Vector2(0, 0);
        rb.linearVelocity = new Vector2(randomX, randomY);
        Debug.Log("afuiafuibayiv");
    }

   

    private void OnMouseDown()
    {
        //call the IncrementScore() method from the GameManager Script
        float randomX = gameObject.transform.position.x;
        float randomY = gameObject.transform.position.y;

        Vector2 game2DPositione = new Vector2(randomX, randomY);
        Instantiate(explosionSprite);
        explosionSprite.transform.position = game2DPositione;
        gameManager.scoreAmount = pointValue;
        gameManager.IncrementScore();
        Destroy(gameObject);
    }
}
