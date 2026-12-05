using UnityEngine;

public class LevelFinish : MonoBehaviour
{

    public ItemDrag bowlFilledZoomed;

    public GameObject nextButton;
    public DialogTrigger itemMessage;

    public bool levelFinished;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (bowlFilledZoomed.complete == true && levelFinished == false){

            itemMessage.StartDialogue();
            nextButton.SetActive(true);

            levelFinished = true;

        }
    }
}
