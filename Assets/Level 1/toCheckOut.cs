using UnityEngine;
using UnityEngine.SceneManagement;

public class ToCheckOut : MonoBehaviour
{

    public GameObject batstreamersItem;
    public GameObject pumpkinItem;
    public GameObject balloonsItem;

    public DialogTrigger itemMessage;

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
            && pumpkinItem.activeSelf == true){

                itemMessage.StartDialogue();
                sceneFinish = true;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);


            }
    }

}
