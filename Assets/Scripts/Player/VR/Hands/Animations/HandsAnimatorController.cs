using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.VR.Hands.Animations
{
    [RequireComponent(typeof(Animator))]
    public class HandsAnimatorController : MonoBehaviour
    {
        [SerializeField] private InputActionProperty _handInputActionPinch;
        [SerializeField] private InputActionProperty _handInputActionGrip;
        
        private Animator _animator;

        private void Start()
        {
            _animator = GetComponent<Animator>();
        }

        private void Update()
        {
            var pinchValue = _handInputActionPinch.action.ReadValue<float>();
            var gripValue = _handInputActionGrip.action.ReadValue<float>();
            
            _animator.SetFloat("Trigger", pinchValue);
            _animator.SetFloat("Grip", gripValue);
        }
    }
}
