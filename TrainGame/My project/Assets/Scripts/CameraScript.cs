using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform target;

    public float distance = 3f;

    //[Range(0.5f, 10f)]
    //public float sensitivity = 2f;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 newPosition = target.position - transform.forward * distance;
        transform.position = new Vector3(transform.position.x, transform.position.y, newPosition.z);

        //transform.RotateAround(target.position, Vector3.up, Input.GetAxis("Mouse X") * sensitivity);
    }
}
