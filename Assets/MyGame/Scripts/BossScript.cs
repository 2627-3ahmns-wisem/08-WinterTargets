using UnityEngine;

public class BossScript : MonoBehaviour
{
    [SerializeField] private int hP;
    [SerializeField] private int points;
    public GameManager gameManager;
    public GameObject explosionSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame

    void OnMouseDown()
    {
        hP--;
    }
    void Update()
    {

        if(hP <= 0)
        {
            gameManager.scoreAmount = points;
            gameManager.IncrementScore();
            float randomX = gameObject.transform.position.x;
            float randomY = gameObject.transform.position.y;

            Vector2 game2DPosition = new Vector2(randomX, randomY);
            Instantiate(explosionSprite);
            explosionSprite.transform.position = game2DPosition;
            Destroy(gameObject);
        }
    }
}
