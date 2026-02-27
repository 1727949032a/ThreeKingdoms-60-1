using System;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000CE RID: 206
	public class TKTariffsBehavior : CampaignBehaviorBase
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x00044983 File Offset: 0x00042B83
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000449A0 File Offset: 0x00042BA0
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			try
			{
				bool flag = mobileParty != null && mobileParty.IsActive && mobileParty.IsVillager && settlement.IsTown;
				if (flag)
				{
					float num = (float)settlement.Town.TradeTaxAccumulated;
					bool flag2 = settlement.Town.Governor != null;
					if (flag2)
					{
						SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.CommercialTalent, settlement.Town.Governor, ref num, 2);
						settlement.Town.TradeTaxAccumulated = MathF.Round(num);
					}
				}
				bool flag3 = mobileParty != null && mobileParty.IsActive && mobileParty.IsCaravan && settlement.IsTown;
				if (flag3)
				{
					float num2 = (float)settlement.Town.TradeTaxAccumulated;
					bool flag4 = settlement.Town.Governor != null;
					if (flag4)
					{
						SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.CommercialTalent, settlement.Town.Governor, ref num2, 3);
						settlement.Town.TradeTaxAccumulated = MathF.Round(num2);
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance = TKLog.Instance;
				string str = "TKVillagerCampaignBehavior OnSettlementEntered had err:";
				Exception ex2 = ex;
				instance.Debug(str + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00044ACC File Offset: 0x00042CCC
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
