using NUnit.Framework;
using Unity.Collections;
using UnityEngine;
using System;
using UnityEngine.UI;


public class Target : MonoBehaviour
{
    public GameManager gameManager;
    public int pointValue;
    public GameObject explosionSprite;
    


    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 3f);
      
    }



    private void OnMouseDown()
    {
        //call the IncrementScore() method from the GameManager Script
        float randomX = gameObject.transform.position.x;
        float randomY = gameObject.transform.position.y;

        Vector2 game2DPosition = new Vector2(randomX, randomY);
        Instantiate(explosionSprite);
        explosionSprite.transform.position = game2DPosition;
        gameManager.scoreAmount = pointValue;
        gameManager.IncrementScore();
        Destroy(gameObject);
    }
}
