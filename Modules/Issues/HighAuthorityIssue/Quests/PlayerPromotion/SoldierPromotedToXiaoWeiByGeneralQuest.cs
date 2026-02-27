using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Issues.Rewards;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion
{
	// Token: 0x02000200 RID: 512
	public class SoldierPromotedToXiaoWeiByGeneralQuest : PlayerPromotionQuestBase
	{
		// Token: 0x06001085 RID: 4229 RVA: 0x000A02A7 File Offset: 0x0009E4A7
		public SoldierPromotedToXiaoWeiByGeneralQuest(string questId, Hero questGiver, Hero questReportTo, OfficialPosition promoteToOP, CampaignTime questDueTime, int rewardGold) : base(questId, questGiver, questReportTo, promoteToOP, questDueTime, rewardGold)
		{
			base.InitializeQuestOnCreation();
			base.PromotionType = PromotionType.SoliderToXiaoWei_ByGeneral;
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x000A02CC File Offset: 0x0009E4CC
		public override TextObject Title
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"Title}{",
					DialogConstants.QuestReportToOnlyTitle,
					"}召見"
				}), null).SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo));
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x000A0328 File Offset: 0x0009E528
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000A032B File Offset: 0x0009E52B
		public override void StartTKQuest()
		{
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
			base.StartTKQuest();
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x000A034C File Offset: 0x0009E54C
		protected override void OnStartQuest()
		{
			TextObject textObject = new TextObject(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"QuestIntro}{",
				DialogConstants.QuestGiverWithTitle,
				"}告知你，{",
				DialogConstants.QuestReportToWithTitle,
				"}已多次听闻了你在戰場上的事跡，對你頗感興趣，近日派遣信使，專門召你前去聽命。"
			}), null).SetTextVariable(DialogConstants.QuestGiverWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver)).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			TextObject textObject2 = new TextObject(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"QuestProgress}謁見{",
				DialogConstants.QuestReportToWithTitle,
				"}"
			}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			this.playerReportToPromoteQuestCompletorLog = base.AddDiscreteLog(textObject, textObject2, 0, 1, null, false);
			base.OnStartQuest();
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x000A0438 File Offset: 0x0009E638
		protected override void OnTimedOut()
		{
			this.RelationshipChangeWithQuestGiver = -3;
			base.RelationshipChangeWithQuestReportTo = -6;
			base.OnTimedOut();
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x000A0454 File Offset: 0x0009E654
		protected override void OnCompleteWithSuccess()
		{
			this.playerReportToPromoteQuestCompletorLog.UpdateCurrentProgress(1);
			this.RelationshipChangeWithQuestGiver = 3;
			base.RelationshipChangeWithQuestReportTo = 6;
			this.PlayerAcceptedByNewParty();
			base.OnCompleteWithSuccess();
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x000A0484 File Offset: 0x0009E684
		private void PlayerAcceptedByNewParty()
		{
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
			TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty = base.QuestReportTo.PartyBelongedTo.Party;
			TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(base.QuestReportTo.PartyBelongedTo.Party, true);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000A0578 File Offset: 0x0009E778
		private void PlayerBackToCurrentParty()
		{
			TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty = base.QuestGiver.PartyBelongedTo.Party;
			TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(base.QuestGiver.PartyBelongedTo.Party, true);
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x000A05C8 File Offset: 0x0009E7C8
		protected override void SealQuest(TKQuestStates questState, TKQuestSeal seal)
		{
			bool flag = questState == TKQuestStates.TimedOut && seal == TKQuestSeal.Succeed;
			if (flag)
			{
				this.PlayerAcceptedByNewParty();
				base.AddLog(new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"SealTimedOut00}雖然超過了約定的抵達時間，但{",
					DialogConstants.QuestReportToWithTitle,
					"}並不以為忤。你被{",
					DialogConstants.QuestReportToOnlyTitle,
					"}留在帳下聽命，且被拔擢为【{",
					DialogConstants.PromoteToOP,
					"}】。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo)).SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo)).SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name), false);
			}
			else
			{
				bool flag2 = questState == TKQuestStates.Canceled && seal == TKQuestSeal.Succeed;
				if (flag2)
				{
					this.PlayerBackToCurrentParty();
					base.AddLog(new TextObject(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussResult00}你最終決定留在{",
						DialogConstants.QuestDiscussWithWithTitle,
						"}身邊，繼續輔佐之。"
					}), null).SetTextVariable(DialogConstants.QuestDiscussWithWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver)), false);
				}
			}
			base.SealQuest(questState, seal);
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x000A070D File Offset: 0x0009E90D
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x000A0710 File Offset: 0x0009E910
		protected override void SetDialogs()
		{
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x000A0714 File Offset: 0x0009E914
		public override void FillInQuestIntroDialog(DialogFlow questsIntroduceDialogFlow)
		{
			questsIntroduceDialogFlow.NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc00}近日{",
				DialogConstants.QuestReportToWithTitle,
				"}傳來軍令，其中提及召你前去帐下效力一事。"
			}), null, null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "Npc01}你自入本將所部以來，在战场上得表现，我都看在眼里...老实说，像你這樣作戰勇猛果決的勁卒，本將著實喜愛。", null, null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "Npc02}...", null, null).NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc03}只是既然{",
				DialogConstants.QuestReportToOnlyTitle,
				"}特意提及此事，定然是要重用於你。我等戰場廝殺，所求不過名利，此番大好前程，汝勿要錯失！"
			}), null, null).NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"Npc04}可速速回營帳整備，召集部下，随你觐见{",
				DialogConstants.QuestReportToOnlyTitle,
				"}。切不可誤時而反被治罪！"
			}), null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "Player00}屬下遵命！", null);
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x000A0828 File Offset: 0x0009EA28
		public override void SetupQuestIntroTextVariableConversationOnCondition()
		{
			base.SetupQuestIntroTextVariableConversationOnCondition();
			MBTextManager.SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo), false);
			MBTextManager.SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x000A0860 File Offset: 0x0009EA60
		public override void FillInQuestReportDialog(DialogFlow questsReportDialogFlow)
		{
			questsReportDialogFlow.NpcLine(string.Concat(new string[]
			{
				"{=",
				this.TextObjectLocalizationPrefix,
				"ReportNpc00}哦？閣下就是{",
				DialogConstants.QuestGiverWithTitle,
				"}麾下的驍勇之士{",
				DialogConstants.PlayerName,
				"}？"
			}), null, null).Condition(delegate()
			{
				TKHighAuthorityQuestBase questReporting = Campaign.Current.TKHighAuthorityIssueManager().QuestReporting;
				return questReporting == this;
			}).PlayerLine("回將軍，正是在下！", null).BeginNpcOptions().NpcOption("嗯...數日前即召你前來，為何今日才到？！", () => base.TKQuestState == TKQuestStates.TimedOut, null, null).PlayerLine(string.Concat(new string[]
			{
				"{",
				DialogConstants.QuestReportToOnlyTitle,
				"}恕罪！小人在行進途中偶遇敵軍，數日周旋，方得率小隊全身而退！因此延誤時辰，望{",
				DialogConstants.QuestReportToOnlyTitle,
				"}恕罪！"
			}), null).NpcLine("原來如此！目下戰事日頻，已經開始有小股敵軍滲透入我們疆域。閣下能夠率隊周旋而不至有失，著實是如{" + DialogConstants.QuestGiverWithTitle + "}文書裡所述的【善戰】！", null, null).PlayerLine("{" + DialogConstants.QuestReportToOnlyTitle + "}謬讚。", null).NpcLine(string.Concat(new string[]
			{
				"很好！我拔擢爾為【{",
				DialogConstants.PromoteToOP,
				"}】，賜錢{",
				DialogConstants.MoneyReward,
				"}{GOLD_ICON}！命：即刻點齊親隨人馬，安頓營盤，隨時聽令！"
			}), null, null).PlayerLine("是！屬下告退！", null).Consequence(delegate()
			{
				this.SealQuest(TKQuestStates.TimedOut, TKQuestSeal.Succeed);
				bool flag = PlayerEncounter.Current != null;
				if (flag)
				{
					PlayerEncounter.Finish(true);
				}
			}).CloseDialog().NpcOption("好！这次聽從征召，長途跋涉，辛苦了！", () => base.TKQuestState == TKQuestStates.Ongoing, null, null).PlayerLine("聽後{" + DialogConstants.QuestReportToOnlyTitle + "}差遣！", null).NpcLine(string.Concat(new string[]
			{
				"很好！我命爾為【{",
				DialogConstants.PromoteToOP,
				"}】，賜錢{",
				DialogConstants.MoneyReward,
				"}{GOLD_ICON}！命：即刻點齊親隨人馬，安頓營盤，隨時聽令！"
			}), null, null).PlayerLine("是！屬下告退！", null).Consequence(delegate()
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

		// Token: 0x06001094 RID: 4244 RVA: 0x000A0A4C File Offset: 0x0009EC4C
		public override void SetupQuestReportTextVariableConversationOnCondition()
		{
			base.SetupQuestReportTextVariableConversationOnCondition();
			MBTextManager.SetTextVariable(DialogConstants.QuestGiverWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver), false);
			MBTextManager.SetTextVariable(DialogConstants.PlayerName, Hero.MainHero.EncyclopediaLinkWithName, false);
			MBTextManager.SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
			MBTextManager.SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name, false);
			MBTextManager.SetTextVariable(DialogConstants.MoneyReward, base.ArmyOPToBePromotedTo.Level * 3200U);
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x000A0ADC File Offset: 0x0009ECDC
		public override bool TryToGenerateDiscussionDialogWithHero(Hero discussWithHero, DialogFlow dialogFlow = null)
		{
			bool flag = discussWithHero == base.QuestGiver && base.TKQuestState == TKQuestStates.TimedOut && !TKFlagHelper.IsFlaggedWith(this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_0);
			bool result;
			if (flag)
			{
				bool flag2 = dialogFlow != null;
				if (flag2)
				{
					dialogFlow.NpcLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussNpc00}哦？差你去往{",
						DialogConstants.QuestReportToOnlyTitle,
						"}處報到已多有時日...莫非你目下竟然還未前去？！"
					}), null, null).Condition(delegate()
					{
						TKHighAuthorityQuestBase questDiscussing = Campaign.Current.TKHighAuthorityIssueManager().QuestDiscussing;
						return questDiscussing == this;
					}).BeginPlayerOptions().PlayerOption(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussPlayer00}稟{",
						DialogConstants.QuestDiscussWithOnlyTitle,
						"}，確實如此...途中多有耽擱，現在欲去往{",
						DialogConstants.QuestReportToOnlyTitle,
						"}處，又恐見罪，故而向{",
						DialogConstants.QuestDiscussWithOnlyTitle,
						"}請教該如何行事。"
					}), null).NpcLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussNpc01}唔...此事並非太過要緊，{",
						DialogConstants.QuestReportToOnlyTitle,
						"}素來愛才，想必也不會因為你初次晚至而怪罪於你。"
					}), null, null).NpcLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussNpc02}這樣...我稍後修書一封，著令兵報與{",
						DialogConstants.QuestReportToOnlyTitle,
						"}，陳明你未能如約而至的原委。你且寬心去往{",
						DialogConstants.QuestReportToOnlyTitle,
						"}帳下報到。"
					}), null, null).PlayerLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussPlayer01}多謝{",
						DialogConstants.QuestDiscussWithOnlyTitle,
						"}！屬下這就動身！"
					}), null).Consequence(delegate()
					{
						TextObject textObject = new TextObject(string.Concat(new string[]
						{
							"{=",
							this.TextObjectLocalizationPrefix,
							"DiscussResult00}雖然已經超過約定報到的日期，但幸得{",
							DialogConstants.QuestDiscussWithWithTitle,
							"}修書一封，報與{",
							DialogConstants.QuestReportToWithTitle,
							"}，說明原委。現在可放心前往{",
							DialogConstants.QuestReportToOnlyTitle,
							"}處報到。"
						}), null);
						textObject.SetTextVariable(DialogConstants.QuestDiscussWithWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver));
						textObject.SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
						textObject.SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo));
						base.AddLog(textObject, false);
						TKFlagHelper.ApplyFlag(ref this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_0);
						bool flag5 = PlayerEncounter.Current != null;
						if (flag5)
						{
							PlayerEncounter.Finish(true);
						}
					}).CloseDialog().PlayerOption(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussPlayer10}稟{",
						DialogConstants.QuestDiscussWithOnlyTitle,
						"}，確實如此..."
					}), null).NpcLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussNpc11}究竟有何緣由？可速速道來。否則...恐怕我也難以在{",
						DialogConstants.QuestReportToOnlyTitle,
						"}面前為汝開脫！"
					}), null, null).PlayerLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussPlayer11}（抱拳）屬下還是想要在{",
						DialogConstants.QuestDiscussWithOnlyTitle,
						"}麾下效力！"
					}), null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "DiscussNpc12}...", null, null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "DiscussNpc13}... ...", null, null).NpcLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussNpc14}既如此，我當在下次提呈給{",
						DialogConstants.QuestReportToOnlyTitle,
						"}的軍報中說明此事，你且放心在軍中效力。"
					}), null, null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "DiscussNpc15}雖如此，萬不可因此而心生怠惰，汝可明白？", null, null).PlayerLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"DiscussPlayer12}（抱拳）謝{",
						DialogConstants.QuestDiscussWithOnlyTitle,
						"}！"
					}), null).NpcLine("{=" + this.TextObjectLocalizationPrefix + "DiscussNpc16}好...你且退下吧，我會囑咐軍需官重新安排營帳與供給。", null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "DiscussPlayer13}（抱拳）是！", null).Consequence(delegate()
					{
						TKFlagHelper.ApplyFlag(ref this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_0);
						TKQuestReward item = new TKQuestReward(JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet(), null, CampaignTime.HoursFromNow(6f), base.QuestGiver.PartyBelongedTo.Party, PartyOfficer.JunXuGuan, this);
						Campaign.Current.TKIssueManager().QuestRewardQueue.Enqueue(item);
						TKFlagHelper.ApplyFlag(ref this.questRewardFlag, 1UL);
						this.SealQuest(TKQuestStates.Canceled, TKQuestSeal.Succeed);
						bool flag5 = PlayerEncounter.Current != null;
						if (flag5)
						{
							PlayerEncounter.Finish(true);
						}
					}).CloseDialog().EndPlayerOptions();
				}
				result = true;
			}
			else
			{
				bool flag3 = discussWithHero == base.QuestGiver && base.TKQuestState == TKQuestStates.TimedOut && TKFlagHelper.IsFlaggedWith(this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_0) && !TKFlagHelper.IsFlaggedWith(this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_1);
				if (flag3)
				{
					bool flag4 = dialogFlow != null;
					if (flag4)
					{
						dialogFlow.NpcLine(string.Concat(new string[]
						{
							"{=",
							this.TextObjectLocalizationPrefix,
							"DiscussNpc10}哦？我此前已修書一封報與將軍，因此關於你未能在約定時間向{",
							DialogConstants.QuestReportToOnlyTitle,
							"}報到一事，已無需擔心責罰，你大可放心率部前去。"
						}), null, null).Condition(delegate()
						{
							TKHighAuthorityQuestBase questDiscussing = Campaign.Current.TKHighAuthorityIssueManager().QuestDiscussing;
							return questDiscussing == this;
						}).PlayerLine(string.Concat(new string[]
						{
							"{=",
							this.TextObjectLocalizationPrefix,
							"DiscussPlayer11}多謝{",
							DialogConstants.QuestDiscussWithOnlyTitle,
							"}！屬下這就動身！"
						}), null).Consequence(delegate()
						{
							TKFlagHelper.ApplyFlag(ref this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_1);
							bool flag5 = PlayerEncounter.Current != null;
							if (flag5)
							{
								PlayerEncounter.Finish(true);
							}
						}).CloseDialog();
					}
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x000A0F74 File Offset: 0x0009F174
		public override void SetupQuestDiscussTextVariableConversationOnCondition(Hero discussWithHero)
		{
			bool flag = discussWithHero == base.QuestGiver && base.TKQuestState == TKQuestStates.TimedOut && !TKFlagHelper.IsFlaggedWith(this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_0);
			if (flag)
			{
				MBTextManager.SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
				MBTextManager.SetTextVariable(DialogConstants.QuestDiscussWithOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestGiver), false);
			}
			else
			{
				bool flag2 = discussWithHero == base.QuestGiver && base.TKQuestState == TKQuestStates.TimedOut && TKFlagHelper.IsFlaggedWith(this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_0) && !TKFlagHelper.IsFlaggedWith(this.DiscussionFlag, SoldierPromotedToXiaoWeiByGeneralQuest.TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_1);
				if (flag2)
				{
					MBTextManager.SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
					MBTextManager.SetTextVariable(DialogConstants.QuestDiscussWithOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestGiver), false);
				}
			}
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x000A1050 File Offset: 0x0009F250
		public override bool TryToGenerateQuestRewardDialogWith(TKQuestReward reward, PartyOfficer partyOfficer, DialogFlow dialogFlow)
		{
			bool flag = partyOfficer == PartyOfficer.None || dialogFlow == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = partyOfficer == PartyOfficer.JunXuGuan && TKFlagHelper.IsFlaggedWith(this.questRewardFlag, 1UL);
				if (flag2)
				{
					dialogFlow.NpcLine("大人，將軍著我將近日我軍所得的一副上好甲胄交給您使用。", null, null).Condition(() => TKFlagHelper.IsFlaggedWith(this.questRewardFlag, 1UL)).PlayerLine("多謝特意跑一趟。（伸手觸摸甲胄）...", null).NpcLine("...\n大人以為如何？", null, null).PlayerLine("（抱拳）這真是一副上好的甲胄！請替我感謝將軍大人！", null).Consequence(delegate()
					{
						reward.GiverReward();
					}).NpcLine("定然仔細轉達。那麼，告辭了。", null, null).PlayerLine("請！", null).Consequence(delegate()
					{
						TKFlagHelper.RemoveFlag(ref this.questRewardFlag, 1UL);
						bool flag3 = PlayerEncounter.Current != null;
						if (flag3)
						{
							PlayerEncounter.Finish(true);
						}
					}).CloseDialog();
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x000A112B File Offset: 0x0009F32B
		protected override void HourlyTick()
		{
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x000A1130 File Offset: 0x0009F330
		protected override string TextObjectLocalizationPrefix
		{
			get
			{
				return "SoldierToXiaoWei_ByGeneral_";
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x000A1148 File Offset: 0x0009F348
		protected override TextObject SuccessQuestLogText
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestSucceed}拜見了{",
					DialogConstants.QuestReportToWithTitle,
					"}，被拔擢为【{",
					DialogConstants.PromoteToOP,
					"}】。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo)).SetTextVariable(DialogConstants.PromoteToOP, base.ArmyOPToBePromotedTo.Name);
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x000A11D0 File Offset: 0x0009F3D0
		protected override TextObject QuestTimeoutLog
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestTimeOut}未能在約定時間內至{",
					DialogConstants.QuestReportToWithTitle,
					"}處報到。究竟該回去{",
					DialogConstants.QuestGiverWithTitle,
					"}處稟報此事，還是繼續前往{",
					DialogConstants.QuestReportToOnlyTitle,
					"}處報到..."
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo)).SetTextVariable(DialogConstants.QuestGiverWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestGiver)).SetTextVariable(DialogConstants.QuestReportToOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo));
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x000A127C File Offset: 0x0009F47C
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
					"}所率軍隊大敗，以致自身被俘。\n看來前往投奔報效一事只得推遲約莫半月了。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x000A12E0 File Offset: 0x0009F4E0
		public override TextObject ReportToHeroPrisonerReleasedReminder
		{
			get
			{
				return new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"ReportToHeroPrisonerReleasedReminder}傳令官來報：{",
					DialogConstants.QuestReportToWithTitle,
					"}現已脫困，回到治所。\n待歇息准頓完畢，便可接受覲見。"
				}), null).SetTextVariable(DialogConstants.QuestReportToWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
			}
		}

		// Token: 0x0400078A RID: 1930
		[SaveableField(1)]
		private JournalLog playerReportToPromoteQuestCompletorLog;

		// Token: 0x0400078B RID: 1931
		[SaveableField(2)]
		private ulong questRewardFlag;

		// Token: 0x0400078C RID: 1932
		public static ulong TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_0 = 1UL;

		// Token: 0x0400078D RID: 1933
		public static ulong TIMEOUT_DISCUSS_WITH_QUEST_GIVER_PHASE_1 = 2UL;

		// Token: 0x02000399 RID: 921
		[Flags]
		private enum QuestReward : ulong
		{
			// Token: 0x04000D3B RID: 3387
			StayWithCurrentGeneral = 1UL
		}
	}
}
