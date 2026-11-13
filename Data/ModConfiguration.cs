using System;

namespace CompleteQuestsToGainSkills.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
public class ModConfiguration
{
    public const bool ExcludeSkillsAboveLimitDefault = false;
    public const int SkillLevelLimitDefault = 330;
    public const int SkillLevelLimitMin = 50;
    public const int SkillLevelLimitMax = 1000;
    public const float WeightExponentDefault = 1.0f;
    public const float WeightExponentMin = 0.0f;
    public const float WeightExponentMax = 3.0f;
    public const bool NotificationsEnabledDefault = true;
    public const bool LoggingEnabledDefault = false;

    public MainSettingsSection MainSettings { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        MainSettings.SkillLevelLimit = Math.Min(Math.Max(MainSettings.SkillLevelLimit, SkillLevelLimitMin), SkillLevelLimitMax);

        float exponent = MainSettings.WeightExponent;
        MainSettings.WeightExponent = float.IsNaN(exponent) ? WeightExponentDefault : Math.Min(Math.Max(exponent, WeightExponentMin), WeightExponentMax);
    }

    public class MainSettingsSection
    {
        public bool ExcludeSkillsAboveLimit { get; set; } = ExcludeSkillsAboveLimitDefault;
        public int SkillLevelLimit { get; set; } = SkillLevelLimitDefault;
        public float WeightExponent { get; set; } = WeightExponentDefault;
        public bool NotificationsEnabled { get; set; } = NotificationsEnabledDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}