using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Serializable]
    private struct ClipEntry
    {
        public string key;
        public AudioClip clip;
    }

    [SerializeField] private ClipEntry[] _clips;
    [SerializeField] private int _poolSize = 8;

    private readonly Dictionary<string, AudioClip> _byKey = new Dictionary<string, AudioClip>();
    private readonly List<AudioSource> _pool = new List<AudioSource>();
    private int _next;

    private void Awake()
    {
        if (_clips != null)
        {
            foreach (var entry in _clips)
            {
                if (!string.IsNullOrEmpty(entry.key) && entry.clip != null)
                    _byKey[entry.key] = entry.clip;
            }
        }

        // Browsers only allow audio after a user click, so keep playOnAwake off
        for (int i = 0; i < _poolSize; i++)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            _pool.Add(src);
        }
    }

    public void Play(string key, float pitch = 1f)
    {
        if (_pool.Count == 0 || !_byKey.TryGetValue(key, out var clip) || clip == null)
            return;

        // Round-robin pool so rapid clicks and anticipation ticks never cut each other off
        var src = _pool[_next];
        _next = (_next + 1) % _pool.Count;
        src.pitch = pitch;
        src.PlayOneShot(clip);
    }
}
