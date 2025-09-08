using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Microsoft.MixedReality.Toolkit.Experimental.UI;

/*
Компонент цепляется на все поля, с которыми клавиатура должна взаимодействовать. 
Поле становится частью клавиатуры и все данные передаются напрямую таким образом.
*/


public class KeyboardRunner : MonoBehaviour
{
    //Поле ввода
    public GameObject point;
    private TMP_InputField inputField; 
    [SerializeField] bool isPicoDefaultKeyboard;
    [SerializeField] Canvas KeyboardCanvas;
    [SerializeField] bool isStatic; // мы не будем трогать смену позиции клавиатуры

    //на случай если нужно отладить, по умолчанию корректируется сама точка (point) размещения рядом с игроком
    private float verticalKeyboardOffset = 0f;
    void Start()
    {
        //Забираем из объекта на котором компонент
        inputField = GetComponent<TMP_InputField>();
        //В статусе onSelect вызываем клавиатуру.
        inputField.onSelect.AddListener(x => RunKeyboard());
    }
    public void RunKeyboard(){
        if (isPicoDefaultKeyboard)
        {
            NonNativeKeyboard.Instance.InputField = inputField; //Поле ввода клавиатуры = наше поле клавиатуры
            //...если PresentKeyboard вызывает Pico клавиатуру, то можно ее вставить сюда, но пока нет нужды.
        } else
        {
            ShowKeyboard();
            Debug.Log("Show keyboard");
        }
    }
    private void ShowKeyboard(){
        if (KeyboardCanvas && KeyboardCanvas.enabled == false) KeyboardCanvas.enabled = true;
        NonNativeKeyboard.Instance.InputField = inputField; //Поле ввода клавиатуры = наше поле клавиатуры
        NonNativeKeyboard.Instance.PresentKeyboard(inputField.text); //Вызов клавиатуры, текст отражаем в inputField.text
        if (!isStatic) NonNativeKeyboard.Instance.RepositionKeyboard(point.GetComponent<Transform>(), null, verticalKeyboardOffset);
    }
}
