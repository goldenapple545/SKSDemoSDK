using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator)), ExecuteAlways]
public class AnimRanges : MonoBehaviour
{
    [SerializeField, Range(0,1.0f)] float NearFar, IdleRight;
    int nearFarHash, leftRightHash;
    Animator target;
    
    void OnValidate()
    {
        if (target == null) 
        {
            target = GetComponent<Animator>();
            nearFarHash = Animator.StringToHash("Near-Far");
            leftRightHash = Animator.StringToHash("Idle-Right");
        }
        target.SetFloat(nearFarHash, NearFar);
        target.SetFloat(leftRightHash, IdleRight);
    }
    
    void Start()
    {
        OnValidate();
    }
}
