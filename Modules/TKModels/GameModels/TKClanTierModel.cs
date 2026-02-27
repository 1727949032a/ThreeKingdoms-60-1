using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000062 RID: 98
	public class TKClanTierModel : DefaultClanTierModel
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0001F484 File Offset: 0x0001D684
		public override int GetPartyLimitForTier(Clan clan, int clanTierToCheck)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(0f, false, null);
			bool flag = !clan.IsMinorFaction;
			if (flag)
			{
				bool flag2 = clanTierToCheck < 3;
				if (flag2)
				{
					explainedNumber.Add(1f, null, null);
				}
				else
				{
					bool flag3 = clanTierToCheck < 5;
					if (flag3)
					{
						explainedNumber.Add(2f, null, null);
					}
					else
					{
						explainedNumber.Add(3f, null, null);
					}
				}
			}
			else
			{
				explainedNumber.Add(MathF.Clamp((float)clanTierToCheck, 1f, 4f), null, null);
			}
			this.AddPartyLimitPerkEffects(clan, ref explainedNumber);
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(clan.Leader);
			explainedNumber.Add((float)((heroActiveMilitaryOP == null) ? 0 : heroActiveMilitaryOP.ArmyNumberBonus), null, null);
			return MathF.Round(explainedNumber.ResultNumber);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0001F560 File Offset: 0x0001D760
		private void AddPartyLimitPerkEffects(Clan clan, ref ExplainedNumber result)
		{
			bool flag = clan.Leader != null && clan.Leader.GetPerkValue(DefaultPerks.Leadership.TalentMagnet);
			if (flag)
			{
				result.Add(DefaultPerks.Leadership.TalentMagnet.SecondaryBonus, DefaultPerks.Leadership.TalentMagnet.Name, null);
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0001F5AC File Offset: 0x0001D7AC
		public override int GetCompanionLimit(Clan clan)
		{
			int companionLimit = base.GetCompanionLimit(clan);
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(clan.Leader);
			return companionLimit + heroActiveMilitaryOP.CompanionNumberBonus;
		}
	}
}
