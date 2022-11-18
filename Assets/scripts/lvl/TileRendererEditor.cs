using UnityEngine;
using System.Collections.Generic;
using System;
using portalBan;
using UnityEngine.UI;
using lvl;

public sealed class TileRendererEditor : TileRenderer
{
    private new void Awake()
    {
        base.Awake();

        UpdateButtons(controllerEditor.placeTile);
    }

    public void UpdateButtons(bool b) 
    {
        SpriteButton[] buttons = GetComponentsInChildren<SpriteButton>(true);
        buttons[0].gameObject.SetActive(b);
        for (int i = 1; i < 5; i++)
            buttons[i].gameObject.SetActive(!b);
    }
}
