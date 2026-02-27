using System;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000179 RID: 377
	public class EncounterGameMenuPlayerJoinArmyOptions
	{
		// Token: 0x06000B9D RID: 2973 RVA: 0x0006AC14 File Offset: 0x00068E14
		public static void Postfix(ref bool __result)
		{
			bool flag = __result;
			if (flag)
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				bool flag2 = heroActiveMilitaryOP != null && heroActiveMilitaryOP.IsHighLevelMilitaryOP();
				if (flag2)
				{
					__result = true;
				}
				else
				{
					__result = false;
				}
			}
		}
	}
}
