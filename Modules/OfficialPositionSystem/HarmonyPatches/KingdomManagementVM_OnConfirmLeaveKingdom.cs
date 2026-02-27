using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200016B RID: 363
	[HarmonyPatch]
	public static class KingdomManagementVM_OnConfirmLeaveKingdom
	{
		// Token: 0x06000B7B RID: 2939 RVA: 0x00069EDC File Offset: 0x000680DC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(KingdomManagementVM), "OnConfirmLeaveKingdom")]
		private static bool OnConfirmLeaveKingdom_Prefix()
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

		// Token: 0x06000B7C RID: 2940 RVA: 0x00069F43 File Offset: 0x00068143
		[HarmonyPostfix]
		[HarmonyPatch(typeof(KingdomManagementVM), "OnConfirmLeaveKingdom")]
		private static void OnConfirmLeaveKingdom_Postfix()
		{
			TKCampaign.Current.PlayerCampSystem.IsDoingRetirement = false;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00069F58 File Offset: 0x00068158
		[HarmonyPrefix]
		[HarmonyPatch(typeof(KingdomManagementVM), "OnConfirmLeaveKingdomWithOption")]
		private static bool OnConfirmLeaveKingdomWithOption_Prefix()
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

		// Token: 0x06000B7E RID: 2942 RVA: 0x00069FBF File Offset: 0x000681BF
		[HarmonyPostfix]
		[HarmonyPatch(typeof(KingdomManagementVM), "OnConfirmLeaveKingdomWithOption")]
		private static void OnConfirmLeaveKingdomWithOption_Postfix()
		{
			TKCampaign.Current.PlayerCampSystem.IsDoingRetirement = false;
		}
	}
}
