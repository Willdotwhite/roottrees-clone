using System;
using UnityEngine;

namespace Settings
{
    /// <summary>
    ///     Settings options, mostly debug for now
    /// </summary>
    [Serializable]
    public class SettingsState
    {
        public int Version = 1;

        // WARN: This only works as long as SettingsState uses primitives!
        public SettingsState Clone()
        {
            return (SettingsState)MemberwiseClone();
        }

        #region Video

        public int ResolutionWidth;
        public int ResolutionHeight;
        public FullScreenMode FullScreenMode;
        public bool RunInBackground;
        public int UIScaleTenth = 10; // mult by 10 ==> %

        #endregion

        #region Audio

        public float MasterVolume01 = 0.8f;
        public float MusicVolume01 = 0.8f;
        public float SFXVolume01 = 0.8f;
        public float DialogueVolume01 = 0.8f;

        #endregion
    }
}
