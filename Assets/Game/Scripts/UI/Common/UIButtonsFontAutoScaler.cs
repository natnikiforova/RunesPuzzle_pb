using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class UIButtonsFontAutoScaler : MonoBehaviour
{
    [SerializeField]
    private List<TextMeshProUGUI> _buttonsText = new();

    private Vector2 _lastScreenSize;

    private void Start()
    {
        _lastScreenSize = new Vector2(Screen.width, Screen.height);
        AdjustFontSizes();
    }

    private void Update()
    {
        if (Screen.width != _lastScreenSize.x || Screen.height != _lastScreenSize.y)
        {
            _lastScreenSize = new Vector2(Screen.width, Screen.height);
            StartCoroutine(DelayedAdjustFontSizes());
        }
    }

    private void AdjustFontSizes()
    {
        float smallestFontSize = float.MaxValue;

        foreach(var text in _buttonsText)
        {
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.enableAutoSizing = true;
            text.ForceMeshUpdate();
            if (text.fontSize < smallestFontSize)
                smallestFontSize = text.fontSize;
        }

        foreach(var text in _buttonsText)
        {
            text.enableAutoSizing = false;
            text.fontSize = smallestFontSize;
        }
    }

    private IEnumerator DelayedAdjustFontSizes()
    {
        yield return null;
        AdjustFontSizes();
    }
}
