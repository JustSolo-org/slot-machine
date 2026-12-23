using System.Collections;
using UnityEngine;

public enum GameState { Idle, Spinning, Evaluating, Payout }

public class SlotMachineController : MonoBehaviour
{
    [SerializeField] private SlotConfig _config;
    [SerializeField] private ReelController[] _reels;
    [SerializeField] private SlotUIController _ui;
    [SerializeField] private AudioManager _audio;
    [SerializeField] private CoinBurstFX _coinBurst;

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
            _audio?.Play("deny");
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
        _audio?.Play("spinStart");

        // Roll the final result before any reel starts moving so visuals always match payout
        SymbolId[] outcome = _rng.RollOutcome();

        bool firstTwoMatch = outcome[0] == outcome[1]
            || outcome[0] == SymbolId.Wild
            || outcome[1] == SymbolId.Wild;
        float reel3Duration = firstTwoMatch ? _config.AnticipationDuration3 : _config.SpinDuration3;

        _reels[0].SpinTo(_config.Get(outcome[0]), _config.SpinDuration1, 1, () => _audio?.Play("stop", 0.94f));
        _reels[1].SpinTo(_config.Get(outcome[1]), _config.SpinDuration2, 2, () => _audio?.Play("stop", 1.02f));
        _reels[2].SpinTo(_config.Get(outcome[2]), reel3Duration, 2, () => _audio?.Play("stop", 1.12f));

        Coroutine anticipation = null;
        if (firstTwoMatch)
            anticipation = StartCoroutine(AnticipationRoutine());

        while (_reels[0].IsSpinning || _reels[1].IsSpinning || _reels[2].IsSpinning)
            yield return null;

        if (anticipation != null) StopCoroutine(anticipation);
        _reels[2].SetGlow(false);

        _state = GameState.Evaluating;
        var result = PayoutEvaluator.Evaluate(outcome, CurrentBet, _config);

        if (result.IsWin)
        {
            _state = GameState.Payout;
            // Credit the wallet before running the count-up animation
            _wallet.AddWin(result.WinAmount);
            foreach (var reel in _reels)
                reel.SetGlow(true);

            _audio?.Play("win");
            _coinBurst?.Play();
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

    // Starts only after reels 1 and 2 stop so the player actually sees the match before tension builds
    private IEnumerator AnticipationRoutine()
    {
        while (_reels[0].IsSpinning || _reels[1].IsSpinning)
            yield return null;

        if (!_reels[2].IsSpinning) yield break;
        _ui.ShowMessage("ONE MORE...!");

        bool glowOn = true;
        int tick = 0;
        while (_reels[2].IsSpinning)
        {
            _reels[2].SetGlow(glowOn);
            float progress = Mathf.Clamp01(tick / 6f);
            _audio?.Play("anticipation", Mathf.Lerp(1.0f, 1.48f, progress));
            glowOn = !glowOn;
            tick++;
            yield return new WaitForSeconds(Mathf.Lerp(0.19f, 0.11f, progress));
        }
    }

    public void OnBetPlus()
    {
        if (!CanSpin) return;
        _betIndex = Mathf.Min(_betIndex + 1, _config.BetSteps.Count - 1);
        RefreshBetText();
        _audio?.Play("click");
    }

    public void OnBetMinus()
    {
        if (!CanSpin) return;
        _betIndex = Mathf.Max(_betIndex - 1, 0);
        RefreshBetText();
        _audio?.Play("click");
    }

    public void OnMaxBet()
    {
        if (!CanSpin) return;
        _betIndex = _config.BetSteps.Count - 1;
        RefreshBetText();
        _audio?.Play("click");
    }

    public void OnRescuePressed()
    {
        if (!CanSpin || _wallet.Balance >= _config.BetSteps[0]) return;
        _wallet.Rescue(1000);
        _audio?.Play("win", 1.05f);
        _ui.ShowBalance(_wallet.Balance, instant: false);
        _ui.ShowRescue(false);
        _ui.ShowMessage("1,000 CREDITS ADDED");
    }

    private void RefreshBetText() => _ui.ShowBet(CurrentBet);
}
