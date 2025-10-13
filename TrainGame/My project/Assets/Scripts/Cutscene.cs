/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cutscene : MonoBehaviour
{
    public GameObject player;
    public GameObject dialogueCanvas;
    public GameObject CgCanvas;

    // Start is called before the first frame update
    void Start()
    {
        player.GetComponent<Movement>().enabled = false;
        StartCoroutine(CGDisplay());
    }

    IEnumerator CGDisplay()
    {
        Instantiate(CgCanvas, transform.position, Quaternion.identity);
    }

    IEnumerator dialogue()
    {
        Instantiate(dialogueCanvas, transform.position, Quaternion.identity);
    }

}
*/