using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Armies;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000178 RID: 376
	[HarmonyPatch(typeof(KingdomArmyVM))]
	public class KingdomArmyVMRefreshCanManageArmy
	{
		// Token: 0x06000B9B RID: 2971 RVA: 0x0006ABB0 File Offset: 0x00068DB0
		[HarmonyPostfix]
		[HarmonyPatch("RefreshCanManageArmy")]
		public static void Postfix(KingdomArmyVM __instance)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			bool flag = heroActiveMilitaryOP != null;
			if (flag)
			{
				bool flag2 = !heroActiveMilitaryOP.CanPlayerInPolitics;
				if (flag2)
				{
					__instance.CreateArmyHint.HintText = new TextObject("当前官职并无召集军团的权力。", null);
					__instance.CanCreateArmy = false;
				}
			}
		}
	}
}
