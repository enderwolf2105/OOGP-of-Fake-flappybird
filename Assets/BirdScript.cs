using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float Flap;
    public LogicScript logic;
    public bool BirdIsAlive = true;

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && BirdIsAlive == true)
        {
            myRigidBody.velocity = Vector2.up * Flap;
        }
    
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        BirdIsAlive = false;
    }
}
