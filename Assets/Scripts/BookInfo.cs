using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "new Book", menuName = "ScriptableObject")]
public class BookInfo : ScriptableObject
{
    [TextArea(5, 20)]
    public List<string> TextList = new(4);
    public Color bookCoverColor = Color.cyan;
    public Color bookInsideColor = Color.white;
    public Color bookTextColor = Color.black;
}