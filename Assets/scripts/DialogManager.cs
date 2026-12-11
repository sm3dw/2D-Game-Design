using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour  //, IPointerClickHandler
{

    public Text messageText;
    public Text messageText1;
    public GameObject textBubble;
    public GameObject textBubble1;


    Message[] currentMessages;
    int activeMessage = 0;

    public bool isActive = false;
    public bool conversation;

    public GameObject hotBarItem;
    public GameObject getItem;
    public GameObject winScreen;

    
    public void OpenDialogue(Message[] messages)
    {
        currentMessages = messages;
        activeMessage = 0;


        isActive = true;
        Debug.Log("Started contersations, Loaded messages: " + messages.Length);
        DisplaymMessage();

        //if (interactive == true){ //for level 1.5 the dialog is just max talking to themselves, not interactive
        GetComponent<Collider2D>().enabled = true;// turns on collider to click next message
        //

    }

    void DisplaymMessage()
    {
        //Actor actorToDisplay = currentActors[messageToDisplay.actorID];


        Message messageToDisplay = currentMessages[activeMessage]; //get the first message in the array
        int currentActorID =  messageToDisplay.actorID;

        if (conversation == true){ //if max is talking to somebody, need to connect another text bubble insecptor

            if (currentActorID == 0){
            messageText.text = messageToDisplay.message; //send it to messageText max's dialog
            textBubble.SetActive(true);
            textBubble1.SetActive(false);
            }

            if (currentActorID == 1){
                messageText1.text = messageToDisplay.message; //send it to messageText cashier's dialog
                textBubble1.SetActive(true);
                textBubble.SetActive(false);
            }
        }
        else { // max is talking to themselves/player
            messageText.text = messageToDisplay.message; 
            textBubble.SetActive(true); //only need one text buble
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

            GetComponent<Collider2D>().enabled = false;// turns off collider to click next message

            //close text bubble
            isActive = false;
            textBubble.SetActive(false);

            if (conversation == true){
                textBubble1.SetActive(false);
            }

            if (getItem != null){ //for level 3, deletes the item AFTER the dialog

                hotBarItem.SetActive(true);
                Destroy(getItem);
                getItem = null;

            }

            if (winScreen != null){ //for level 3 shows winscreen AFTER the final dialog

                winScreen.SetActive(true);
            }
            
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

    void OnMouseDown()
    {
        if (isActive == true)
        {
            NextMessage(); //if player clicks on text bubble, next message
        }
    }
}
