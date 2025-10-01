using UnityEngine;

public class propagate_OnCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        transform.parent.GetComponent<player_controler>().CollisionDetected();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
