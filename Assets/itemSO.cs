using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item")]
public class itemSO : ScriptableObject
{
    [Header("Score Value")]
    public int point = 10;
}
