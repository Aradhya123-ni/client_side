using UnityEngine;
using UnityEngine.SceneManagement;

// create new class to store scene names 
public class SplashController : MonoBehaviour
{
   public GameObject GridSelection; 
   public void start()
    {
        GridSelection.gameObject.SetActive(false);
        
    }
   
    public void onOfflineClick(){
        GameSettings.Instance.gamemode=GameMode.Offline;
       GridSelection.gameObject.SetActive(true); 
       
    }
    public void onPassplayClick(){
        GameSettings.Instance.gamemode=GameMode.PassNplay;
        GridSelection.gameObject.SetActive(true);
    }
    public void onOnlineClick(){
        GameSettings.Instance.gamemode=GameMode.Online;
        GridSelection.gameObject.SetActive(true);
    }
    public void onCloseClick()
    {
        Application.Quit();

        
    }
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
