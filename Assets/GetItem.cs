using UnityEngine;

public class GetItem : MonoBehaviour
{
    public GameObject magnifyingGlassItem;
    public GameObject frameItem;
    public GameObject hatItem;
    public GameObject bladeItem;
    public GameObject shieldItem;
    public GameObject mirrorSolvedItem;


    public DialogTigger itemMessage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics2D.queriesHitTriggers = true;
        /*magnifyingGlassItem = GameObject.Find("magnifyingGlass_0");
        frameItem = GameObject.Find("frame_0");
        Debug.Log(frameItem.name);
        hatItem = GameObject.Find("hat_0");
        bladeItem = GameObject.Find("blade_0");
        shieldItem = GameObject.Find("shield_0");
        mirrorSolvedItem = GameObject.Find("mirrorSolved_0");*/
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
