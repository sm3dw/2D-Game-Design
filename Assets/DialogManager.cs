using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{

    public Text messageText;
    public RectTransform backgroundBox;

    Message[] currentMessages;
    int activeMessage = 0;
    public static bool isActive = false;
    
    public void OpenDialogue(Message[] messages)
    {
        currentMessages = messages;
        activeMessage = 0;


        isActive = true;
        Debug.Log("Started contersations, Loaded messages: " + messages.Length);
        DisplaymMessage();
    }

    void DisplaymMessage()
    {
        Message messageToDisplay = currentMessages[activeMessage];
        messageText.text = messageToDisplay.message;
    }

    public void NextMessage()
    {
        activeMessage++;
        if (activeMessage < currentMessages.Length)
        {
            DisplaymMessage();
        }
        else
        {
            Debug.Log("Conversation ended");
            isActive = false;
        }
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isActive == true)
        {
            NextMessage();
        }
    }
}
