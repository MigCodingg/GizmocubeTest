using System;
using UnityEngine;

public class Octreenode
{
    Vector3 basePosition = Vector3.zero; 
    Vector3 baseSize = new Vector3(25f,25f,25f);

    void Start()
    {
        
    }

    public void DrawGizmos()
    {
        //Gizmos.DrawCube(basePosition,baseSize);
        Gizmos.DrawWireCube(basePosition,baseSize);
    }


    void Update()
    {
        
    }
    public void CreateNode(Vector3 Pos, Vector3 Size)
    {
        basePosition = Pos;
        baseSize = Size;
    }
}
