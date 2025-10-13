using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueBox : MonoBehaviour
{

    public DialogueSegment[] DialogueSegments;
    [Space]
    public Image SpeakerFaceDisplay;
    public Image DialogueBoxBorder;
    public Image DialogueBoxInner;
    public Image SkipIndicator;
    [Space]
    public TextMeshProUGUI SpeakerNameDisplay;
    public TextMeshProUGUI DialogueDisplay;
    [Space]
    public float TextSpeed;
    private GameObject player;

    private bool CanSkip;
    private int DialogueIndex;


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        player.GetComponent<Movement>().enabled = false;
        SetStyle(DialogueSegments[0].Speaker);
        StartCoroutine(PlayDialogue(DialogueSegments[0].Dialogue));
    }

    // Update is called once per frame
    void Update()
    {
        SkipIndicator.enabled = CanSkip;
        if(Input.GetKeyDown(KeyCode.Space) && CanSkip)
        {
            DialogueIndex++;
            if(DialogueIndex == DialogueSegments.Length)
            {
                player.GetComponent<Movement>().enabled = true;
                Destroy(this.gameObject);
                return;
            }

            SetStyle(DialogueSegments[DialogueIndex].Speaker);
            StartCoroutine(PlayDialogue(DialogueSegments[DialogueIndex].Dialogue));

        }
    }

    void SetStyle(Subject Speaker)
    {
        if(Speaker.SubjectFace == null)
        {
            SpeakerFaceDisplay.color = new Color(0, 0, 0, 0);
        } else
        {
            SpeakerFaceDisplay.sprite = Speaker.SubjectFace;
            SpeakerFaceDisplay.color = Color.white;
        }

        DialogueBoxBorder.color = Speaker.BorderColor;
        DialogueBoxInner.color = Speaker.InnerColor;
        SpeakerNameDisplay.SetText(Speaker.SubjectName);

    }

    IEnumerator PlayDialogue(string Dialogue)
    {
        CanSkip = false;
        DialogueDisplay.SetText(string.Empty);

        for(int i = 0; i < Dialogue.Length; i ++)
        {
            DialogueDisplay.text += Dialogue[i];
            yield return new WaitForSeconds(1f / TextSpeed);
        }

        CanSkip = true;
    }
}

[System.Serializable]
public class DialogueSegment
{
    public string Dialogue;
    public Subject Speaker;
}
