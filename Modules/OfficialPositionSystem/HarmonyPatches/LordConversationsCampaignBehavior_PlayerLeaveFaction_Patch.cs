using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200016C RID: 364
	[HarmonyPatch(typeof(LordConversationsCampaignBehavior))]
	public class LordConversationsCampaignBehavior_PlayerLeaveFaction_Patch
	{
		// Token: 0x06000B7F RID: 2943 RVA: 0x00069FD4 File Offset: 0x000681D4
		[HarmonyPrefix]
		[HarmonyPatch("conversation_player_leave_faction_accepted_on_consequence")]
		public static bool PlayerLeaveFaction_Accepted_Prefix()
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
			bool flag = heroActiveOfficialPosition == null;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
				bool flag2 = heroMilitaryOP == null;
				if (flag2)
				{
					result = true;
				}
				else
				{
					bool flag3 = heroMilitaryOP.IsLowLevelMilitaryOP();
					if (flag3)
					{
						TKCampaign.Current.PlayerCampSystem.IsDoingRetirement = true;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0006A03B File Offset: 0x0006823B
		[HarmonyPostfix]
		[HarmonyPatch("conversation_player_leave_faction_accepted_on_consequence")]
		public static void PlayerLeaveFaction_Accepted_Postfix()
		{
			TKCampaign.Current.PlayerCampSystem.IsDoingRetirement = false;
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0006A050 File Offset: 0x00068250
		[HarmonyPostfix]
		[HarmonyPatch("conversation_player_is_accepted_as_a_vassal_on_consequence")]
		public static void PlayerAccepted_As_Vassal_Postfix()
		{
			Kingdom kingdom = Hero.OneToOneConversationHero.Clan.Kingdom;
			bool flag = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero).Force != kingdom.Name.ToString();
			if (flag)
			{
				OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
				uint playerInitOPLevel = (uint)(Clan.PlayerClan.Tier + (int)officialPositionByID.Level - 2);
				Dictionary<OfficialPosition, Hero> allUnlockedCourtOfficialPosition2HeroAsDict = TKCampaign.Current.Military.GetAllUnlockedCourtOfficialPosition2HeroAsDict(kingdom);
				IEnumerable<OfficialPosition> enumerable = from kvp in allUnlockedCourtOfficialPosition2HeroAsDict
				where kvp.Key.Level == playerInitOPLevel && kvp.Value == null
				select kvp.Key;
				bool flag2 = enumerable.Count<OfficialPosition>() > 0;
				if (flag2)
				{
					TKCampaign.Current.OfficialPositionSystem.HeroJoinForceWithInitialMilitaryOp(Hero.MainHero, Hero.OneToOneConversationHero.Clan.Leader, kingdom.Name.ToString(), Extensions.GetRandomElementInefficiently<OfficialPosition>(enumerable), 0);
				}
				else
				{
					TKCampaign.Current.OfficialPositionSystem.HeroJoinForceWithInitialMilitaryOp(Hero.MainHero, Hero.OneToOneConversationHero.Clan.Leader, kingdom.Name.ToString(), officialPositionByID, 0);
				}
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0006A1A0 File Offset: 0x000683A0
		[HarmonyPrefix]
		[HarmonyPatch("conversation_player_is_offering_vassalage_on_condition")]
		public static bool PlayerAsk_ToJoinAs_Vassal_Prefix(ref bool __result)
		{
			__result = false;
			return false;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0006A1B8 File Offset: 0x000683B8
		[HarmonyPrefix]
		[HarmonyPatch("conversation_player_is_offering_vassalage_while_at_mercenary_service_on_condition")]
		public static bool PlayerAsk_ToTurn_From_Mercenary_To_Vassal_Prefix(ref bool __result)
		{
			__result = false;
			return false;
		}
	}
}
