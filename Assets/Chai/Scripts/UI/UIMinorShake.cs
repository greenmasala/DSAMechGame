using DG.Tweening;
using UnityEngine;

public class UIMinorShake : MonoBehaviour
{
    public float Duration = 2f;
    public float Strength = 0.2f;
    public int Vibrato = 1;
    public float Randomness = 90f;

    private Tween shakeTween;

    void Start()
    {
        shakeTween = transform.DOShakePosition(Duration, Strength, Vibrato, Randomness, false, false).SetLoops(-1, LoopType.Restart);
    }

    void OnDestroy()
    {
        shakeTween.Kill();
    }
}
