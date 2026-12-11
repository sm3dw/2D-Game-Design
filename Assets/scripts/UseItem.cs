using UnityEngine;

public class UseItem : MonoBehaviour
{
    public int itemID;
    public GameObject mFrame;
    public GameObject mBlade;
    public GameObject mShield;
    public GameObject mHat;
    public GameObject garlicBreadZoomed;
    public GameObject bg;
    public GameObject vampire;
    public GameObject magnifyingGlass;
    public GameObject bSlot;
    public GameObject sSlot;
    public GameObject hSlot;
    public GameObject mirrorItem;
    public DialogTrigger dialogTrigger;
    public DialogManager dialogManager;

    public VampireFound VampireFound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(mFrame != null && mFrame.activeSelf==false) //when framed zoomed is closed, verything is closed
        {
            mBlade.SetActive(false);
            bSlot.SetActive(false);
            mShield.SetActive(false);
            sSlot.SetActive(false);
            mHat.SetActive(false);
            hSlot.SetActive(false);
        }
    }

    void OnMouseDown()
    {
        switch(itemID)
        {
            case 0:
                magnifyingGlass.SetActive(true);
                break;
            case 1:
                mFrame.SetActive(!mFrame.activeSelf);
                break;
            case 2:
                if(mFrame.activeSelf==true)
                {
                    mHat.SetActive(true);
                    hSlot.SetActive(true);
                }
                break;
            case 3:
                if(mFrame.activeSelf==true)
                {
                    mBlade.SetActive(true);
                    bSlot.SetActive(true);
                }
                break;
            case 4:
                if(mFrame.activeSelf==true)
                {
                    mShield.SetActive(true);
                    sSlot.SetActive(true);
                }
                break;
            case 5:
                vampire.SetActive(false);
                mirrorItem.SetActive(true);
               
                break;

            case 6:
                garlicBreadZoomed.SetActive(!garlicBreadZoomed.activeSelf);

                if (VampireFound.mirrorWasActivied==false){ //when mirror hasnt been activated, remind the play that they have garlic bread
                    dialogTrigger.StartDialogue(); //otherwise turn it off because the dialog box stops clicking on the bunny from happening
                }

                

            break;

        }
    }
    void OnMouseUp()
    {
        if(itemID==5)
        {
            vampire.SetActive(true);
        }
    }
}
