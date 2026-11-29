using UnityEngine;

public class PlayerDirection : MonoBehaviour
{
    private Camera mainCamera;
    private Vector2 mousePos;

    private void Start()
    {
        mainCamera = Camera.main;
    }
    private void Update()
    {
        mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
    }
    private void FixedUpdate()
    {
        if (mainCamera != null)
        {
            Vector2 lookDirection = mousePos - (Vector2)transform.position;

            float angle = Mathf.Atan2(lookDirection.y, lookDirection.x)* Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f,0f,angle);
        }
    }
}
