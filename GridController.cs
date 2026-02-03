using UnityEngine;
using UnityEngine.SceneManagement;

public class GridController : MonoBehaviour
{
    //function naming improvement
    public void On3by3GridClick(){
        GameSettings.Instance.grid_size=3;
        SoundManager.Instance.PlayClick();
        SceneManager.LoadScene("MainGame_arena");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
