using System.Collections.Generic;
using System.Linq;
using Reflex.Attributes;
using TMPro;
using UnityEngine;

namespace Settings.Views
{
    /// <summary>
    ///     See <see>https://docs.unity3d.com/ScriptReference/FullScreenMode.html</see>
    /// </summary>
    [RequireComponent(typeof(TMP_Dropdown))]
    public class WindowModeSelectorView : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;

        [Inject] private ISettingsCommand _command;

        private List<FullScreenMode> _modes;
        [Inject] private ISettingsQuery _query;

        private void Awake()
        {
            // ExclusiveFullScreen	Windows platforms only. Sets your application so it has sole full-screen use of a display.
            // FullScreenWindow	All platforms. Sets your application window to the full-screen native display resolution, covering the whole screen.
            // MaximizedWindow	Windows and macOS platforms only. Sets your application window to the operating system's definition of maximized.
            // Windowed
            _modes = new List<FullScreenMode>
            {
                // TODO: #if platform Win
                FullScreenMode.ExclusiveFullScreen,
                FullScreenMode.FullScreenWindow,
                // TODO: #if platform Win/Mac
                FullScreenMode.MaximizedWindow,
                FullScreenMode.Windowed
            };

            dropdown.ClearOptions();
            List<string> options = _modes.Select(resolution => resolution.ToString()).ToList();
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
            FullScreenMode mode = _modes[index];
            Debug.Log($"FullScreenMode picked: {mode}");
            Screen.fullScreenMode = mode;
            _command.Stage(state => { state.FullScreenMode = mode; });
        }

        private void OnSettingsChanged(SettingsState settingsState)
        {
            // ?
            // Debug.Log($"Settings saved: {settingsState}");
        }
    }
}
