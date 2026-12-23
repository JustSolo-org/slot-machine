using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotUIController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private SlotConfig _config;

    [Header("Paytable")]
    [SerializeField] private GameObject _paytablePanel;
    [SerializeField] private Transform _paytableContent;
    [SerializeField] private GameObject _paytableRowPrefab;
    [SerializeField] private Button _paytableButton;
    [SerializeField] private Button _paytableCloseButton;

    private void Awake()
    {
        if (_paytableButton != null)
            _paytableButton.onClick.AddListener(() => _paytablePanel.SetActive(true));
        if (_paytableCloseButton != null)
            _paytableCloseButton.onClick.AddListener(() => _paytablePanel.SetActive(false));

        BuildPaytable();
        if (_paytablePanel != null)
            _paytablePanel.SetActive(false);
    }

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
