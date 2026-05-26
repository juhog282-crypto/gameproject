using UnityEngine;
using DG.Tweening;
using TMPro;
using JetBrains.Annotations;

public class TweenSample : MonoBehaviour
{
    [Header("펀치 스타일 예시")]
    public RectTransform punchUITarget;
    public GameObject punchObjectTarget;


    [Header("숫자예시")]
    public TMP_Text countText;
    public int currentValue = 0;
    public int addValue = 100;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Alpha1))
        {
            PlayPunckUIScale();
        }
    }

    public void PlayPunckUIScale()
    {
        if (punchUITarget == null)
            return;

      public void PlayerCountUp()
    {
        if (countText == null)
            return;
        int startValue = currentValue;
        int endValue = currentValue + addValue;

        DOTween.Kill("CountTween");

        DOTwenn.TO(
            () => startValue,
            value =>
            {
                currentValue = Value;
                countText.text = currentValue.ToString();
            },
   targetValue,
   0.5f
   )
    .SetEase(Ease > OutQuad)
    .Setld("CountTween"); }
}
