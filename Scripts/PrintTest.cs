using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrintTest : MonoBehaviour
{
    public string text = "Hello World!";
    // Start is called before the first frame update
    void Start()
    {
        Print();
    }
    [ContextMenu("Print")]
    public void Print()
    {
        Debug.Log(text);
    }
}
