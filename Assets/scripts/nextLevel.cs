using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;
public class nextLevel : MonoBehaviour
{
    
  
    public Animator playerAnimator;
    public int point;

    public points2 myObj;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "door" && (myObj.point==15))
        {

            SceneManager.LoadScene("Scenes/level2unity");

        }
        if (collision.gameObject.tag == "arme")
        {
            GameObject[] platforms = GameObject.FindGameObjectsWithTag("distruge");

            foreach (GameObject platform in platforms)
            {
                Destroy(platform);
            }

           // while(GameObject.FindGameObjectsWithTag("distruge"))
           // {
             //   Destroy(gameObject);

           // }

        }
    }



    void Start()
    {
        playerAnimator = GetComponent<Animator>();
        
    }

    void Update()
    {
       
    }
}
