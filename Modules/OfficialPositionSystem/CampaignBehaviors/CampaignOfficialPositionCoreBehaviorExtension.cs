using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001AE RID: 430
	public static class CampaignOfficialPositionCoreBehaviorExtension
	{
		// Token: 0x06000CA7 RID: 3239 RVA: 0x00070F40 File Offset: 0x0006F140
		public static OfficialPositionCoreBehavior OfficialPositionSystem(this Campaign campaign)
		{
			return (campaign != null) ? campaign.GetCampaignBehavior<OfficialPositionCoreBehavior>() : null;
		}
	}
}
