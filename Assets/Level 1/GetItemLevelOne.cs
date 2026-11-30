using UnityEngine;

public class GetItemLevelOne : MonoBehaviour
{
    public GameObject shoppingListZoomed;

    public GameObject batstreamersItem;
    public GameObject pumpkinItem;
    public GameObject balloonsItem;

    public GameObject ballLine;
    public GameObject batLine;
    public GameObject pumpLine;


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
        if (shoppingListZoomed.activeSelf == false){

            switch(gameObject.name)
                {
                    case "batstreamers":
                        batstreamersItem.SetActive(true);
                        batLine.SetActive(true); //cross out item on the shopping list
                    
                        //itemMessage.StartDialogue(); //triggers message to inform player

                        break;
                    case "pumpkin":
                        pumpkinItem.SetActive(true);
                        pumpLine.SetActive(true);

                        //itemMessage.StartDialogue(); //triggers message to inform player
                        break;

                    case "balloons":
                        balloonsItem.SetActive(true);
                        ballLine.SetActive(true);

                        //itemMessage.StartDialogue(); //triggers message to inform player

                        break;
                }
                Destroy(gameObject);
        }
      
    }
}
