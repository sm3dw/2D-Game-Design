using UnityEngine;

public class DialogTigger : MonoBehaviour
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
    public string message;
}
