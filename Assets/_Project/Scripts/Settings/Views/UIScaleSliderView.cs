using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace Settings.Views
{
    [RequireComponent(typeof(Slider))]
    public class UIScaleSliderView : MonoBehaviour
    {
        [SerializeField] private int numberOfSteps = 20;
        [SerializeField] private Slider slider;

        [Inject] private ISettingsCommand _command;
        [Inject] private ISettingsQuery _query;

        private void Awake()
        {
            // 10 single steps for discrete percentages
            slider.minValue = 5f;
            slider.maxValue = numberOfSteps;
            slider.wholeNumbers = true;
        }

        private void Start()
        {
            slider.SetValueWithoutNotify(Mathf.Round(_query.Current.UIScaleTenth));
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
            int tenth = (int)value;

            // TODO: Review for better option
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) canvas.scaleFactor = tenth / 10f;

            // Force slider to match actual value exactly
            slider.SetValueWithoutNotify(value);

            _command.Stage(state => state.UIScaleTenth = tenth);
        }

        private void OnSettingsChanged(SettingsState newState)
        {
            // Keep UI correct if settings modified elsewhere (e.g. 'Reset To Default')
            slider.SetValueWithoutNotify(newState.UIScaleTenth);
        }
    }
}
