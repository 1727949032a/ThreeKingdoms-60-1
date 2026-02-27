using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.MapPass.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.MapPass
{
	// Token: 0x020001CE RID: 462
	public class MapPassCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000ED0 RID: 3792 RVA: 0x0008A7CC File Offset: 0x000889CC
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.OnSiegeEventStartedEvent.AddNonSerializedListener(this, new Action<SiegeEvent>(this.OnSiegeEventStarted));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0008A83A File Offset: 0x00088A3A
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddGameMenus(starter);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0008A848 File Offset: 0x00088A48
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddWaitGameMenu("map_pass_siege_after_menu", "现在你决定...", null, null, null, null, 2, 0, 0f, 0, null);
			starter.AddGameMenuOption("map_pass_siege_after_menu", "map_pass_siege_after_option_1", "亲率进攻", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				args.Tooltip = new TextObject("率领你的军队，直接进攻！", null);
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				EncounterManager.StartSettlementEncounter(MobileParty.MainParty, PlayerSiege.PlayerSiegeEvent.BesiegedSettlement);
				GameMenu.SwitchToMenu("assault_town");
			}, true, -1, false, null);
			starter.AddGameMenuOption("map_pass_siege_after_menu", "map_pass_siege_after_option_2", "坐镇指挥", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				args.Tooltip = new TextObject("稳坐中军，让你的部队发起攻击", null);
				return true;
			}, delegate(MenuCallbackArgs args)
			{
			}, true, -1, false, null);
			starter.AddGameMenuOption("map_pass_siege_after_menu", "map_pass_siege_after_option_3", "离开", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				args.Tooltip = new TextObject("放弃进攻，是否确定？", null);
				return true;
			}, delegate(MenuCallbackArgs <p0>)
			{
				GameMenu.ExitToLast();
			}, true, -1, false, null);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0008A97C File Offset: 0x00088B7C
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this._mobilePartyEnterGateType.Clear();
			this._passSiegeGateType.Clear();
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0008A997 File Offset: 0x00088B97
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<MobileParty, MapPassGateType>>("sg_pass_mobilePartyEnterGateType", ref this._mobilePartyEnterGateType);
			dataStore.SyncData<Dictionary<Settlement, MapPassGateType>>("sg_pass_passSiegeGateType", ref this._passSiegeGateType);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0008A9C0 File Offset: 0x00088BC0
		private void OnSettlementLeft(MobileParty mobileParty, Settlement settlement)
		{
			bool isCastle = settlement.IsCastle;
			if (isCastle)
			{
				MapPassData passData = MapPass.GetPassData(settlement);
				bool flag = passData == null;
				if (!flag)
				{
					bool flag2 = this.GetPartyEnterGateType(mobileParty) == MapPassGateType.Back;
					if (flag2)
					{
						mobileParty.Position2D = passData.GatePositionBack;
					}
				}
			}
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0008AA08 File Offset: 0x00088C08
		private void OnSiegeEventStarted(SiegeEvent siegeEvent)
		{
			bool isCastle = siegeEvent.BesiegedSettlement.IsCastle;
			if (isCastle)
			{
				MapPassData passData = MapPass.GetPassData(siegeEvent.BesiegedSettlement);
				bool flag = passData == null;
				if (!flag)
				{
					bool flag2 = siegeEvent.BesiegerCamp.LeaderParty != null;
					if (flag2)
					{
						MapPassGateType mapPassGateType;
						passData.GetClosestGatePosition(siegeEvent.BesiegerCamp.LeaderParty.Position2D, out mapPassGateType);
						TKLog.Instance.Debug(string.Format("OnSiegeEventStarted: {0}", mapPassGateType));
					}
				}
			}
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0008AA86 File Offset: 0x00088C86
		public void SetPartyEnterGateType(MobileParty mobileParty, MapPassGateType type)
		{
			this._mobilePartyEnterGateType[mobileParty] = type;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0008AA98 File Offset: 0x00088C98
		public MapPassGateType GetPartyEnterGateType(MobileParty mobileParty)
		{
			MapPassGateType mapPassGateType;
			bool flag = this._mobilePartyEnterGateType.TryGetValue(mobileParty, out mapPassGateType);
			MapPassGateType result;
			if (flag)
			{
				result = mapPassGateType;
			}
			else
			{
				result = MapPassGateType.Front;
			}
			return result;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0008AAC2 File Offset: 0x00088CC2
		public void SetPassSiegeGateType(Settlement settlement, MapPassGateType type)
		{
			this._passSiegeGateType[settlement] = type;
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0008AAD4 File Offset: 0x00088CD4
		public MapPassGateType GetPassSiegeGateType(Settlement settlement)
		{
			MapPassGateType mapPassGateType;
			bool flag = this._passSiegeGateType.TryGetValue(settlement, out mapPassGateType);
			MapPassGateType result;
			if (flag)
			{
				result = mapPassGateType;
			}
			else
			{
				result = MapPassGateType.Front;
			}
			return result;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0008AB00 File Offset: 0x00088D00
		public bool PassSiegeContainsKey(Settlement settlement)
		{
			bool flag = settlement == null;
			return !flag && this._passSiegeGateType.ContainsKey(settlement);
		}

		// Token: 0x040006C1 RID: 1729
		private Dictionary<MobileParty, MapPassGateType> _mobilePartyEnterGateType = new Dictionary<MobileParty, MapPassGateType>();

		// Token: 0x040006C2 RID: 1730
		private Dictionary<Settlement, MapPassGateType> _passSiegeGateType = new Dictionary<Settlement, MapPassGateType>();
	}
}
