using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{

    private float cooldown;

    public float min_cd = 0.5F;
    public float max_cd = 1.5F;

    public Object obstacle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cooldown = 0;
    }

    // Update is called once per frame
    void Update()
    {
        // decrease cooldown by delta-time
        cooldown = cooldown - Time.deltaTime;

        if (cooldown <= 0)
        {
            // 1. instantiate an object
            Instantiate(obstacle);
            // 2. set a new cooldown
            // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Random.Range.html
            cooldown = Random.Range(min_cd, max_cd);
        }
    }
}
