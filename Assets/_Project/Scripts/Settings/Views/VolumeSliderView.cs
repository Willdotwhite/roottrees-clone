using System;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace Settings.Views
{
    [RequireComponent(typeof(Slider))]
    public class VolumeSliderView : MonoBehaviour
    {
        public enum VolumeSliderTarget
        {
            MasterVolume,
            Music,
            SFX,
            Dialogue
        }

        [SerializeField] private int numberOfSteps = 10;
        [SerializeField] private Slider slider;
        [SerializeField] private VolumeSliderTarget target;

        [Inject] private ISettingsCommand _command;
        [Inject] private ISettingsQuery _query;

        private void Awake()
        {
            // 10 single steps for discrete percentages
            slider.minValue = 0f;
            slider.maxValue = numberOfSteps;
            slider.wholeNumbers = true;
        }

        private void Start()
        {
            slider.SetValueWithoutNotify(Mathf.Round(GetCurrentTargetValue01() * numberOfSteps));
            slider.onValueChanged.AddListener(OnSliderValueChanged);
            _query.OnSettingsChanged += OnSettingsChanged;
        }

        private void OnDestroy()
        {
            if (slider != null) slider.onValueChanged.RemoveListener(OnSliderValueChanged);

            if (_query != null) _query.OnSettingsChanged -= OnSettingsChanged;
        }

        private float GetCurrentTargetValue01()
        {
            return target switch
            {
                VolumeSliderTarget.MasterVolume => _query.Current.MasterVolume01,
                VolumeSliderTarget.Music => _query.Current.MusicVolume01,
                VolumeSliderTarget.SFX => _query.Current.SFXVolume01,
                VolumeSliderTarget.Dialogue => _query.Current.DialogueVolume01,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private void OnSliderValueChanged(float value)
        {
            // Escape early if value is unchanged (for a float)
            float value01 = value / numberOfSteps;
            if (Mathf.Approximately(GetCurrentTargetValue01(), value01)) return;

            // Force slider to match actual value exactly
            slider.SetValueWithoutNotify(value);

            _command.Stage(state =>
            {
                switch (target)
                {
                    case VolumeSliderTarget.MasterVolume:
                        state.MasterVolume01 = value01;
                        break;
                    case VolumeSliderTarget.Music:
                        state.MusicVolume01 = value01;
                        break;
                    case VolumeSliderTarget.SFX:
                        state.SFXVolume01 = value01;
                        break;
                    case VolumeSliderTarget.Dialogue:
                        state.DialogueVolume01 = value01;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            });
        }

        private void OnSettingsChanged(SettingsState newState)
        {
            // Keep UI correct if settings modified elsewhere (e.g. 'Reset To Default')
            float value = GetCurrentTargetValue01() * numberOfSteps;
            slider.SetValueWithoutNotify(value);
        }
    }
}
