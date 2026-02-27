using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200016F RID: 367
	[HarmonyPatch(typeof(PlayerTownVisitCampaignBehavior))]
	public class PlayerRecruitTroopsForbiddenForVillage
	{
		// Token: 0x06000B89 RID: 2953 RVA: 0x0006A5D4 File Offset: 0x000687D4
		[HarmonyPostfix]
		[HarmonyPatch("game_menu_recruit_volunteers_on_condition")]
		public static void Postfix(MenuCallbackArgs args)
		{
			bool flag = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).IsLowLevelMilitaryOP();
			if (flag)
			{
				MenuHelper.SetOptionProperties(args, false, true, new TextObject("军中职务等阶太低，无法从郡县招募士卒。", null));
			}
			else
			{
				bool flag2 = Hero.MainHero.Clan.Kingdom != null && Hero.MainHero.Clan.Kingdom != Settlement.CurrentSettlement.Village.Settlement.OwnerClan.Kingdom;
				if (flag2)
				{
					MenuHelper.SetOptionProperties(args, false, true, new TextObject("无法从非我方势力处招募士卒。", null));
				}
			}
		}
	}
}
