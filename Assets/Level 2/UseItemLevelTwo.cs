using UnityEngine;

public class UseItemLevelTwo : MonoBehaviour
{


    public GameObject bowlFilledItem;

    
    public GameObject eggsZoomed;
    public GameObject flourZoomed;
    public GameObject bowlZoomed;
    public GameObject garlicZoomed;
    public GameObject bowlFilledZoomed;



    public GameObject magnifyingGlass;

    //public DialogTrigger itemMessage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(bowlZoomed.activeSelf == false){ //if bowl is not open, other items cant be used, if bowl is closes, other items also close
            eggsZoomed.SetActive(false);
            flourZoomed.SetActive(false);
            garlicZoomed.SetActive(false);

        }
 
    }

    void OnMouseDown()
    {
        switch(gameObject.name)
        {
            case "bowlItem":
                //bowlZoomed.SetActive(true);
                bowlZoomed.SetActive(!bowlZoomed.activeSelf);

                break;

            case "eggsItem":
                eggsZoomed.SetActive(true);
                //Destroy(gameObject);

                break;

            case "flourItem":

                flourZoomed.SetActive(true);

                break;

            case "garlicItem":

                garlicZoomed.SetActive(true);

                break;

            case "bowlFilledItem":

                bowlFilledZoomed.SetActive(true);
                Destroy(gameObject);

                break;



        }

        
    }


  
}
