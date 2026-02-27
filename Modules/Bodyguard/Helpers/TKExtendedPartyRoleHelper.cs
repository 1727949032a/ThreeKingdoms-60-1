using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers
{
	// Token: 0x02000265 RID: 613
	public static class TKExtendedPartyRoleHelper
	{
		// Token: 0x060013CD RID: 5069 RVA: 0x000BBC48 File Offset: 0x000B9E48
		public static ExtendedPartyRole GetExtendedHeroPerkRole(this MobileParty mobileParty, Hero hero)
		{
			bool flag = mobileParty == null || hero == null;
			ExtendedPartyRole result;
			if (flag)
			{
				result = ExtendedPartyRole.None;
			}
			else
			{
				bool flag2 = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(mobileParty) == hero;
				if (flag2)
				{
					result = ExtendedPartyRole.CaptainOfBodyguard;
				}
				else
				{
					result = ExtendedPartyRole.None;
				}
			}
			return result;
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x000BBC8C File Offset: 0x000B9E8C
		public static void RemoveExtendedHeroPerkRole(this MobileParty mobileParty, Hero hero)
		{
			bool flag = mobileParty == null || hero == null;
			if (!flag)
			{
				bool flag2 = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(mobileParty) == hero;
				if (flag2)
				{
					Campaign.Current.BodyguardComponent().UpdateCaptainOfBodyguard(mobileParty, null);
				}
			}
		}
	}
}
