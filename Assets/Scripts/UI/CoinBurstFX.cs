using UnityEngine;
using UnityEngine.UI;

// Pooled UI coin burst so wins look lively in WebGL without heavy UI ParticleSystems
public class CoinBurstFX : MonoBehaviour
{
    [SerializeField] private Sprite _coinSprite;
    [SerializeField] private int _poolSize = 20;
    [SerializeField] private float _coinSize = 34f;
    [SerializeField] private float _gravity = -420f;
    [SerializeField] private float _lifetime = 0.85f;

    private struct Coin
    {
        public RectTransform Rect;
        public Image Image;
        public Vector2 Velocity;
        public float SpinSpeed;
        public float Age;
        public bool Active;
    }

    private Coin[] _coins;
    private bool _anyActive;

    private void Awake()
    {
        _coins = new Coin[_poolSize];
        for (int i = 0; i < _poolSize; i++)
        {
            var go = new GameObject($"Coin_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(_coinSize, _coinSize);

            var img = go.GetComponent<Image>();
            img.sprite = _coinSprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            go.SetActive(false);

            _coins[i] = new Coin { Rect = rt, Image = img };
        }
    }

    public void Play()
    {
        for (int i = 0; i < _coins.Length; i++)
        {
            float angle = Random.Range(35f, 145f) * Mathf.Deg2Rad;
            float speed = Random.Range(190f, 430f);

            _coins[i].Rect.anchoredPosition = new Vector2(Random.Range(-110f, 110f), Random.Range(-20f, 20f));
            _coins[i].Rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            _coins[i].Velocity = new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed);
            _coins[i].SpinSpeed = Random.Range(-360f, 360f);
            _coins[i].Age = 0f;
            _coins[i].Active = true;
            _coins[i].Image.color = Color.white;
            _coins[i].Rect.gameObject.SetActive(true);
        }

        _anyActive = true;
    }

    private void Update()
    {
        if (!_anyActive) return;

        bool stillRunning = false;
        float dt = Time.deltaTime;

        for (int i = 0; i < _coins.Length; i++)
        {
            if (!_coins[i].Active) continue;

            _coins[i].Age += dt;
            if (_coins[i].Age >= _lifetime)
            {
                _coins[i].Active = false;
                _coins[i].Rect.gameObject.SetActive(false);
                continue;
            }

            _coins[i].Velocity.y += _gravity * dt;
            _coins[i].Rect.anchoredPosition += _coins[i].Velocity * dt;
            _coins[i].Rect.Rotate(0f, 0f, _coins[i].SpinSpeed * dt);

            float t = _coins[i].Age / _lifetime;
            float alpha = t < 0.6f ? 1f : Mathf.Clamp01(1f - (t - 0.6f) / 0.4f);
            _coins[i].Image.color = new Color(1f, 1f, 1f, alpha);
            stillRunning = true;
        }

        _anyActive = stillRunning;
    }
}
