using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class Stairs : MonoBehaviour
{
    public GameObject sfx;
    public GameObject player;

    IEnumerator sceneTransition()
    {
        //Play sound
        //freeze player
        //fade out
        
        player.GetComponent<Movement>().enabled = false;
        Scene scene = SceneManager.GetActiveScene();

        yield return new WaitForSeconds(1);

        if(scene.name == "stationTop")
        {
            SceneManager.LoadScene("stationBottom");
        } else if (scene.name == "stationBottom")
        {
            SceneManager.LoadScene("stationTop");
        }
        
        //fade in

    }

    private void OnTriggerEnter(Collider other)
    {
        StartCoroutine(sceneTransition());
    }
}
