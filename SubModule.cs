using CompleteQuestsToGainSkills.Behaviors;
using CompleteQuestsToGainSkills.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace CompleteQuestsToGainSkills
{
    public class SubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            McmBridge.Load();
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);
            if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
            ModSettings.Reload();
            CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
            campaignGameStarter.AddBehavior(new CompleteQuestsToGainSkillsBehavior());
        }
    }
}