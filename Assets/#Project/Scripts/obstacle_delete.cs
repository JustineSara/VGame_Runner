using UnityEngine;

public class obstacle_delete : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Transform.html
        if (transform.position.x <= -5)
        {
            // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Object.Destroy.html
            Destroy(gameObject);
        }
    }
}
