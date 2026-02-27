using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents
{
	// Token: 0x02000186 RID: 390
	public class TKDiplomacyModel : DefaultDiplomacyModel
	{
		// Token: 0x06000BCF RID: 3023 RVA: 0x0006D474 File Offset: 0x0006B674
		public override float GetHeroGoverningStrengthForClan(Hero hero)
		{
			float heroGoverningStrengthForClan = base.GetHeroGoverningStrengthForClan(hero);
			bool isAlive = hero.IsAlive;
			float result;
			if (isAlive)
			{
				List<HeroSpeciality> heroSpecialitiesByClassReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialitiesByClassReadOnly(hero, SpecialityClass.Governor);
				bool flag = heroSpecialitiesByClassReadOnly == null || heroSpecialitiesByClassReadOnly.Count == 0;
				if (flag)
				{
					result = heroGoverningStrengthForClan;
				}
				else
				{
					result = heroGoverningStrengthForClan * (1f + (float)heroSpecialitiesByClassReadOnly.Count / 20f);
				}
			}
			else
			{
				result = heroGoverningStrengthForClan;
			}
			return result;
		}
	}
}
