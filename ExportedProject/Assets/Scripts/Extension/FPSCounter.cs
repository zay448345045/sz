using System;
using TMPro;
using UnityEngine;

namespace Extensions
{
    public class FPSCounter : MonoBehaviour
    {
        [SerializeField] private float SamplingPeriod = 0.1f;
        [SerializeField] private int FilterCount = 10;

        private int _counter = 0, sptr = 0;
        private int[] _samples;
        private int _lastTime;
        private string text = "";

        private void Awake()
        {
            _samples = new int[FilterCount];
        }

        private void Start()
        {
            _lastTime = (int)(Time.timeSinceLevelLoad / SamplingPeriod);
        }

        private void Update()
        {
            int now = (int)(Time.timeSinceLevelLoad / SamplingPeriod);
            // Count only
            if (now == _lastTime)
            {
                _samples[sptr]++;
                _counter++;
                return;
            }
            // Purge completely lost samples
            for (_lastTime++; _lastTime < now; _lastTime++)
            {
                _counter -= _samples[_lastTime % FilterCount];
                _samples[_lastTime % FilterCount] = 0;
            }

            text = (_counter / (SamplingPeriod * FilterCount)).ToString("000") + " FPS";

            sptr = now % FilterCount;
            _counter = _counter - _samples[sptr] + 1;
            _samples[sptr] = 1;
        }

        private void OnGUI()
        {
            if (!VirtualSystemButton.FPSVisible)
            {
                return;
            }
            Rect location = new Rect(Screen.width - 190, 0, 190, 50);
            Texture black = Texture2D.linearGrayTexture;
            GUI.DrawTexture(location, black, ScaleMode.StretchToFill);
            GUI.color = Color.yellow;
            GUI.skin.label.fontSize = 46;
            GUI.skin.label.alignment = TextAnchor.UpperRight;
            GUI.Label(location, text);
        }
    }
}