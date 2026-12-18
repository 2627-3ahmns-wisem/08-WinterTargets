using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject target;
    public GameObject targetSnow;
    public GameObject targetIce;
    public GameObject targetPresent;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;
    public Text timeText;
    public int scoreAmount;
    public int randomTarget;
    public GameObject boss;
    private int bossNum;

    private int score = 0;
    private bool win = false;
    [SerializeField]private float timeCountDown;

    private void Start()
    {
        InvokeRepeating("Spawn",0.5f,0.5f);
        bossNum = 0;
    }

    private void Update()
    {
        //if the player hits 10 times, the player has won and the Spawn method will not called further. 
        if(win)
        {
            CancelInvoke("Spawn");
        }

        //every shoot (clicking left mouse button) produce a shooting sound.
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }

        
        if (timeCountDown <= 0)
        {
            win = true;
            winSprite.SetActive(true);
    
        }
        else
        {
            timeCountDown -= Time.deltaTime;

            timeText.text = timeCountDown.ToString("Time Left:  0s");
        }

        if(score >= 50 && bossNum == 0)
        {
            float randomX = UnityEngine.Random.Range(-365f, 365f);
            float randomY = UnityEngine.Random.Range(-202f,202f);
            Vector3 random3DPosition = new Vector3(randomX, randomY,-1);
            GameObject newTarget = Instantiate(boss, parentOfTargets.transform);
            newTarget.transform.localPosition = random3DPosition;
            bossNum = 1;
        }
    }

    //Spawn a target at a random position within a specified x and y range.
    //Instantiate (make a concrete GameObject, i.e., a clone from the given prefeb target) the target as a child
    //of the GameObject ParentTargets. In this case transform.localPosition instead of transform.position is important!!
    private void Spawn()
    {
        float randomX = UnityEngine.Random.Range(-365f, 365f);
        float randomY = UnityEngine.Random.Range(-202f,202f);
        randomTarget = UnityEngine.Random.Range(1, 100);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        if(randomTarget <= 10)
        {
            GameObject newTarget = Instantiate(targetIce, parentOfTargets.transform);
            newTarget.transform.localPosition = random2DPosition;
        }

        if(randomTarget >= 11 && randomTarget <= 60)
        {
            GameObject newTarget = Instantiate(target, parentOfTargets.transform);
            newTarget.transform.localPosition = random2DPosition;
        }

        if(randomTarget >= 61 && randomTarget <= 90)
        {
            GameObject newTarget = Instantiate(targetSnow, parentOfTargets.transform);
            newTarget.transform.localPosition = random2DPosition;
        }

        if(randomTarget <= 100 && randomTarget >= 91)
        {
            GameObject newTarget = Instantiate(targetPresent, parentOfTargets.transform);
            newTarget.transform.localPosition = random2DPosition;
        }
        
    }

    //is called in the class Target
    public void IncrementScore()
    {
        if(timeCountDown <= 0)
        {
            scoreAmount = 0;
        }
        score = score + scoreAmount;
        print(score);

        scoreText.text = score.ToString();
    }
}
