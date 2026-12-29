using CompleteQuestsToGainSkills.Core;
using CompleteQuestsToGainSkills.Data;

namespace CompleteQuestsToGainSkills.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool ExcludeSkillsAboveLimit() => MCMSettings.Instance?.ExcludeSkillsAboveLimit ?? ModConfiguration.ExcludeSkillsAboveLimitDefault;

    internal override int SkillLevelLimit() => MCMSettings.Instance?.SkillLevelLimit ?? ModConfiguration.SkillLevelLimitDefault;

    internal override float WeightExponent() => MCMSettings.Instance?.WeightExponent ?? ModConfiguration.WeightExponentDefault;

    internal override bool NotificationsEnabled() => MCMSettings.Instance?.NotificationsEnabled ?? ModConfiguration.NotificationsEnabledDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
