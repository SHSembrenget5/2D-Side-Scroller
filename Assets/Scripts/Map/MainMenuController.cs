using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public TMP_Text bestScoreText;
    public AudioSource bgmAudio;
    public AudioSource uiAudio;
    public AudioClip clickClip;

    void Start()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        bestScoreText.text = "Best Score: " + bestScore;
        
        if (bgmAudio != null)
        {
            bgmAudio.loop = true;
            bgmAudio.Play();
        }
    }
    
    public void PlayClickSound()
    {
        if (uiAudio != null && clickClip != null)
        {
            uiAudio.PlayOneShot(clickClip);
        }
    }

    public void PlayGame()
    {
        PlayClickSound();
        Invoke("LoadLevel", clickClip != null ? clickClip.length : 0f);
    }

    private void LoadLevel()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void ExitGame()
    {
        PlayClickSound();
        Invoke("Quit", clickClip != null ? clickClip.length : 0f);
    }

    private void Quit()
    {
        Application.Quit();
    }
}
