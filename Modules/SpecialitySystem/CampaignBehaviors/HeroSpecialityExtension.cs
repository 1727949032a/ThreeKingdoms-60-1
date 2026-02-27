using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000C9 RID: 201
	public static class HeroSpecialityExtension
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00043554 File Offset: 0x00041754
		public static HashSet<HeroSpeciality> Specialities(this Hero hero)
		{
			return TKCampaign.Current.SpecialitySystem.GetHeroAllSpecialities(hero);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00043578 File Offset: 0x00041778
		public static HeroSpeciality Speciality(this Hero hero, string specialityId)
		{
			return TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(hero, specialityId);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0004359C File Offset: 0x0004179C
		public static HashSet<HeroSpeciality> SpecialitiesReadOnly(this Hero hero)
		{
			return TKCampaign.Current.SpecialitySystem.GetHeroAllSpecialitiesReadOnly(hero);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000435C0 File Offset: 0x000417C0
		public static HeroSpeciality SpecialityReadOnly(this Hero hero, string specialityId)
		{
			return TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(hero, specialityId);
		}
	}
}
