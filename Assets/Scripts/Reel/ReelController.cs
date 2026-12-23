using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReelController : MonoBehaviour
{
    [SerializeField] private RectTransform _strip;
    [SerializeField] private RectTransform _window;
    [SerializeField] private SlotConfig _config;
    [SerializeField] private SymbolCellView _cellPrefab;

    private readonly List<SymbolCellView> _cells = new List<SymbolCellView>();
    private int _centreIndex;
    private float _cellH;
    private float _topY;
    private Vector3 _windowRestScale = Vector3.one;
    private Coroutine _punchRoutine;

    public bool IsSpinning { get; private set; }
    public SymbolId CentreSymbol => _cells[_centreIndex].Current;

    private void Awake()
    {
        if (_window != null)
            _windowRestScale = _window.localScale;
    }

    private void Start()
    {
        if (_cells.Count == 0 && _config != null && _cellPrefab != null)
            Initialize(_config, _cellPrefab);
    }

    public void Initialize(SlotConfig config, SymbolCellView cellPrefab)
    {
        _config = config;
        _cellPrefab = cellPrefab;

        for (int i = _strip.childCount - 1; i >= 0; i--)
            Destroy(_strip.GetChild(i).gameObject);
        _cells.Clear();

        int n = config.StripLength;
        _centreIndex = n / 2;
        _cellH = _window.rect.height / 3f;

        // Cell 0 starts at the top above the mask; index _centreIndex lands dead-centre on the payline
        for (int i = 0; i < n; i++)
        {
            var cell = Instantiate(cellPrefab, _strip);
            cell.SetSymbol(RandomSymbol());
            cell.transform.localPosition = new Vector3(0f, (_centreIndex - i) * _cellH, 0f);
            _cells.Add(cell);
        }

        _topY = _centreIndex * _cellH;
        _strip.anchoredPosition = Vector2.zero;
        IsSpinning = false;
    }

    public void SpinTo(SymbolData target, float duration, int loops, Action onStopped = null)
    {
        if (IsSpinning) return;
        StartCoroutine(SpinRoutine(target, Mathf.Max(0.01f, duration), loops, onStopped));
    }

    private IEnumerator SpinRoutine(SymbolData target, float duration, int loops, Action onStopped)
    {
        IsSpinning = true;
        SetGlow(false);

        int n = _cells.Count;
        const int leadIn = 6; // Target cell starts hidden above the window
        int totalSteps = loops * n + leadIn;
        // Each recycle shifts every cell index forward by +1 (mod n), so this cell lands on _centreIndex
        var targetCell = _cells[(_centreIndex - leadIn + n) % n];

        int recycled = 0;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float offset = SmoothStep(t) * totalSteps * _cellH;
            _strip.anchoredPosition = new Vector2(0f, -offset);

            while (recycled < totalSteps && offset >= (recycled + 1) * _cellH)
            {
                RecycleBottomCell(targetCell, target, totalSteps - recycled);
                recycled++;
            }

            yield return null;
        }

        // Snap the final offset to an exact whole-cell step before rebasing
        _strip.anchoredPosition = new Vector2(0f, -totalSteps * _cellH);
        while (recycled < totalSteps)
        {
            RecycleBottomCell(targetCell, target, totalSteps - recycled);
            recycled++;
        }

        Rebase();

        // Catch any reel misalignment immediately instead of patching it at payout time
        Debug.Assert(CentreSymbol == target.Id,
            $"Reel mismatch on {name}: centre={CentreSymbol}, expected={target.Id}");

        IsSpinning = false;
        PlayStopPunch();
        onStopped?.Invoke();
    }

    public void PlayStopPunch()
    {
        if (_window == null) return;
        if (_punchRoutine != null) StopCoroutine(_punchRoutine);
        _punchRoutine = StartCoroutine(StopPunchRoutine());
    }

    private IEnumerator StopPunchRoutine()
    {
        Vector3 peak = _windowRestScale * 1.055f;
        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / 0.045f);
            _window.localScale = Vector3.Lerp(_windowRestScale, peak, t);
            yield return null;
        }

        t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / 0.065f);
            _window.localScale = Vector3.Lerp(peak, _windowRestScale, t);
            yield return null;
        }

        _window.localScale = _windowRestScale;
        _punchRoutine = null;
    }

    private void RecycleBottomCell(SymbolCellView targetCell, SymbolData target, int cellsRemaining)
    {
        var cell = _cells[_cells.Count - 1];
        _cells.RemoveAt(_cells.Count - 1);
        _cells.Insert(0, cell);

        _topY += _cellH;
        cell.transform.localPosition = new Vector3(0f, _topY, 0f);

        if (cell == targetCell)
        {
            // Keep random filler until the final pass so the winning symbol isn't spotted early
            cell.SetSymbol(cellsRemaining - 1 <= _cells.Count ? target : RandomSymbol());
        }
        else if (UnityEngine.Random.value < 0.15f)
        {
            cell.SetSymbol(RandomSymbol());
        }
    }

    private void Rebase()
    {
        // Reset strip back to 0 and re-snap every cell to exact integer multiples to avoid float drift
        for (int i = 0; i < _cells.Count; i++)
            _cells[i].transform.localPosition = new Vector3(0f, (_centreIndex - i) * _cellH, 0f);

        _topY = _centreIndex * _cellH;
        _strip.anchoredPosition = Vector2.zero;
    }

    private SymbolData RandomSymbol()
    {
        // Visual filler only; real outcomes come from WeightedRng
        var list = _config.Symbols;
        return list[UnityEngine.Random.Range(0, list.Count)];
    }

    // Ease-in-out curve so velocity hits zero smoothly at both launch and stop
    private static float SmoothStep(float t) => t * t * (3f - 2f * t);

    public void SetGlow(bool on)
    {
        for (int i = _centreIndex - 1; i <= _centreIndex + 1; i++)
            _cells[i].SetGlow(on);
    }
}
