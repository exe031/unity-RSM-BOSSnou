using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class toL2 : MonoBehaviour
{



    public Animator playerAnimator;
    public int point;

    public points2 myObj;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "door2")
        {
            Debug.Log("atins");
            SceneManager.LoadScene("Level3unity");

        }

    }
}
