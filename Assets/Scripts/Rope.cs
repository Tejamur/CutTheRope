using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rope : MonoBehaviour
{
    public bool onAwake;
    
    public HingeJoint2D pin;
    public Rigidbody2D candy;
    public GameObject ropePrefab;
    public float offset = 0.5f;
    
    private List<GameObject> rope = new();
    
    void Start()
    {
        if (onAwake) GenerateRope();
    }

    void GenerateRope()
    {
        var count = (int)(Vector3.Distance(pin.transform.position, candy.position) / offset);
        
        var ropeParent = new GameObject("Rope");
        var pos = pin.transform.position;
        for (int i = 0; i < count; i++)
        {
            var joint = Instantiate(ropePrefab, pos, Quaternion.identity);
            joint.name += i;
            joint.transform.parent = ropeParent.transform;
            
            pos = Vector3.Lerp(pin.transform.position, candy.position, (i / (float)count));

            if (i == 0) pin.connectedBody = joint.GetComponent<Rigidbody2D>();
            else rope[i - 1].GetComponent<HingeJoint2D>().connectedBody = joint.GetComponent<Rigidbody2D>();
            
            rope.Add(joint);
        }

        rope[^1].GetComponent<HingeJoint2D>().connectedBody = candy;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!onAwake && other.CompareTag("Candy"))
        {
            GenerateRope();
            Destroy(this);
        }
    }
}