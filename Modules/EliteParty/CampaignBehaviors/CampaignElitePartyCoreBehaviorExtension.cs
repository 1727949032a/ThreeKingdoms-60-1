using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.CampaignBehaviors
{
	// Token: 0x02000232 RID: 562
	public static class CampaignElitePartyCoreBehaviorExtension
	{
		// Token: 0x0600124A RID: 4682 RVA: 0x000AF8F0 File Offset: 0x000ADAF0
		public static ElitePartyCoreBehavior ElitePartySystem(this Campaign campaign)
		{
			bool flag = campaign == null;
			ElitePartyCoreBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<ElitePartyCoreBehavior>();
			}
			return result;
		}
	}
}
