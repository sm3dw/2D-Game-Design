using UnityEngine;

public class ScanItems : MonoBehaviour
{
    
    public GameObject redScan;

    public bool ballScan;
    public bool batScan;
    public bool pumpScan;

    public DialogManager dialogManager;

    public DialogTrigger ballDialog;
    public DialogTrigger batDialog;
    public DialogTrigger pumpDialog;

    void Start(){
        //dialogManager.interactive = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        {
            Debug.Log(other.name + "has entered");
            redScan.SetActive(true);

            if (other.name == "balloonsItems"){
                ballScan = true;
                ballDialog.StartDialogue(); //max talking to themselves about the party items
            }

            if (other.name == "batStreamersItem"){
                batScan = true;
                batDialog.StartDialogue();

            }

            if (other.name == "pumpkinItem"){
                pumpScan = true;
                pumpDialog.StartDialogue();

            }
            //beep
            //marks the item as scanned

        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        {
            Debug.Log(other.name + "has exited");
            redScan.SetActive(false);


        }
    }
}
