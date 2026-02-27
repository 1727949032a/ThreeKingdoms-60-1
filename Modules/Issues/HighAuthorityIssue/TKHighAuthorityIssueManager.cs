using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue
{
	// Token: 0x020001F9 RID: 505
	public class TKHighAuthorityIssueManager : CampaignBehaviorBase
	{
		// Token: 0x06001030 RID: 4144 RVA: 0x0009E0D2 File Offset: 0x0009C2D2
		public TKHighAuthorityIssueManager()
		{
			this.activeHighAuthorityIssues = new Dictionary<Hero, List<TKHighAuthorityQuestBase>>();
			this.HighAuthorityIssues = Extensions.GetReadOnlyDictionary<Hero, List<TKHighAuthorityQuestBase>>(this.activeHighAuthorityIssues);
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0009E104 File Offset: 0x0009C304
		public override void RegisterEvents()
		{
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.ConversationEnded.AddNonSerializedListener(this, new Action<IEnumerable<CharacterObject>>(this.OnConversationEnded));
			CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0009E172 File Offset: 0x0009C372
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, List<TKHighAuthorityQuestBase>>>("quests", ref this.activeHighAuthorityIssues);
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0009E187 File Offset: 0x0009C387
		private void OnGameLoadFinished()
		{
			this.HighAuthorityIssues = Extensions.GetReadOnlyDictionary<Hero, List<TKHighAuthorityQuestBase>>(this.activeHighAuthorityIssues);
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x0009E19B File Offset: 0x0009C39B
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogs(campaignGameStarter);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0009E1A6 File Offset: 0x0009C3A6
		private void AddDialogs(CampaignGameStarter starter)
		{
			this.PrepareHighAuthorityIssueIntroDialogs(starter);
			this.PrepareHighAuthorityIssueReportDialogs(starter);
			this.PrepareHighAuthorityIssueDiscussDialogs(starter);
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0009E1C4 File Offset: 0x0009C3C4
		private void PrepareHighAuthorityIssueIntroDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("high_authority_quests_intro", "hero_main_options", "high_authority_quests_prologue", string.Concat(new string[]
			{
				"{=",
				TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
				"ReportToGeneral}拜见{",
				DialogConstants.NpcTitle,
				"}！{",
				DialogConstants.NpcTitle,
				"}有要事召我？"
			}), delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = heroObject == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = OfficialPositionUtilities.IsHeroGeneral(heroObject);
					if (flag2)
					{
						MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_GENERAL, false);
					}
					else
					{
						bool flag3 = OfficialPositionUtilities.IsHeroDuDu(heroObject);
						if (flag3)
						{
							MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_DUDU, false);
						}
						else
						{
							bool flag4 = OfficialPositionUtilities.IsHeroZhuGong(heroObject);
							if (flag4)
							{
								MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_ZHUGONG, false);
							}
						}
					}
					bool flag5 = !this.HighAuthorityIssues.ContainsKey(heroObject);
					if (flag5)
					{
						result = false;
					}
					else
					{
						result = ((from quest in this.HighAuthorityIssues[heroObject]
						where !quest.IsQuestIntroDialogTriggered
						select quest).ToList<TKHighAuthorityQuestBase>().Count > 0);
					}
				}
				return result;
			}, delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				List<TKHighAuthorityQuestBase> talkingHerosQuests = (from quest in this.HighAuthorityIssues[heroObject]
				where !quest.IsQuestIntroDialogTriggered
				select quest).ToList<TKHighAuthorityQuestBase>();
				bool flag = talkingHerosQuests.Count > 3;
				if (flag)
				{
					talkingHerosQuests = talkingHerosQuests.Take(3).ToList<TKHighAuthorityQuestBase>();
				}
				this.QuestsAssignDialogFlow = DialogFlow.CreateDialogFlow("start_high_authority_quests_intro", 100);
				for (int i = 0; i < talkingHerosQuests.Count; i++)
				{
					TKHighAuthorityQuestBase highAuthorityQuest = talkingHerosQuests[i];
					switch (i)
					{
					case 0:
						this.QuestsAssignDialogFlow.NpcLine(TKHighAuthorityIssueManager.FirstQuestIntro, null, null).Condition(delegate()
						{
							highAuthorityQuest.SetupQuestIntroTextVariableConversationOnCondition();
							return true;
						});
						break;
					case 1:
						this.QuestsAssignDialogFlow.NpcLine(TKHighAuthorityIssueManager.SecondQuestIntro, null, null).Condition(delegate()
						{
							highAuthorityQuest.SetupQuestIntroTextVariableConversationOnCondition();
							return true;
						});
						break;
					case 2:
						this.QuestsAssignDialogFlow.NpcLine(TKHighAuthorityIssueManager.ThirdQuestIntro, null, null).Condition(delegate()
						{
							highAuthorityQuest.SetupQuestIntroTextVariableConversationOnCondition();
							return true;
						});
						break;
					}
					highAuthorityQuest.FillInQuestIntroDialog(this.QuestsAssignDialogFlow);
				}
				this.QuestsAssignDialogFlow.NpcLine(TKHighAuthorityIssueManager.NpcConsolidateQuestsVariation[TKHighAuthorityIssueManager.Random.Next(0, TKHighAuthorityIssueManager.NpcConsolidateQuestsVariation.Length)], null, null).Condition(delegate()
				{
					MBTextManager.SetTextVariable(DialogConstants.TotalCount, OfficialPositionUtilities.NumToChinese(talkingHerosQuests.Count), false);
					return true;
				}).PlayerLine(TKHighAuthorityIssueManager.PlayerAcceptQuestVariation[TKHighAuthorityIssueManager.Random.Next(0, TKHighAuthorityIssueManager.PlayerAcceptQuestVariation.Length)], null).Consequence(delegate()
				{
					(from quest in talkingHerosQuests
					where quest.TKQuestState == TKQuestStates.NotStarted
					select quest).ToList<TKHighAuthorityQuestBase>().ForEach(delegate(TKHighAuthorityQuestBase quest)
					{
						quest.StartTKQuest();
					});
					talkingHerosQuests.ForEach(delegate(TKHighAuthorityQuestBase quest)
					{
						quest.IsQuestIntroDialogTriggered = true;
					});
					bool flag2 = PlayerEncounter.Current != null;
					if (flag2)
					{
						PlayerEncounter.Finish(true);
					}
					GameMenu.ExitToLast();
				}).CloseDialog();
				Campaign.Current.ConversationManager.AddDialogFlow(this.QuestsAssignDialogFlow, this);
			}, 100, null, null);
			starter.AddDialogLineWithVariation("high_authority_quests_intro_npc00", "high_authority_quests_prologue", "high_authority_quests_intro_npc00", null, null, 100, "", "", "", "", null).Variation(new object[]
			{
				"{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "StartAssign_Variation0}眼下正有几件紧急事务，你来得正好，且听军令！",
				"DefaultTag",
				1
			}).Variation(new object[]
			{
				"{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "StartAssign_Variation1}不必多礼。此次召你前来，乃是有要事相托，你且仔细听好。",
				"FriendlyRelationshipTag",
				1
			});
			starter.AddPlayerLine("high_authority_quests_intro_player00", "high_authority_quests_intro_npc00", "start_high_authority_quests_intro", string.Concat(new string[]
			{
				"{=",
				TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
				"PlayerAccept0}{",
				DialogConstants.NpcTitle,
				"}请讲！"
			}), null, null, 100, null, null);
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0009E32C File Offset: 0x0009C52C
		private void PrepareHighAuthorityIssueReportDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("high_authority_quests_report", "hero_main_options", "start_high_authority_quests_report", string.Concat(new string[]
			{
				"{=",
				TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
				"ReportToGeneral}禀{",
				DialogConstants.NpcTitle,
				"}，属下{",
				DialogConstants.PlayerNameWithOP,
				"}，有军务求见！"
			}), delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = heroObject == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = OfficialPositionUtilities.IsHeroGeneral(heroObject);
					if (flag2)
					{
						MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_GENERAL, false);
					}
					else
					{
						bool flag3 = OfficialPositionUtilities.IsHeroDuDu(heroObject);
						if (flag3)
						{
							MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_DUDU, false);
						}
						else
						{
							bool flag4 = OfficialPositionUtilities.IsHeroZhuGong(heroObject);
							if (flag4)
							{
								MBTextManager.SetTextVariable(DialogConstants.NpcTitle, OfficialPositionConstants.SG_ZHUGONG, false);
							}
						}
					}
					HashSet<TKHighAuthorityQuestBase> hashSet = new HashSet<TKHighAuthorityQuestBase>();
					foreach (List<TKHighAuthorityQuestBase> list in this.HighAuthorityIssues.Values)
					{
						foreach (TKHighAuthorityQuestBase tkhighAuthorityQuestBase in list)
						{
							bool flag5 = tkhighAuthorityQuestBase.QuestReportTo == heroObject && tkhighAuthorityQuestBase.IsQuestIntroDialogTriggered && tkhighAuthorityQuestBase.TKQuestState > TKQuestStates.NotStarted;
							if (flag5)
							{
								hashSet.Add(tkhighAuthorityQuestBase);
							}
						}
					}
					bool flag6 = hashSet.Count > 0;
					if (flag6)
					{
						ConversationSentence.SetObjectsToRepeatOver(hashSet.ToList<TKHighAuthorityQuestBase>(), 5);
						MBTextManager.SetTextVariable(DialogConstants.PlayerNameWithOP, OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(Hero.MainHero), false);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}, null, 100, null, null);
			starter.AddDialogLine("start_high_authority_quests_report_npc00", "start_high_authority_quests_report", "high_authority_quests_report_player_options", "{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "StartReport_Npc00_Variation0}不必拘谨，你且细细道来。", null, null, 100, null);
			starter.AddRepeatablePlayerLine("high_authority_quests_report_player_options", "high_authority_quests_report_player_options", "high_authority_quests_report_start", "是關於【{" + DialogConstants.QuestTitle + "}】一事...", "{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "ReportIssue_OtherOption}其他事务...", "start_high_authority_quests_report", delegate()
			{
				TKHighAuthorityQuestBase tkhighAuthorityQuestBase = ConversationSentence.CurrentProcessedRepeatObject as TKHighAuthorityQuestBase;
				bool flag = tkhighAuthorityQuestBase == null || tkhighAuthorityQuestBase.QuestReportTo == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					MBTextManager.SetTextVariable(DialogConstants.QuestTitle, tkhighAuthorityQuestBase.Title, false);
					DialogFlow dialogFlow = DialogFlow.CreateDialogFlow("high_authority_quests_report_start", 100);
					tkhighAuthorityQuestBase.FillInQuestReportDialog(dialogFlow);
					Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow, this);
					result = true;
				}
				return result;
			}, delegate()
			{
				TKHighAuthorityQuestBase questReporting = ConversationSentence.CurrentProcessedRepeatObject as TKHighAuthorityQuestBase;
				this.QuestReporting = questReporting;
				this.QuestReporting.SetupQuestReportTextVariableConversationOnCondition();
			}, 100, null);
			starter.AddPlayerLine("high_authority_quests_report_cancel", "high_authority_quests_report_player_options", "lord_start", "目下并無重要進展，容屬下稍後稟報。", null, null, 100, null, null);
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x0009E454 File Offset: 0x0009C654
		private void PrepareHighAuthorityIssueDiscussDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("high_authority_quests_discuss", "hero_main_options", "start_high_authority_quests_discuss", string.Concat(new string[]
			{
				"{=",
				TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
				"DiscussWithGeneral}禀{",
				DialogConstants.QuestDiscussWithOnlyTitle,
				"}，属下有军务想要商議！"
			}), delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				bool flag = heroObject == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					HashSet<TKHighAuthorityQuestBase> hashSet = new HashSet<TKHighAuthorityQuestBase>();
					foreach (List<TKHighAuthorityQuestBase> list in this.HighAuthorityIssues.Values)
					{
						foreach (TKHighAuthorityQuestBase tkhighAuthorityQuestBase in list)
						{
							bool flag2 = tkhighAuthorityQuestBase.TryToGenerateDiscussionDialogWithHero(heroObject, null);
							if (flag2)
							{
								hashSet.Add(tkhighAuthorityQuestBase);
							}
						}
					}
					bool flag3 = hashSet.Count > 0;
					if (flag3)
					{
						ConversationSentence.SetObjectsToRepeatOver(hashSet.ToList<TKHighAuthorityQuestBase>(), 5);
						MBTextManager.SetTextVariable(DialogConstants.QuestDiscussWithOnlyTitle, OfficialPositionUtilities.GetHeroSGTitle(heroObject), false);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}, null, 100, null, null);
			starter.AddDialogLine("start_high_authority_quests_discuss_npc00", "start_high_authority_quests_discuss", "high_authority_quests_discuss_player_options", "{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "StartDiscuss_Npc00_Variation0}哦？可細細稟報。", null, null, 100, null);
			starter.AddRepeatablePlayerLine("high_authority_quests_discuss_player_options", "high_authority_quests_discuss_player_options", "high_authority_quests_discuss_start", "是關於【{" + DialogConstants.QuestTitle + "}】一事...", "{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "DiscussIssue_OtherOption}其他事务...", "start_high_authority_quests_discuss", delegate()
			{
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				TKHighAuthorityQuestBase tkhighAuthorityQuestBase = ConversationSentence.CurrentProcessedRepeatObject as TKHighAuthorityQuestBase;
				bool flag = tkhighAuthorityQuestBase == null || tkhighAuthorityQuestBase.QuestReportTo == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					MBTextManager.SetTextVariable(DialogConstants.QuestTitle, tkhighAuthorityQuestBase.Title, false);
					DialogFlow dialogFlow = DialogFlow.CreateDialogFlow("high_authority_quests_discuss_start", 100);
					bool flag2 = tkhighAuthorityQuestBase.TryToGenerateDiscussionDialogWithHero(heroObject, dialogFlow);
					if (flag2)
					{
						Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow, this);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}, delegate()
			{
				TKHighAuthorityQuestBase questDiscussing = ConversationSentence.CurrentProcessedRepeatObject as TKHighAuthorityQuestBase;
				Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
				this.QuestDiscussing = questDiscussing;
				this.QuestDiscussing.SetupQuestDiscussTextVariableConversationOnCondition(heroObject);
			}, 100, null);
			starter.AddPlayerLine("high_authority_quests_discuss_cancel", "high_authority_quests_discuss_player_options", "lord_start", "目下并無重要進展，容屬下稍後稟報。", null, null, 100, null, null);
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x0009E56A File Offset: 0x0009C76A
		public void OnConversationEnded(IEnumerable<CharacterObject> characterTalkedTo)
		{
			Campaign.Current.ConversationManager.RemoveRelatedLines(this);
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0009E580 File Offset: 0x0009C780
		private void OnQuestCompleted(QuestBase questBase, QuestBase.QuestCompleteDetails questCompleteDetails)
		{
			StackTrace stackTrace = new StackTrace(true);
			TKLog.Instance.Debug("TKHighAuthorityIssueManager|OnQuestCompleted StackTrace: " + stackTrace.ToString());
			bool flag = questBase.GetType().IsSubclassOf(typeof(TKHighAuthorityQuestBase)) || questBase.GetType() == typeof(TKHighAuthorityQuestBase);
			if (flag)
			{
				TKHighAuthorityQuestBase tkhighAuthorityQuestBase = questBase as TKHighAuthorityQuestBase;
				bool flag2 = !tkhighAuthorityQuestBase.IsQuestResultSettled;
				if (flag2)
				{
					switch (questCompleteDetails)
					{
					case 1:
					case 3:
					case 4:
					case 5:
					{
						ChangeRelationAction.ApplyPlayerRelation(tkhighAuthorityQuestBase.QuestGiver, tkhighAuthorityQuestBase.RelationshipChangeWithQuestGiver, true, true);
						bool flag3 = tkhighAuthorityQuestBase.QuestGiver != tkhighAuthorityQuestBase.QuestReportTo;
						if (flag3)
						{
							ChangeRelationAction.ApplyPlayerRelation(tkhighAuthorityQuestBase.QuestReportTo, tkhighAuthorityQuestBase.RelationshipChangeWithQuestReportTo, true, true);
						}
						GainRenownAction.Apply(Hero.MainHero, tkhighAuthorityQuestBase.RenownReward, false);
						GainKingdomInfluenceAction.ApplyForDefault(Hero.MainHero, tkhighAuthorityQuestBase.InfluenceReward);
						break;
					}
					}
					tkhighAuthorityQuestBase.IsQuestResultSettled = true;
				}
				bool flag4 = tkhighAuthorityQuestBase.Seal > TKQuestSeal.Nil;
				if (flag4)
				{
					this.TryUnregisterTKQuest(tkhighAuthorityQuestBase);
				}
			}
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x0009E6B0 File Offset: 0x0009C8B0
		public bool TryRegisterTKQuest(TKHighAuthorityQuestBase quest)
		{
			bool flag = ((quest != null) ? quest.QuestGiver : null) == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = !this.activeHighAuthorityIssues.ContainsKey(quest.QuestGiver);
				if (flag2)
				{
					this.activeHighAuthorityIssues[quest.QuestGiver] = new List<TKHighAuthorityQuestBase>();
				}
				bool flag3 = !this.IsDuplicateQuest(quest);
				if (flag3)
				{
					this.activeHighAuthorityIssues[quest.QuestGiver].Add(quest);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x0009E738 File Offset: 0x0009C938
		private bool IsDuplicateQuest(TKHighAuthorityQuestBase quest)
		{
			bool flag = quest == null || quest.QuestGiver == null;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = !this.activeHighAuthorityIssues.ContainsKey(quest.QuestGiver);
				if (flag2)
				{
					result = false;
				}
				else
				{
					foreach (TKHighAuthorityQuestBase tkhighAuthorityQuestBase in this.activeHighAuthorityIssues[quest.QuestGiver])
					{
						bool flag3 = tkhighAuthorityQuestBase.Equals(quest);
						if (flag3)
						{
							return true;
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x0009E7E0 File Offset: 0x0009C9E0
		public bool TryUnregisterTKQuest(TKHighAuthorityQuestBase quest)
		{
			bool flag = quest == null || quest.QuestGiver == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = quest.Seal == TKQuestSeal.Nil;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = !this.activeHighAuthorityIssues.ContainsKey(quest.QuestGiver);
					if (flag3)
					{
						result = false;
					}
					else
					{
						bool flag4 = this.activeHighAuthorityIssues[quest.QuestGiver].Remove(quest);
						if (flag4)
						{
							this.questSealed.Invoke(quest);
							result = true;
						}
						else
						{
							result = false;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0009E868 File Offset: 0x0009CA68
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x0009E870 File Offset: 0x0009CA70
		public TKHighAuthorityQuestBase QuestReporting { get; private set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x0009E879 File Offset: 0x0009CA79
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x0009E881 File Offset: 0x0009CA81
		public TKHighAuthorityQuestBase QuestDiscussing { get; private set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0009E88A File Offset: 0x0009CA8A
		public static IMbEvent<TKHighAuthorityQuestBase> QuestSealed
		{
			get
			{
				return Campaign.Current.TKHighAuthorityIssueManager().questSealed;
			}
		}

		// Token: 0x04000769 RID: 1897
		public MBReadOnlyDictionary<Hero, List<TKHighAuthorityQuestBase>> HighAuthorityIssues;

		// Token: 0x0400076C RID: 1900
		[SaveableField(1)]
		private Dictionary<Hero, List<TKHighAuthorityQuestBase>> activeHighAuthorityIssues;

		// Token: 0x0400076D RID: 1901
		private static readonly string TextObjectLocalizationPrefix = "TK_HAIM_";

		// Token: 0x0400076E RID: 1902
		private static readonly TextObject NewOrderTitle = new TextObject("{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "SummoningTitle}軍令", null);

		// Token: 0x0400076F RID: 1903
		private static readonly TextObject NewOrderBody = new TextObject(string.Concat(new string[]
		{
			"{=",
			TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
			"SummoningBody}{",
			DialogConstants.NpcTitle,
			"}有召，可速至營盤聽令。"
		}), null);

		// Token: 0x04000770 RID: 1904
		private static readonly TextObject NewOrderAffirmative = new TextObject("{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "SummoningAffirmative}諾", null);

		// Token: 0x04000771 RID: 1905
		private static readonly TextObject PlayerReportToGeneralBySummoning = new TextObject(string.Concat(new string[]
		{
			"{=",
			TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
			"ReportToGeneral}稟{",
			DialogConstants.NpcTitle,
			"}，【{",
			DialogConstants.PlayerOP,
			"}】{",
			DialogConstants.PlayerName,
			"}，求見！ "
		}), null);

		// Token: 0x04000772 RID: 1906
		private DialogFlow QuestsAssignDialogFlow;

		// Token: 0x04000773 RID: 1907
		private static TextObject FirstQuestIntro = new TextObject(string.Concat(new string[]
		{
			"{=",
			TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
			"1stQuestIntro}很好！\n\n这第一件事嘛，就是【{",
			DialogConstants.QuestTitle,
			"}】一事。"
		}), null);

		// Token: 0x04000774 RID: 1908
		private static TextObject SecondQuestIntro = new TextObject(string.Concat(new string[]
		{
			"{=",
			TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
			"2ndQuestIntro}好！第二件军务则是关于【{",
			DialogConstants.QuestTitle,
			"}】一事。"
		}), null);

		// Token: 0x04000775 RID: 1909
		private static TextObject ThirdQuestIntro = new TextObject(string.Concat(new string[]
		{
			"{=",
			TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
			"3rdQuestIntro}还有最后一件要事，是关于【{",
			DialogConstants.QuestTitle,
			"}】一事。"
		}), null);

		// Token: 0x04000776 RID: 1910
		private static TextObject[] NpcConsolidateQuestsVariation = new TextObject[]
		{
			new TextObject(string.Concat(new string[]
			{
				"{=",
				TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
				"EndIntroduce0}此次召你前来，特意交付这{",
				DialogConstants.TotalCount,
				"}件要事，切记速速行动！"
			}), null)
		};

		// Token: 0x04000777 RID: 1911
		private static TextObject[] PlayerAcceptQuestVariation = new TextObject[]
		{
			new TextObject("{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "Accept0}属下领命！", null),
			new TextObject("{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "Accept1}遵命！", null),
			new TextObject("{=" + TKHighAuthorityIssueManager.TextObjectLocalizationPrefix + "Accept2}领命！", null),
			new TextObject(string.Concat(new string[]
			{
				"{=",
				TKHighAuthorityIssueManager.TextObjectLocalizationPrefix,
				"Accept3}请{",
				DialogConstants.NpcTitle,
				"}放心，属下定然不负所托！"
			}), null)
		};

		// Token: 0x04000778 RID: 1912
		private static Random Random = new Random(DateTime.UtcNow.Millisecond);

		// Token: 0x04000779 RID: 1913
		private readonly MbEvent<TKHighAuthorityQuestBase> questSealed = new MbEvent<TKHighAuthorityQuestBase>();
	}
}
