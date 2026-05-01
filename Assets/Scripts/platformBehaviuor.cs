using UnityEngine;

public class platformBehaviuor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < GameObject.FindGameObjectWithTag("Killer").transform.position.y)
        {
            GameObject.FindGameObjectWithTag("Spawner").GetComponent<spawnerBehavior>().newPlatform();
            Destroy(gameObject);
        }
    }
}
