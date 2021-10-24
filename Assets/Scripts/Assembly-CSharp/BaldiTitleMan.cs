using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG;
using DG.Tweening;

public class BaldiTitleMan : MonoBehaviour
{

    [SerializeField]
    private RectTransform parent;

    [SerializeField]
    private float tweenToX;
    [SerializeField]
    private float tweenToY;
    [SerializeField]
    private float tweenFromX;
    [SerializeField]
    private float tweenFromY;
    [SerializeField]
    private float tweenDuration;
    [SerializeField]
    private bool inOnStart;
    [SerializeField]
    private bool inOnAwake;

    private bool hasDoneStartMove;

    // just sets the parents transform...
    void Start()
    {
        if(inOnStart)
        {
            parent
                .DOAnchorPos(new Vector3(tweenToX, tweenToY, 0), tweenDuration).SetEase(Ease.OutBounce)
                .SetEase(Ease.OutBounce);
            hasDoneStartMove = true;
        }
    }

    void Awake()
    {
        if (inOnAwake)
        {
            if(inOnStart && hasDoneStartMove || !inOnStart)
                parent
                .DOAnchorPos(new Vector3(tweenToX, tweenToY, 0), tweenDuration).SetEase(Ease.OutBounce)
                .SetEase(Ease.OutBounce);
        }
    }

    public void tween(bool isTweeningIn)
    {
        if(isTweeningIn)
        {
            parent
                .DOAnchorPos(new Vector3(tweenToX, tweenToY, 0), tweenDuration).SetEase(Ease.OutBounce)
                .SetEase(Ease.OutBounce);
        }
        else
        {
            parent
                .DOAnchorPos(new Vector3(tweenFromX, tweenFromY, 0), tweenDuration).SetEase(Ease.OutBounce)
                .SetEase(Ease.OutBounce);
        }
    }
}
