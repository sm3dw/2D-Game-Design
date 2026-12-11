using UnityEngine;
using UnityEngine.UI;

public class StartTalkLevelThree : MonoBehaviour

{

    public DialogManager dialogManager;
    public DialogTrigger dialogTrigger;

    public GameObject frame;
    public GameObject blade;


    //public LevelFinish levelFinish;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown(){ // clicking on character's collider

        if (dialogManager.isActive == false){ //if no other dialog is active and the level isnt completed

        //Debug.Log("items collected?" + GetItemLevelTwo.itemsCollected);
            switch(gameObject.name)
            {
                case "TinMan":
                    dialogTrigger.StartDialogue(); //triggers message to inform player
                    break;

                case "MonaLisa":
                    if (frame != null){ //if the item hasnt been taken, player triggers dialog
                        dialogTrigger.StartDialogue(); 
                    }
                    break;

                case "SerialKiller":
                    if (blade != null){ //if the item hasnt been taken, player triggers dialog
                        dialogTrigger.StartDialogue(); 
                    }
                    break;

                case "Knight":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;

                case "Doctor":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;

                case "Witch":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;

                case "Minion":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;
                
                case "Pirate":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;
                
                case "TeeShirtGuy":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;
                
                case "Ghost":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;

                case "bunny":
                    dialogTrigger.StartDialogue(); //triggers character's dialog
                    break;
            }

        }
        
    }
}
