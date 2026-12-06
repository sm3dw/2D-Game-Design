using UnityEngine;

public class TextManagerLevel1 : MonoBehaviour

{
    //public GameObject Max;

    public DialogTrigger MaxDialog;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MaxDialog.StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown(){
        //MaxDialog.NextMessage();
    }
}
