public static class PayoutEvaluator
{
    public static SpinResult Evaluate(SymbolId[] payline, int bet, SlotConfig config)
    {
        // Default to Seven so three Wilds pay the top award
        SymbolId target = SymbolId.Seven;
        foreach (var symbol in payline)
        {
            if (symbol != SymbolId.Wild)
            {
                target = symbol;
                break;
            }
        }

        foreach (var symbol in payline)
        {
            if (symbol != SymbolId.Wild && symbol != target)
                return new SpinResult { IsWin = false, WinAmount = 0 };
        }

        float multiplier = config.Get(target).PayoutMultiplier;
        // Plain rounding keeps this class free of UnityEngine math dependencies
        int winAmount = (int)(bet * multiplier + 0.5f);

        return new SpinResult
        {
            IsWin = true,
            WinningSymbol = target,
            WinAmount = winAmount
        };
    }
}
