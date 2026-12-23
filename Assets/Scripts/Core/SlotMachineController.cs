using System.Collections;
using UnityEngine;

public enum GameState { Idle, Spinning, Evaluating, Payout }

public class SlotMachineController : MonoBehaviour
{
    [SerializeField] private SlotConfig _config;
    [SerializeField] private ReelController[] _reels;
    [SerializeField] private SlotUIController _ui;

    private Wallet _wallet;
    private WeightedRng _rng;
    private int _betIndex;
    private GameState _state = GameState.Idle;

    public int CurrentBet => _config.BetSteps[_betIndex];
    public bool CanSpin => _state == GameState.Idle;

    private void Start()
    {
        _wallet = new Wallet(_config.StartBalance);
        _rng = new WeightedRng(_config.Symbols);

        _ui.Bind(this);
        _ui.ShowBalance(_wallet.Balance, instant: true);
        _ui.ResetWin();
        RefreshBetText();
        // A saved balance from a previous session may already be below the minimum bet
        _ui.ShowRescue(_wallet.Balance < _config.BetSteps[0]);
    }

    public void OnSpinPressed()
    {
        if (!CanSpin) return;

        if (!_wallet.TrySpend(CurrentBet))
        {
            _ui.ShowMessage("NOT ENOUGH CREDITS");
            return;
        }

        StartCoroutine(SpinSequence());
    }

    private IEnumerator SpinSequence()
    {
        _state = GameState.Spinning;
        _ui.SetSpinning(true);
        _ui.ResetWin();
        _ui.ShowBalance(_wallet.Balance, instant: true);
        _ui.ShowMessage("SPINNING...");
        _ui.PlayLeverPull();

        // Roll the final result before any reel starts moving so visuals always match payout
        SymbolId[] outcome = _rng.RollOutcome();

        bool firstTwoMatch = outcome[0] == outcome[1]
            || outcome[0] == SymbolId.Wild
            || outcome[1] == SymbolId.Wild;
        float reel3Duration = firstTwoMatch ? _config.AnticipationDuration3 : _config.SpinDuration3;

        _reels[0].SpinTo(_config.Get(outcome[0]), _config.SpinDuration1, 1);
        _reels[1].SpinTo(_config.Get(outcome[1]), _config.SpinDuration2, 2);
        _reels[2].SpinTo(_config.Get(outcome[2]), reel3Duration, 2);

        while (_reels[0].IsSpinning || _reels[1].IsSpinning || _reels[2].IsSpinning)
            yield return null;

        _state = GameState.Evaluating;
        var result = PayoutEvaluator.Evaluate(outcome, CurrentBet, _config);

        if (result.IsWin)
        {
            _state = GameState.Payout;
            // Credit the wallet before running the count-up animation
            _wallet.AddWin(result.WinAmount);
            foreach (var reel in _reels)
                reel.SetGlow(true);

            _ui.ShowMessage(result.WinningSymbol == SymbolId.Seven ? "JACKPOT! YOU WIN!" : "WINNER!");
            yield return _ui.CountUpWin(result.WinAmount, _wallet.Balance);
        }
        else
        {
            _ui.ShowMessage(firstTwoMatch ? "SO CLOSE!" : "TRY AGAIN");
        }

        _ui.SetSpinning(false);
        _ui.ShowRescue(_wallet.Balance < _config.BetSteps[0]);
        _state = GameState.Idle;
    }

    public void OnBetPlus()
    {
        if (!CanSpin) return;
        _betIndex = Mathf.Min(_betIndex + 1, _config.BetSteps.Count - 1);
        RefreshBetText();
    }

    public void OnBetMinus()
    {
        if (!CanSpin) return;
        _betIndex = Mathf.Max(_betIndex - 1, 0);
        RefreshBetText();
    }

    public void OnMaxBet()
    {
        if (!CanSpin) return;
        _betIndex = _config.BetSteps.Count - 1;
        RefreshBetText();
    }

    public void OnRescuePressed()
    {
        if (!CanSpin || _wallet.Balance >= _config.BetSteps[0]) return;
        _wallet.Rescue(1000);
        _ui.ShowBalance(_wallet.Balance, instant: false);
        _ui.ShowRescue(false);
        _ui.ShowMessage("1,000 CREDITS ADDED");
    }

    private void RefreshBetText() => _ui.ShowBet(CurrentBet);
}
