using UnityEngine;

public class GetItem : MonoBehaviour
{
    public GameObject magnifyingGlassItem;
    public GameObject frameItem;
    public GameObject hatItem;
    public GameObject bladeItem;
    public GameObject shieldItem;
    public GameObject mirrorSolvedItem;

    public DialogManager dialogManager;

    public DialogTrigger itemMessage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics2D.queriesHitTriggers = true;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
    {
        if (dialogManager.isActive == false) { //if dialog on, you cannot click on items

            switch(gameObject.name)
            {
                case "hat":
                    dialogManager.getItem = gameObject; //gives dialog manager the game objects to activate/deactivate
                    dialogManager.hotBarItem = hatItem;
                
                    itemMessage.StartDialogue(); //triggers message to inform player

                    break;
                case "frame":
                    dialogManager.getItem = gameObject;
                    dialogManager.hotBarItem = frameItem;

                    itemMessage.StartDialogue(); //triggers message to inform player
                    break;
                case "blade":
                    dialogManager.getItem = gameObject;
                    dialogManager.hotBarItem = bladeItem;

                    itemMessage.StartDialogue(); //triggers message to inform player

                    break;
                case "shield":

                    dialogManager.getItem = gameObject;
                    dialogManager.hotBarItem = shieldItem;

                    itemMessage.StartDialogue(); //triggers message to inform player

                    break;

            }
            //Destroy(gameObject);
        }
    }
}
