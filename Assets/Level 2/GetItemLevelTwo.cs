using UnityEngine;

public class GetItemLevelTwo : MonoBehaviour
{

    public GameObject eggsItem;
    public GameObject flourItem;
    public GameObject bowlItem;
    public GameObject garlicItem;
    public GameObject bowlFilledItem;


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
            Destroy(gameObject);
      
    }
}
