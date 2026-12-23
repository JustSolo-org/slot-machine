using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SlotConfig", menuName = "Slot/Config")]
public class SlotConfig : ScriptableObject
{
    [SerializeField] private List<SymbolData> _symbols = new List<SymbolData>();
    [SerializeField] private int _stripLength = 24;
    [SerializeField] private float _spinDuration1 = 1.15f;
    [SerializeField] private float _spinDuration2 = 1.75f;
    [SerializeField] private float _spinDuration3 = 2.35f;
    [SerializeField] private float _anticipationDuration3 = 3.3f;
    [SerializeField] private int[] _betSteps = { 10, 25, 50, 100 };
    [SerializeField] private int _startBalance = 1000;

    public IReadOnlyList<SymbolData> Symbols => _symbols;
    public int StripLength => _stripLength;
    public float SpinDuration1 => _spinDuration1;
    public float SpinDuration2 => _spinDuration2;
    public float SpinDuration3 => _spinDuration3;
    public float AnticipationDuration3 => _anticipationDuration3;
    public IReadOnlyList<int> BetSteps => _betSteps;
    public int StartBalance => _startBalance;

    public SymbolData Get(SymbolId id)
    {
        foreach (var symbol in _symbols)
        {
            if (symbol != null && symbol.Id == id)
                return symbol;
        }
        return null;
    }
}
