using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000075 RID: 117
	public class TKSiegeEventModel : DefaultSiegeEventModel
	{
		// Token: 0x0600029B RID: 667 RVA: 0x00026D38 File Offset: 0x00024F38
		public override float GetSiegeEngineDamage(SiegeEvent siegeEvent, BattleSideEnum battleSide, SiegeEngineType siegeEngine, SiegeBombardTargets target)
		{
			float siegeEngineDamage = base.GetSiegeEngineDamage(siegeEvent, battleSide, siegeEngine, target);
			MobileParty effectiveSiegePartyForSide = this.GetEffectiveSiegePartyForSide(siegeEvent, battleSide);
			bool flag = effectiveSiegePartyForSide != null;
			if (flag)
			{
				bool flag2 = battleSide == 1;
				if (flag2)
				{
					bool flag3 = target == 1;
					if (flag3)
					{
						Hero governor = siegeEvent.BesiegedSettlement.Town.Governor;
						bool flag4 = governor != null;
						if (flag4)
						{
							TKLog.Speciality.Debug(string.Format("太守特性：固城。攻城器原本伤害：{0}", siegeEngineDamage));
							SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.CityDefender, governor, ref siegeEngineDamage, 1);
							TKLog.Speciality.Debug(string.Format("太守特性：固城。攻城器伤害（修正后）：{0}", siegeEngineDamage));
						}
					}
					bool flag5 = target == 2 && effectiveSiegePartyForSide.HasPerk(DefaultPerks.Tactics.MakeThemPay, false);
					if (flag5)
					{
					}
				}
			}
			return siegeEngineDamage;
		}
	}
}
