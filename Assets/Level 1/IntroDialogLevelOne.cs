using UnityEngine;

public class IntroDialogLevelOne : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public DialogTrigger MaxDialog;
    public DialogManager dialogManager;


    void Start()
    {
        dialogManager.conversation = true; //max is talking to someone, set true so dialog manger uses 2 text bubbles
        MaxDialog.StartDialogue();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
