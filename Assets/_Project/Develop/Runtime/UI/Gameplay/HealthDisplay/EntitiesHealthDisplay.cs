using Assets._Project.Develop.Runtime.UI.CommonViews;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntitiesHealthDisplay : ElementsListView<BarWithText>
{
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    public void UpdatePositionFor(BarWithText bar, Vector3 worldPosition)
    {
        Vector3 position = _camera.WorldToScreenPoint(worldPosition);

        bar.transform.position = position;
    }

}
