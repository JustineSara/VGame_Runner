using UnityEngine;

public class obstacle_reset : MonoBehaviour
{

    private Vector3 initPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initPos = transform.position;
    }
    // Update is called once per frame
    void Update()
    {
        // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Transform.html
        if (transform.position.x <= -5)
        {
            transform.position = initPos;
        }
    }
}
