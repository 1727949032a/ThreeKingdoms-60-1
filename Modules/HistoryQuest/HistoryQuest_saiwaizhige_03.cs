using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;

namespace YiGu.ThreeKingdoms.Modules.HistoryQuest
{
	// Token: 0x0200020B RID: 523
	public class HistoryQuest_saiwaizhige_03 : QuestBase
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x000A7FD4 File Offset: 0x000A61D4
		private TextObject _itemLogText
		{
			get
			{
				return new TextObject("通过各种线索，你发现了匈奴巡逻队，你现在需要消灭他们。然后从他们口中获得蔡文姬的下落！", null);
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x000A7FF4 File Offset: 0x000A61F4
		private TextObject _itemLogText2
		{
			get
			{
				return new TextObject("在成功击败匈奴巡逻队后，你从俘虏口中得知了蔡文姬的下落，她正在匈奴单于手中！", null);
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x000A8013 File Offset: 0x000A6213
		public HistoryQuest_saiwaizhige_03(string questId, Hero questGiver, CampaignTime duration, int rewardGold) : base(questId, questGiver, duration, rewardGold)
		{
			base.InitializeQuestOnCreation();
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x000A8029 File Offset: 0x000A6229
		protected override void RegisterEvents()
		{
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x000A8044 File Offset: 0x000A6244
		private void OnPlayerBattleEnd(MapEvent @event)
		{
			bool flag = @event == null;
			if (!flag)
			{
				bool isFieldBattle = @event.IsFieldBattle;
				if (isFieldBattle)
				{
					BattleSideEnum oppositeSide = Extensions.GetOppositeSide(@event.PlayerSide);
					MBReadOnlyList<MapEventParty> parties = @event.GetMapEventSide(oppositeSide).Parties;
					bool flag2 = parties == null;
					if (flag2)
					{
						return;
					}
					foreach (MapEventParty mapEventParty in parties)
					{
						bool flag3 = mapEventParty.Party.MobileParty.IsBandit && mapEventParty.Party.MobileParty.Name.ToString() == "匈奴控弦精锐" && mapEventParty.Party.IsMobile;
						if (flag3)
						{
							TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_win_count++;
						}
					}
					foreach (MapEventParty mapEventParty2 in parties)
					{
						bool flag4 = mapEventParty2.Party.MobileParty.IsBandit && mapEventParty2.Party.MobileParty.Name.ToString() == "匈奴王庭卫队" && mapEventParty2.Party.IsMobile;
						if (flag4)
						{
							TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_boss_win_count++;
						}
					}
				}
				this.UpdateProgresses();
			}
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x000A81E0 File Offset: 0x000A63E0
		protected override void HourlyTick()
		{
			this.UpdateProgresses();
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x000A81EC File Offset: 0x000A63EC
		private void UpdateProgresses()
		{
			bool isPrisoner = Hero.MainHero.IsPrisoner;
			if (!isPrisoner)
			{
				this._itemLog.UpdateCurrentProgress((TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_win_count > 4) ? 4 : TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_win_count);
				bool flag = TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_win_count >= 4 && !TKCampaign.Current.HistoryQuest.is_spawn_boss;
				if (flag)
				{
					TKCampaign.Current.HistoryQuest.is_spawn_boss = true;
					Clan clan = (from x in Clan.All
					where x.StringId == "xiongnu_bandits"
					select x).FirstOrDefault<Clan>();
					PartyTemplateObject defaultPartyTemplate = clan.DefaultPartyTemplate;
					Settlement settlement = Settlement.Find("village_bingzhou_shangjun_guizi");
					TKCampaign.Current.HistoryQuest.is_talk_quest_02 = false;
					MobileParty mobileParty = BanditPartyComponent.CreateLooterParty("xiongnuBanditPartyBoss_1", clan, settlement, false);
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("xiongnu_sol_005");
					mobileParty.SetCustomName(new TextObject("匈奴王庭卫队", null));
					mobileParty.AddElementToMemberRoster(@object, 80, false);
					mobileParty.InitializeMobilePartyAroundPosition(defaultPartyTemplate, settlement.GatePosition, 100f, 0f, -1);
					mobileParty.SetPartyUsedByQuest(true);
					this._itemLog2 = base.AddDiscreteLog(this._itemLogText2, new TextObject("击败单于的王庭卫队！", null), TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_boss_win_count, 1, null, true);
					mobileParty.Ai.SetMovePatrolAroundSettlement(settlement);
					CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("xiongnu_sol_006");
					mobileParty.AddElementToMemberRoster(object2, 20, false);
				}
				bool flag2 = TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_boss_win_count > 0;
				if (flag2)
				{
					this._itemLog2.UpdateCurrentProgress((TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_boss_win_count > 1) ? 1 : TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_boss_win_count);
					base.CompleteQuestWithSuccess();
					TKCampaign.Current.HistoryQuest.is_talk_caiwenji_jiejiu = true;
					ConversationHelper.MeetPromotedSoldierToCompanion(HistoryQuestBehavior.hero_caiwenji);
					TKCampaign.Current.HistoryQuest.is_talk_quest_03_finsh = true;
					TKCampaign.Current.HistoryQuest.is_talk_quest_03_start = false;
					TKCampaign.Current.HistoryQuest.is_bound_wangyue = true;
				}
				bool flag3 = false;
				foreach (MobileParty mobileParty2 in MobileParty.AllBanditParties)
				{
					bool flag4 = mobileParty2.StringId == "xiongnuBanditParty_1";
					if (flag4)
					{
						flag3 = true;
					}
				}
				bool flag5 = TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_win_count < 4 && !flag3;
				if (flag5)
				{
					for (int i = 0; i < 4; i++)
					{
						Clan clan2 = (from x in Clan.All
						where x.StringId == "xiongnu_bandits"
						select x).FirstOrDefault<Clan>();
						PartyTemplateObject defaultPartyTemplate2 = clan2.DefaultPartyTemplate;
						Settlement settlement2 = Settlement.Find("village_bingzhou_shangjun_guizi");
						MobileParty mobileParty3 = BanditPartyComponent.CreateLooterParty("xiongnuBanditParty_1", clan2, settlement2, false);
						CharacterObject object3 = MBObjectManager.Instance.GetObject<CharacterObject>("xiongnu_sol_003");
						mobileParty3.SetCustomName(new TextObject("匈奴控弦精锐", null));
						mobileParty3.AddElementToMemberRoster(object3, MBRandom.RandomInt(25, 50), false);
						mobileParty3.InitializeMobilePartyAroundPosition(defaultPartyTemplate2, settlement2.GatePosition, 100f, 0f, -1);
						mobileParty3.Ai.SetMovePatrolAroundSettlement(settlement2);
						mobileParty3.SetPartyUsedByQuest(true);
					}
				}
			}
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x000A8598 File Offset: 0x000A6798
		protected override void OnStartQuest()
		{
			this._itemLog = base.AddDiscreteLog(this._itemLogText, new TextObject("消灭匈奴的南下巡逻队！(你收到消息，他们正在龟滋一带)", null), TKCampaign.Current.HistoryQuest.quest_saiwaizhige_03_win_count, 4, null, true);
			base.OnStartQuest();
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000A85D1 File Offset: 0x000A67D1
		protected override void OnCompleteWithSuccess()
		{
			this.RelationshipChangeWithQuestGiver += 5;
			base.AddLog(new TextObject("你成功的营救了蔡文姬！\r\n\r\n王越正在等着你呢！", null), false);
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x000A85F6 File Offset: 0x000A67F6
		public override TextObject Title
		{
			get
			{
				return new TextObject("塞外之歌-终章", null);
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x000A8603 File Offset: 0x000A6803
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x000A8606 File Offset: 0x000A6806
		public override bool IsSpecialQuest
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000A8609 File Offset: 0x000A6809
		protected override void InitializeQuestOnGameLoad()
		{
			this.SetDialogs();
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x000A8613 File Offset: 0x000A6813
		protected override void SetDialogs()
		{
		}

		// Token: 0x040007CA RID: 1994
		[SaveableField(1)]
		private JournalLog _itemLog;

		// Token: 0x040007CB RID: 1995
		[SaveableField(2)]
		private JournalLog _itemLog2;
	}
}
