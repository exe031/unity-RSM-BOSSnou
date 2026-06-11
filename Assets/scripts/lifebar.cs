using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class lifebar : MonoBehaviour
{
    public AudioClip hitAudio;
    public AudioSource audioSource;

    public slidebar healthBar;
    public int playerLife;
    public GameObject gameOverPanel;

    public AudioClip goverAudio;
    private AudioSource musicStop;

    private void Start()
    {
        if (healthBar != null)
        {
            healthBar.SetHealth(playerLife);
        }

        audioSource = GetComponent<AudioSource>();
    }

    // --- FUNCTIE NOUĂ: Permite inamicilor să îți dea damage direct din cod ---
    public void TakeDamage()
    {
        if (playerLife > 0)
        {
            if (audioSource != null && hitAudio != null)
            {
                audioSource.PlayOneShot(hitAudio);
            }

            playerLife--; // Scade 1 punct de viață

            if (healthBar != null)
            {
                healthBar.SetHealth(playerLife);
            }

            Debug.Log("Jucătorul a fost lovit! Viață rămasă: " + playerLife);
        }
    }

    // Păstrăm și vechea metodă prin coliziune fizică (în caz că ai alte capcane pe hartă cu tag-ul DealDamage)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("DealDamage")) // REPARAT: Scris cu 'C' mare
        {
            TakeDamage();
        }
    }


    void Update()
    {
        if (playerLife <= 0)
        {
            // Recomandat: Verifică dacă ai adăugat scena "Game over" în Build Settings!
            SceneManager.LoadScene("Game over");

            if (audioSource != null && goverAudio != null)
            {
                audioSource.PlayOneShot(goverAudio);
            }
        }
    }
}
