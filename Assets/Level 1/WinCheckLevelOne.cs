using UnityEngine;
using UnityEngine.SceneManagement;

public class WinCheckLevelOne : MonoBehaviour
{


    public ItemDrag batstreamersItem;
    public ItemDrag pumpkinItem;
    public ItemDrag balloonsItem;

    public ScanItems scanned; //references scanItems bool varibles

    public GameObject nextButton;

    public DialogTrigger itemMessage;

    public bool itemsCollected = false;
    public bool itemsScanned = false;
    public bool levelFinish = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   //if items are all bagged 
        if (itemsCollected == false 
            && batstreamersItem.complete == true 
            && balloonsItem.complete == true 
            && pumpkinItem.complete == true){

                itemsCollected = true;

            }
        
        //if items are all scanned  
        if (itemsScanned == false && scanned.ballScan == true 
            && scanned.batScan == true && scanned.pumpScan == true){

                itemsScanned = true;
        }

        if (levelFinish == false && itemsScanned == true && itemsCollected == true){

            levelFinish = true;
            nextButton.SetActive(true); //turn next level button on

            itemMessage.StartDialogue();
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
