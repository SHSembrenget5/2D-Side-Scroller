using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathBorder : MonoBehaviour
{
    public AudioSource deathAudio; // Pastikan assign AudioSource di Inspector

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (deathAudio != null)
            {
                // Play audio, lalu restart setelah durasi audio
                deathAudio.PlayOneShot(deathAudio.clip);
                Invoke("RestartLevel", deathAudio.clip.length);
            }
            else
            {
                RestartLevel();
            }
        }
        else if (collision.tag == "Caterpillar")
        {
            Destroy(collision.gameObject);
        }
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }
}
