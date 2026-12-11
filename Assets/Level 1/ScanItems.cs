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
            

            if (other.name == "balloonsItems"){
                ballScan = true;
                ballDialog.StartDialogue(); //max talking to themselves about the party items
                redScan.SetActive(true);
            }

            if (other.name == "batStreamersItem"){
                batScan = true;
                batDialog.StartDialogue();
                redScan.SetActive(true);

            }

            if (other.name == "pumpkinItem"){
                pumpScan = true;
                pumpDialog.StartDialogue();
                redScan.SetActive(true);

            }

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
