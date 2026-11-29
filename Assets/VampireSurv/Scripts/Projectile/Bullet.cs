using System;
using System.Threading;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Transform _player;
    private float _timer;
    private Rigidbody2D _rb;
    public float bulletSpeed = 25f;
    public PlayerData playerData;
    public CircleCollider2D NinjaStarCollider;

    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        _rb = GetComponent<Rigidbody2D>();
        Collider2D playerCollider = _player.gameObject.GetComponent<Collider2D>();
        Collider2D bulletCollider = GetComponent<Collider2D>();
        if (playerCollider != null && bulletCollider != null && NinjaStarCollider != null)
            Physics2D.IgnoreCollision(bulletCollider, playerCollider, true);
            Physics2D.IgnoreCollision(bulletCollider, NinjaStarCollider, true);
    }
    private void OnEnable()
    {
        transform.position = _player.position;
        transform.rotation = _player.rotation;
        if(_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0f;
            _rb.AddForce(transform.right * bulletSpeed, ForceMode2D.Impulse);
        }
    }
    private void Update()
    {
        if (gameObject.activeInHierarchy)
        {
            _timer += Time.deltaTime;
        }
        
        if (_timer > 2)
        {
            DeactiveBullet();
            _timer = 0;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //ENEMY
        if (collision.CompareTag("Enemy"))
        {
            Health targetHealth = collision.GetComponent<Health>();
            if(targetHealth != null)
                targetHealth.TakeDamage(playerData.Damage);
            DeactiveBullet();
        }
        //CHEST
        else if (collision.CompareTag("Chest"))
        {
            DestroyableHealth targetHealth = collision.GetComponent<DestroyableHealth>();
            if (targetHealth != null)
                targetHealth.TakeDamage(playerData.Damage);
            DeactiveBullet();
        }
        //
    }
    private void DeactiveBullet()
    {
        gameObject.SetActive(false);
    }
}
