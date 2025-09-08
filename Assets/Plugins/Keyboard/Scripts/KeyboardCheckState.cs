using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardCheckState : MonoBehaviour
{
    public void HideKeyboard()
    {
        GetComponent<Canvas>().enabled = false;
    }
    public void ShowKeyboard()
    {
        GetComponent<Canvas>().enabled = true;
    }
}
