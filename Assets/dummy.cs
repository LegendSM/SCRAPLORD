using UnityEngine;

public class dummy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void OnTriggerEnter(Collider hit)
    {

        if (hit.CompareTag("SwordBox"))
        {
            
            Destroy(gameObject);

        }

    }

}