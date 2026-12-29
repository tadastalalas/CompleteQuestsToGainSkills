using CompleteQuestsToGainSkills.Core;
using CompleteQuestsToGainSkills.Data;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace CompleteQuestsToGainSkills.Mcm;

// Compiled into CompleteQuestsToGainSkills.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "CompleteQuestsToGainSkillsSettings";
    private const string SaveFormat = "json2";
    private const string WholeNumberFormat = "0";
    private const string OneDecimalFormat = "0.0";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyBool(Texts.Ids.ExcludeSkillsAboveLimit, Order = 0, RequireRestart = false, HintText = Texts.Ids.ExcludeSkillsAboveLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool ExcludeSkillsAboveLimit { get; set; } = ModConfiguration.ExcludeSkillsAboveLimitDefault;

    [SettingPropertyInteger(Texts.Ids.SkillLevelLimit, ModConfiguration.SkillLevelLimitMin, ModConfiguration.SkillLevelLimitMax, WholeNumberFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.SkillLevelLimitHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public int SkillLevelLimit { get; set; } = ModConfiguration.SkillLevelLimitDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.WeightExponent, ModConfiguration.WeightExponentMin, ModConfiguration.WeightExponentMax, OneDecimalFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.WeightExponentHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public float WeightExponent { get; set; } = ModConfiguration.WeightExponentDefault;

    [SettingPropertyBool(Texts.Ids.NotificationsEnabled, Order = 3, RequireRestart = false, HintText = Texts.Ids.NotificationsEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool NotificationsEnabled { get; set; } = ModConfiguration.NotificationsEnabledDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 1)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}