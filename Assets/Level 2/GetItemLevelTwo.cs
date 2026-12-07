using UnityEngine;

public class GetItemLevelTwo : MonoBehaviour
{

    public GameObject eggsItem;
    public GameObject flourItem;
    public GameObject bowlItem;
    public GameObject garlicItem;

    public DialogManager dialogManager;

    public static bool itemsCollected = false;

     //static, doesnt need a connection in the inspector for other sripts to access 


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
        if (dialogManager.isActive == false) { //if in dialog, cannot collect items

            switch(gameObject.name)
            {
                case "eggs":
                    eggsItem.SetActive(true);
                    break;

                case "flour":
                    flourItem.SetActive(true);
                    break;

                case "bowl":
                    bowlItem.SetActive(true);
                    break;

                case "garlic":
                    garlicItem.SetActive(true);
                    break;
            }

            if (eggsItem.activeSelf == true && flourItem.activeSelf == true
                && garlicItem.activeSelf == true && bowlItem.activeSelf == true){

                itemsCollected = true;

            }

            Destroy(gameObject);

        } 
   


      
    }
}
