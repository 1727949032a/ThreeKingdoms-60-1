using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.GhostMarketplace
{
	// Token: 0x02000222 RID: 546
	public class GhostMarketplaceBehavior : CampaignBehaviorBase
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000AE41E File Offset: 0x000AC61E
		// (set) Token: 0x060011F2 RID: 4594 RVA: 0x000AE425 File Offset: 0x000AC625
		public static bool isStartGM
		{
			get
			{
				return GhostMarketplaceBehavior._isStartGm;
			}
			private set
			{
				GhostMarketplaceBehavior._isStartGm = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x000AE42D File Offset: 0x000AC62D
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x000AE434 File Offset: 0x000AC634
		public static bool isCreate_gm_npc
		{
			get
			{
				return GhostMarketplaceBehavior._isCreate_gm_npc;
			}
			private set
			{
				GhostMarketplaceBehavior._isCreate_gm_npc = value;
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x000AE43C File Offset: 0x000AC63C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterNewGameCreated));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnDailyTickParty));
			this._gmDurationTime = CampaignTime.Days((float)GhostMarketplaceData.Config.DurationDay);
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x000AE4D8 File Offset: 0x000AC6D8
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddPlayerLine("inquiry_gm_info", "tavernkeeper_talk", "ghostMarketplace_give_gold", "{=jlgscw}近来可有一些传闻(打听鬼市{INQUIRY_PRICE}{GOLD_ICON}一次)?", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("inquiry_give_gm_info", "ghostMarketplace_give_gold", "close_window", "{=rywgs}汝欲往鬼市,可寻日近黄昏之地", new ConversationSentence.OnConditionDelegate(this.guishiCondition), new ConversationSentence.OnConsequenceDelegate(this.GetGhostMarketplaceInfo), 100, null);
			campaignGameStarter.AddDialogLine("inquiry_give_gm_info", "ghostMarketplace_give_gold", "close_window", "{=mqzs}没钱在这作甚", null, null, 100, null);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x000AE560 File Offset: 0x000AC760
		private bool guishiCondition()
		{
			MBTextManager.SetTextVariable("INQUIRY_PRICE", GhostMarketplaceData.Config.InquiryPrice);
			return Hero.MainHero.Gold >= GhostMarketplaceData.Config.InquiryPrice;
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x000AE5A0 File Offset: 0x000AC7A0
		private void GetGhostMarketplaceInfo()
		{
			int inquiryPrice = GhostMarketplaceData.Config.InquiryPrice;
			GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, inquiryPrice, false);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x000AE5C7 File Offset: 0x000AC7C7
		private void OnAfterNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
			GhostMarketplaceBehavior.isStartGM = false;
			this._lastStartTime = CampaignTime.Now;
			this.AddGameMenus(campaignGameStarter);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x000AE5E4 File Offset: 0x000AC7E4
		private void OnDailyTickParty(MobileParty mobileParty)
		{
			bool flag = !GhostMarketplaceBehavior.isStartGM;
			if (flag)
			{
				bool flag2 = CampaignTime.Now - this._lastStartTime >= this._gmRefreshTime;
				if (flag2)
				{
					this._lastStartTime = CampaignTime.Now;
					GhostMarketplaceBehavior.isStartGM = true;
					MBHelper.DisplayMessage("鬼市开启...", null);
				}
			}
			else
			{
				bool flag3 = CampaignTime.Now - this._lastStartTime >= this._gmDurationTime;
				if (flag3)
				{
					this._lastStartTime = CampaignTime.Now;
					MBHelper.DisplayMessage("鬼市关闭...", null);
					GhostMarketplaceBehavior.isStartGM = false;
					GhostMarketplaceBehavior.isCreate_gm_npc = false;
				}
			}
			bool flag4 = GhostMarketplaceBehavior.isStartGM && (CampaignTime.Now.GetHourOfDay >= GhostMarketplaceData.Config.AppearHour || CampaignTime.Now.GetHourOfDay <= GhostMarketplaceData.Config.DurationHour);
			if (flag4)
			{
				GhostMarketplaceBehavior.isCreate_gm_npc = true;
			}
			else
			{
				GhostMarketplaceBehavior.isCreate_gm_npc = false;
			}
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x000AE6F8 File Offset: 0x000AC8F8
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			bool flag = party == null;
			if (!flag)
			{
				bool isMainParty = party.IsMainParty;
				if (isMainParty)
				{
					settlement.HasVisited = true;
				}
				bool flag2 = !settlement.IsTown || !party.IsMainParty || GhostMarketplaceBehavior.isStartGM;
				if (flag2)
				{
				}
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000AE742 File Offset: 0x000AC942
		protected void AddGameMenus(CampaignGameStarter campaignGameSystemStarter)
		{
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000AE748 File Offset: 0x000AC948
		private void InquiryGhostMarketplace_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("town_backstreet");
			Campaign.Current.GameMenuManager.NextLocation = LocationComplex.Current.GetLocationWithId("tavern");
			Campaign.Current.GameMenuManager.PreviousLocation = LocationComplex.Current.GetLocationWithId("tavern");
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(Campaign.Current.GameMenuManager.NextLocation, null, Hero.MainHero.CurrentSettlement.Culture.Tavernkeeper, null);
			Campaign.Current.GameMenuManager.NextLocation = null;
			Campaign.Current.GameMenuManager.PreviousLocation = null;
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x000AE7F0 File Offset: 0x000AC9F0
		private void TalkInquiryGhostMarketplace(Hero player, Hero other)
		{
			Campaign.Current.CampaignMissionManager.OpenConversationMission(new ConversationCharacterData(player.CharacterObject, null, false, false, false, false, false, false), new ConversationCharacterData(other.CharacterObject, null, false, false, false, false, false, false), "", "");
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x000AE83C File Offset: 0x000ACA3C
		private bool InquiryGhostMarketplace_on_condition(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("INQUIRY_PRICE", GhostMarketplaceData.Config.InquiryPrice);
			args.optionLeaveType = 1;
			return true;
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x000AE86B File Offset: 0x000ACA6B
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000810 RID: 2064
		public CampaignTime _gmRefreshTime = CampaignTime.Days(3f);

		// Token: 0x04000811 RID: 2065
		public CampaignTime _gmDurationTime = CampaignTime.Days(1f);

		// Token: 0x04000812 RID: 2066
		private static bool _isStartGm;

		// Token: 0x04000813 RID: 2067
		private static bool _isCreate_gm_npc;

		// Token: 0x04000814 RID: 2068
		public CampaignTime _lastStartTime;
	}
}
