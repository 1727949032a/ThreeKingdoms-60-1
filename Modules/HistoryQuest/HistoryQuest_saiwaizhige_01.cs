using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.HistoryQuest
{
	// Token: 0x02000209 RID: 521
	public class HistoryQuest_saiwaizhige_01 : QuestBase
	{
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x000A7A8C File Offset: 0x000A5C8C
		private TextObject ItemLogText
		{
			get
			{
				return new TextObject("你见到了王越，你请求跟他一起抗击匈奴，但他对你的实力感到担忧，你需要证明自己的实力！", null);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x000A7AAC File Offset: 0x000A5CAC
		private TextObject ItemLogText2
		{
			get
			{
				return new TextObject("王越听说了你的勇敢，你现在需要进一步展现你的实力，去击败更加强大的被北方游牧氏族吧！", null);
			}
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x000A7ACB File Offset: 0x000A5CCB
		public HistoryQuest_saiwaizhige_01(string questId, Hero questGiver, CampaignTime duration, int rewardGold) : base(questId, questGiver, duration, rewardGold)
		{
			base.InitializeQuestOnCreation();
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x000A7AF6 File Offset: 0x000A5CF6
		protected override void RegisterEvents()
		{
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x000A7B29 File Offset: 0x000A5D29
		private void DailyTick()
		{
			this.UpdateProgresses();
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x000A7B34 File Offset: 0x000A5D34
		private void OnPlayerBattleEnd(MapEvent @event)
		{
			BattleSideEnum oppositeSide = Extensions.GetOppositeSide(@event.PlayerSide);
			BattleSideEnum playerSide = @event.PlayerSide;
			MBReadOnlyList<MapEventParty> parties = @event.GetMapEventSide(oppositeSide).Parties;
			foreach (MapEventParty mapEventParty in parties)
			{
				bool flag = mapEventParty.Party.IsMobile && mapEventParty.Party.MobileParty.IsBandit;
				if (flag)
				{
					TKCampaign.Current.HistoryQuest.saiWaiZhiGe_quest_1++;
					this.UpdateProgresses();
				}
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x000A7BEC File Offset: 0x000A5DEC
		protected override void HourlyTick()
		{
			this.UpdateProgresses();
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x000A7BF8 File Offset: 0x000A5DF8
		private void UpdateProgresses()
		{
			bool isPrisoner = Hero.MainHero.IsPrisoner;
			if (!isPrisoner)
			{
				bool flag = this.itemObject_wuping == null;
				if (flag)
				{
					this.itemObject_wuping = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
				}
				int saiWaiZhiGe_quest_ = TKCampaign.Current.HistoryQuest.saiWaiZhiGe_quest_1;
				this._itemLog.UpdateCurrentProgress((saiWaiZhiGe_quest_ > 4) ? 4 : saiWaiZhiGe_quest_);
				bool flag2 = saiWaiZhiGe_quest_ >= 4;
				if (flag2)
				{
					TKCampaign.Current.HistoryQuest.is_ok_quest_1 = true;
				}
				int num = 0;
				bool flag3 = TKCampaign.Current.HistoryQuest.is_ok_quest_1 && TKCampaign.Current.HistoryQuest.is_ok_quest_1_jihuo;
				if (flag3)
				{
					num = Hero.MainHero.PartyBelongedTo.ItemRoster.GetItemNumber(this.itemObject_wuping);
					this._itemLog2 = base.AddDiscreteLog(this.ItemLogText2, new TextObject("获取十块北方氏族的令牌！(击败北方游牧野怪可以获得)", null), (num > 10) ? 10 : num, 10, null, false);
					TKCampaign.Current.HistoryQuest.is_ok_quest_1_jihuo = false;
				}
				bool is_ok_quest_ = TKCampaign.Current.HistoryQuest.is_ok_quest_1;
				if (is_ok_quest_)
				{
					num = Hero.MainHero.PartyBelongedTo.ItemRoster.GetItemNumber(this.itemObject_wuping);
					this._itemLog2.UpdateCurrentProgress((num > 10) ? 10 : num);
					TKLog.Quest.Debug(string.Format("室外之歌-初识王越：{0}数量:", this.itemObject_wuping.Name) + num.ToString());
				}
				bool flag4 = num >= 10;
				if (flag4)
				{
					TKCampaign.Current.HistoryQuest.is_talk_quest_01_finsh = true;
					TKCampaign.Current.HistoryQuest.is_talk_quest_01 = false;
					base.CompleteQuestWithSuccess();
				}
			}
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x000A7DAE File Offset: 0x000A5FAE
		protected override void OnCompleteWithSuccess()
		{
			this.RelationshipChangeWithQuestGiver = 8;
			base.AddLog(new TextObject("你成功地收集到了10个北方氏族的令牌，王越认同了你！\r\n\r\n并且，希望你能怀揣着拯救万民的理想，砥砺前行！", null), false);
			base.OnCompleteWithSuccess();
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x000A7DD3 File Offset: 0x000A5FD3
		protected override void OnStartQuest()
		{
			this._itemLog = base.AddDiscreteLog(this.ItemLogText, new TextObject("为了证明你的实力，王越要求你击败四队敌人(野怪势力)。", null), TKCampaign.Current.HistoryQuest.saiWaiZhiGe_quest_1, 4, null, true);
			base.OnStartQuest();
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000A7E0C File Offset: 0x000A600C
		protected override void OnFinalize()
		{
			base.OnFinalize();
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x000A7E16 File Offset: 0x000A6016
		protected override void OnTimedOut()
		{
			this.RelationshipChangeWithQuestGiver = -5;
			base.OnTimedOut();
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x000A7E29 File Offset: 0x000A6029
		public override TextObject Title
		{
			get
			{
				return new TextObject("室外之歌-初识王越", null);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x000A7E36 File Offset: 0x000A6036
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x000A7E39 File Offset: 0x000A6039
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x000A7E3C File Offset: 0x000A603C
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x000A7E3F File Offset: 0x000A603F
		protected override void SetDialogs()
		{
		}

		// Token: 0x040007C6 RID: 1990
		[SaveableField(1)]
		private JournalLog _itemLog;

		// Token: 0x040007C7 RID: 1991
		[SaveableField(2)]
		private JournalLog _itemLog2;

		// Token: 0x040007C8 RID: 1992
		private ItemObject itemObject_wuping = MBObjectManager.Instance.GetObject<ItemObject>("beifangshizulingpai");
	}
}
