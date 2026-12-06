using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookOpen : MonoBehaviour
{
    [SerializeField] private MouseInputBook mouseInputBook;
    [SerializeField] private Image bookCover;
    [SerializeField] private Image bookPaper;
    [SerializeField] private TMP_Text[] bookText = new TMP_Text[2];
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    
    private BookInfo currentBookInfo;
    private int page = 0;

    public void SetBookInfo(BookInfo bookInfo)
    {
        currentBookInfo = bookInfo;
        page = 0;
    }

    public void OpenBook()
    {
        bookCover.color = currentBookInfo.bookCoverColor;
        bookPaper.color = currentBookInfo.bookInsideColor;

        bookText[0].color = currentBookInfo.bookTextColor;
        bookText[1].color = currentBookInfo.bookTextColor;

        OpenPage(page);

        gameObject.SetActive(true);

        CheckCanNextPage();
        CheckCanPreviousPage();
    }

    public void OnClickNextPageButton()
    {
        NextPage();
    }

    public void OnClickPreviousPageButton()
    {
        PreviousPage();
    }

    public void OnClickXButton()
    {
        D.Log("ㅇㅅㅇ");
        gameObject.SetActive(false);
        mouseInputBook.canMoveBook = true;
    }

    private void NextPage()
    {
        if (!CheckCanNextPage())
        {
            return;
        }

        OpenPage(++page);
        CheckCanPreviousPage();
        CheckCanNextPage();
    }
    private void PreviousPage()
    {
        if (!CheckCanPreviousPage())
        {
            return;
        }

        OpenPage(--page);
        CheckCanPreviousPage();
        CheckCanNextPage();
    }

    private bool CheckCanNextPage()
    {
        bool canNextPage = (page + 1) * 2 < currentBookInfo.TextList.Count;
        
        nextButton.interactable = canNextPage;
        return canNextPage;
    }

    private bool CheckCanPreviousPage()
    {
        bool canPreviousPage = page - 1 >= 0;

        previousButton.interactable = canPreviousPage;
        return canPreviousPage;
    }

    private void OpenPage(int page)
    {
        for (int i = 0; i < bookText.Length; i++)
        {
            if (i + page * 2 < 0 || i + page * 2 >= currentBookInfo.TextList.Count)
            {
                bookText[i].text = "";
                continue;
            }

            bookText[i].text = currentBookInfo.TextList[i + page * 2];
        }
    }
}