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
        // get component in children
        playerBod = GetComponentInChildren<Rigidbody2D>();
        // initialise jump count
        jump_count_cur = 0;
    }

    // this is link to the new input system (if I am not mistaken),
    //      from the PlayerInput Components, the behavior is set to "Send Messages",
    //      which includes "OnJump"
    void OnJump()
    {
        // check number of jump count
        if (jump_count_cur < jump_count_max)
        {
            playerBod.linearVelocityY = 0;
            playerBod.AddForceY(jump_strength);
            jump_count_cur++;
        }
    }

    void resetJumpCount()
    {
        jump_count_cur = 0;
    }

    public void CollisionDetected()
    {
        resetJumpCount();
    }
}
