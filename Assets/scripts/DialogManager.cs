using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour, IPointerClickHandler
{

    public Text messageText;
    public Text messageText1;

    public RectTransform backgroundBox;

    public GameObject textBubble;
    public GameObject textBubble1;

    Message[] currentMessages;
    Actor[] currentActors;
    int activeMessage = 0;

    public static bool isActive = false;
    
    public void OpenDialogue(Message[] messages)
    {
        currentMessages = messages;
        //currentActors = actors;
        activeMessage = 0;


        isActive = true;
        Debug.Log("Started contersations, Loaded messages: " + messages.Length);
        DisplaymMessage();
    }

    void DisplaymMessage()
    {
        //Actor actorToDisplay = currentActors[messageToDisplay.actorID];


        Message messageToDisplay = currentMessages[activeMessage]; //get the first message in the array
        int currentActorID =  messageToDisplay.actorID;

        if (currentActorID == 0){
            messageText.text = messageToDisplay.message; //send it to messageText max's dialog
            textBubble.SetActive(true);
            
        }

        if (currentActorID == 1){
            messageText1.text = messageToDisplay.message; //send it to messageText max's dialog
            textBubble1.SetActive(true);
        }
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

            //close text bubble
            isActive = false;
            textBubble.SetActive(false);
            textBubble1.SetActive(false);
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

    public void OnPointerClick(PointerEventData eventData)
    {
        NextMessage(); //if player clicks on text bubble, next message
    }
}
