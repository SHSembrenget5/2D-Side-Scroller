using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathBorder : MonoBehaviour
{
    
    public AudioSource deathAudio; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            // Matikan pergerakan player
            var player = collision.GetComponent<PlayerController>();
            if (player != null) {
                player.enabled = false;
                collision.GetComponent<Rigidbody2D>().simulated = false;
            }

            if (deathAudio != null && deathAudio.clip != null)
            {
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
