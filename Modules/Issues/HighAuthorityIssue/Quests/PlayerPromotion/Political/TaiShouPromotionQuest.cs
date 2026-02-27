using System;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion.Political
{
	// Token: 0x02000204 RID: 516
	public class TaiShouPromotionQuest : PlayerPromotionQuestBase
	{
		// Token: 0x060010E3 RID: 4323 RVA: 0x000A27AB File Offset: 0x000A09AB
		public TaiShouPromotionQuest(string questId, Hero questGiver, CampaignTime questDueTime, int rewardGold, Settlement settlementToGrant) : base(questId, questGiver, questGiver, null, questDueTime, rewardGold)
		{
			this.settlementToGrant = settlementToGrant;
			base.PromotionType = PromotionType.TaiShou;
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x000A27CE File Offset: 0x000A09CE
		public Settlement SettlementToBeGranted
		{
			get
			{
				return this.settlementToGrant;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x000A27D6 File Offset: 0x000A09D6
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "Title}商议城池防务", null);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x000A27F3 File Offset: 0x000A09F3
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x000A27F8 File Offset: 0x000A09F8
		protected override void OnStartQuest()
		{
			Settlement settlement = this.settlementToGrant;
			bool flag = ((settlement != null) ? settlement.Town : null) == null;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				string str = "【太守晋升任务】启动失败：城池对象为null或无有效城镇，城池名称：";
				Settlement settlement2 = this.settlementToGrant;
				instance.Error(str + (((settlement2 != null) ? settlement2.Name.ToString() : null) ?? "未知"));
				this.SealQuest(TKQuestStates.Canceled, TKQuestSeal.Failed);
				this.OnCanceled();
			}
			else
			{
				try
				{
					this.settlementToGrant.Town.IsOwnerUnassigned = false;
					MBTextManager.SetTextVariable(DialogConstants.SettlementGrant, this.settlementToGrant.EncyclopediaLinkWithName, false);
					MBTextManager.SetTextVariable(DialogConstants.GeneralNameWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo), false);
					TextObject textObject = new TextObject(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"QuestIntro}我军新得{",
						DialogConstants.SettlementGrant,
						"}一城，主公召你前去商议该城防务。"
					}), null).SetTextVariable(DialogConstants.SettlementGrant, this.settlementToGrant.EncyclopediaLinkWithName);
					TextObject textObject2 = new TextObject(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"QuestProgress}谒见{",
						DialogConstants.GeneralNameWithTitle,
						"}"
					}), null).SetTextVariable(DialogConstants.GeneralNameWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(base.QuestReportTo));
					this.playerReportToPromoteQuestCompletorLog = base.AddDiscreteLog(textObject, textObject2, 0, 1, null, false);
					base.OnStartQuest();
					TKLog.Instance.Debug(string.Format("【太守晋升任务】启动成功，目标城池：{0}", this.settlementToGrant.Name));
				}
				catch (Exception ex)
				{
					ILogger instance2 = TKLog.Instance;
					string format = "【太守晋升任务】初始化异常：{0}，目标城池：{1}";
					object arg = ex;
					Settlement settlement3 = this.settlementToGrant;
					instance2.Error(string.Format(format, arg, ((settlement3 != null) ? settlement3.Name.ToString() : null) ?? "未知"));
					this.SealQuest(TKQuestStates.Canceled, TKQuestSeal.Failed);
					this.OnCanceled();
				}
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x000A29F0 File Offset: 0x000A0BF0
		public override void OnCanceled()
		{
			try
			{
				base.AddLog(this.QuestCanceledLog, false);
				this.SealQuest(TKQuestStates.Canceled, TKQuestSeal.Failed);
				base.OnCanceled();
				ILogger instance = TKLog.Instance;
				string str = "【太守晋升任务】已取消，目标城池：";
				Settlement settlement = this.settlementToGrant;
				instance.Debug(str + (((settlement != null) ? settlement.Name.ToString() : null) ?? "未知"));
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("【太守晋升任务】取消处理异常：{0}", arg));
			}
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x000A2A80 File Offset: 0x000A0C80
		protected override void OnTimedOut()
		{
			try
			{
				Settlement settlement = this.settlementToGrant;
				bool flag = ((settlement != null) ? settlement.Town : null) != null;
				if (flag)
				{
					this.settlementToGrant.Town.IsOwnerUnassigned = true;
				}
				this.RelationshipChangeWithQuestGiver = -5;
				base.RelationshipChangeWithQuestReportTo = -8;
				base.OnTimedOut();
				ILogger instance = TKLog.Instance;
				string str = "【太守晋升任务】已超时，目标城池：";
				Settlement settlement2 = this.settlementToGrant;
				instance.Debug(str + (((settlement2 != null) ? settlement2.Name.ToString() : null) ?? "未知") + "，玩家与主公关系-5");
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("【太守晋升任务】超时处理异常：{0}", arg));
			}
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000A2B40 File Offset: 0x000A0D40
		public override void OnFailed()
		{
			try
			{
				JournalLog journalLog = this.playerReportToPromoteQuestCompletorLog;
				if (journalLog != null)
				{
					journalLog.UpdateCurrentProgress(1);
				}
				this.RelationshipChangeWithQuestGiver = -5;
				base.RelationshipChangeWithQuestReportTo = -8;
				bool flag = PlayerEncounter.Current != null;
				if (flag)
				{
					PlayerEncounter.Finish(true);
				}
				base.OnFailed();
				ILogger instance = TKLog.Instance;
				string str = "【太守晋升任务】失败，目标城池：";
				Settlement settlement = this.settlementToGrant;
				instance.Debug(str + (((settlement != null) ? settlement.Name.ToString() : null) ?? "未知") + "，玩家与主公关系-5");
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("【太守晋升任务】失败处理异常：{0}", arg));
			}
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x000A2BF8 File Offset: 0x000A0DF8
		protected override void OnCompleteWithSuccess()
		{
			Settlement settlement = this.settlementToGrant;
			bool flag = ((settlement != null) ? settlement.Town : null) == null || Hero.MainHero == null || base.QuestGiver == null || TKCampaign.Current == null || TKCampaign.Current.OfficialPositionSystem == null;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				string str = "【太守晋升任务】完成失败：核心对象为空，城池：";
				Settlement settlement2 = this.settlementToGrant;
				instance.Error(str + (((settlement2 != null) ? settlement2.Name.ToString() : null) ?? "未知"));
				this.SealQuest(TKQuestStates.Failed, TKQuestSeal.Failed);
				this.OnFailed();
			}
			else
			{
				try
				{
					OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_taishou");
					bool flag2 = officialPositionByID == null;
					if (flag2)
					{
						TKLog.Instance.Error("【太守晋升任务】完成失败：未找到太守官职配置，ID：sg_op_taishou");
						this.SealQuest(TKQuestStates.Failed, TKQuestSeal.Failed);
						this.OnFailed();
					}
					else
					{
						this.RelationshipChangeWithQuestGiver = 8;
						base.RelationshipChangeWithQuestReportTo = 8;
						JournalLog journalLog = this.playerReportToPromoteQuestCompletorLog;
						if (journalLog != null)
						{
							journalLog.UpdateCurrentProgress(1);
						}
						TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, base.QuestGiver, base.QuestGiver.Clan.Kingdom.ToString(), officialPositionByID, OfficialPositionPromoteReason.ASSESSMENT, true);
						OfficialPositionPoliticalBehavior officialPositionPoliticalBehavior = Campaign.Current.PoliticalOPComponent();
						if (officialPositionPoliticalBehavior != null)
						{
							officialPositionPoliticalBehavior.TryEntitleTaiShouForSettlement(Hero.MainHero, this.settlementToGrant);
						}
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
						bool flag3 = heroActiveOfficialPosition != null;
						if (flag3)
						{
							heroActiveOfficialPosition.SetHeroPoliticalOP(officialPositionByID);
						}
						else
						{
							TKLog.Instance.Debug(string.Format("【太守晋升任务】玩家无有效官职记录，已跳过官职更新，玩家：{0}", Hero.MainHero.Name));
						}
						ChangeOwnerOfSettlementAction.ApplyByDefault(Hero.MainHero, this.settlementToGrant);
						bool flag4 = PlayerEncounter.Current != null;
						if (flag4)
						{
							PlayerEncounter.Finish(true);
						}
						base.OnCompleteWithSuccess();
						InformationManager.DisplayMessage(new InformationMessage(string.Format("恭喜！你已被任命为{0}太守！", this.settlementToGrant.Name)));
						TKLog.Instance.Debug(string.Format("【太守晋升任务】成功完成：玩家{0}已就任{1}太守，主公：{2}", Hero.MainHero.Name, this.settlementToGrant.Name, base.QuestGiver.Name));
					}
				}
				catch (Exception ex)
				{
					ILogger instance2 = TKLog.Instance;
					string format = "【太守晋升任务】成功完成环节异常：{0}，城池：{1}";
					object arg = ex;
					Settlement settlement3 = this.settlementToGrant;
					instance2.Error(string.Format(format, arg, ((settlement3 != null) ? settlement3.Name.ToString() : null) ?? "未知"));
					this.SealQuest(TKQuestStates.Failed, TKQuestSeal.Failed);
					this.OnFailed();
				}
			}
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x000A2E88 File Offset: 0x000A1088
		public override void FillInQuestIntroDialog(DialogFlow questsIntroduceDialogFlow)
		{
			bool flag = this.settlementToGrant == null;
			if (flag)
			{
				TKLog.Instance.Error("【太守晋升任务】构建对话失败：城池对象为null");
			}
			else
			{
				try
				{
					questsIntroduceDialogFlow.BeginNpcOptions().NpcOption("将军如何今日乃至！前番我军新得{" + DialogConstants.SettlementGrant + "}一城，本欲将之交由将军镇守！怎奈敌军重聚军势，猛攻数日，城池已被敌军夺回矣！", delegate()
					{
						Clan ownerClan = this.settlementToGrant.OwnerClan;
						return ((ownerClan != null) ? ownerClan.Kingdom : null) != Hero.MainHero.Clan.Kingdom;
					}, null, null).PlayerLine("末将失职，有违主公厚望！", null).NpcLine("此事就此作罢，将军日后切不可拖延军令，贻误军机！", null, null).PlayerLine("是！罪臣告退！", null).Consequence(delegate()
					{
						this.SealQuest(TKQuestStates.Failed, TKQuestSeal.Failed);
						base.CompleteQuestWithFail(null);
					}).CloseDialog().NpcOption(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"Npc00}{PLAYER.LINK}将军，我军近日新得{",
						DialogConstants.SettlementGrant,
						"}一城，此地民心未附，更兼周遭敌人依旧虎视眈眈，意图重新夺回该座城池。目下正值战况胶著之际，且此城地处要冲，断不可有失！"
					}), delegate()
					{
						Clan ownerClan = this.settlementToGrant.OwnerClan;
						return ((ownerClan != null) ? ownerClan.Kingdom : null) == Hero.MainHero.Clan.Kingdom;
					}, null, null).NpcLine("我欲以汝为太守，为我军镇守此地，你可愿意？", null, null).PlayerLine("{=" + this.TextObjectLocalizationPrefix + "Player00}多谢主公信任，末将纵是肝脑涂地，也为我军镇守此地！", null).NpcLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"Npc01}善！{PLAYER.LINK}将军听令！{",
						DialogConstants.SettlementGrant,
						"}地处要冲，乃是我等制约{",
						DialogConstants.SingleEnemyForce,
						"}之要害，故此地防务不可稍迟！今授尔以{",
						DialogConstants.SettlementGrant,
						"}太守一职，为我军屏障。将军可星夜赶往此地，招募部众，操练士卒。所需钱粮军械，自有供应。务必要替我军守得此城！倘若有失，必然重罚！"
					}), null, null).PlayerLine(string.Concat(new string[]
					{
						"{=",
						this.TextObjectLocalizationPrefix,
						"Player01}诺！微臣这就集结部众，倍道兼程，赶往{",
						DialogConstants.SettlementGrant,
						"}！"
					}), null).NpcLine("去吧！", null, null).Consequence(delegate()
					{
						this.SealQuest(TKQuestStates.Completed, TKQuestSeal.Succeed);
						base.CompleteQuestWithSuccess();
					}).CloseDialog().EndNpcOptions();
				}
				catch (Exception arg)
				{
					TKLog.Instance.Error(string.Format("【太守晋升任务】构建对话流程异常：{0}", arg));
				}
			}
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x000A3088 File Offset: 0x000A1288
		public override void SetupQuestIntroTextVariableConversationOnCondition()
		{
			try
			{
				base.SetupQuestIntroTextVariableConversationOnCondition();
				bool flag = this.settlementToGrant != null;
				if (flag)
				{
					MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionUtilities.GetHeroSGTitle(base.QuestReportTo), false);
					MBTextManager.SetTextVariable(DialogConstants.SettlementGrant, this.settlementToGrant.EncyclopediaLinkWithName, false);
				}
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("【太守晋升任务】初始化对话变量异常：{0}", arg));
			}
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x000A310C File Offset: 0x000A130C
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x000A310F File Offset: 0x000A130F
		protected override void SetDialogs()
		{
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x000A3112 File Offset: 0x000A1312
		public override void FillInQuestReportDialog(DialogFlow questsReportDialogFlow)
		{
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x000A3115 File Offset: 0x000A1315
		public override void SetupQuestReportTextVariableConversationOnCondition()
		{
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x000A3118 File Offset: 0x000A1318
		protected override void HourlyTick()
		{
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x000A311B File Offset: 0x000A131B
		protected override string TextObjectLocalizationPrefix
		{
			get
			{
				return "TaiShouQuest_";
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x000A3124 File Offset: 0x000A1324
		protected override TextObject SuccessQuestLogText
		{
			get
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPosition officialPosition;
				if (tkcampaign == null)
				{
					officialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetOfficialPositionByID("sg_op_taishou") : null);
				}
				OfficialPosition officialPosition2 = officialPosition;
				TextObject textObject = new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestSuccess}主公授你{",
					DialogConstants.SettlementGrant,
					"}太守一职，望你镇守该城。"
				}), null);
				string settlementGrant = DialogConstants.SettlementGrant;
				Settlement settlement = this.settlementToGrant;
				TextObject textObject2 = textObject.SetTextVariable(settlementGrant, ((settlement != null) ? settlement.EncyclopediaLinkWithName.ToString() : null) ?? "未知城池");
				bool flag = officialPosition2 != null;
				if (flag)
				{
					textObject2.SetTextVariable(DialogConstants.PromoteToOP, officialPosition2.Name);
				}
				return textObject2;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x000A31DC File Offset: 0x000A13DC
		protected override TextObject QuestTimeoutLog
		{
			get
			{
				TextObject textObject = new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestTimeout}{",
					DialogConstants.SettlementGrant,
					"}的防务已商议完毕。你因复命过晚，贻误军机，而见罪于主公。"
				}), null);
				string settlementGrant = DialogConstants.SettlementGrant;
				Settlement settlement = this.settlementToGrant;
				return textObject.SetTextVariable(settlementGrant, ((settlement != null) ? settlement.EncyclopediaLinkWithName.ToString() : null) ?? "未知城池");
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x000A3250 File Offset: 0x000A1450
		protected override TextObject QuestFailedLog
		{
			get
			{
				TextObject textObject = new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestFailed}{",
					DialogConstants.SettlementGrant,
					"}已被敌军重新夺取，你因复命过晚，贻误军机，而见罪于主公。"
				}), null);
				string settlementGrant = DialogConstants.SettlementGrant;
				Settlement settlement = this.settlementToGrant;
				return textObject.SetTextVariable(settlementGrant, ((settlement != null) ? settlement.EncyclopediaLinkWithName.ToString() : null) ?? "未知城池");
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x000A32C4 File Offset: 0x000A14C4
		protected override TextObject QuestCanceledLog
		{
			get
			{
				TextObject textObject = new TextObject(string.Concat(new string[]
				{
					"{=",
					this.TextObjectLocalizationPrefix,
					"QuestCanceled}{",
					DialogConstants.SettlementGrant,
					"}已被敌军重新夺取，商议城池防务一事已无意义。"
				}), null);
				string settlementGrant = DialogConstants.SettlementGrant;
				Settlement settlement = this.settlementToGrant;
				return textObject.SetTextVariable(settlementGrant, ((settlement != null) ? settlement.EncyclopediaLinkWithName.ToString() : null) ?? "未知城池");
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x000A3335 File Offset: 0x000A1535
		public override TextObject ReportToHeroTakenPrisonerReminder
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "ReportToHeroTakenPrisonerReminder}主公如今身陷囹圄。\n看来在主公脱困之前，商议新得城池防务一事，只得推迟了。", null);
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x000A3352 File Offset: 0x000A1552
		public override TextObject ReportToHeroPrisonerReleasedReminder
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "ReportToHeroPrisonerReleasedReminder}传令官来报：主公現已脫困，回到治所。\n待歇息准顿完毕，便可接见将军，商议城池防务一事。", null);
			}
		}

		// Token: 0x04000792 RID: 1938
		[SaveableField(1)]
		private JournalLog playerReportToPromoteQuestCompletorLog;

		// Token: 0x04000793 RID: 1939
		[SaveableField(2)]
		private Settlement settlementToGrant;
	}
}
