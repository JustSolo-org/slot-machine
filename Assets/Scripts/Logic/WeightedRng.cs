using System;
using System.Collections.Generic;

// Uses System.Random instead of UnityEngine.Random so it stays independent of scene state and can be seeded for tests
public class WeightedRng
{
    private readonly Random _random;
    private readonly SymbolId[] _ids;
    private readonly int[] _cumulative;
    private readonly int _totalWeight;

    public WeightedRng(IReadOnlyList<SymbolData> symbols, int seed = -1)
    {
        if (symbols == null || symbols.Count == 0)
            throw new ArgumentException("Symbol list cannot be empty.", nameof(symbols));

        // Negative seed uses clock-based constructor; new Random(-1) would actually be deterministic
        _random = seed < 0 ? new Random() : new Random(seed);
        _ids = new SymbolId[symbols.Count];
        _cumulative = new int[symbols.Count];

        int running = 0;
        for (int i = 0; i < symbols.Count; i++)
        {
            _ids[i] = symbols[i].Id;
            running += symbols[i].Weight;
            _cumulative[i] = running;
        }

        if (running <= 0)
            throw new ArgumentException("Total symbol weight must be greater than zero.", nameof(symbols));

        _totalWeight = running;
    }

    public SymbolId RollOne()
    {
        int ticket = _random.Next(_totalWeight);
        for (int i = 0; i < _cumulative.Length; i++)
        {
            if (ticket < _cumulative[i])
                return _ids[i];
        }

        return _ids[_ids.Length - 1];
    }

    // Rolled before any reel spins so the animation follows the decided result
    public SymbolId[] RollOutcome()
    {
        return new[] { RollOne(), RollOne(), RollOne() };
    }
}
