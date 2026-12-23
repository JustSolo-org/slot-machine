using UnityEngine;

[CreateAssetMenu(fileName = "Symbol_New", menuName = "Slot/Symbol Data")]
public class SymbolData : ScriptableObject
{
    [SerializeField] private SymbolId _id;
    [SerializeField] private string _displayName;
    [SerializeField] private Sprite _icon; // Leave empty for Wild; it uses the text + star cell instead
    [SerializeField] private int _weight; // Relative chance weight; RNG normalizes by total sum
    [SerializeField] private float _payoutMultiplier; // Paid as bet * multiplier for 3-of-a-kind
    [SerializeField] private bool _isWild;

    public SymbolId Id => _id;
    public string DisplayName => _displayName;
    public Sprite Icon => _icon;
    public int Weight => _weight;
    public float PayoutMultiplier => _payoutMultiplier;
    public bool IsWild => _isWild;
}
