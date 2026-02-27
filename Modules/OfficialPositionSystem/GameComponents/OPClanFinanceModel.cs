using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents
{
	// Token: 0x02000183 RID: 387
	public class OPClanFinanceModel : DefaultClanFinanceModel
	{
		// Token: 0x06000BC0 RID: 3008 RVA: 0x0006C36C File Offset: 0x0006A56C
		public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber result = base.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
			this.AddIncomeFromHeroOfficialPosition(clan, ref result, applyWithdrawals, includeDetails);
			bool flag = clan != Clan.PlayerClan;
			if (flag)
			{
				bool flag2 = result.ResultNumber > 0f;
				if (flag2)
				{
					result.Add(result.ResultNumber * 0.5f, null, null);
				}
			}
			return result;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0006C3D4 File Offset: 0x0006A5D4
		private void AddIncomeFromHeroOfficialPosition(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, bool includeDetails)
		{
			bool flag = clan.Leader != null;
			if (flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(clan.Leader);
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, goldChange.IncludeDescriptions, null);
				for (int i = 0; i < heroActiveOfficialPosition.OfficialPositions.Length; i++)
				{
					OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
					bool flag2 = heroMilitaryOP != null;
					if (flag2)
					{
						bool flag3 = goldChange.ResultNumber + (float)heroMilitaryOP.SupportWageFromForce < 0f && heroMilitaryOP.ShouldSupportWageFromForceCoverAllCost();
						if (flag3)
						{
							explainedNumber.Add(Math.Abs(goldChange.ResultNumber), OfficialPositionConstants.OPFinanceSupportFromForce, null);
						}
						else
						{
							explainedNumber.Add((float)heroMilitaryOP.SupportWageFromForce, OfficialPositionConstants.OPFinanceSupportFromForce, null);
						}
						OfficialPositionConstants.MILITARY_OFFICIAL_POSITION_FULL_NAME.SetTextVariable("MILITARY_OP", heroMilitaryOP.Name);
						explainedNumber.Add((float)heroMilitaryOP.DailyWage, OfficialPositionConstants.MILITARY_OFFICIAL_POSITION_FULL_NAME, null);
					}
					ValueTuple<OfficialPosition, Settlement, TextObject> heroNobleOP = Campaign.Current.NobleOPComponent().GetHeroNobleOP(clan.Leader, clan.Kingdom);
					bool flag4 = heroNobleOP.Item1 != null && heroNobleOP.Item2 != null;
					if (flag4)
					{
						TextObject textObject = new TextObject(OfficialPositionConstants.NOBLE_OFFICIAL_POSITION_FULL_NAME.Value, null);
						textObject.SetTextVariable("FIEF", heroNobleOP.Item2.Name);
						explainedNumber.Add((float)heroNobleOP.Item2.Village.TradeTaxAccumulated / this.RevenueSmoothenFraction(), textObject, null);
					}
				}
				bool flag5 = !includeDetails;
				if (flag5)
				{
					goldChange.Add(explainedNumber.ResultNumber, OfficialPositionConstants.OFFICIAL_POSITION_WAGE, null);
				}
				else
				{
					goldChange.AddFromExplainedNumber(explainedNumber, OfficialPositionConstants.OFFICIAL_POSITION_WAGE);
				}
			}
		}
	}
}
