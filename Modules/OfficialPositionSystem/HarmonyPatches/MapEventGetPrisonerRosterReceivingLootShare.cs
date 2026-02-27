using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000171 RID: 369
	[HarmonyPatch(typeof(MapEvent))]
	public class MapEventGetPrisonerRosterReceivingLootShare
	{
		// Token: 0x06000B8D RID: 2957 RVA: 0x0006A6C0 File Offset: 0x000688C0
		[HarmonyPostfix]
		[HarmonyPatch("GetPrisonerRosterReceivingLootShare")]
		public static void Postfix(PartyBase party, ref TroopRoster __result)
		{
			bool flag = party != null && party == PartyBase.MainParty && !TKCampaign.Current.PlayerCampSystem.IsPlayerLeadingOwnArmy();
			if (flag)
			{
				bool flag2 = !TKCampaign.Current.PlayerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
				if (flag2)
				{
					__result = new TroopRoster(party);
				}
				else
				{
					OfficialPositionJunSiMaBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<OfficialPositionJunSiMaBehavior>();
					bool flag3 = !campaignBehavior.IsEnemySentryRegular;
					if (flag3)
					{
						__result = new TroopRoster(party);
					}
				}
			}
			else
			{
				bool flag4 = party != null && party == PartyBase.MainParty;
				if (flag4)
				{
					float num = 0.6f;
					SpecialityHelper.AddPerkBonusForSubCommander(SpecialityCollection.Capture, MobileParty.MainParty, ref num, 1);
					Random random = new Random();
					TroopRoster troopRoster = __result;
					for (int i = troopRoster.Count - 1; i >= 0; i--)
					{
						TroopRosterElement elementCopyAtIndex = troopRoster.GetElementCopyAtIndex(i);
						bool flag5 = elementCopyAtIndex.Character.IsHero && random.NextDouble() > (double)num;
						if (flag5)
						{
							troopRoster.AddToCounts(elementCopyAtIndex.Character, -elementCopyAtIndex.Number, false, 0, 0, true, -1);
							bool flag6 = elementCopyAtIndex.Character.HeroObject != null;
							if (flag6)
							{
								EndCaptivityAction.ApplyByReleasedAfterBattle(elementCopyAtIndex.Character.HeroObject);
							}
						}
					}
				}
			}
		}
	}
}
