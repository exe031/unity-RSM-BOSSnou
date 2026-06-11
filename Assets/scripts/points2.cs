using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;
public class points2 : MonoBehaviour
{
    public int point=0;
    public playerPoints myObj;
    public Text point_text;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void points()
    {
        Debug.Log("point");
        point++;
        point_text.text = point.ToString();
    }
}
