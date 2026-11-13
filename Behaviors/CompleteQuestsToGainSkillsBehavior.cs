using System;
using System.Collections.Generic;
using CompleteQuestsToGainSkills.Core;
using CompleteQuestsToGainSkills.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace CompleteQuestsToGainSkills.Behaviors;

// CQTGS-FEATURE: Heroes in a party gain +1 level in a random skill when the player completes a quest or an AI lord solves an issue | gate: always
public class CompleteQuestsToGainSkillsBehavior : CampaignBehaviorBase
{
    public override void RegisterEvents()
    {
        CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, OnQuestCompleted);
        CampaignEvents.OnIssueUpdatedEvent.AddNonSerializedListener(this, OnIssueUpdated);
    }

    private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails detail)
    {
        if (detail != QuestBase.QuestCompleteDetails.Success) return;
        Random random = new Random();
        bool any = false;
        foreach (Hero hero in ListOfHeroesInParty(Hero.MainHero))
        {
            SkillObject skill = GetRandomSkillBasedOnLevel(hero, random, ModSettings.WeightExponent);
            if (skill == null) continue;
            if (!any && ModSettings.NotificationsEnabled)
            {
                InformationManager.DisplayMessage(new InformationMessage(Texts.PartySkillsImproved.ToString(), Colors.Yellow));
                any = true;
            }
            IncreaseHeroSkill(hero, skill, ModSettings.NotificationsEnabled);
        }
    }

    private void OnIssueUpdated(IssueBase issue, IssueBase.IssueUpdateDetails details, Hero issueSolver)
    {
        if (details != IssueBase.IssueUpdateDetails.IssueFinishedByAILord || issueSolver == null || issueSolver == Hero.MainHero || issueSolver.Clan == Clan.PlayerClan)
            return;

        Random random = new Random();
        List<Hero> heroes = ListOfHeroesInParty(issueSolver);
        for (int i = 0; i < heroes.Count; i++)
        {
            SkillObject skill = GetRandomSkillBasedOnLevel(heroes[i], random, ModSettings.WeightExponent, false);
            if (skill != null)
                IncreaseHeroSkill(heroes[i], skill, false);
        }
    }

    private SkillObject GetRandomSkillBasedOnLevel(Hero hero, Random random, double exponent = 1.0, bool log = true)
    {
        bool debug = log && ModSettings.LoggingEnabled;

        List<SkillObject> skills = new List<SkillObject>
        {
            DefaultSkills.OneHanded,
            DefaultSkills.TwoHanded,
            DefaultSkills.Polearm,
            DefaultSkills.Bow,
            DefaultSkills.Crossbow,
            DefaultSkills.Throwing,
            DefaultSkills.Riding,
            DefaultSkills.Athletics,
            DefaultSkills.Crafting,
            DefaultSkills.Tactics,
            DefaultSkills.Scouting,
            DefaultSkills.Roguery,
            DefaultSkills.Charm,
            DefaultSkills.Leadership,
            DefaultSkills.Trade,
            DefaultSkills.Steward,
            DefaultSkills.Medicine,
            DefaultSkills.Engineering
        };

        List<(SkillObject skill, double weight)> skillWeights = new List<(SkillObject, double)>();
        double totalWeight = 0;
        foreach (var skill in skills)
        {
            int skillLevel = Math.Max(1, hero.GetSkillValue(skill));

            if (ModSettings.ExcludeSkillsAboveLimit && skillLevel > ModSettings.SkillLevelLimit)
                continue;

            double weight = Math.Max(1, 200 / Math.Pow(Math.Log(skillLevel + 1), exponent));
            skillWeights.Add((skill, weight));
            totalWeight += weight;
        }

        if (skillWeights.Count == 0)
        {
            if (debug)
                CqtgsLog.Debug("No eligible skills found for selection.");
            return null;
        }

        skillWeights.Sort((x, y) => y.weight.CompareTo(x.weight));

        if (debug)
        {
            foreach (var skillWeight in skillWeights)
            {
                CqtgsLog.Debug($"{skillWeight.skill.Name}: Level {hero.GetSkillValue(skillWeight.skill)}, Weight {skillWeight.weight}");
            }
            CqtgsLog.Debug($"Total Weight: {totalWeight}");
        }

        double randomValue = random.NextDouble() * totalWeight;

        if (debug)
            CqtgsLog.Debug($"Random Value: {randomValue}");

        double cumulativeWeight = 0;
        foreach (var skillWeight in skillWeights)
        {
            cumulativeWeight += skillWeight.weight;
            if (randomValue < cumulativeWeight)
            {
                if (debug)
                    CqtgsLog.Debug($"Selected Skill: {skillWeight.skill.Name}");

                return skillWeight.skill;
            }
        }

        if (debug)
            CqtgsLog.Debug($"Fallback Selected Skill: {skillWeights[skillWeights.Count - 1].skill.Name}");

        return skillWeights[skillWeights.Count - 1].skill;
    }

    private void IncreaseHeroSkill(Hero hero, SkillObject skill, bool notify)
    {
        if (hero?.HeroDeveloper == null || skill == null)
            return;

        if (hero.PartyBelongedTo == null || hero.IsDead || !hero.IsActive)
            return;

        hero.HeroDeveloper.ChangeSkillLevel(skill, 1, notify);
    }

    public static List<Hero> ListOfHeroesInParty(Hero hero)
    {
        List<Hero> listHeroes = new List<Hero>();

        if (hero?.PartyBelongedTo?.MemberRoster == null)
            return listHeroes;

        MBList<TroopRosterElement> listTroops = hero.PartyBelongedTo.MemberRoster.GetTroopRoster();

        if (listTroops == null)
            return listHeroes;

        foreach (var member in listTroops)
        {
            if (member.Character != null && member.Character.IsHero)
            {
                var partyHero = member.Character.HeroObject;

                if (partyHero != null && !listHeroes.Contains(partyHero))
                    listHeroes.Add(partyHero);
            }
        }

        return listHeroes;
    }

    public override void SyncData(IDataStore dataStore) { }
}