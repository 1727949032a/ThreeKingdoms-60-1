using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.HistoryQuest
{
	// Token: 0x0200020A RID: 522
	public class HistoryQuest_saiwaizhige_02 : QuestBase
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x000A7E44 File Offset: 0x000A6044
		private TextObject _itemLogText
		{
			get
			{
				return new TextObject("你通过自己的表现获得了王越的信任，他将门下弟子史阿托付与你，希望你们能去天下闯荡一番！", null);
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x000A7E63 File Offset: 0x000A6063
		public HistoryQuest_saiwaizhige_02(string questId, Hero questGiver, CampaignTime duration, int rewardGold) : base(questId, questGiver, duration, rewardGold)
		{
			base.InitializeQuestOnCreation();
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x000A7E79 File Offset: 0x000A6079
		protected override void RegisterEvents()
		{
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x000A7E95 File Offset: 0x000A6095
		protected override void HourlyTick()
		{
			this.UpdateProgresses();
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x000A7E9F File Offset: 0x000A609F
		protected override void OnStartQuest()
		{
			this._itemLog = base.AddDiscreteLog(this._itemLogText, new TextObject("你带着史阿开始了闯荡天下的旅途！", null), 0, 1, null, true);
			base.OnStartQuest();
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x000A7ECC File Offset: 0x000A60CC
		private void UpdateProgresses()
		{
			bool isPrisoner = Hero.MainHero.IsPrisoner;
			if (!isPrisoner)
			{
				bool quest_02_start = TKCampaign.Current.HistoryQuest.quest_02_start;
				if (quest_02_start)
				{
					base.CompleteQuestWithSuccess();
				}
			}
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x000A7F08 File Offset: 0x000A6108
		protected override void OnCompleteWithSuccess()
		{
			bool flag = HistoryQuestBehavior.hero_shie.Level > 38;
			if (flag)
			{
				TKCampaign.Current.HistoryQuest.is_shieyingchangrenwu = true;
				this.RelationshipChangeWithQuestGiver += 20;
				base.AddLog(new TextObject("你收到了王越的信件，他告诉你，蔡邕之女蔡文姬被匈奴抓走了，需要你的帮忙！(恭喜你完成了隐藏任务：史阿的历练)", null), false);
				TKCampaign.Current.HistoryQuest.is_shiedelilian = true;
			}
			else
			{
				this.RelationshipChangeWithQuestGiver += 10;
				base.AddLog(new TextObject("你收到了王越的信件，他告诉你，蔡邕之女蔡文姬被匈奴抓走了，需要你的帮忙！", null), false);
			}
			TKCampaign.Current.HistoryQuest.is_talk_quest_02_start = false;
			TKCampaign.Current.HistoryQuest.is_talk_quest_02 = true;
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x000A7FB4 File Offset: 0x000A61B4
		public override TextObject Title
		{
			get
			{
				return new TextObject("室外之歌-闯荡天下", null);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x000A7FC1 File Offset: 0x000A61C1
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x000A7FC4 File Offset: 0x000A61C4
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x000A7FC7 File Offset: 0x000A61C7
		protected override void InitializeQuestOnGameLoad()
		{
			this.SetDialogs();
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x000A7FD1 File Offset: 0x000A61D1
		protected override void SetDialogs()
		{
		}

		// Token: 0x040007C9 RID: 1993
		[SaveableField(1)]
		private JournalLog _itemLog;
	}
}
