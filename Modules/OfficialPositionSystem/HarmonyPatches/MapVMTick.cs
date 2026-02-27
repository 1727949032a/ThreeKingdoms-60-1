using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000177 RID: 375
	[HarmonyPatch(typeof(MapBarVM))]
	public class MapVMTick
	{
		// Token: 0x06000B99 RID: 2969 RVA: 0x0006AB4C File Offset: 0x00068D4C
		[HarmonyPostfix]
		[HarmonyPatch("Tick")]
		public static void Postfix(MapBarVM __instance)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			bool flag = heroActiveMilitaryOP != null;
			if (flag)
			{
				bool flag2 = !heroActiveMilitaryOP.CanPlayerInPolitics;
				if (flag2)
				{
					__instance.GatherArmyHint.HintText = new TextObject("当前官职并无召集军团的权力。", null);
					__instance.CanGatherArmy = false;
				}
			}
		}
	}
}
