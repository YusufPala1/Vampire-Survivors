using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float Speed;
    private Rigidbody2D _rb;
    private Vector2 moveInput;
    public PlayerData _PlayerData;
    private void Start()
    {
        transform.position = Vector2.zero;
        _rb = GetComponent<Rigidbody2D>();
        Speed = _PlayerData.Speed;
    }
    private void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;
        Speed = _PlayerData.Speed;

    }
    private void FixedUpdate()
    {
        _rb.linearVelocity = moveInput * Speed;
    }
}
