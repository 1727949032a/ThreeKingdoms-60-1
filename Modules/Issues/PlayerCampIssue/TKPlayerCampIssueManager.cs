using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Issues.PlayerCampIssue
{
	// Token: 0x020001F4 RID: 500
	public class TKPlayerCampIssueManager : CampaignBehaviorBase
	{
		// Token: 0x06000FEF RID: 4079 RVA: 0x0009BB7A File Offset: 0x00099D7A
		public TKPlayerCampIssueManager()
		{
			this.availablePlayerCampIssues = new Dictionary<PartyOfficer, List<TKPlayerCampQuestBase>>();
			this.ongoingPlayerCampIssues = new Dictionary<PartyOfficer, List<TKPlayerCampQuestBase>>();
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0009BB9A File Offset: 0x00099D9A
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunchedEvent));
			CampaignEvents.OnQuarterDailyPartyTick.AddNonSerializedListener(this, new Action<MobileParty>(this.OnQuarterDailyPartyTick));
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0009BBCD File Offset: 0x00099DCD
		private void OnAfterSessionLaunchedEvent(CampaignGameStarter campaignGameStarter)
		{
			this.AddQuestMenuItems(campaignGameStarter);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0009BBD8 File Offset: 0x00099DD8
		private void AddQuestMenuItems(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddPlayerLine("op_junxuguan_ask_for_quest_option", "op_junxuguan_camp_option", "op_junxuguan_ask_for_quest_option", "可有军需事务需要帮手？", null, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_confirm_quest_exist", "op_junxuguan_ask_for_quest_option", "op_junxuguan_confirm_quest_exist", "{JUNXUGUAN_NEW_QUEST_INTRO}", delegate()
			{
				bool flag = this.queryingNewQuest != null;
				if (flag)
				{
					MBTextManager.SetTextVariable("JUNXUGUAN_NEW_QUEST_INTRO", "如何？可还有余力帮衬一二？", false);
					Campaign.Current.ConversationManager.RemoveRelatedLines(this.queryingNewQuest);
					this.queryingNewQuest = null;
				}
				else
				{
					MBTextManager.SetTextVariable("JUNXUGUAN_NEW_QUEST_INTRO", "来得正好。最近确实有些许事务需要人手，不如你来帮衬一二？", false);
				}
				bool flag2 = !this.availablePlayerCampIssues.ContainsKey(PartyOfficer.JunXuGuan);
				bool result;
				if (flag2)
				{
					result = false;
				}
				else
				{
					List<TKPlayerCampQuestBase> list = (from quest in this.availablePlayerCampIssues[PartyOfficer.JunXuGuan]
					where quest.TKQuestState == TKQuestStates.NotStarted
					select quest).ToList<TKPlayerCampQuestBase>();
					bool flag3 = list.Count > 0;
					if (flag3)
					{
						ConversationSentence.SetObjectsToRepeatOver(list, 5);
						result = true;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_quest_not_exist", "op_junxuguan_ask_for_quest_option", "op_junxuguan_camp_option", "近日军中粮草衣甲充足，没什么紧急事务。", delegate()
			{
				bool flag = !this.availablePlayerCampIssues.ContainsKey(PartyOfficer.JunXuGuan);
				bool result;
				if (flag)
				{
					result = true;
				}
				else
				{
					List<TKPlayerCampQuestBase> list = (from quest in this.availablePlayerCampIssues[PartyOfficer.JunXuGuan]
					where quest.TKQuestState == TKQuestStates.NotStarted
					select quest).ToList<TKPlayerCampQuestBase>();
					bool flag2 = list.Count <= 0;
					result = flag2;
				}
				return result;
			}, null, 200, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_junxuguan_available_quest_options", "op_junxuguan_confirm_quest_exist", "op_junxuguan_player_choose_quest", "{" + DialogConstants.QuestTitle + "}", "{=xxxxxx}其余事务...", "op_junxuguan_ask_for_quest_option", delegate()
			{
				TKPlayerCampQuestBase tkplayerCampQuestBase = ConversationSentence.SelectedRepeatObject as TKPlayerCampQuestBase;
				MBTextManager.SetTextVariable(DialogConstants.QuestTitle, tkplayerCampQuestBase.Title, false);
				return true;
			}, delegate()
			{
				TKPlayerCampQuestBase tkplayerCampQuestBase = ConversationSentence.SelectedRepeatObject as TKPlayerCampQuestBase;
				this.queryingNewQuest = tkplayerCampQuestBase;
				tkplayerCampQuestBase.FillInQuestIntroDialog("op_junxuguan_player_choose_quest");
			}, 100, null);
			campaignGameStarter.AddPlayerLine("op_junxuguan_available_quest_exit", "op_junxuguan_confirm_quest_exist", "start", "容我再做打算。", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("op_junxuguan_discuss_quest", "op_junxuguan_camp_option", "op_junxuguan_discuss_quest", "关于前番交予我的任务...", delegate()
			{
				bool flag = !this.ongoingPlayerCampIssues.ContainsKey(PartyOfficer.JunXuGuan);
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = this.ongoingPlayerCampIssues[PartyOfficer.JunXuGuan].Count <= 0;
					result = !flag2;
				}
				return result;
			}, null, 200, null, null);
			campaignGameStarter.AddDialogLine("op_junxuguan_quest_discuss_option", "op_junxuguan_discuss_quest", "op_junxuguan_discuss_quest_option", "{JUNXUGUAN_QUEST_DISCUSS_INTRO}", delegate()
			{
				ConversationSentence.SetObjectsToRepeatOver(this.ongoingPlayerCampIssues[PartyOfficer.JunXuGuan], 5);
				bool flag = this.discussingQuest != null;
				if (flag)
				{
					MBTextManager.SetTextVariable("JUNXUGUAN_QUEST_DISCUSS_INTRO", "那么，还有其他任务需要汇报的吗？", false);
					Campaign.Current.ConversationManager.RemoveRelatedLines(this.discussingQuest);
					this.discussingQuest = null;
				}
				else
				{
					MBTextManager.SetTextVariable("JUNXUGUAN_QUEST_DISCUSS_INTRO", "哦？足下是指的哪一项事务？", false);
				}
				return true;
			}, null, 200, null);
			campaignGameStarter.AddRepeatablePlayerLine("op_junxuguan_list_discuss_quest_option", "op_junxuguan_discuss_quest_option", "op_junxuguan_player_choose_discuss_quest", "{" + DialogConstants.QuestTitle + "}", "{=xxxxxx}其余事务...", "op_junxuguan_ask_for_quest_option", delegate()
			{
				TKPlayerCampQuestBase tkplayerCampQuestBase = ConversationSentence.SelectedRepeatObject as TKPlayerCampQuestBase;
				MBTextManager.SetTextVariable(DialogConstants.QuestTitle, tkplayerCampQuestBase.Title, false);
				return true;
			}, delegate()
			{
				TKPlayerCampQuestBase tkplayerCampQuestBase = ConversationSentence.SelectedRepeatObject as TKPlayerCampQuestBase;
				this.discussingQuest = tkplayerCampQuestBase;
				tkplayerCampQuestBase.FillInQuestDiscussDialog("op_junxuguan_player_choose_discuss_quest");
			}, 100, null);
			campaignGameStarter.AddPlayerLine("op_junxuguan_discuss_quest_exit", "op_junxuguan_discuss_quest_option", "start", "稍后再做讨论。", null, null, 100, null, null);
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0009BDC9 File Offset: 0x00099FC9
		private void OnQuarterDailyPartyTick(MobileParty mobileParty)
		{
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0009BDCC File Offset: 0x00099FCC
		public void OnQuestStarted(TKPlayerCampQuestBase quest)
		{
			bool flag = this.availablePlayerCampIssues.ContainsKey(quest.CampOfficer);
			if (flag)
			{
				bool flag2 = this.availablePlayerCampIssues[quest.CampOfficer].Remove(quest);
				if (flag2)
				{
					bool flag3 = !this.ongoingPlayerCampIssues.ContainsKey(quest.CampOfficer);
					if (flag3)
					{
						this.ongoingPlayerCampIssues[quest.CampOfficer] = new List<TKPlayerCampQuestBase>();
					}
					this.ongoingPlayerCampIssues[quest.CampOfficer].Add(quest);
				}
				else
				{
					TKLog.Instance.Error("军营任务异常。");
				}
			}
			else
			{
				TKLog.Instance.Error("军营任务异常。");
			}
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0009BE80 File Offset: 0x0009A080
		public void OnQuestEndedWithStatus(TKPlayerCampQuestBase quest)
		{
			bool flag = this.ongoingPlayerCampIssues.ContainsKey(quest.CampOfficer);
			if (flag)
			{
				bool flag2 = this.ongoingPlayerCampIssues[quest.CampOfficer].Find((TKPlayerCampQuestBase x) => x.StringId == quest.StringId) != null;
				if (flag2)
				{
					TKQuestStates tkquestState = quest.TKQuestState;
					TKQuestStates tkquestStates = tkquestState;
					if (tkquestStates > TKQuestStates.Ongoing)
					{
						if (tkquestStates - TKQuestStates.TimedOut <= 4)
						{
							this.ongoingPlayerCampIssues[quest.CampOfficer].Remove(quest);
						}
					}
					else
					{
						TKLog.Instance.Error(string.Format("军营任务异常: OnQuestEndedWithStatus Error: Quest to be ended with [TKQuestStates=={0}].", quest.TKQuestState));
						this.ongoingPlayerCampIssues[quest.CampOfficer].Remove(quest);
					}
				}
				else
				{
					TKLog.Instance.Error("军营任务异常: OnQuestEndedWithStatus Error: Cannot_found_the_given_ongoing_request.");
				}
			}
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0009BF8C File Offset: 0x0009A18C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<PartyOfficer, List<TKPlayerCampQuestBase>>>(base.GetType().Name + "_availablePlayerCampIssues", ref this.availablePlayerCampIssues);
			dataStore.SyncData<Dictionary<PartyOfficer, List<TKPlayerCampQuestBase>>>(base.GetType().Name + "_ongoingPlayerCampIssues", ref this.ongoingPlayerCampIssues);
		}

		// Token: 0x0400075D RID: 1885
		private Dictionary<PartyOfficer, List<TKPlayerCampQuestBase>> availablePlayerCampIssues;

		// Token: 0x0400075E RID: 1886
		private Dictionary<PartyOfficer, List<TKPlayerCampQuestBase>> ongoingPlayerCampIssues;

		// Token: 0x0400075F RID: 1887
		private TKPlayerCampQuestBase queryingNewQuest;

		// Token: 0x04000760 RID: 1888
		private TKPlayerCampQuestBase discussingQuest;
	}
}
