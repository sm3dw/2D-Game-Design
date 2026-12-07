using UnityEngine;
using UnityEngine.SceneManagement;

public class ToCheckOut : MonoBehaviour
{

    public GameObject batstreamersItem;
    public GameObject pumpkinItem;
    public GameObject balloonsItem;

    public GameObject nextButton;

    //public DialogTrigger itemMessage;

    public bool sceneFinish = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   
        if (sceneFinish == false 
            && batstreamersItem.activeSelf == true 
            && balloonsItem.activeSelf == true 
            && pumpkinItem.activeSelf == true){ //if hotbar items are activiated,

                //itemMessage.StartDialogue(); //update message
                sceneFinish = true; //for the if statement

                nextButton.SetActive(true); //activite to shelf checkout button


            }
    }

}
