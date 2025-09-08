using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SendLocalPos : MonoBehaviour
{
    [SerializeField] Transform Target;
    void Update()
    {
        if (Target== null) return;
        //Target.localEulerAngles = transform.localEulerAngles;
        Target.localPosition = transform.position - transform.parent.position;
    }
}
