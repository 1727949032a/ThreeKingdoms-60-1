using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200016E RID: 366
	[HarmonyPatch(typeof(DefaultSettlementAccessModel))]
	public class PlayerRecruitTroopsForbiddenForTown
	{
		// Token: 0x06000B87 RID: 2951 RVA: 0x0006A4FC File Offset: 0x000686FC
		[HarmonyPostfix]
		[HarmonyPatch("CanMainHeroRecruitTroops")]
		public static void Postfix(Settlement settlement, out bool disableOption, out TextObject disabledText, ref bool __result)
		{
			bool flag = Hero.MainHero.Clan.Kingdom != null && Hero.MainHero.Clan.Kingdom != settlement.OwnerClan.Kingdom;
			if (flag)
			{
				disabledText = new TextObject("无法从非我方势力处招募士卒。", null);
				disableOption = true;
				__result = false;
			}
			else
			{
				bool flag2 = !TKCampaign.Current.PlayerCampSystem.IsPlayerLeadingOwnArmy();
				if (flag2)
				{
					disabledText = new TextObject("你正于帐下听令，无法单独招募士卒。", null);
					disableOption = true;
					__result = false;
				}
				else
				{
					bool flag3 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).IsLowLevelMilitaryOP();
					if (flag3)
					{
						disabledText = new TextObject("军中职务等阶太低，无法从郡县招募士卒。", null);
						disableOption = true;
						__result = false;
					}
					else
					{
						disabledText = TextObject.Empty;
						disableOption = false;
						__result = true;
					}
				}
			}
		}
	}
}
