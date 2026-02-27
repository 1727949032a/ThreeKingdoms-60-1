using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000170 RID: 368
	[HarmonyPatch(typeof(PlayerTownVisitCampaignBehavior))]
	public class PlayerLeaveTownForbiddenForVillage
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x0006A67C File Offset: 0x0006887C
		[HarmonyPostfix]
		[HarmonyPatch("game_menu_town_town_leave_on_condition")]
		public static void Postfix(MenuCallbackArgs args)
		{
			bool flag = TKCampaign.Current.PlayerCampSystem.PartyToFollow != null;
			if (flag)
			{
				MenuHelper.SetOptionProperties(args, false, true, new TextObject("军旅之中，切忌擅离驻地。", null));
			}
		}
	}
}
