using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    public playerMovement player;
    private int groundContactCount = 0; // numaraom cate suprafete Ground atingem

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            groundContactCount++;
            player.canJump = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            groundContactCount--;
            // canJump false DOAR daca nu mai atingem nicio suprafata
            if (groundContactCount <= 0)
            {
                groundContactCount = 0; // safety, sa nu fie negativ
                player.canJump = false;
            }
        }
    }
}