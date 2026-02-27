using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B0 RID: 432
	public static class CampaignOfficialPositionDuDuBehaviorExtension
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x0007592C File Offset: 0x00073B2C
		public static OfficialPositionDuDuBehavior DuDuComponent(this Campaign campaign)
		{
			bool flag = campaign == null;
			OfficialPositionDuDuBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<OfficialPositionDuDuBehavior>();
			}
			return result;
		}
	}
}
