using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class Outstand : MonoBehaviour
{
    [SerializeField] float Delta;
    Transform parent;
    
    void Update()
    {
        if (parent == null) parent = transform.parent;
        var ResultPos = transform.position -transform.up * Delta;
        var DeltaV = parent.position - ResultPos;
        transform.localPosition += DeltaV;
    }
}
