using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SchimbaScena : MonoBehaviour
{
    public void IncarcaScena(string CaveEntrance)
    {
        SceneManager.LoadScene("CaveEntrance");
    }
}