using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class SwiwelHelp : MonoBehaviour
{
    [SerializeField] bool RequireDrawGizmos;
    [SerializeField] Transform AnotherPoint, Target;
    Vector3 mineOldPos, pairOldPos;
    Transform mineTransform;
    Vector3 MidPoint, Delta, Up, Right;
    [SerializeField, Range(-90, 90)] int Angle; 
    [SerializeField] bool Mirror;
    [SerializeField] float OutstandDistance;
    
    void Update()
    {
        if (AnotherPoint == null) return;
        if (Target == null) return;
        if (mineOldPos.Equals(mineTransform.position) && pairOldPos.Equals(AnotherPoint.position)) return;
        Refresh();
    }
    
    void OnValidate() => Refresh();
    
    void Refresh()
    {
        if (AnotherPoint == null) return;
        if (Target == null) return;
        if (mineTransform == null) mineTransform = transform;
        
        mineOldPos = mineTransform.position;
        pairOldPos = AnotherPoint.position;
        
        MidPoint = (mineOldPos + pairOldPos) * 0.5f;
        Delta = mineOldPos - pairOldPos;
        Up = Vector3.Cross(Delta, mineTransform.up).normalized;
        Right = Vector3.Cross(Up, Delta).normalized;
        
        MidPoint += (Up * Mathf.Sin(Angle * Mathf.Deg2Rad) + Right * Mathf.Cos(Angle * Mathf.Deg2Rad) * (Mirror? -1 : 1)) * OutstandDistance;
        Target.position = MidPoint;
    }
    
    void OnDrawGizmos()
    {
        if(!RequireDrawGizmos) return;
        if (AnotherPoint == null) return;
        if (mineTransform == null) mineTransform = transform;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, AnotherPoint.position);
    }
}
