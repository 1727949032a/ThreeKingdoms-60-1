using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion
{
	// Token: 0x020001FF RID: 511
	public abstract class PlayerPromotionQuestBase : TKHighAuthorityQuestBase
	{
		// Token: 0x06001073 RID: 4211 RVA: 0x000A013C File Offset: 0x0009E33C
		public PlayerPromotionQuestBase(string questId, Hero questGiver, Hero questReportTo, OfficialPosition promoteToOP, CampaignTime questDueTime, int rewardGold) : base(questId, questGiver, questReportTo, questDueTime, rewardGold)
		{
			this.ArmyOPToBePromotedTo = promoteToOP;
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x000A0156 File Offset: 0x0009E356
		public void UpdateReportTo(Hero questReportTo)
		{
			base.QuestReportTo = questReportTo;
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x000A0161 File Offset: 0x0009E361
		public void UpdatePromotionOP(OfficialPosition promoteToArmyOP)
		{
			this.ArmyOPToBePromotedTo = promoteToArmyOP;
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x000A016C File Offset: 0x0009E36C
		public override void SetupQuestIntroTextVariableConversationOnCondition()
		{
			base.SetupQuestIntroTextVariableConversationOnCondition();
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x000A0176 File Offset: 0x0009E376
		public override void SetupQuestReportTextVariableConversationOnCondition()
		{
			base.SetupQuestReportTextVariableConversationOnCondition();
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x000A0180 File Offset: 0x0009E380
		protected override void OnTimedOut()
		{
			base.OnTimedOut();
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x000A018A File Offset: 0x0009E38A
		protected override void OnCompleteWithSuccess()
		{
			base.OnCompleteWithSuccess();
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x000A0194 File Offset: 0x0009E394
		protected override void OnBetrayal()
		{
			this.RelationshipChangeWithQuestGiver = 10;
			base.RelationshipChangeWithQuestReportTo = -6;
			base.OnBetrayal();
			this.SealQuest(TKQuestStates.Betrayed, TKQuestSeal.Failed);
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x000A01B9 File Offset: 0x0009E3B9
		protected override void OnStartQuest()
		{
			Campaign.Current.GetCampaignBehavior<PlayerPromotionIssueBehavior>().FlagPromotionQuestsTriggered(this.PromotionType);
			base.OnStartQuest();
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x000A01D9 File Offset: 0x0009E3D9
		protected override void OnFinalize()
		{
			base.OnFinalize();
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x000A01E4 File Offset: 0x0009E3E4
		protected override TextObject QuestTimeoutLog
		{
			get
			{
				MBTextManager.SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo), false);
				return new TextObject(string.Concat(new string[]
				{
					"{",
					this.TextObjectLocalizationPrefix,
					"_QuestTimeOut}未能在约定时间内向",
					DialogConstants.QuestReportToWithTitle,
					"报到。"
				}), null);
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x000A0248 File Offset: 0x0009E448
		protected override TextObject QuestBetrayalLog
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "QuestBetrayal}我等已背離該勢力，前往報到一事，自然無從談起。", null);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x000A0275 File Offset: 0x0009E475
		public virtual TextObject ReportToHeroTakenPrisonerReminder { get; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x000A027D File Offset: 0x0009E47D
		public virtual TextObject ReportToHeroPrisonerReleasedReminder { get; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x000A0285 File Offset: 0x0009E485
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x000A028D File Offset: 0x0009E48D
		[SaveableProperty(2)]
		public OfficialPosition ArmyOPToBePromotedTo { get; protected set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x000A0296 File Offset: 0x0009E496
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x000A029E File Offset: 0x0009E49E
		[SaveableProperty(3)]
		public PromotionType PromotionType { get; protected set; }
	}
}
