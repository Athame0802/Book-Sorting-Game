using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<BookShelf> bookShelfs = new(2);
    private List<bool> bookShelfsClear = new(2);

    [SerializeField] private GameObject EndPanel;
    [SerializeField] private MouseInputBook mouseInputBook;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private int nextScene;

    private float time = 0f;
    private int index = 0;

    private void Awake()
    {
        for (int i = 0; i < bookShelfs.Count; i++)
        {
            bookShelfs[i].OnBookShelfCompleted += StartClear;
            bookShelfsClear.Add(false);
        }
    }

    private void Update()
    {
        time += Time.deltaTime;
    }

    private void OnCompleted()
    {
        bookShelfsClear[index] = true;
        if (++index == bookShelfsClear.Count)
        {
            mouseInputBook.canMoveBook = false;
            timeText.text = $"걸린 시간 : {(int)(time / 60)}분";
            EndPanel.SetActive(true);
        }
    }

    private void StartClear(BookShelf bookShelf)
    {
        StartCoroutine(Clear(bookShelf));
    }

    private IEnumerator Clear(BookShelf bookShelf)
    {
        bookShelf.StartGlowAll();

        yield return new WaitForSeconds(5f);
        
        OnCompleted();
    }

    public void OnNextSceneButtonClicked()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void OnExitButtonClicked()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}