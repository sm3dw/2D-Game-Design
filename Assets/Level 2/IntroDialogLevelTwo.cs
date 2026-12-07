using UnityEngine;

public class IntroDialogLevelTwo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public DialogTrigger introDialog;
    public DialogManager dialogManager;


    void Start()
    {
        dialogManager.conversation = true; //max is talking to someone, set true so dialog manger uses 2 text bubbles
        introDialog.StartDialogue();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
