using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000039 RID: 57
	[HarmonyPatch(typeof(PlayerTownVisitCampaignBehavior))]
	public class CampaignTimePatch
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00010594 File Offset: 0x0000E794
		[HarmonyPatch("SetIntroductionText")]
		[HarmonyPrefix]
		public static bool Prefix(Settlement settlement, bool fromKeep)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(settlement.OwnerClan.Leader);
			MBTextManager.SetTextVariable("RULER_OP", heroActiveMilitaryOP.Name, false);
			return true;
		}
	}
}
