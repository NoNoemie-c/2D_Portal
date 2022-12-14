using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public sealed class bullet : MonoBehaviour
{
    public float speed;
    public Color color;
    public Vector2 dir, end;
    public Action death;

    private void Start() 
    {
        ParticleSystem.MainModule m = GetComponent<ParticleSystem>().main;
        m.startColor = color;
    }

    private void FixedUpdate() 
    {
        transform.position += dir.V3() * speed;

        if (transform.position == end.V3())
            die();
    }

    public void die() 
    {
        death();

        if (this != null && gameObject != null)
            Destroy(gameObject);
    }
}