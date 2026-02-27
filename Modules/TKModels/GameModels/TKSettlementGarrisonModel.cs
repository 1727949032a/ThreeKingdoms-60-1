using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200006F RID: 111
	public class TKSettlementGarrisonModel : DefaultSettlementGarrisonModel
	{
		// Token: 0x0600027C RID: 636 RVA: 0x00024258 File Offset: 0x00022458
		public override int FindNumberOfTroopsToTakeFromGarrison(MobileParty mobileParty, Settlement settlement, float defaultIdealGarrisonStrengthPerWalledCenter = 0f)
		{
			int num = base.FindNumberOfTroopsToTakeFromGarrison(mobileParty, settlement, defaultIdealGarrisonStrengthPerWalledCenter);
			bool flag;
			if (settlement == null)
			{
				flag = (null != null);
			}
			else
			{
				Town town = settlement.Town;
				flag = (((town != null) ? town.GarrisonParty : null) != null);
			}
			bool flag2 = !flag || mobileParty == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				MobileParty garrisonParty = settlement.Town.GarrisonParty;
				bool flag3 = garrisonParty.Party.NumberOfHealthyMembers <= garrisonParty.LimitedPartySize && !garrisonParty.IsWageLimitExceeded();
				if (flag3)
				{
					result = 0;
				}
				else
				{
					int val = MathF.Max(garrisonParty.IsWageLimitExceeded() ? MathF.Min(20, MathF.Max(1, (int)((double)((float)(garrisonParty.TotalWage - garrisonParty.PaymentLimit) / Campaign.Current.AverageWage) / 5.0))) : 0, Campaign.Current.Models.PartyDesertionModel.GetNumberOfDeserters(garrisonParty));
					int val2 = Math.Max(0, mobileParty.LimitedPartySize - mobileParty.Party.NumberOfAllMembers);
					int val3 = Math.Max(0, garrisonParty.Party.NumberOfHealthyMembers - 25);
					num = Math.Min(Math.Min(num, val), Math.Min(val2, val3));
					result = Math.Max(0, num);
				}
			}
			return result;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00024384 File Offset: 0x00022584
		public override int FindNumberOfTroopsToLeaveToGarrison(MobileParty mobileParty, Settlement settlement)
		{
			int val = base.FindNumberOfTroopsToLeaveToGarrison(mobileParty, settlement);
			bool flag;
			if (settlement == null)
			{
				flag = (null != null);
			}
			else
			{
				Town town = settlement.Town;
				flag = (((town != null) ? town.GarrisonParty : null) != null);
			}
			bool flag2 = !flag || mobileParty == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				MobileParty garrisonParty = settlement.Town.GarrisonParty;
				int numberOfAllMembers = garrisonParty.Party.NumberOfAllMembers;
				int limitedPartySize = garrisonParty.LimitedPartySize;
				int val2 = Math.Max(0, limitedPartySize - numberOfAllMembers);
				int val3 = Math.Max(0, mobileParty.Party.NumberOfRegularMembers);
				int num = Math.Min(Math.Min(val, val2), val3);
				bool flag3 = num > 0;
				if (flag3)
				{
					int totalWage = garrisonParty.TotalWage;
					int num2 = num * (int)Campaign.Current.AverageWage * 5;
					int num3 = totalWage + num2;
					bool flag4 = num3 > garrisonParty.PaymentLimit;
					if (flag4)
					{
						int val4 = Math.Max(0, (garrisonParty.PaymentLimit - totalWage) / ((int)Campaign.Current.AverageWage * 5));
						num = Math.Min(num, val4);
					}
				}
				result = Math.Max(0, num);
			}
			return result;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00024490 File Offset: 0x00022690
		public override ExplainedNumber CalculateGarrisonChange(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber explainedNumber = base.CalculateGarrisonChange(settlement, includeDescriptions);
			bool flag = !settlement.Town.GarrisonAutoRecruitmentIsEnabled || !settlement.IsFortification;
			ExplainedNumber result;
			if (flag)
			{
				result = explainedNumber;
			}
			else
			{
				MobileParty garrisonParty = settlement.Town.GarrisonParty;
				bool flag2 = garrisonParty != null && garrisonParty.HasUnpaidWages > 0f;
				if (flag2)
				{
					result = explainedNumber;
				}
				else
				{
					bool isUnderSiege = settlement.Town.IsUnderSiege;
					if (isUnderSiege)
					{
						result = explainedNumber;
					}
					else
					{
						bool flag3 = settlement.Town.GarrisonParty != null && ((float)settlement.Town.GarrisonParty.Party.NumberOfHealthyMembers + explainedNumber.ResultNumber > (float)settlement.Town.GarrisonParty.LimitedPartySize || settlement.Town.GarrisonParty.IsWageLimitExceeded());
						if (flag3)
						{
							result = explainedNumber;
						}
						else
						{
							bool flag4 = settlement.OwnerClan != Clan.PlayerClan;
							if (flag4)
							{
								explainedNumber.Add(4f, new TextObject("征兵", null), null);
							}
							result = explainedNumber;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0400012F RID: 303
		private const int DaysToConsider = 5;
	}
}
