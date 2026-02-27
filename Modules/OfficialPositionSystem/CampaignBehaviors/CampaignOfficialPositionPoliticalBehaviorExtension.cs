using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C4 RID: 452
	public static class CampaignOfficialPositionPoliticalBehaviorExtension
	{
		// Token: 0x06000E88 RID: 3720 RVA: 0x00087258 File Offset: 0x00085458
		public static OfficialPositionPoliticalBehavior PoliticalOPComponent(this Campaign campaign)
		{
			bool flag = campaign == null;
			OfficialPositionPoliticalBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<OfficialPositionPoliticalBehavior>();
			}
			return result;
		}
	}
}
