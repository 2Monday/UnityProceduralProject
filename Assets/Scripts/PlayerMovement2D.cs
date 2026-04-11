using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    Rigidbody2D rb;

    float xVal;
    float yVal;
    float normVal = .7f;

    public float moveSpeed = 20f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Input Check
    void Update()
    {
        xVal  = Input.GetAxisRaw("Horizontal");
        yVal = Input.GetAxisRaw("Vertical");
    }

    // Framerate doesn't matter
    void FixedUpdate()
    {
        if (xVal != 0 && yVal != 0)
        {
            xVal *= normVal;
            yVal *= normVal;
        }

        rb.velocity = new Vector2(xVal * moveSpeed, yVal * moveSpeed);
    }
}
