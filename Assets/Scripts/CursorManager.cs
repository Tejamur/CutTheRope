using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Transform cursor;
    
    private bool isActive = false;
    private Rigidbody2D rb;
    
    void Start()
    {
        cursor.gameObject.SetActive(false);
        rb = cursor.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            cursor.position = MouseToWorld();
            cursor.gameObject.SetActive(true);
            isActive = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            cursor.gameObject.SetActive(false);
            isActive = false;
        }
    }

    private void FixedUpdate()
    {
        if (isActive)
        {
            rb.MovePosition(MouseToWorld());
        }
    }

    Vector3 MouseToWorld()
    {
        var position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0;
        return position;
    }
}
