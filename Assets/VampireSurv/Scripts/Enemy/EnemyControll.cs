using UnityEngine;

public class EnemyControll : MonoBehaviour
{
    public EnemyData enemyData;
    public Transform player;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if (player == null) return;
        Vector2 direction = ((Vector2)player.position - _rb.position).normalized;
        _rb.MovePosition(_rb.position + direction * enemyData.Speed * Time.deltaTime);
    }
    private void Update()
    {
        float Distance = Vector2.Distance(_rb.position, player.position);
        if(Distance >= 35)
        {
            gameObject.SetActive(false);
        }
    }
    
}
