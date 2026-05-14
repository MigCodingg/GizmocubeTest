using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    
    [SerializeField] float Size;
    [SerializeField] Vector3 Pos;
    Octreenode spawn;
    Vector3 posPrefabs;
    List<Octreenode> octreenodes;
   
    
    [SerializeField] GameObject Spawnable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        octreenodes = new List<Octreenode>();
        
        for(int i = 0; i < 10; i++)
        {
            posPrefabs = Pos + new Vector3( Random.Range(-Size*0.5f,Size*0.5f), Random.Range(-Size*0.5f,Size*0.5f), Random.Range(-Size*0.5f,Size*0.5f));
            Instantiate(Spawnable, posPrefabs,Quaternion.identity);
        }
        spawn = new Octreenode();
        spawn.CreateNode(Pos,new Vector3(Size,Size,Size));
        
        Octreenode testspawn = new Octreenode();
        float testSize = Size*0.5f;
        testspawn.CreateNode(Pos + new Vector3(testSize*0.5f,testSize*0.5f,testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn);
        Octreenode testspawn2 = new Octreenode();
        testspawn2.CreateNode(Pos + new Vector3(-testSize*0.5f,testSize*0.5f,testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn2);
        Octreenode testspawn3 = new Octreenode();
        testspawn3.CreateNode(Pos + new Vector3(-testSize*0.5f,-testSize*0.5f,testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn3);
        Octreenode testspawn4 = new Octreenode();
        testspawn4.CreateNode(Pos + new Vector3(-testSize*0.5f,-testSize*0.5f,-testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn4);
        Octreenode testspawn5 = new Octreenode();
        testspawn5.CreateNode(Pos + new Vector3(testSize*0.5f,-testSize*0.5f,testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn5);
        Octreenode testspawn6 = new Octreenode();
        testspawn6.CreateNode(Pos + new Vector3(testSize*0.5f,testSize*0.5f,-testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn6);
        Octreenode testspawn7 = new Octreenode();
        testspawn7.CreateNode(Pos + new Vector3(-testSize*0.5f,testSize*0.5f,-testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn7);
        Octreenode testspawn8 = new Octreenode();
        testspawn8.CreateNode(Pos + new Vector3(testSize*0.5f,-testSize*0.5f,-testSize*0.5f),new Vector3(testSize,testSize,testSize));
        octreenodes.Add(testspawn8);
    }   
    void OnDrawGizmos()
    {
        spawn.DrawGizmos();
        foreach(Octreenode item in octreenodes)
        {
            item.DrawGizmos();
        }
            
            
            
    }

    void Update()
    {
        
    }
}
