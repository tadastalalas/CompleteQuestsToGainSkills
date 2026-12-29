using TaleWorlds.Localization;

namespace CompleteQuestsToGainSkills.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    #region Quest rewards
    public static readonly TextObject PartySkillsImproved = new(Ids.PartySkillsImproved);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=CQTGS_THXRbXba}Complete Quests To Gain Skills";
        public const string GroupMain = "{=CQTGS_CWJ2Qq7o}Main settings";
        public const string ExcludeSkillsAboveLimit = "{=CQTGS_gz6KzX0w}Exclude Skills Above Limit";
        public const string ExcludeSkillsAboveLimitHint = "{=CQTGS_7ITa6UqH}Toggle excluding skills above a certain level from random selection using slider value below. [Default: disabled]";
        public const string SkillLevelLimit = "{=CQTGS_DjNHBZmC}Skill Level Limit";
        // TODO-CQTGS: the hint says 300, the default is 330 (ModConfiguration.SkillLevelLimitDefault). Change it in all 13 language files.
        public const string SkillLevelLimitHint = "{=CQTGS_tJVNwaoT}Set the maximum skill level for skills to be included in random selection. [Default: 300]";
        public const string WeightExponent = "{=CQTGS_NK5OQ7Tl}Weight Exponent";
        public const string WeightExponentHint = "{=CQTGS_JD4o4eBb}Controls how much more likely lower-level skills are to be increased. Higher values make low-level skills more likely to increase, while a value of 0 gives all skills an equal chance of being increased. [Default: 1.0]";
        public const string NotificationsEnabled = "{=CQTGS_EkjJT9pW}Skill Increases Notifications";
        public const string NotificationsEnabledHint = "{=CQTGS_9gBjEs7r}Notifications for skill increases after a quest is completed. [Default: enabled]";
        public const string GroupTechnical = "{=CQTGS_OwsWuWum}Technical settings";
        public const string LoggingEnabled = "{=CQTGS_hCh6K70k}Logging for debugging";
        public const string LoggingEnabledHint = "{=CQTGS_KcYHRAqu}Logging for debugging (English only). [Default: disabled]";
        #endregion

        #region Quest rewards
        public const string PartySkillsImproved = "{=CQTGS_edy4tT9Y}After completing the quest, your party improved their skills:";
        #endregion
    }
}