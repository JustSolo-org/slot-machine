public struct SpinResult
{
    public bool IsWin;
    public SymbolId WinningSymbol; // Only meaningful when IsWin is true
    public int WinAmount;
}
