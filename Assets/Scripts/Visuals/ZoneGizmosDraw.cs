using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Visuals
{
    public class ZoneGizmosDraw : MonoBehaviour
    {
        [SerializeField] Color Color;
        [SerializeField] float Radius, Height;
        [SerializeField] bool DrawZoneCircles, DrawForwardWall;
        
        void OnDrawGizmos()
        {
            Gizmos.color = Color;
            DrawCircles();
            DrawWall();
            
            void DrawCircles()
            {
                if (!DrawZoneCircles) return;
                var BasePos =  transform.position;
                Vector3 LowerOldPoint = BasePos + Vector3.forward * Radius;
                Vector3 UpperOldPoint = LowerOldPoint + Vector3.up * Height;
                Vector3 Direction;
                Vector3 UpperNewPoint, LowerNewPoint;
                for (int i=1; i<=32; i++)
                {
                    var Angle = 360 * i / 32f  * Mathf.Deg2Rad;
                    Direction = new Vector3(Mathf.Sin(Angle),0, Mathf.Cos(Angle));
                    LowerNewPoint = BasePos + Direction * Radius;
                    UpperNewPoint = LowerNewPoint + Vector3.up * Height;
                    Gizmos.DrawLine(UpperOldPoint, UpperNewPoint);
                    Gizmos.DrawLine(LowerOldPoint, LowerNewPoint);
                    LowerOldPoint = LowerNewPoint;
                    UpperOldPoint = UpperNewPoint;
                }
            }
            
            void DrawWall()
            {
                if (!DrawForwardWall) return;
                Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
                var ForwardCenter = Vector3.zero;;
                ForwardCenter += Vector3.forward * Radius * 0.5f;
                ForwardCenter += Vector3.up * Height * 0.5f;
                Gizmos.DrawCube(ForwardCenter, new Vector3(0.01f, Height, Radius));
            }
        }
    }
}