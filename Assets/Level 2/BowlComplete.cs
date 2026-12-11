using UnityEngine;

public class BowlComplete : MonoBehaviour
{
    public GameObject bowl;
    public ItemDragLevel2 eggs;
    public ItemDragLevel2 flour;
    public ItemDragLevel2 garlic;

    public GameObject bowlFilledItem;
    public GameObject eggsItem;
    public GameObject flourItem;
    public GameObject garlicItem;
    public GameObject bowlItem;

    public GameObject ovenSlot;
    public bool clearHotbar;



    //public DialogTrigger itemMessage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if(bowl.activeSelf == true && eggs.complete == true && flour.complete == true && garlic.complete == true)
        { //if ingriednents are in the bowl

            bowlFilledItem.SetActive(true);
            ovenSlot.SetActive(true);

            clearHotbar = true;
            //itemMessage.StartDialogue(); //informs the player that they made the batter

            //turns off ingriedents that made the batter (zoomed)
            bowl.SetActive(false);


        }

        if (clearHotbar == true){

            //turns off ingriedents that made the batter (hotbar)
            eggsItem.SetActive(false);
            flourItem.SetActive(false);
            garlicItem.SetActive(false);
            bowlItem.GetComponent<SpriteRenderer>().enabled = false; //need to turn off sprite renderer because if i turn off the
            //object the other zoomed ingreidents wont disappear

            clearHotbar = false;

        }
    }
}
