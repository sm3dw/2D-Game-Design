using UnityEngine;

public class DialogTrigger : MonoBehaviour
{
    public Message[] messages;


    public void StartDialogue()
    {
        FindFirstObjectByType<DialogManager>().OpenDialogue(messages);
    }
}


[System.Serializable]
public class Message
{
    public int actorID;
    public string message;
}


