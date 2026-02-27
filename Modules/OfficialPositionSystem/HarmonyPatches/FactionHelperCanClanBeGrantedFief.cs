using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000166 RID: 358
	[HarmonyPatch(typeof(FactionHelper))]
	public class FactionHelperCanClanBeGrantedFief
	{
		// Token: 0x06000B71 RID: 2929 RVA: 0x00069A4C File Offset: 0x00067C4C
		[HarmonyPostfix]
		[HarmonyPatch("CanClanBeGrantedFief")]
		public static void Postfix(Clan clan, ref bool __result)
		{
			bool flag = __result;
			if (flag)
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				bool flag2 = heroActiveMilitaryOP == null || !heroActiveMilitaryOP.IsHighLevelMilitaryOP();
				if (flag2)
				{
					__result = false;
				}
			}
		}
	}
}
