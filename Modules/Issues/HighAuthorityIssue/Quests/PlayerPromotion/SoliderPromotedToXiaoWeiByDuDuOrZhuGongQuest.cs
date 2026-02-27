using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion
{
	// Token: 0x02000201 RID: 513
	public class SoliderPromotedToXiaoWeiByDuDuOrZhuGongQuest : PlayerPromotionQuestBase
	{
		// Token: 0x060010A9 RID: 4265 RVA: 0x000A15F2 File Offset: 0x0009F7F2
		public SoliderPromotedToXiaoWeiByDuDuOrZhuGongQuest(string questId, Hero questGiver, OfficialPosition promoteToOP, CampaignTime questDueTime, int rewardGold) : base(questId, questGiver, questGiver, promoteToOP, questDueTime, rewardGold)
		{
			base.InitializeQuestOnCreation();
			base.PromotionType = PromotionType.SoliderToXiaoWei_ByDuDuOrZhuGong;
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x000A1614 File Offset: 0x0009F814
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "Title}行伍升迁", null);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x000A1631 File Offset: 0x0009F831
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x000A1634 File Offset: 0x0009F834
		public override void StartTKQuest()
		{
			base.StartTKQuest();
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x000A1640 File Offset: 0x0009F840
		protected override void OnStartQuest()
		{
			TextObject textObject = new TextObject(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"QuestIntro}你自入{",
				DialogConstants.QuestReportToWithTitle,
				"}帐下效命以来，多有建功。故而{",
				DialogConstants.QuestReportToOnlyTitle,
				"}认为应该授予你更高的军中职务，并期待你之后的表现。"
			}), null);
			textObject.SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			textObject.SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo));
			TextObject textObject2 = new TextObject("{=" + this.TextObjectLocalizationPrefix + "QuestProgress}接受职务升迁", null);
			this.playerReportToPromoteQuestCompletorLog = base.AddDiscreteLog(textObject, textObject2, 0, 1, null, false);
			base.OnStartQuest();
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x000A16FC File Offset: 0x0009F8FC
		protected override void OnCompleteWithSuccess()
		{
			this.playerReportToPromoteQuestCompletorLog.UpdateCurrentProgress(1);
			bool flag = OfficialPositionUtilities.IsHeroZhuGong(base.QuestReportTo);
			if (flag)
			{
				TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
			}
			else
			{
				TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
			}
			TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, base.QuestReportTo, base.QuestReportTo.PartyBelongedTo.Party.LeaderHero.Clan.Kingdom.ToString(), base.ArmyOPToBePromotedTo, OfficialPositionPromoteReason.MERIT, true);
			GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, (int)(base.ArmyOPToBePromotedTo.Level * 3200U), false);
			base.OnCompleteWithSuccess();
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x000A17C2 File Offset: 0x0009F9C2
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x000A17C5 File Offset: 0x0009F9C5
		protected override void SetDialogs()
		{
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x000A17C8 File Offset: 0x0009F9C8
		public override void FillInQuestIntroDialog(DialogFlow questsIntroduceDialogFlow)
		{
			questsIntroduceDialogFlow.NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc00}{",
				DialogConstants.PlayerName,
				"}，自尔加入本将帐下以来，作战勇猛，多有头功！今日特意召见你，便是要亲自提拔尔为【{",
				DialogConstants.PromoteToOP,
				"}】！汝可愿意？"
			}), null, null).PlayerLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Player00}多谢{",
				DialogConstants.QuestReportToWithTitle,
				"}赏识，属下愿效死命！"
			}), null).NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc01}善！{",
				DialogConstants.PlayerName,
				"}听令！今授尔以【{",
				DialogConstants.PromoteToOP,
				"}】，赏钱{",
				DialogConstants.MoneyReward,
				"}{GOLD_ICON}！望日后操练士卒，率队先登，以长军威！"
			}), null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "Player01}诺！属下定然不负重托！", null).Consequence(delegate()
			{
				this.StartTKQuest();
				base.CompleteQuestWithSuccess();
				this.SealQuest(TKQuestStates.Completed, TKQuestSeal.Succeed);
			});
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x000A18E8 File Offset: 0x0009FAE8
		public override void SetupQuestIntroTextVariableConversationOnCondition()
		{
			base.SetupQuestIntroTextVariableConversationOnCondition();
			MBTextManager.SetTextVariable(DialogConstants.PlayerName, Hero.MainHero.EncyclopediaLinkWithName, false);
			MBTextManager.SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
			MBTextManager.SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name, false);
			MBTextManager.SetTextVariable(DialogConstants.MoneyReward, base.ArmyOPToBePromotedTo.Level * 3200U);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x000A195F File Offset: 0x0009FB5F
		public override void FillInQuestReportDialog(DialogFlow questsReportDialogFlow)
		{
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x000A1964 File Offset: 0x0009FB64
		protected override void HourlyTick()
		{
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x000A1968 File Offset: 0x0009FB68
		protected override string TextObjectLocalizationPrefix
		{
			get
			{
				return "SoldierToXiaoWei1_";
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x000A1980 File Offset: 0x0009FB80
		protected override TextObject SuccessQuestLogText
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestSucceed}被{",
					DialogConstants.QuestReportToWithTitle,
					"}拔擢为【{",
					DialogConstants.PromoteToOP,
					"}】。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo)).SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name);
			}
		}

		// Token: 0x0400078E RID: 1934
		[SaveableField(1)]
		private JournalLog playerReportToPromoteQuestCompletorLog;
	}
}
