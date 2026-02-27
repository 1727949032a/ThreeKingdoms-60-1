using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors
{
	// Token: 0x02000276 RID: 630
	public static class CampaignBodyguardCoreBehaviorExtension
	{
		// Token: 0x06001489 RID: 5257 RVA: 0x000C0630 File Offset: 0x000BE830
		public static BodyguardCoreBehavior BodyguardComponent(this Campaign campaign)
		{
			bool flag = campaign == null;
			BodyguardCoreBehavior result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = campaign.GetCampaignBehavior<BodyguardCoreBehavior>();
			}
			return result;
		}
	}
}
