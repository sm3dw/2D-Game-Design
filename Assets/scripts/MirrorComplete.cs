using UnityEngine;

public class MirrorComplete : MonoBehaviour
{
    public GameObject frame;
    public ItemDrag hat;
    public ItemDrag shield;
    public ItemDrag blade;
    public GameObject mirrorItem;
    public GameObject frameItem;
    public GameObject hatItem;
    public GameObject shieldItem;
    public GameObject bladeItem;

    public DialogTrigger itemMessage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(frame.activeSelf == true && hat.complete == true && shield.complete == true && blade.complete == true)
        {

            mirrorItem.SetActive(true);
            itemMessage.StartDialogue(); //informs the player that they made a mirror
            frame.SetActive(false);
            frameItem.SetActive(false);
            hatItem.SetActive(false);
            shieldItem.SetActive(false);
            bladeItem.SetActive(false);
        }
    }
}
