using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager instance;
    
    public Sprite filledStar;
    public Image[] stars;

    private int index = 0;

    private void Awake()
    {
        instance = this;
    }

    public void UpdateStars()
    {
        stars[index++].sprite = filledStar;
        //stars[++index].sprite = filledStar;
    }
}
