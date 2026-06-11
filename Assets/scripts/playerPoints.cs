using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class playerPoints : MonoBehaviour
{
    public AudioClip pointAudio;
    public AudioSource audioSource;
    public points2 points;
    private bool grabbed = false;

    void Start()
    {
         audioSource = GetComponent<AudioSource>();

    }

    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (grabbed) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            grabbed = true;

            // 1. Adăugăm punctele
            points.points();

            // 2. Redăm sunetul MAI ÎNTÂI
            if (audioSource != null && pointAudio != null)
            {
                audioSource.PlayOneShot(pointAudio);
            }

            // 3. Trimitem comanda de distrugere cu o mică întârziere (ex: 0.3 secunde) 
            // pentru a lăsa timp sunetului să se audă complet în boxe înainte ca obiectul să dispară
            Destroy(gameObject, 0.5f);
        }
    }

}
