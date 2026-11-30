using UnityEngine;

public class VampireFound : MonoBehaviour
{
    public GameObject mirrorItem;
    public GameObject winScreen;
    public bool mirrorWasActivied = false;

    public DialogTrigger DialogTrigger;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DialogTrigger.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(mirrorItem.activeSelf==true)
        {
            mirrorWasActivied = true;
            DialogTrigger.enabled = true; //enable win message

            //Debug.Log("mirror was activited");
        }
    }
    void OnMouseDown()
    {
        if(mirrorWasActivied==true) //if the mirror was once activited, vampire can still be found, even if mirrorItem isnt currently active
        {
            //winScreen.SetActive(true);
           DialogTrigger.StartDialogue(); //enable win message
        }
    }
}
