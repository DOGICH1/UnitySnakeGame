using UnityEngine;
using System;

public class ColorRandomizer : MonoBehaviour
{
    [SerializeField]private float color1;
    [SerializeField]private float color2;
    private SpriteRenderer _spriteRenderer;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        double rand = Math.Round(UnityEngine.Random.Range(color1, color2), 2);
        float randF = (float)(rand);
        _spriteRenderer.color = new Color(randF,randF,randF);
    }

    
}
