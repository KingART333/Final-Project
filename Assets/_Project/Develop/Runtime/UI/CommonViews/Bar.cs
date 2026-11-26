using Assets._Project.Develop.Runtime.UI.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bar : MonoBehaviour, IView
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Image _filler;

    public void UpdateValue(float sliderValue) => _slider.value = sliderValue;

    public void SetFillerColor(Color color) => _filler.color = color;
}
