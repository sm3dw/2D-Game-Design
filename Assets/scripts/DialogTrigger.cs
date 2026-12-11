using UnityEngine;
using UnityEngine.UI;

public class DialogTrigger : MonoBehaviour
{
    public Message[] messages;
    public DialogManager dialogManager;
    public GameObject textBubble1;
    public Text messageText1;

    public GameObject mFrame;

    public void StartDialogue()
    {
        if (mFrame != null && mFrame.activeSelf == true)
        return; //if zoomed frame exsists, and it is activated, no dialog should start.(for level3)

        if(dialogManager.conversation == true){ //if its a 2 person dialog, give the text bubble components to dialog manager
            dialogManager.textBubble1 = textBubble1;
            dialogManager.messageText1 = messageText1;
        }

        FindFirstObjectByType<DialogManager>().OpenDialogue(messages);
    }

    void Start() {

    }

}




[System.Serializable]
public class Message
{
    public int actorID;
    public string message;
}


