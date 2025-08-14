using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public class Enemy : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private Renderer _renderer;
    private Vector3 _movementDirection;
    private Target _target;
    private float _movementSpeed = 8.0f;
    
    public event Action<Enemy> ReleaseZoneReached;
    
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();
    }

    public void Initialize(Target target)
    {
        _rigidbody.transform.rotation = Quaternion.identity;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _renderer.material.color = Color.red;
        _target = target;
    }

    private void FixedUpdate()
    {
        _movementDirection = (_target.transform.position - transform.position).normalized;
        
        _rigidbody.MovePosition(_rigidbody.position + _movementDirection * Time.fixedDeltaTime * _movementSpeed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Target>(out _))
        {
            ReleaseZoneReached?.Invoke(this);
        }
    }
}