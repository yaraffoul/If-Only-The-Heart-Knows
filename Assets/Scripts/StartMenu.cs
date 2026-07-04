using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayButton : MonoBehaviour
{
    public void LoadGame()
    {
        print("Play Button Clicked!");
        SceneManager.LoadScene("SampleScene");
    }
}
