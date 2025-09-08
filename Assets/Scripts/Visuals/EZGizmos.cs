using UnityEngine;

namespace Visuals
{
    public class EZGizmos : MonoBehaviour
    {
        [System.Serializable]
        public enum DrawType
        {
            Cube, Sphere, WireMesh, Mesh
        }
        
        [SerializeField] DrawType FigureType;
        [SerializeField] Color DrawColor;
        [SerializeField] Mesh DrawnMesh;
        [SerializeField] Vector3 Outstand;
        
        void OnDrawGizmos()
        {
            Gizmos.color = DrawColor;
            Gizmos.matrix = transform.localToWorldMatrix;
            if (FigureType == DrawType.Cube)
            {
                Gizmos.DrawCube(Outstand, Vector3.one);
            }
            else if (FigureType == DrawType.Sphere)
            {
                Gizmos.DrawSphere(Outstand, 1);
            }
            else if (FigureType == DrawType.WireMesh)
            {
                for (int i=0; i< DrawnMesh.vertexCount-1; i++)
                {
                    Gizmos.DrawLine(Outstand + DrawnMesh.vertices[i], Outstand +  DrawnMesh.vertices[i+1]);
                }
                Gizmos.DrawLine(Outstand + DrawnMesh.vertices[0], Outstand + DrawnMesh.vertices[DrawnMesh.vertexCount-1]);
                //Gizmos.DrawWireMesh(DrawnMesh);
            }
            else if (FigureType == DrawType.Mesh)
            {
                Gizmos.DrawMesh(DrawnMesh, 0, Outstand);
            }
        }
    }
}