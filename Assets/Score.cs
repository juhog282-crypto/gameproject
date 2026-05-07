using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI stage1;
    public TextMeshProUGUI stage2;
    public TextMeshProUGUI stage3;
    public TextMeshProUGUI stage4;
    void Start()
    {
        stage1.text = "stage1 : " + HighScore.Load(1).ToString();
        stage2.text = "stage2 : " + HighScore.Load(2).ToString();
        stage3.text = "stage3 : " + HighScore.Load(3).ToString();
        stage4.text = "stage4 : " + HighScore.Load(4).ToString();
    }
}



