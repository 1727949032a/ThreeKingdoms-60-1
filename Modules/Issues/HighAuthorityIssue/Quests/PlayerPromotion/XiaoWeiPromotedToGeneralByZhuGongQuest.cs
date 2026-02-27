using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion
{
	// Token: 0x02000203 RID: 515
	public class XiaoWeiPromotedToGeneralByZhuGongQuest : PlayerPromotionQuestBase
	{
		// Token: 0x060010D3 RID: 4307 RVA: 0x000A238D File Offset: 0x000A058D
		public XiaoWeiPromotedToGeneralByZhuGongQuest(string questId, Hero questGiver, OfficialPosition promoteToOP, CampaignTime questDueTime, int rewardGold) : base(questId, questGiver, questGiver, promoteToOP, questDueTime, rewardGold)
		{
			base.InitializeQuestOnCreation();
			base.PromotionType = PromotionType.XiaoWeiToGeneral_ByZhuGong;
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x000A23B0 File Offset: 0x000A05B0
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "Title}受封將軍", null);
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x000A23CD File Offset: 0x000A05CD
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x000A23D0 File Offset: 0x000A05D0
		public override void StartTKQuest()
		{
			base.StartTKQuest();
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x000A23DC File Offset: 0x000A05DC
		protected override void OnStartQuest()
		{
			TextObject textObject = new TextObject(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"QuestIntro}你在主公帐下效力日久，更兼在战场上多次鼓振士气，力战败敌，主公开始对你青眼有加，意欲正式封赏你为【{",
				DialogConstants.PromoteToOP,
				"}】"
			}), null);
			textObject.SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name);
			TextObject textObject2 = new TextObject(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"QuestProgress}被主公封为【{",
				DialogConstants.PromoteToOP,
				"}】"
			}), null);
			textObject2.SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name);
			this.playerReportToPromoteQuestCompletorLog = base.AddDiscreteLog(textObject, textObject2, 0, 1, null, false);
			base.OnStartQuest();
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x000A24A8 File Offset: 0x000A06A8
		protected override void OnCompleteWithSuccess()
		{
			this.playerReportToPromoteQuestCompletorLog.UpdateCurrentProgress(1);
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
			TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, base.QuestGiver, base.QuestGiver.PartyBelongedTo.Party.LeaderHero.Clan.Kingdom.ToString(), base.ArmyOPToBePromotedTo, OfficialPositionPromoteReason.MERIT, true);
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.Finish(true);
			}
			base.OnCompleteWithSuccess();
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x000A2539 File Offset: 0x000A0739
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x000A253C File Offset: 0x000A073C
		protected override void SetDialogs()
		{
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x000A2540 File Offset: 0x000A0740
		public override void FillInQuestIntroDialog(DialogFlow questsIntroduceDialogFlow)
		{
			questsIntroduceDialogFlow.NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc00}{",
				DialogConstants.PlayerName,
				"}，自尔加入我军已有一段时日了。以一介轻卒的身份，跻身行伍，屡立战功而能于中军大帐敬陪末座的人，实在是少之又少..."
			}), null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "Player00}诚如主公所说，昔日与小人一同入伍而今尚存者，实在屈指可数...", null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "Npc01}正是如此...昔闻：“十五从军征 八十始得归”。\n天下大乱，已有数年，军阀混战，未有稍减...", null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "Player01}（点头致意）", null).Consequence(delegate()
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				HashSet<OfficialPosition> hashSet = TKCampaign.Current.OfficialPositionSystem.GetAllPossibleUpmostMilitaryOPs(heroActiveOfficialPosition.Merit, heroActiveMilitaryOP);
				hashSet = (from op in hashSet
				where op.IsMilitaryOP() && op.IsHighLevelMilitaryOP()
				select op).ToHashSet<OfficialPosition>();
				bool flag = hashSet.Count > 0;
				if (flag)
				{
					base.ArmyOPToBePromotedTo = (from op in hashSet
					orderby op.Level
					select op).First<OfficialPosition>();
					MBTextManager.SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name, false);
				}
			}).NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc02}{ThreeKingdomsTextObjectConstants.PlayerName}听令！今我已上表天子，奏封尔为{",
				DialogConstants.PromoteToOP,
				"}。自今以后，命汝招募勇士，砺兵磨甲，独立设军，随我共安天下，以慰圣心！"
			}), null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "Player02}多谢主公厚恩，末将遵命！", null).Consequence(delegate()
			{
				this.StartTKQuest();
				base.CompleteQuestWithSuccess();
				this.SealQuest(TKQuestStates.Completed, TKQuestSeal.Succeed);
			});
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x000A2655 File Offset: 0x000A0855
		public override void SetupQuestIntroTextVariableConversationOnCondition()
		{
			base.SetupQuestIntroTextVariableConversationOnCondition();
			MBTextManager.SetTextVariable(DialogConstants.PlayerName, Hero.MainHero.EncyclopediaLinkWithName, false);
			MBTextManager.SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name, false);
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x000A268C File Offset: 0x000A088C
		public override void FillInQuestReportDialog(DialogFlow questsReportDialogFlow)
		{
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x000A2691 File Offset: 0x000A0891
		protected override void HourlyTick()
		{
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x000A2694 File Offset: 0x000A0894
		protected override string TextObjectLocalizationPrefix
		{
			get
			{
				return "XiaoWeiToGeneral0_";
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x000A26AC File Offset: 0x000A08AC
		protected override TextObject SuccessQuestLogText
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04000791 RID: 1937
		[SaveableField(1)]
		private JournalLog playerReportToPromoteQuestCompletorLog;
	}
}
