using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.Issues.PlayerCampIssue
{
	// Token: 0x020001F6 RID: 502
	public abstract class TKPlayerCampQuestBase : TKQuestBase
	{
		// Token: 0x06001001 RID: 4097 RVA: 0x0009C2E6 File Offset: 0x0009A4E6
		public TKPlayerCampQuestBase(string questId, Hero questGiver, Hero questReportTo, PartyOfficer campOfficer, CampaignTime duration, int rewardGold) : base(questId, questGiver, questReportTo, duration, rewardGold)
		{
			this.CampOfficer = campOfficer;
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0009C300 File Offset: 0x0009A500
		public new static string NextQuestStringID
		{
			get
			{
				return "tk_player_camp_quest_" + TKQuestBase.NextQuestIndex++.ToString();
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0009C32C File Offset: 0x0009A52C
		public override void StartTKQuest()
		{
			Campaign.Current.TKPlayerCampIssueManager().OnQuestStarted(this);
			base.StartQuest();
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0009C348 File Offset: 0x0009A548
		public void FillInQuestIntroDialog(string dialogInputToken)
		{
			this.questsIntroDialogFlow = DialogFlow.CreateDialogFlow(dialogInputToken, 100);
			this.PrepareQuestIntroDialogs(this.questsIntroDialogFlow);
			this.PostpareQuestIntroDialogs(this.questsIntroDialogFlow);
			Campaign.Current.ConversationManager.AddDialogFlow(this.questsIntroDialogFlow, this);
		}

		// Token: 0x06001005 RID: 4101
		protected abstract void PrepareQuestIntroDialogs(DialogFlow questsIntroDialogFlow);

		// Token: 0x06001006 RID: 4102 RVA: 0x0009C398 File Offset: 0x0009A598
		private void PostpareQuestIntroDialogs(DialogFlow questsIntroDialogFlow)
		{
			questsIntroDialogFlow.BeginPlayerOptions().PlayerOption("此事包在我身上。", null).Consequence(delegate()
			{
				this.StartTKQuest();
			}).NpcLine("好，此事可尽快处理，我静候佳音！", null, null).PlayerLine("请放心。", null).GotoDialogState("start").PlayerOption("此事颇感棘手，我还是再看看。", null).GotoDialogState("op_junxuguan_ask_for_quest_option").EndPlayerOptions();
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0009C404 File Offset: 0x0009A604
		public void FillInQuestDiscussDialog(string dialogInputToken)
		{
			this.questsDiscussDialogFlow = DialogFlow.CreateDialogFlow(dialogInputToken, 100);
			this.PrepareQuestDiscussDialogs(this.questsDiscussDialogFlow);
			this.PostpareQuestDiscussDialogs(this.questsDiscussDialogFlow);
			Campaign.Current.ConversationManager.AddDialogFlow(this.questsDiscussDialogFlow, this);
		}

		// Token: 0x06001008 RID: 4104
		protected abstract void PrepareQuestDiscussDialogs(DialogFlow questsDiscussDialogFlow);

		// Token: 0x06001009 RID: 4105 RVA: 0x0009C451 File Offset: 0x0009A651
		private void PostpareQuestDiscussDialogs(DialogFlow questsDiscussDialogFlow)
		{
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0009C454 File Offset: 0x0009A654
		protected void GiveItemBetween(Hero giver, Hero receiver, ItemRosterElement item, int count)
		{
			bool flag = giver.PartyBelongedTo != null;
			if (flag)
			{
				giver.PartyBelongedTo.Party.ItemRoster.AddToCounts(item.EquipmentElement, -count);
				bool flag2 = receiver.PartyBelongedTo != null;
				if (flag2)
				{
					receiver.PartyBelongedTo.Party.ItemRoster.AddToCounts(item.EquipmentElement, count);
				}
			}
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0009C4BF File Offset: 0x0009A6BF
		protected override void OnCompleteWithSuccess()
		{
			this.EndQuestWithStatus(TKQuestStates.Completed);
			base.OnCompleteWithSuccess();
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0009C4D1 File Offset: 0x0009A6D1
		public override void OnFailed()
		{
			base.TKQuestState = TKQuestStates.Failed;
			base.OnFailed();
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0009C4E3 File Offset: 0x0009A6E3
		protected override void OnTimedOut()
		{
			base.TKQuestState = TKQuestStates.TimedOut;
			base.OnTimedOut();
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x0009C4F5 File Offset: 0x0009A6F5
		protected override void OnBetrayal()
		{
			base.TKQuestState = TKQuestStates.Betrayed;
			base.OnBetrayal();
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x0009C507 File Offset: 0x0009A707
		public override void OnCanceled()
		{
			base.TKQuestState = TKQuestStates.Canceled;
			base.OnCanceled();
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0009C519 File Offset: 0x0009A719
		protected override void OnFinalize()
		{
			Campaign.Current.ConversationManager.RemoveRelatedLines(this);
			Campaign.Current.TKPlayerCampIssueManager().OnQuestEndedWithStatus(this);
			base.OnFinalize();
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x0009C545 File Offset: 0x0009A745
		private void EndQuestWithStatus(TKQuestStates state)
		{
		}

		// Token: 0x04000761 RID: 1889
		protected DialogFlow questsIntroDialogFlow;

		// Token: 0x04000762 RID: 1890
		protected DialogFlow questsDiscussDialogFlow;

		// Token: 0x04000763 RID: 1891
		[SaveableField(1)]
		public PartyOfficer CampOfficer;
	}
}
