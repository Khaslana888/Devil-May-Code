using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Target : MonoBehaviour
{
    public event Action<Target> Hit;

    public void TakeHit()
    {
        Hit?.Invoke(this);
        gameObject.SetActive(false);
    }
}