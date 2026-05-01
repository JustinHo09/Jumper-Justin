using UnityEngine;

public class spawnerBehavior : MonoBehaviour
{
    public GameObject[] platforms;
    public GameObject left;
    public GameObject right;

    public GameObject start;
    public float currentPos;
    public float space;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPos = start.transform.position.y + space;
        
        for(int i=0; i < 8; i++)
        {
            newPlatform();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void newPlatform()
    {
        Vector3 pos = new Vector3(Random.Range(left.transform.position.x, right.transform.position.x),
            currentPos, 0.0f);
        Instantiate(platforms[Random.Range(0, platforms.Length)], pos, Quaternion.identity);
        currentPos += space;
    }

    public void restart()
    {
        

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = new Vector2(start.transform.position.x, start.transform.position.y + 0.2f);
        player.GetComponent<PlayerBehavior>().restart();
        currentPos = start.transform.position.y + space;

        for (int i = 0; i < 8; i++)
        {
            newPlatform();
        }
    }
}
