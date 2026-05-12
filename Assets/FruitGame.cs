using UnityEngine;

public class FruitGame : MonoBehaviour
{
    public GameObject[] fruitPrefabs;
    public float[] fruitSizes = { 0.5f, 0.7f, 0.9f, 1.1f, 1.3f, 1.5f, 1.7f, 1.9f };

    public GameObject currentFruit;
    public int currentFruitType;

    public float fruitStartHeight = 6.0f;
    public float gameWidth = 5.0f;
    public bool isGameOver = false;
    public Camera mainCamera;

    public float fruitTimer;

    void Start()
    {
        mainCamera = Camera.main;
        SpawnNewFruit();
        
        fruitTimer = -1f;
    }

    void Update()
    {
        if (isGameOver) return;

        
        if (currentFruit == null)
        {
            if (fruitTimer > 0)
            {
                fruitTimer -= Time.deltaTime;
            }
            else
            {
                SpawnNewFruit();
                fruitTimer = -1f; 

            }
        }


        if (currentFruit != null && fruitTimer == -1f)
        {
            MoveFruit();

            if (Input.GetMouseButtonDown(0))
            {
                DropFruit();
            }
        }
    }

    void SpawnNewFruit()
    {
        if (isGameOver) return;

        currentFruitType = Random.Range(0, 3);

       

        Vector3 spawnPosition = GetMouseWorldPosition();
        spawnPosition.y = fruitStartHeight;
        spawnPosition.z = 0;

        currentFruit = Instantiate(fruitPrefabs[currentFruitType], spawnPosition, Quaternion.identity);
        currentFruit.transform.localScale = new Vector3(fruitSizes[currentFruitType], fruitSizes[currentFruitType], 1);

        Rigidbody2D rb = currentFruit.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f; 

        }
    }

    void MoveFruit()
    {
        Vector3 worldPosition = GetMouseWorldPosition();
        float halfFruitSize = fruitSizes[currentFruitType] / 2f;

        

        float clampX = Mathf.Clamp(worldPosition.x, -gameWidth / 2 + halfFruitSize, gameWidth / 2 - halfFruitSize);

        currentFruit.transform.position = new Vector3(clampX, fruitStartHeight, 0);
    }

    void DropFruit()
    {
        Rigidbody2D rb = currentFruit.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 1f;
            currentFruit = null;
            fruitTimer = 1.0f; 

        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z; 

        return mainCamera.ScreenToWorldPoint(mousePos);
    }

    public void MergeFruits(int fruitType, Vector3 position)
    {
        if (fruitType < fruitPrefabs.Length - 1)
        {
            GameObject newFruit = Instantiate(fruitPrefabs[fruitType + 1], position, Quaternion.identity);
            newFruit.transform.localScale = new Vector3(fruitSizes[fruitType + 1], fruitSizes[fruitType + 1], 1.0f);
        }
    }
}
