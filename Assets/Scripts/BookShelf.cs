using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookShelf : MonoBehaviour
{
    [SerializeField] private List<BookSlot> bookSlotList = new(15);
    private int correctBookAmount = 0;
    public bool IsCompleted { get { return isCompleted; } private set { isCompleted = value; if (value == true) OnBookShelfCompleted?.Invoke(this); } }
    private bool isCompleted;
    public event Action<BookShelf> OnBookShelfCompleted;

    public const float GLOW_DURATION = 1.4f;

    public void PutBookInSlot(Book book)
    {
        Vector3 bookPos = book.transform.position;

        int targetIndex = FindNearestSlotIndex(bookPos);
        int emptyIndex = FindEmptySlotIndex();

        if (IsCompleted)
        {
            InsertBookAt(book, emptyIndex, emptyIndex);
            return;
        }

        if (targetIndex == -1)
        {
            D.LogError("책 슬롯을 찾지 못함");
            return;
        }

        if (emptyIndex == -1)
        {
            D.LogError("책장에 빈 공간이 없음");
            return;
        }

        InsertBookAt(book, targetIndex, emptyIndex);

        CheckCorrectAll();
    }

    private int FindNearestSlotIndex(Vector3 bookPosition)
    {
        float minDistance = float.MaxValue;
        int nearestIndex = -1;

        for (int i = 0; i < bookSlotList.Count; i++)
        {
            float distance = Vector3.Distance(bookPosition, bookSlotList[i].transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestIndex = i;
            }
        }

        return nearestIndex;
    }

    private void CheckCorrectAll()
    {
        int correctBookCount = 0;

        foreach (BookSlot bookSlot in bookSlotList)
        {
            if (bookSlot.CheckCorrectBook())
            {
                correctBookCount++;
            }
        }

        correctBookAmount = correctBookCount;
        D.Log($"{correctBookAmount} / {bookSlotList.Count} 완료됨", this);
        
        if (correctBookAmount == bookSlotList.Count)
        {
            IsCompleted = true;
            D.Log($"{this} 책장 정리 완료!", this);
        }
    }

    private void CheckCorrectAndGlow(BookSlot bookSlot, float glowDuration)
    {
        bookSlot.CurrentBook.StartGlow(bookSlot.CheckCorrectBook(), glowDuration);
    }

    private void InsertBookAt(Book book, int insertIndex, int emptyIndex)
    {
        if (!IsValidIndex(insertIndex) || !IsValidIndex(emptyIndex))
        {
            D.LogError($"{this} 책 삽입에 잘못된 인덱스가 전달됨!");
            return;
        }

        if (insertIndex == emptyIndex) // 같은 데에 놓을 때
        {
            SetBookAndSlot(book, bookSlotList[insertIndex]);
            return;
        }

        if (emptyIndex > insertIndex) // 오른쪽으로 밀어야 할 때
        {
            for (int i = emptyIndex; i > insertIndex; i--)
            {
                Book movingBook = bookSlotList[i - 1].CurrentBook;
                SetBookAndSlot(movingBook, bookSlotList[i]);
            }
        }
        else // 왼쪽으로 밀어야 할 때
        { 
            for (int i = emptyIndex; i < insertIndex; i++)
            {
                Book movingBook = bookSlotList[i + 1].CurrentBook;
                SetBookAndSlot(movingBook, bookSlotList[i]);
            }
        }

        SetBookAndSlot(book, bookSlotList[insertIndex]);
        CheckCorrectAndGlow(bookSlotList[insertIndex], GLOW_DURATION);
    }

    // 인덱스 잘못 넣을 가능성 있을 때만
    private bool IsValidIndex(int index)
    {
        return 0 <= index && index < bookSlotList.Count;
    }

    private void SetBookAndSlot(Book book, BookSlot slot)
    {
        slot.SetBook(book);

        if (book != null)
        {
            book.SetSlot(slot);
        }
    }

    private int FindEmptySlotIndex()
    {
        for (int i = 0; i < bookSlotList.Count; i++)
        {
            if (bookSlotList[i].CurrentBook == null)
            {
                return i;
            }
        }

        return -1;
    }

    public void StartGlowAll()
    {
        StartCoroutine(GlowAll());
    }

    private IEnumerator GlowAll()
    {
        WaitForSeconds seconds = new(0.1f);

        for (int i = 0; i < bookSlotList.Count; i++)
        {
            bookSlotList[i].CurrentBook.StartGlow(null, GLOW_DURATION * 2);

            yield return seconds;
        }
    }
}