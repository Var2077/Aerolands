using UnityEngine;
using UnityEngine.SceneManagement;
public class Mainmenu : MonoBehaviour
{
public void PlayGame()
{SceneManager.LoadScene("Town");}
public void QuitGame()
{Application.Quit();}
}
