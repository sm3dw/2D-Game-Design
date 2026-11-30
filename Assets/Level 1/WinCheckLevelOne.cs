using UnityEngine;
using UnityEngine.SceneManagement;

public class WinCheckLevelOne : MonoBehaviour
{

    public ItemDrag batstreamersItem;
    public ItemDrag pumpkinItem;
    public ItemDrag balloonsItem;

    public DialogTrigger itemMessage;

    public bool itemsCollected = false;

    public bool levelFinish = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   
        if (levelFinish == false 
            && batstreamersItem.complete == true 
            && balloonsItem.complete == true 
            && pumpkinItem.complete == true){

                levelFinish = true;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);


            }
    }

    public void winCheck(){
        // if(batstreamersItem.activeSelf == true && balloonsItem.activeSelf == true && pumpkinItem.activeSelf == true){
            
        //     itemsCollected = true; 
        //     itemMessage.StartDialogue();
        //     SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        // }
    }
}
