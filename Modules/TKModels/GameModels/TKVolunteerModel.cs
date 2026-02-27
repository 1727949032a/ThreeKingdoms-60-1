using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000078 RID: 120
	public class TKVolunteerModel : DefaultVolunteerModel
	{
		// Token: 0x060002A1 RID: 673 RVA: 0x00028110 File Offset: 0x00026310
		public override float GetDailyVolunteerProductionProbability(Hero hero, int index, Settlement settlement)
		{
			float num = base.GetDailyVolunteerProductionProbability(hero, index, settlement);
			bool flag = settlement != null && settlement.IsTown && settlement.Town.Governor != null;
			if (flag)
			{
				float num2 = 0f;
				SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.Population, settlement.Town.Governor, ref num2, 2);
				bool flag2 = num2 > 0f;
				if (flag2)
				{
					num += num2;
				}
			}
			return num * 1.5f;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00028188 File Offset: 0x00026388
		public override int MaxVolunteerTier
		{
			get
			{
				return 3;
			}
		}
	}
}
