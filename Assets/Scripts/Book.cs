using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Book : MonoBehaviour
{
    public BookInfo BookInfo { get { return bookInfo; } private set { bookInfo = value; } }
    [SerializeField] private BookInfo bookInfo;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public BookSlot CurrentBookSlot { get { return currentBookSlot; } private set { currentBookSlot = value; } }
    private BookSlot currentBookSlot;

    private Coroutine currentGlow = null;

    private Color originalColor;

    private void Awake()
    {
        originalColor = spriteRenderer.color;
    }

    public void SetSlot(BookSlot slot)
    {
        currentBookSlot = slot;
    } 

    public void StartGlow(bool? isCorrect, float duration)
    {
        if (currentGlow != null)
        {
            StopCoroutine(currentGlow);
            spriteRenderer.color = originalColor;
        }

        currentGlow = StartCoroutine(Glow(isCorrect, duration));
    }

    private IEnumerator Glow(bool? isCorrect, float duration)
    {
        float time = Time.deltaTime;
        Color newColor = Color.white;

        if (isCorrect == true)
        {
            newColor = Color.green;
        }
        else if (isCorrect == false)
        {
            newColor = Color.red;
        }
        else if (isCorrect == null)
        {
            newColor = Color.yellow;
        }
        
        while (time < duration)
        {
            time += Time.deltaTime;
            float x = time / duration;

            float alpha = -3.2f * x * x + 3.2f * x + 0.2f; // -3.2x^2 + 3.2x
            newColor.a = alpha;
            spriteRenderer.color = newColor;

            yield return null;
        }

        spriteRenderer.color = originalColor;
        currentGlow = null;
    }
}