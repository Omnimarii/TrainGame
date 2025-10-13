using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed;
    public float sprintSpeed;
    public float speed2;


    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        if (Input.GetKey(KeyCode.LeftShift)) {
            speed = sprintSpeed;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift)) {
            speed = speed2;
        }

        Vector3 iAmSpeed = new Vector3(horizontalInput, 0, verticalInput) * speed;
        transform.Translate(iAmSpeed * Time.deltaTime);

    }
}
