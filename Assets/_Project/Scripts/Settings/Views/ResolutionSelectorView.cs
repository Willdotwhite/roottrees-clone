using System.Collections.Generic;
using System.Linq;
using Reflex.Attributes;
using TMPro;
using UnityEngine;

namespace Settings.Views
{
    /// <summary>
    ///     Worth caring about?
    ///     1920x1080
    ///     2560x1440
    ///     3840x2160
    ///     1280x720
    /// </summary>
    [RequireComponent(typeof(TMP_Dropdown))]
    public class ResolutionSelectorView : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;

        [Inject] private ISettingsCommand _command;
        [Inject] private ISettingsQuery _query;

        private List<Resolution> _resolutions;

        private void Awake()
        {
            _resolutions = Screen.resolutions.ToList();

            dropdown.ClearOptions();
            List<string> options = _resolutions.Select(resolution => resolution.ToString()).ToList();
            dropdown.AddOptions(options);
        }

        private void OnEnable()
        {
            dropdown.onValueChanged.AddListener(OnSelection);
        }

        private void OnDestroy()
        {
            if (dropdown != null) dropdown.onValueChanged.RemoveListener(OnSelection);
            if (_query != null) _query.OnSettingsChanged -= OnSettingsChanged;
        }

        private void OnSelection(int index)
        {
            // Change screen res
            Resolution resolution = _resolutions[index];
            Debug.Log($"Resolution picked: {resolution}");
            Screen.SetResolution(resolution.width, resolution.height, _query.Current.FullScreenMode);
            _command.Stage(state =>
            {
                state.ResolutionWidth = resolution.width;
                state.ResolutionHeight = resolution.height;
            });
        }

        private void OnSettingsChanged(SettingsState settingsState)
        {
            Debug.Log($"Settings saved: {settingsState}");
        }
    }
}
