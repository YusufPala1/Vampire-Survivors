using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class XPManager : MonoBehaviour
{
    public XpData _XpData;
    public PlayerXP _PlayerXp;
    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;
    private void Awake()
    {
        _PlayerXp = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerXP>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    private void OnEnable()
    {
        if (_spriteRenderer != null && _XpData != null)
        {
            Color color = _XpData._Color;
            color.a = 1; 
            _spriteRenderer.color = color;
        }
    }

    private void OnDisable()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _originalColor;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _PlayerXp.AddXP(_XpData.XpAmount);
            gameObject.SetActive(false);

        }
    }
}