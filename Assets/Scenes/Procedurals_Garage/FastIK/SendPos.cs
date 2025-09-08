using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SendPos : MonoBehaviour
{
    [SerializeField] Transform Target;
    
    void Update()
    {
        Target.position = transform.position;
        Target.rotation = transform.rotation;
    }
}
