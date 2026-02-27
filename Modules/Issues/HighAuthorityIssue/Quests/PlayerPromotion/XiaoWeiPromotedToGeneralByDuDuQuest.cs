using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion
{
	// Token: 0x02000202 RID: 514
	public class XiaoWeiPromotedToGeneralByDuDuQuest : PlayerPromotionQuestBase
	{
		// Token: 0x060010B8 RID: 4280 RVA: 0x000A1A20 File Offset: 0x0009FC20
		public XiaoWeiPromotedToGeneralByDuDuQuest(string questId, Hero questGiver, Hero questReportTo, OfficialPosition promoteToOP, CampaignTime questDueTime, int rewardGold) : base(questId, questGiver, questReportTo, promoteToOP, questDueTime, rewardGold)
		{
			base.InitializeQuestOnCreation();
			base.PromotionType = PromotionType.XiaoWeiToGeneral_ByDuDu;
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x000A1A43 File Offset: 0x0009FC43
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "Title}主公遣使召見", null);
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x000A1A60 File Offset: 0x0009FC60
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x000A1A63 File Offset: 0x0009FC63
		public override void StartTKQuest()
		{
			base.StartTKQuest();
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x000A1A6D File Offset: 0x0009FC6D
		protected override void OnTimedOut()
		{
			this.RelationshipChangeWithQuestGiver = -5;
			base.RelationshipChangeWithQuestReportTo = -8;
			base.OnTimedOut();
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x000A1A8C File Offset: 0x0009FC8C
		protected override void OnStartQuest()
		{
			TextObject textObject = new TextObject(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"ReportTo}据{",
				DialogConstants.QuestGiverWithTitle,
				"}所说，{",
				DialogConstants.QuestReportToWithTitle,
				"}对你青眼有加，此次特意派遣信使过来，召你前去他帐下听命。"
			}), null);
			textObject.SetTextVariable(DialogConstants.QuestGiverWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver));
			TextObject textObject2 = new TextObject("{=" + this.TextObjectLocalizationPrefix + "QuestReportToProgress}谒见主公", null);
			this.questReportLog = base.AddDiscreteLog(textObject, textObject2, 0, 1, null, false);
			base.OnStartQuest();
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x000A1B34 File Offset: 0x0009FD34
		protected override void OnCompleteWithSuccess()
		{
			this.questReportLog.UpdateCurrentProgress(1);
			this.RelationshipChangeWithQuestGiver = 3;
			base.RelationshipChangeWithQuestReportTo = 10;
			this.PlayerPromotedToDuDu();
			GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, (int)(base.ArmyOPToBePromotedTo.Level * 3200U), false);
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.Finish(true);
			}
			base.OnCompleteWithSuccess();
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x000A1BA0 File Offset: 0x0009FDA0
		private void PlayerPromotedToDuDu()
		{
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
			TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, base.QuestReportTo, base.QuestReportTo.PartyBelongedTo.Party.LeaderHero.Clan.Kingdom.ToString(), base.ArmyOPToBePromotedTo, OfficialPositionPromoteReason.MERIT, true);
			TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(null, true);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x000A1C1C File Offset: 0x0009FE1C
		protected override void SealQuest(TKQuestStates questState, TKQuestSeal seal)
		{
			this.PlayerPromotedToDuDu();
			bool flag = questState == TKQuestStates.TimedOut && seal == TKQuestSeal.Succeed;
			if (flag)
			{
				base.AddLog(new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"SealTimedOut00}虽然超过了约定的抵达时间，但{",
					DialogConstants.QuestReportToWithTitle,
					"}认为你将才难得，封你为{",
					DialogConstants.PromoteToOP,
					"}。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo)).SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name), false);
			}
			base.SealQuest(questState, seal);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x000A1CC7 File Offset: 0x0009FEC7
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x000A1CCA File Offset: 0x0009FECA
		protected override void SetDialogs()
		{
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x000A1CD0 File Offset: 0x0009FED0
		public override void FillInQuestIntroDialog(DialogFlow questsIntroduceDialogFlow)
		{
			questsIntroduceDialogFlow.NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc00}近日{",
				DialogConstants.QuestReportToWithTitle,
				"}传来书信，说是对你颇感兴趣，想要召你前去他帐下效力。"
			}), null, null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "Npc01}你自在本督帐下效命以来，操练士卒，率队退敌，著实是我身边一大臂助。", null, null).NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc02}只是既然{",
				DialogConstants.QuestReportToOnlyTitle,
				"}特意着人召见，定然是要重用于你..."
			}), null, null).NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc03}汝可速速回营帐准备行囊，召集部下，随你觐见{",
				DialogConstants.QuestReportToWithTitle,
				"}。切不可误时而反被治罪！"
			}), null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "Player00}属下遵命！", null).Consequence(delegate()
			{
				TextObject textObject = new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestIntro}{",
					DialogConstants.QuestGiverWithTitle,
					"}召你前去商议要事，请速速前往。"
				}), null);
				textObject.SetTextVariable(DialogConstants.QuestGiverWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver));
				TextObject textObject2 = new TextObject("{=" + this.TextObjectLocalizationPrefix + "QuestProgress}拜见都督", null);
				this.questIntroLog = base.AddDiscreteLog(textObject, textObject2, 0, 1, null, false);
				this.questIntroLog.UpdateCurrentProgress(1);
			});
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x000A1DD9 File Offset: 0x0009FFD9
		public override void SetupQuestIntroTextVariableConversationOnCondition()
		{
			base.SetupQuestIntroTextVariableConversationOnCondition();
			MBTextManager.SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo), false);
			MBTextManager.SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x000A1E14 File Offset: 0x000A0014
		public override void FillInQuestReportDialog(DialogFlow questsReportDialogFlow)
		{
			questsReportDialogFlow.NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"ReportNpc00}我听军中司马报告过了...你就是{",
				DialogConstants.QuestGiverWithTitle,
				"}麾下的{",
				DialogConstants.PlayerNameWithOP,
				"}？"
			}), null, null).Condition(delegate()
			{
				TKHighAuthorityQuestBase questReporting = Campaign.Current.TKHighAuthorityIssueManager().QuestReporting;
				return questReporting == this;
			}).PlayerLine("启稟主公，正是在下！", null).BeginNpcOptions().NpcOption("嗯...此次召尔前来听命，所给时限十分充裕，尔为何今日才到？", () => base.TKQuestState == TKQuestStates.TimedOut, null, null).PlayerLine("望主公恕罪！", null).NpcLine("也罢...此次召你前来，本意是想要奏封尔为{" + DialogConstants.PromoteToOP + "}，并另有各项赏赐。", null, null).NpcLine("只是阁下身为军中士官，却故意延误时辰。如果不加以惩戒，恐军心将难以羁縻。", null, null).PlayerLine("惭愧！听后主公发落！", null).NpcLine("很好！{" + DialogConstants.PlayerNameWithOP + "}听令！", null, null).PlayerLine("（抱拳）", null).NpcLine("现今多方势力逐鹿南北。倘若我等想要统合乱局，则少不了像阁下一样能征善战的军中豪杰以为助力！故而，我封尔为{" + DialogConstants.PromoteToOP + "}。", null, null).NpcLine("然而，此次尔延误召令时辰，有违军规，故而罚没此次所有封赏钱粮，可有异议？", null, null).PlayerLine("主公治军严明，属下没有异议！", null).NpcLine("好！可即刻点齐亲随人马，安顿营盘，随时听令！", null, null).PlayerLine("多谢主公！属下告退！", null).Consequence(delegate()
			{
				this.SealQuest(TKQuestStates.TimedOut, TKQuestSeal.Succeed);
				bool flag = PlayerEncounter.Current != null;
				if (flag)
				{
					PlayerEncounter.Finish(true);
				}
			}).CloseDialog().NpcOption("好！这次听从征召，长途跋涉，辛苦了！", () => base.TKQuestState == TKQuestStates.Ongoing, null, null).PlayerLine("听后主公差遣！", null).NpcLine("很好！阁下在{" + DialogConstants.QuestGiverWithTitle + "}军中的事迹我多有耳闻，今日一见，确实当得起豪杰二字！", null, null).NpcLine(string.Concat(new string[]
			{
				"我等若要戕伐乱贼，像阁下这样的军中骁锐则必不可少！今日，我拜阁下为{",
				DialogConstants.PromoteToOP,
				"}，赐钱{",
				DialogConstants.MoneyReward,
				"}{GOLD_ICON}！命：即刻点齐亲随人马，安顿营盘，操练士卒，以待后用！"
			}), null, null).PlayerLine("多谢主公！末将告退！", null).Consequence(delegate()
			{
				base.CompleteQuestWithSuccess();
				this.SealQuest(TKQuestStates.Completed, TKQuestSeal.Succeed);
				bool flag = PlayerEncounter.Current != null;
				if (flag)
				{
					PlayerEncounter.Finish(true);
				}
			}).CloseDialog();
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x000A2004 File Offset: 0x000A0204
		public override void SetupQuestReportTextVariableConversationOnCondition()
		{
			base.SetupQuestReportTextVariableConversationOnCondition();
			MBTextManager.SetTextVariable(DialogConstants.QuestGiverWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver), false);
			MBTextManager.SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
			MBTextManager.SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name, false);
			MBTextManager.SetTextVariable(DialogConstants.MoneyReward, base.ArmyOPToBePromotedTo.Level * 3200U);
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x000A207C File Offset: 0x000A027C
		protected override void HourlyTick()
		{
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x000A2080 File Offset: 0x000A0280
		protected override string TextObjectLocalizationPrefix
		{
			get
			{
				return "XiaoWeiToGeneral1_";
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x000A2098 File Offset: 0x000A0298
		protected override TextObject SuccessQuestLogText
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestSucceed}拜见了{",
					DialogConstants.QuestReportToWithTitle,
					"}，被拜为【{",
					DialogConstants.PromoteToOP,
					"}】。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo)).SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name);
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x000A2120 File Offset: 0x000A0320
		protected override TextObject QuestTimeoutLog
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestTimeOut}未能在约定时间内至{",
					DialogConstants.QuestReportToWithTitle,
					"}处报到。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x000A2184 File Offset: 0x000A0384
		public override TextObject ReportToHeroTakenPrisonerReminder
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"ReportToHeroTakenPrisonerReminder}{",
					DialogConstants.QuestReportToWithTitle,
					"}所率军队大败，已经身陷囹圄。看来前往主公帐下报到一事只得推迟半月了。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x000A21E8 File Offset: 0x000A03E8
		public override TextObject ReportToHeroPrisonerReleasedReminder
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"ReportToHeroPrisonerReleasedReminder}传令官来报：{",
					DialogConstants.QuestReportToWithTitle,
					"}现已脱困，回到治所。待歇息准顿完毕，便可接受觐见。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			}
		}

		// Token: 0x0400078F RID: 1935
		[SaveableField(1)]
		private JournalLog questIntroLog;

		// Token: 0x04000790 RID: 1936
		[SaveableField(2)]
		private JournalLog questReportLog;
	}
}
