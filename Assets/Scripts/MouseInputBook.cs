using System.Collections.Generic;
using UnityEngine;

public class MouseInputBook : MonoBehaviour
{
    [SerializeField] private List<BookShelf> bookShelves;
    [SerializeField] private BookOpen bookOpen;
    public bool canMoveBook = true;

    private Camera mainCamera;
    private Book currentBook;
    private Vector3 dragLocation;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!canMoveBook)
        {
            return;
        }


        if (Input.GetMouseButtonDown(0))
        {
            OnLMBDown();
        }
        else if (Input.GetMouseButton(0))
        {
            OnLMBDrag();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            OnLMBUp();
        }
        else if (Input.GetMouseButtonDown(1))
        {
            OnRMBDown();
        }
    }

    private Vector3 GetMouseLotation()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;

        return mainCamera.ScreenToWorldPoint(mousePos);
    }

    private void OnLMBDown()
    {
        Vector3 mousePos = GetMouseLotation();

        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider == null)
        {
            return;
        }

        if (!hit.collider.TryGetComponent<Book>(out Book book))
        {
            return;
        }



        currentBook = book;
        book.CurrentBookSlot.SetBook(null);
        dragLocation = currentBook.transform.position - mousePos;
    }

    private void OnLMBDrag()
    {
        if (currentBook == null)
        {
            return;
        }

        currentBook.transform.position = GetMouseLotation() + dragLocation;
    }

    private void OnLMBUp()
    {
        if (currentBook == null)
        {
            return;
        }

        BookShelf nearestBookShelf = FindNearestBookShelf(currentBook.transform.position);

        if (nearestBookShelf != null)
        {
            nearestBookShelf.PutBookInSlot(currentBook);
        }

        currentBook = null;
    }

    private BookShelf FindNearestBookShelf(Vector3 bookPosition)
    {
        BookShelf nearestBookShelf = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < bookShelves.Count; i++)
        {
            if (bookShelves[i] == null)
            {
                continue;
            }

            float distance = Vector3.Distance(bookPosition, bookShelves[i].transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestBookShelf = bookShelves[i];
            }
        }

        return nearestBookShelf;
    }

    private void OnRMBDown()
    {
        Vector3 mousePos = GetMouseLotation();

        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider == null)
        {
            return;
        }

        if (!hit.collider.TryGetComponent<Book>(out Book book))
        {
            return;
        }

        bookOpen.SetBookInfo(book.BookInfo);
        bookOpen.OpenBook();
        canMoveBook = false;
    }
}