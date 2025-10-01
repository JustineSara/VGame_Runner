using UnityEngine;
using UnityEngine.InputSystem;

public class player_controler : MonoBehaviour
{

    public float jump_strength;
    // public  : visible in the inspector AND accessible to other scripts
    // private : NOT visible              AND   NOT accessible
    // [SerializeField] :    visible      AND   NOT accessible
    // [HideInInspector] : NOT visible    AND   accessible
    
    private Rigidbody2D playerBod;

    public GameObject ground;

    public int jump_count_max;
    private int jump_count_cur;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Test");

        // get component in children
        playerBod = GetComponentInChildren<Rigidbody2D>();
        Debug.Log("RigidBody?" + playerBod.name);

        jump_count_cur = 0;

    }

    void OnJump()
    {
        Debug.Log(jump_count_cur);
        if (jump_count_cur < jump_count_max)
        {
            Debug.Log("Jump!");
            playerBod.linearVelocityY = 0;
            playerBod.AddForceY(jump_strength);
            jump_count_cur++;
            Debug.Log("after ++ : " + jump_count_cur);

        }
    }

    void resetJumpCount()
    {
        Debug.Log("Reset jump count");
        jump_count_cur = 0;
    }

    public void CollisionDetected()
    {
        resetJumpCount();
    }

    // Update is called once per frame
    void Update()
    {
        // translate to 5 on the Y axis
        // transform.Translate(0, 5, 0);

        // get delta time: Time.deltaTime


    }
}
