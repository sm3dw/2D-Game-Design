using UnityEngine;

public class StartTalkLevelTwo : MonoBehaviour

{

    public DialogTrigger EriDialogBefore;
    public DialogTrigger EriDialogAfter;

    public DialogManager isActive;
    public LevelFinish levelFinish;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown(){ // clicking on Eri's collider

        if (isActive.isActive == false && levelFinish.levelFinished == false){ //if no other dialog is active and the level isnt completed

        Debug.Log("items collected?" + GetItemLevelTwo.itemsCollected);

            if (GetItemLevelTwo.itemsCollected == true){ //if the player has collected all items
                EriDialogAfter.StartDialogue(); //run dialog for when player collected the items
            }
            else {
                EriDialogBefore.StartDialogue(); //run dialog for when player hasnt collected all items

            }


        }
        
    }
}
