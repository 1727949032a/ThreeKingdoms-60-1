using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue
{
	// Token: 0x020001FB RID: 507
	public abstract class TKHighAuthorityQuestBase : TKQuestBase
	{
		// Token: 0x06001050 RID: 4176 RVA: 0x0009F24E File Offset: 0x0009D44E
		protected TKHighAuthorityQuestBase(string questId, Hero questGiver, Hero questReportTo, CampaignTime duration, int rewardGold) : base(questId, questGiver, questReportTo, duration, rewardGold)
		{
			this.IsQuestResultSettled = false;
			this.IsQuestIntroDialogTriggered = false;
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0009F270 File Offset: 0x0009D470
		public new static string NextQuestStringID
		{
			get
			{
				return "tk_ha_quest_" + TKQuestBase.NextQuestIndex++.ToString();
			}
		}

		// Token: 0x06001052 RID: 4178
		public abstract void FillInQuestIntroDialog(DialogFlow questsIntroduceDialogFlow);

		// Token: 0x06001053 RID: 4179 RVA: 0x0009F29C File Offset: 0x0009D49C
		public virtual void SetupQuestIntroTextVariableConversationOnCondition()
		{
			MBTextManager.SetTextVariable(DialogConstants.QuestTitle, this.Title, false);
		}

		// Token: 0x06001054 RID: 4180
		public abstract void FillInQuestReportDialog(DialogFlow questsReportDialogFlow);

		// Token: 0x06001055 RID: 4181 RVA: 0x0009F2B1 File Offset: 0x0009D4B1
		public virtual void SetupQuestReportTextVariableConversationOnCondition()
		{
			MBTextManager.SetTextVariable(DialogConstants.QuestTitle, this.Title, false);
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0009F2C6 File Offset: 0x0009D4C6
		protected override void SealQuest(TKQuestStates questState, TKQuestSeal seal)
		{
			base.SealQuest(questState, seal);
			Campaign.Current.TKHighAuthorityIssueManager().TryUnregisterTKQuest(this);
		}

		// Token: 0x0400077A RID: 1914
		[SaveableField(1)]
		public bool IsQuestResultSettled;

		// Token: 0x0400077B RID: 1915
		[SaveableField(2)]
		public bool IsQuestIntroDialogTriggered;
	}
}
