using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches.Debugger
{
	// Token: 0x02000041 RID: 65
	[HarmonyPatch(typeof(HeroAgentSpawnCampaignBehavior))]
	public class HeroAgentSpawnCampaignBehavior_AddLordsHallCharacters_Patch
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00010C4C File Offset: 0x0000EE4C
		[HarmonyPrefix]
		[HarmonyPatch("AddLordsHallCharacters")]
		public static bool Prefix(HeroAgentSpawnCampaignBehavior __instance, Settlement settlement, ref List<MobileParty> partiesToBeSpawn)
		{
			Hero hero = null;
			Hero hero2 = null;
			bool isKingdomFaction = settlement.MapFaction.IsKingdomFaction;
			if (isKingdomFaction)
			{
				Hero leader = ((Kingdom)settlement.MapFaction).Leader;
				bool flag = leader.CurrentSettlement == settlement;
				if (flag)
				{
					hero = leader;
				}
				bool flag2 = leader.Spouse != null && leader.Spouse.CurrentSettlement == settlement;
				if (flag2)
				{
					hero2 = leader.Spouse;
				}
			}
			bool flag3 = hero == null && settlement.OwnerClan.Leader.CurrentSettlement == settlement;
			if (flag3)
			{
				hero = settlement.OwnerClan.Leader;
			}
			bool flag4 = hero2 == null && settlement.OwnerClan.Leader.Spouse != null && settlement.OwnerClan.Leader.Spouse.CurrentSettlement == settlement;
			if (flag4)
			{
				hero2 = settlement.OwnerClan.Leader.Spouse;
			}
			bool flag5 = false;
			Location staticPropertyValue = TKReflectionHelper.GetStaticPropertyValue<HeroAgentSpawnCampaignBehavior, Location>("LordsHall");
			bool flag6 = hero != null && hero != Hero.MainHero;
			if (flag6)
			{
				IFaction mapFaction = hero.MapFaction;
				uint num = (mapFaction != null) ? mapFaction.Color : 4291609515U;
				IFaction mapFaction2 = hero.MapFaction;
				uint num2 = (mapFaction2 != null) ? mapFaction2.Color : 4291609515U;
				flag5 = true;
				Tuple<string, Monster> tuple = (Tuple<string, Monster>)TKReflectionHelper.InvokeNonPublicStaticMethod(typeof(HeroAgentSpawnCampaignBehavior), "GetActionSetAndMonster", new object[]
				{
					hero.CharacterObject
				});
				AgentData agentData = new AgentData(new PartyAgentOrigin(null, hero.CharacterObject, -1, default(UniqueTroopDescriptor), false)).Monster(tuple.Item2).NoHorses(true).ClothingColor1(num).ClothingColor2(num2);
				staticPropertyValue.AddCharacter(new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "sp_throne", true, 0, tuple.Item1, true, false, null, false, false, true));
				bool flag7 = hero.PartyBelongedTo != null && partiesToBeSpawn.Contains(hero.PartyBelongedTo);
				if (flag7)
				{
					partiesToBeSpawn.Remove(hero.PartyBelongedTo);
				}
			}
			bool flag8 = hero2 != null && hero2 != Hero.MainHero;
			if (flag8)
			{
				IFaction mapFaction3 = hero2.MapFaction;
				uint num3 = (mapFaction3 != null) ? mapFaction3.Color : 4291609515U;
				IFaction mapFaction4 = hero2.MapFaction;
				uint num4 = (mapFaction4 != null) ? mapFaction4.Color : 4291609515U;
				Tuple<string, Monster> tuple2 = (Tuple<string, Monster>)TKReflectionHelper.InvokeNonPublicStaticMethod(typeof(HeroAgentSpawnCampaignBehavior), "GetActionSetAndMonster", new object[]
				{
					hero2.CharacterObject
				});
				AgentData agentData2 = new AgentData(new PartyAgentOrigin(null, hero2.CharacterObject, -1, default(UniqueTroopDescriptor), false)).Monster(tuple2.Item2).NoHorses(true).ClothingColor1(num3).ClothingColor2(num4);
				staticPropertyValue.AddCharacter(new LocationCharacter(agentData2, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), flag5 ? "sp_notable" : "sp_throne", true, 0, tuple2.Item1, true, false, null, false, false, true));
				bool flag9 = hero2.PartyBelongedTo != null && partiesToBeSpawn.Contains(hero2.PartyBelongedTo);
				if (flag9)
				{
					partiesToBeSpawn.Remove(hero2.PartyBelongedTo);
				}
			}
			int heroComesOfAge = Campaign.Current.Models.AgeModel.HeroComesOfAge;
			foreach (Hero hero3 in settlement.HeroesWithoutParty)
			{
				bool flag10 = hero3 != hero && hero3 != hero2 && hero3.Age >= (float)heroComesOfAge && !hero3.IsPrisoner && (hero3.Clan != Clan.PlayerClan || (hero3.GovernorOf != null && hero3.GovernorOf == settlement.Town));
				if (flag10)
				{
					Tuple<string, Monster> tuple3 = (Tuple<string, Monster>)TKReflectionHelper.InvokeNonPublicStaticMethod(typeof(HeroAgentSpawnCampaignBehavior), "GetActionSetAndMonster", new object[]
					{
						hero3.CharacterObject
					});
					IFaction mapFaction5 = hero3.MapFaction;
					uint num5 = (mapFaction5 != null) ? mapFaction5.Color : 4291609515U;
					IFaction mapFaction6 = hero3.MapFaction;
					uint num6 = (mapFaction6 != null) ? mapFaction6.Color : 4291609515U;
					AgentData agentData3 = new AgentData(new SimpleAgentOrigin(hero3.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(tuple3.Item2).NoHorses(true).ClothingColor1(num5).ClothingColor2(num6);
					staticPropertyValue.AddCharacter(new LocationCharacter(agentData3, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "sp_notable", true, 0, tuple3.Item1, true, false, null, false, false, true));
				}
			}
			return false;
		}
	}
}
