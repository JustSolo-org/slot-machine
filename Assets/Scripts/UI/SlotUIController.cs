using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Display and input forwarding only; Wallet is the only class allowed to modify credits
public class SlotUIController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private SlotConfig _config;

    [Header("Values")]
    [SerializeField] private TMP_Text _balanceText;
    [SerializeField] private TMP_Text _betText;
    [SerializeField] private TMP_Text _winText;
    [SerializeField] private TMP_Text _messageText;

    [Header("Buttons")]
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _betMinusButton;
    [SerializeField] private Button _betPlusButton;
    [SerializeField] private Button _maxBetButton;
    [SerializeField] private Button _leverButton;
    [SerializeField] private Button _rescueButton;
    [SerializeField] private Button _paytableButton;
    [SerializeField] private Button _paytableCloseButton;

    [Header("Paytable")]
    [SerializeField] private GameObject _paytablePanel;
    [SerializeField] private Transform _paytableContent;
    [SerializeField] private GameObject _paytableRowPrefab;

    [Header("FX")]
    [SerializeField] private RectTransform _leverImage;
    [SerializeField] private Image[] _paylineArrows;
    [SerializeField] private AudioManager _audio;

    private Coroutine _balanceRoutine;
    private Coroutine _leverRoutine;
    private Vector2 _leverRestPos;

    private void Awake()
    {
        if (_leverImage != null)
            _leverRestPos = _leverImage.anchoredPosition;

        if (_paytableButton != null)
            _paytableButton.onClick.AddListener(() => { _audio?.Play("click"); _paytablePanel.SetActive(true); });
        if (_paytableCloseButton != null)
            _paytableCloseButton.onClick.AddListener(() => { _audio?.Play("click"); _paytablePanel.SetActive(false); });

        BuildPaytable();
        if (_paytablePanel != null)
            _paytablePanel.SetActive(false);
        if (_rescueButton != null)
            _rescueButton.gameObject.SetActive(false);
    }

    public void Bind(SlotMachineController game)
    {
        _spinButton.onClick.AddListener(game.OnSpinPressed);
        _leverButton.onClick.AddListener(game.OnSpinPressed);
        _betPlusButton.onClick.AddListener(game.OnBetPlus);
        _betMinusButton.onClick.AddListener(game.OnBetMinus);
        _maxBetButton.onClick.AddListener(game.OnMaxBet);
        _rescueButton.onClick.AddListener(game.OnRescuePressed);
    }

    public void ShowBalance(int value, bool instant)
    {
        if (instant)
        {
            if (_balanceRoutine != null) StopCoroutine(_balanceRoutine);
            _balanceText.text = FormatNumber(value);
            return;
        }

        if (_balanceRoutine != null) StopCoroutine(_balanceRoutine);
        _balanceRoutine = StartCoroutine(CountText(_balanceText, value, 0.5f));
    }

    public void ShowBet(int bet) => _betText.text = FormatNumber(bet);

    public void ShowMessage(string message) => _messageText.text = message;

    public void ResetWin() => _winText.text = "0";

    public void ShowRescue(bool show) => _rescueButton.gameObject.SetActive(show);

    public void SetSpinning(bool spinning)
    {
        _spinButton.interactable = !spinning;
        _betPlusButton.interactable = !spinning;
        _betMinusButton.interactable = !spinning;
        _maxBetButton.interactable = !spinning;
        _leverButton.interactable = !spinning;
    }

    public IEnumerator CountUpWin(int winAmount, int newBalance)
    {
        SetArrowsGold(true);
        _winText.text = "0";
        StartCoroutine(CountText(_winText, winAmount, 0.8f));
        yield return CountText(_balanceText, newBalance, 0.8f);
        SetArrowsGold(false);
    }

    public void PlayLeverPull()
    {
        if (_leverImage == null) return;
        if (_leverRoutine != null) StopCoroutine(_leverRoutine);
        _leverRoutine = StartCoroutine(LeverPullRoutine());
    }

    private IEnumerator LeverPullRoutine()
    {
        // Travel downward from cached rest position so rapid triggers can never drift the lever
        Vector2 down = _leverRestPos + new Vector2(0f, -130f);

        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / 0.18f);
            _leverImage.anchoredPosition = Vector2.Lerp(_leverRestPos, down, t);
            yield return null;
        }

        t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / 0.28f);
            _leverImage.anchoredPosition = Vector2.Lerp(down, _leverRestPos, t * t);
            yield return null;
        }

        _leverImage.anchoredPosition = _leverRestPos;
        _leverRoutine = null;
    }

    private IEnumerator CountText(TMP_Text target, int finalValue, float duration)
    {
        // Use invariant culture so thousands separators parse consistently across all browser locales
        int.TryParse(target.text.Replace(",", ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out int start);

        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / duration);
            float eased = t * t * (3f - 2f * t);
            int shown = Mathf.RoundToInt(Mathf.Lerp(start, finalValue, eased));
            target.text = FormatNumber(shown);
            yield return null;
        }

        target.text = FormatNumber(finalValue);
    }

    private void SetArrowsGold(bool gold)
    {
        if (_paylineArrows == null) return;
        Color color = gold ? new Color(1f, 0.75f, 0.15f) : Color.white;
        foreach (var arrow in _paylineArrows)
        {
            if (arrow != null) arrow.color = color;
        }
    }

    private static string FormatNumber(int value) => value.ToString("N0", CultureInfo.InvariantCulture);

    // Generates paytable rows straight from SlotConfig so Inspector edits show up automatically
    public void BuildPaytable()
    {
        if (_config == null || _paytableRowPrefab == null || _paytableContent == null)
            return;

        for (int i = _paytableContent.childCount - 1; i >= 0; i--)
            Destroy(_paytableContent.GetChild(i).gameObject);

        int rowIndex = 0;
        const float rowHeight = 62f;
        const float rowSpacing = 8f;
        float step = rowHeight + rowSpacing;
        int visibleCount = 0;
        foreach (var s in _config.Symbols)
        {
            if (s != null && !s.IsWild) visibleCount++;
        }

        float startY = ((visibleCount - 1) * step) * 0.5f;

        foreach (var symbol in _config.Symbols)
        {
            if (symbol == null || symbol.IsWild)
                continue; // Wild rule is shown as the fixed star row below the list

            var row = Instantiate(_paytableRowPrefab, _paytableContent);
            var rt = row.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(0f, startY - rowIndex * step);

            // Look up by child name so the row's background Image is never overwritten
            var iconTransform = row.transform.Find("Icon");
            var nameTransform = row.transform.Find("NameText");
            var payoutTransform = row.transform.Find("PayoutText");

            if (iconTransform != null)
                iconTransform.GetComponent<Image>().sprite = symbol.Icon;
            if (nameTransform != null)
                nameTransform.GetComponent<TMP_Text>().text = symbol.DisplayName;
            if (payoutTransform != null)
                payoutTransform.GetComponent<TMP_Text>().text = "x" + symbol.PayoutMultiplier.ToString("0");

            rowIndex++;
        }
    }
}
