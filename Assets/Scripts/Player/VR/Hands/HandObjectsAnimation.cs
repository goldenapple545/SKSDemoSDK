using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.XR.Interaction.Toolkit;

namespace Player.VR.Hands
{
    public class HandObjectsAnimation : MonoBehaviour
    {
        [SerializeField] private HandInputController _handInputController;

        [Header("Ссылка на модели объектов")]
        [SerializeField] private MeshRenderer _screen;
        [SerializeField] private MeshRenderer _arrow;
        
        [Header("Материалы для объектов")]
        [SerializeField] private Material _screenMaterial;
        [SerializeField] private Material _arrowMaterial;

        [Header("Время полностью видимого объекта")]
        [SerializeField] private float _appearanceTime = 0.5f;
        [Header("Время за которое объект становится невидимым")]
        [SerializeField] private float _decreaseTime = 0.5f;
        
        [Header("Значения для вибрации")]
        [SerializeField] private float _impulseAmplitude = 0.5f;
        [SerializeField] private float _impulseDuration = 0.5f;
        
        [Header("Значение для определения движения")]
        [SerializeField] private float _moveThreshold = 0.05f;
        
        [Header("Максимальное значение звука")]
        [SerializeField] private float _maxSoundVolume = 0.5f;
     
        private ActionBasedController _handController;

        private Vector3 _currentPosition;

        private bool _canUseScreen = true;
        private bool _canUseArrow = true;

        private void Awake()
        {
            Debug.Log(_handInputController);
            
            _handInputController.OnHandGripEnded += PlayScreenAnimation;
            _handInputController.OnHandPinchAfterGripPerformed += PlayArrowAnimation;
            
            _handController = GetComponent<ActionBasedController>();
        }

        private void Update()
        {
            _currentPosition = _handController.transform.position;
        }

        private void PlayScreenAnimation()
        {
            if (!_canUseScreen)
            {
                return;
            }
            
            _canUseScreen = false;
            
            _screen.enabled = true;
            _screenMaterial.color = new Color(1f,0.5981132f, 0.5981132f, 0.7f);
            var sequence = DOTween.Sequence();
            sequence.PrependInterval(_appearanceTime);
            sequence.Append(_screenMaterial.DOFade(0, _decreaseTime));
            sequence.onComplete += () =>
            {
                _screen.enabled = false;
                _canUseScreen = true;
            };

            _handController.SendHapticImpulse(_impulseAmplitude, _impulseDuration);
        }
        
        private void PlayArrowAnimation()
        {
            if (!_canUseArrow)
            {
                return;
            }
            
            StartCoroutine(TryDoArrowAnimation());
        }

        private IEnumerator TryDoArrowAnimation()
        {
            var currentPositionInFrame = _currentPosition;
            
            yield return new WaitForSeconds(0.1f);
            
            var difference = Vector3.Distance(currentPositionInFrame, _currentPosition);
            
            var differenceMagnitude = Mathf.Abs(difference);
            
            _canUseArrow = false;

            _arrow.enabled = true;

            if (differenceMagnitude > _moveThreshold)
            {
                _arrowMaterial.color = new Color(1f, 0.5981132f, 0.5981132f, 0.7f);
            }
            else
            {
                var materialAlpha = (differenceMagnitude / _moveThreshold) * 0.7f;
                
                _arrowMaterial.color = new Color(1f, 0.5981132f, 0.5981132f, materialAlpha);
            }
            
            var sequence = DOTween.Sequence();
            sequence.PrependInterval(_appearanceTime);
            sequence.Append(_arrowMaterial.DOFade(0, _decreaseTime));
            sequence.onComplete += () =>
            {
                _arrow.enabled = false;
                _canUseArrow = true;
            };
            
            var soundVolume = (differenceMagnitude / _moveThreshold) * _maxSoundVolume;

            _handController.SendHapticImpulse(_impulseAmplitude, _impulseDuration);
        }

        private void OnDisable()
        {
            _handInputController.OnHandGripEnded -= PlayScreenAnimation;
            _handInputController.OnHandPinchAfterGripPerformed -= PlayArrowAnimation;
        }
    }
}
