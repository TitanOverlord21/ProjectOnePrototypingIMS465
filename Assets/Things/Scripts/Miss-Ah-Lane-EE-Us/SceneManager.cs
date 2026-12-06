using UnityEngine;
using UnityEngine.SceneManagement;

public class CantCallItSceneManager : MonoBehaviour
{

    private string TargetScene = "Playground";

    public void SpaceClickedToPlay(){
        SceneManager.LoadScene(TargetScene);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)){
            SpaceClickedToPlay();
        }
    }
}
