using System;

namespace Settings
{
    /// <summary>
    ///     Settings take a git-style stage/commit/revert approach.
    ///     This allows for change-many-write-once and undo logic
    /// </summary>
    public interface ISettingsCommand
    {
        void Stage(Action<SettingsState> mutator);
        void Commit();
        void Revert();
    }
}
