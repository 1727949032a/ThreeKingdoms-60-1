using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;

namespace YiGu.ThreeKingdoms.Modules.HistoryQuest
{
	// Token: 0x0200020C RID: 524
	public class HistoryQuest_saiwaizhige_dongbai_01 : QuestBase
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x000A8618 File Offset: 0x000A6818
		private TextObject _itemLogText
		{
			get
			{
				return new TextObject("你在王越的身边发现了一名姑娘，自称白儿，但是她心结忡忡，王越请你为其解开心结！", null);
			}
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x000A8637 File Offset: 0x000A6837
		public HistoryQuest_saiwaizhige_dongbai_01(string questId, Hero questGiver, CampaignTime duration, int rewardGold) : base(questId, questGiver, duration, rewardGold)
		{
			base.InitializeQuestOnCreation();
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x000A864D File Offset: 0x000A684D
		protected override void RegisterEvents()
		{
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x000A8681 File Offset: 0x000A6881
		private void OnPlayerBattleEnd(MapEvent @event)
		{
			this.UpdateProgresses();
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000A868C File Offset: 0x000A688C
		protected override void HourlyTick()
		{
			this.UpdateProgresses();
			double toHours = CampaignTime.Now.ToHours;
			double toHours2 = TKCampaign.Current.HistoryQuest.dongbai_info_01_time.ToHours;
			bool flag = TKCampaign.Current.HistoryQuest.saiWaiZhiGe_wangyue_info_start && toHours > toHours2;
			if (flag)
			{
				bool saiWaiZhiGe_dongbai_01_quest_option_ = TKCampaign.Current.HistoryQuest.saiWaiZhiGe_dongbai_01_quest_option_1;
				if (saiWaiZhiGe_dongbai_01_quest_option_)
				{
					ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
				}
				bool saiWaiZhiGe_dongbai_01_quest_option_2 = TKCampaign.Current.HistoryQuest.saiWaiZhiGe_dongbai_01_quest_option_2;
				if (saiWaiZhiGe_dongbai_01_quest_option_2)
				{
					ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
				}
				bool saiWaiZhiGe_dongbai_01_quest_option_3 = TKCampaign.Current.HistoryQuest.saiWaiZhiGe_dongbai_01_quest_option_3;
				if (saiWaiZhiGe_dongbai_01_quest_option_3)
				{
					ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
				}
				bool saiWaiZhiGe_dongbai_01_quest_option_4 = TKCampaign.Current.HistoryQuest.saiWaiZhiGe_dongbai_01_quest_option_4;
				if (saiWaiZhiGe_dongbai_01_quest_option_4)
				{
					ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
				}
				bool saiWaiZhiGe_dongbai_01_quest_option_5 = TKCampaign.Current.HistoryQuest.saiWaiZhiGe_dongbai_01_quest_option_5;
				if (saiWaiZhiGe_dongbai_01_quest_option_5)
				{
					ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
					TKCampaign.Current.HistoryQuest.saiWaiZhiGe_wangyue_info_start = false;
				}
			}
			bool is_talk_first_jianmian_dongbai = TKCampaign.Current.HistoryQuest.is_talk_first_jianmian_dongbai;
			if (is_talk_first_jianmian_dongbai)
			{
				ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
				TKCampaign.Current.HistoryQuest.is_talk_first_jianmian_dongbai = false;
			}
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x000A87D4 File Offset: 0x000A69D4
		private void UpdateProgresses()
		{
			bool is_dongbai_quest_ok = TKCampaign.Current.HistoryQuest.is_dongbai_quest_ok;
			if (is_dongbai_quest_ok)
			{
				this.xinjie = 1;
			}
			this._itemLog.UpdateCurrentProgress((this.xinjie > 1) ? 1 : this.xinjie);
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x000A881C File Offset: 0x000A6A1C
		protected override void OnStartQuest()
		{
			this._itemLog = base.AddDiscreteLog(this._itemLogText, new TextObject("解开心结", null), this.xinjie, 1, null, true);
			base.OnStartQuest();
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000A884C File Offset: 0x000A6A4C
		protected override void OnCompleteWithSuccess()
		{
			ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_dongbai);
			base.AddLog(new TextObject("你成功的解开了董白的心结，她愿意跟你一起征战天下！", null), false);
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x000A886D File Offset: 0x000A6A6D
		public override TextObject Title
		{
			get
			{
				return new TextObject("塞外之歌-少女的心结", null);
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x000A887A File Offset: 0x000A6A7A
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x000A887D File Offset: 0x000A6A7D
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x000A8880 File Offset: 0x000A6A80
		protected override void InitializeQuestOnGameLoad()
		{
			this.SetDialogs();
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x000A888A File Offset: 0x000A6A8A
		protected override void SetDialogs()
		{
		}

		// Token: 0x040007CC RID: 1996
		[SaveableField(1)]
		private JournalLog _itemLog;

		// Token: 0x040007CD RID: 1997
		[SaveableField(2)]
		private int xinjie;
	}
}
