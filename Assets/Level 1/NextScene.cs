using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void GoToNextScene()
    {
        if (SceneManager.GetActiveScene().buildIndex == 4){ //if it is the last scene
            SceneManager.LoadScene(1); //replay game
        }
        else{
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); // go to next scene
        }
        

    }

}
