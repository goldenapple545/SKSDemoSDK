using System;
using UnityEngine;
using UnityEngine.EventSystems;


namespace UI
{
    public class HandRaycastControl : MonoBehaviour
    {
        [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor _rayInteractor;

        [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual _xrInteractorLineVisual;

        private RaycastResult _raycastResult;

        private bool _isLineShown;

        private void Start()
        {
            _xrInteractorLineVisual.enabled = false;
            _isLineShown = false;
        }

        private void Update()
        {
            if (_rayInteractor.TryGetCurrentUIRaycastResult(out _raycastResult))
            {
                if (_isLineShown)
                {
                    return;
                }
                
                ShowLine();
            }
            else
            {
                if (!_isLineShown)
                {
                    return;
                }
                
                HideLine();
            }
        }

        private void ShowLine()
        {
            _isLineShown = true;
            _xrInteractorLineVisual.enabled = true;
        }

        private void HideLine()
        {
            _isLineShown = false;
            _xrInteractorLineVisual.enabled = false;
        }
    }
}
