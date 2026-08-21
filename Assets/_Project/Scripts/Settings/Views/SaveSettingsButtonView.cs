using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace Settings.Views
{
    [RequireComponent(typeof(Button))]
    public class SaveSettingsButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [Inject] private ISettingsCommand _command;
        [Inject] private ISettingsQuery _query;

        private void Start()
        {
            _query.OnSettingsChanged += OnSettingsChanged;
        }

        private void OnEnable()
        {
            button.onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(OnClick);
            if (_query != null) _query.OnSettingsChanged -= OnSettingsChanged;
        }

        private void OnClick()
        {
            _command.Commit();
        }

        private void OnSettingsChanged(SettingsState settingsState)
        {
            Debug.Log($"Settings saved: {settingsState}");
        }
    }
}
