using DG.Tweening;
using UnityEngine;

public class CoinTween : MonoBehaviour
{
   
    void Start()
    {
        Vector3 randomPosition = transform.position + new Vector3(
            Random.Range(-1f, 1f),
            0f,
            Random.Range(-1f, 1f));
            transform.DOJUMP(randomPosition, 1.2f, 1, 0.4f).SetLink(gameObject);

        transform.DORotate(
            new Vector3(0f,360f,0f), 0.4f,RotateMode.FastBeyond360).SetLink(gameObject);
    }

    
    void Update()
    {
        
    }
}
