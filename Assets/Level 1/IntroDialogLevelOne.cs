using UnityEngine;

public class IntroDialogLevelOne : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public DialogTrigger MaxDialog;


    void Start()
    {
        MaxDialog.StartDialogue();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
