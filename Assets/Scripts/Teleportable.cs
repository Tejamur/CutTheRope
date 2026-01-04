using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleportable : MonoBehaviour
{
    public bool IsLocked { get; private set; }

    private void Start()
    {
        IsLocked = false;
    }

    public void Lock(float duration)
    {
        IsLocked = true;
        Invoke("Unlock", duration);
    }

    void Unlock()
    {
        IsLocked = false;
    }
}