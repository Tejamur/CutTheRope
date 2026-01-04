using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hat : MonoBehaviour
{
    public Transform otherHat;
    public float teleportCooldown = 0.2f;

    private void OnCollisionEnter2D(Collision2D other)
    {
        
        if (other.gameObject.CompareTag("Candy"))
        {
            var tp = other.gameObject.GetComponent<Teleportable>();
            
            if(tp == null || tp.IsLocked) return;
            
            other.transform.position = otherHat.position;
            tp.Lock(teleportCooldown);
        }
    }
}