using UnityEngine;

public class GetItem : MonoBehaviour
{
    public GameObject magnifyingGlassItem;
    public GameObject frameItem;
    public GameObject hatItem;
    public GameObject bladeItem;
    public GameObject shieldItem;
    public GameObject mirrorSolvedItem;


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
            case "hat":
                hatItem.SetActive(true);
               
                itemMessage.StartDialogue(); //triggers message to inform player

                break;
            case "frame":
                frameItem.SetActive(true);

                itemMessage.StartDialogue(); //triggers message to inform player
                break;
            case "blade":
                bladeItem.SetActive(true);

                itemMessage.StartDialogue(); //triggers message to inform player

                break;
            case "shield":
                shieldItem.SetActive(true);

                itemMessage.StartDialogue(); //triggers message to inform player

                break;

        }
        Destroy(gameObject);
    }
}
