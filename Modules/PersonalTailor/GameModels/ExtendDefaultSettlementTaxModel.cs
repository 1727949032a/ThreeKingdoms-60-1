using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.GameModels
{
	// Token: 0x0200010A RID: 266
	[Obsolete("Merged into YiGu.ThreeKingdoms.Modules.TKModels.GameModels.TKSettlementTaxModel")]
	public class ExtendDefaultSettlementTaxModel : DefaultSettlementTaxModel
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x0004BD6C File Offset: 0x00049F6C
		[Obsolete("Merged into YiGu.ThreeKingdoms.Modules.TKModels.GameModels.TKSettlementTaxModel.CalculateTownTax")]
		public override ExplainedNumber CalculateTownTax(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.CalculateTownTax(town, includeDescriptions);
			TextObject textObject = new TextObject("Tax", null);
			result.Add(result.ResultNumber * 2f, textObject, null);
			return result;
		}
	}
}
