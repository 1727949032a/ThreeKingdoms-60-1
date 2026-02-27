using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using YiGu.ThreeKingdoms.Modules.Popup.Map;

namespace YiGu.ThreeKingdoms.Modules.Popup.CampaignBehaviors
{
	// Token: 0x020000F1 RID: 241
	internal class PopupTesterBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x0004A688 File Offset: 0x00048888
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>(base.GetType().Name + "_hasShownGameStartIntro", ref this._hasShownGameStartIntro);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0004A6B0 File Offset: 0x000488B0
		public override void RegisterEvents()
		{
			CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnPartyEnteredSettlement));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeftEvent));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyTickEvent));
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0004A708 File Offset: 0x00048908
		private void WeeklyTickEvent()
		{
			bool flag = !this._hasShownGameStartIntro;
			if (flag)
			{
				this._hasShownGameStartIntro = true;
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0004A72C File Offset: 0x0004892C
		private void OnPartyEnteredSettlement(MobileParty party, Settlement settlement, Hero hero)
		{
			bool flag = party == MobileParty.MainParty;
			if (flag)
			{
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0004A748 File Offset: 0x00048948
		private void OnSettlementLeftEvent(MobileParty party, Settlement settlement)
		{
			bool flag = party == MobileParty.MainParty;
			if (flag)
			{
				bool flag2 = this.dialogPopupGlobalLayer != null;
				if (flag2)
				{
				}
			}
		}

		// Token: 0x040002E5 RID: 741
		private GauntletDialogPopupGlobalLayer dialogPopupGlobalLayer = null;

		// Token: 0x040002E6 RID: 742
		private bool _hasShownGameStartIntro;
	}
}
