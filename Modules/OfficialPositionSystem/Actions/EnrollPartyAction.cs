using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Actions
{
	// Token: 0x020001CA RID: 458
	public static class EnrollPartyAction
	{
		// Token: 0x06000EC1 RID: 3777 RVA: 0x0008A130 File Offset: 0x00088330
		public static void Apply(PartyBase enrollParty)
		{
			Hero.MainHero.ChangeState(7);
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.LeaveEncounter = true;
			}
			bool flag2 = MobileParty.MainParty.CurrentSettlement != null;
			if (flag2)
			{
				LeaveSettlementAction.ApplyForParty(MobileParty.MainParty);
			}
			MobileParty.MainParty.IsActive = false;
			PartyBase.MainParty.UpdateVisibilityAndInspected(0f);
			enrollParty.SetAsCameraFollowParty();
			enrollParty.UpdateVisibilityAndInspected(0f);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0008A1AC File Offset: 0x000883AC
		public static void Revoke()
		{
			Hero.MainHero.ChangeState(1);
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.LeaveEncounter = true;
			}
			bool flag2 = MobileParty.MainParty.CurrentSettlement != null;
			if (flag2)
			{
				LeaveSettlementAction.ApplyForParty(MobileParty.MainParty);
			}
			MobileParty.MainParty.IsActive = true;
			PartyBase.MainParty.UpdateVisibilityAndInspected(0f);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0008A215 File Offset: 0x00088415
		public static void ApplySentryStatus()
		{
			Hero.MainHero.ChangeState(1);
			MobileParty.MainParty.IsActive = true;
			PartyBase.MainParty.SetAsCameraFollowParty();
			PartyBase.MainParty.UpdateVisibilityAndInspected(0f);
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0008A24B File Offset: 0x0008844B
		public static void ApplyRevokeSentryStatus()
		{
			Hero.MainHero.ChangeState(7);
			MobileParty.MainParty.IsActive = false;
			TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty().SetAsCameraFollowParty();
			PartyBase.MainParty.UpdateVisibilityAndInspected(0f);
		}
	}
}
