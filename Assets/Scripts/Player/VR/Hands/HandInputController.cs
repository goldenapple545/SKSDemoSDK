using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Player.VR.Hands
{
    public class HandInputController : MonoBehaviour
    {
        public event UnityAction OnHandGripEnded;
        public event UnityAction OnHandPinchAfterGripPerformed;
        
        [SerializeField] private InputActionProperty _handInputActionPinch;
        [SerializeField] private InputActionProperty _handInputActionGrip;

        private void Awake()
        {
            _handInputActionGrip.action.started += OnHandGripped;
            
            Debug.Log("HandInputController Awake");
        }

        private void OnHandGripped(InputAction.CallbackContext obj)
        {
            _handInputActionGrip.action.canceled += OnHandGripCanceled;
            _handInputActionPinch.action.started += OnHandPinchAfterGrip;
            
            Debug.Log("HandInputController OnHandGripped");
        }

        private void OnHandGripCanceled(InputAction.CallbackContext obj)
        {
            OnHandGripEnded?.Invoke();
            
            _handInputActionGrip.action.canceled -= OnHandGripCanceled;
            _handInputActionPinch.action.started -= OnHandPinchAfterGrip;
            
            Debug.Log("HandInputController OnHandGripCanceled");
        }

        private void OnHandPinchAfterGrip(InputAction.CallbackContext obj)
        {
            OnHandPinchAfterGripPerformed?.Invoke();
            
            Debug.Log("HandInputController OnHandPinchAfterGrip");
        }
    }
}