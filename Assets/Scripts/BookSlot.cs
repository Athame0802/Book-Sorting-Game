using System.Collections;
using UnityEngine;

public class BookSlot : MonoBehaviour
{
    [SerializeField] private BookInfo correctBookInfo;
    public Book CurrentBook { get { return currentBook; } private set { currentBook = value; } }
    [SerializeField] private Book currentBook;

    private void Awake()
    {
        CurrentBook.transform.position = transform.position;
        CurrentBook.SetSlot(this);
    }

    public void SetBook(Book book)
    {
        this.CurrentBook = book;
        if (book != null)
        {
            book.transform.position = this.transform.position;
        }

        D.Log($"{this}의 책 정보가 {CurrentBook}로 저장됨", this);
    }

    public bool CheckCorrectBook()
    {
        if (CurrentBook == null)
        {
            return false;
        }

        return CurrentBook.BookInfo == correctBookInfo;
    }
}