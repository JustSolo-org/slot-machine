using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SymbolCellView : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private Image _glow;
    [SerializeField] private TMP_Text _wildLabel;

    public SymbolId Current { get; private set; }

    public void SetSymbol(SymbolData data)
    {
        Current = data.Id;
        bool isWild = data.IsWild;

        // Wild has no sprite asset, so it swaps to the star + label child object
        _icon.sprite = data.Icon;
        _icon.enabled = !isWild;
        _wildLabel.gameObject.SetActive(isWild);
        _glow.enabled = isWild;
    }

    // Wild cells keep their gold glow on even when reel highlights turn off
    public void SetGlow(bool on)
    {
        if (Current != SymbolId.Wild)
            _glow.enabled = on;
    }
}
