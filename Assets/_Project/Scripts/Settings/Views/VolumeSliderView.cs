using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace Settings.Views
{
    [RequireComponent(typeof(Slider))]
    public class VolumeSliderView : MonoBehaviour
    {
        [SerializeField] private int numberOfSteps = 10;
        [SerializeField] private Slider slider;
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
            slider.SetValueWithoutNotify(Mathf.Round(_query.Current.MasterVolume01 * numberOfSteps));
            slider.onValueChanged.AddListener(OnSliderValueChanged);
            _query.OnSettingsChanged += OnSettingsChanged;
        }

        private void OnDestroy()
        {
            if (slider != null) slider.onValueChanged.RemoveListener(OnSliderValueChanged);

            if (_query != null) _query.OnSettingsChanged -= OnSettingsChanged;
        }

        private void OnSliderValueChanged(float value)
        {
            // Escape early if value is unchanged (for a float)
            float value01 = value / numberOfSteps;
            if (Mathf.Approximately(_query.Current.MasterVolume01, value01)) return;

            // Force slider to match actual value exactly
            slider.SetValueWithoutNotify(value);

            // TODO: Could this be made generic for all sliders?
            _command.Stage(state => state.MasterVolume01 = value01);
        }

        private void OnSettingsChanged(SettingsState newState)
        {
            // Keep UI correct if settings modified elsewhere (e.g. 'Reset To Default')
            slider.SetValueWithoutNotify(newState.MasterVolume01 * numberOfSteps);
        }
    }
}
