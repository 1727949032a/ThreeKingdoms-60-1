using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000154 RID: 340
	public class MeritTradeScreenManager
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0005D7E0 File Offset: 0x0005B9E0
		public InventoryMode CurrentMode
		{
			get
			{
				return this._currentMode;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0005D7F8 File Offset: 0x0005B9F8
		public static MeritTradeScreenManager Instance
		{
			get
			{
				bool flag = MeritTradeScreenManager._instance == null;
				if (flag)
				{
					MeritTradeScreenManager._instance = new MeritTradeScreenManager();
				}
				return MeritTradeScreenManager._instance;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0005D828 File Offset: 0x0005BA28
		public static MeritTradeLogic InventoryLogic
		{
			get
			{
				return MeritTradeScreenManager.Instance.meritTradeLogic;
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0005D844 File Offset: 0x0005BA44
		public void PlayerAcceptTradeOffer()
		{
			MeritTradeLogic meritTradeLogic = this.meritTradeLogic;
			bool flag = meritTradeLogic == null;
			if (!flag)
			{
				meritTradeLogic.SetPlayerAcceptTraderOffer();
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0005D86C File Offset: 0x0005BA6C
		public void CloseInventoryPresentation(bool fromCancel)
		{
			bool flag = this.meritTradeLogic.DoneLogic();
			if (flag)
			{
				Game.Current.GameStateManager.PopState(0);
				MeritTradeScreenManager.DoneLogicExtrasDelegate doneLogicExtrasDelegate = this._doneLogicExtrasDelegate;
				bool flag2 = doneLogicExtrasDelegate != null;
				if (flag2)
				{
					doneLogicExtrasDelegate();
				}
				this._doneLogicExtrasDelegate = null;
				this.meritTradeLogic = null;
			}
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0005D8C4 File Offset: 0x0005BAC4
		private void OpenInventoryPresentation(TextObject leftRosterName)
		{
			ItemRoster itemRoster = new ItemRoster();
			bool cheatMode = Game.Current.CheatMode;
			if (cheatMode)
			{
				MBReadOnlyList<ItemObject> objectTypeList = Game.Current.ObjectManager.GetObjectTypeList<ItemObject>();
				for (int num = 0; num != objectTypeList.Count; num++)
				{
					ItemObject itemObject = objectTypeList[num];
					itemRoster.AddToCounts(itemObject, 10);
				}
			}
			this.meritTradeLogic = new MeritTradeLogic(null);
			this.meritTradeLogic.Initialize(itemRoster, MobileParty.MainParty, false, true, CharacterObject.PlayerCharacter, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, leftRosterName, null);
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(this.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0005D98C File Offset: 0x0005BB8C
		private static IMarketData GetCurrentMarketData()
		{
			IMarketData marketData = null;
			bool flag = Campaign.Current.GameMode == 1;
			if (flag)
			{
				Settlement settlement = MobileParty.MainParty.CurrentSettlement;
				bool flag2 = settlement == null;
				if (flag2)
				{
					settlement = SettlementHelper.FindNearestTown(null, null);
				}
				bool flag3 = settlement != null;
				if (flag3)
				{
					bool isVillage = settlement.IsVillage;
					if (isVillage)
					{
						marketData = settlement.Village.MarketData;
					}
					else
					{
						bool isTown = settlement.IsTown;
						if (isTown)
						{
							marketData = settlement.Town.MarketData;
						}
					}
				}
			}
			bool flag4 = marketData == null;
			if (flag4)
			{
			}
			return marketData;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0005DA24 File Offset: 0x0005BC24
		public static void OpenScreenAsInventoryOfSubParty(MobileParty rightParty, MobileParty leftParty, MeritTradeScreenManager.DoneLogicExtrasDelegate doneLogicExtrasDelegate)
		{
			Hero leaderHero = rightParty.LeaderHero;
			MeritTradeLogic meritTradeLogic = new MeritTradeLogic(rightParty, (leaderHero != null) ? leaderHero.CharacterObject : null, leftParty.Party);
			MeritTradeLogic meritTradeLogic2 = meritTradeLogic;
			ItemRoster itemRoster = leftParty.ItemRoster;
			ItemRoster itemRoster2 = rightParty.ItemRoster;
			TroopRoster memberRoster = rightParty.MemberRoster;
			bool isTrading = false;
			bool isSpecialActionsPermitted = false;
			Hero leaderHero2 = rightParty.LeaderHero;
			meritTradeLogic2.Initialize(itemRoster, itemRoster2, memberRoster, isTrading, isSpecialActionsPermitted, (leaderHero2 != null) ? leaderHero2.CharacterObject : null, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, null, null);
			MeritTradeScreenManager.Instance._doneLogicExtrasDelegate = doneLogicExtrasDelegate;
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0005DAD8 File Offset: 0x0005BCD8
		public static void OpenScreenAsInventoryForCraftedItemDecomposition(MobileParty party, CharacterObject character, MeritTradeScreenManager.DoneLogicExtrasDelegate doneLogicExtrasDelegate)
		{
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(null);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(new ItemRoster(), party.ItemRoster, party.MemberRoster, false, false, character, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, null, null);
			MeritTradeScreenManager.Instance._doneLogicExtrasDelegate = doneLogicExtrasDelegate;
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0005DB64 File Offset: 0x0005BD64
		public static void OpenScreenAsInventoryOf(MobileParty party, CharacterObject character)
		{
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(null);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(new ItemRoster(), party.ItemRoster, party.MemberRoster, false, true, character, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, null, null);
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0005DBE4 File Offset: 0x0005BDE4
		public static void OpenScreenAsInventoryOf(PartyBase rightParty, PartyBase leftParty)
		{
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(leftParty);
			MeritTradeLogic meritTradeLogic = MeritTradeScreenManager.Instance.meritTradeLogic;
			ItemRoster itemRoster = leftParty.ItemRoster;
			ItemRoster itemRoster2 = rightParty.ItemRoster;
			TroopRoster memberRoster = rightParty.MemberRoster;
			bool isTrading = false;
			bool isSpecialActionsPermitted = false;
			Hero leaderHero = rightParty.LeaderHero;
			meritTradeLogic.Initialize(itemRoster, itemRoster2, memberRoster, isTrading, isSpecialActionsPermitted, (leaderHero != null) ? leaderHero.CharacterObject : null, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, null, leftParty.MemberRoster);
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0005DC90 File Offset: 0x0005BE90
		public static void OpenScreenAsInventory(MeritTradeScreenManager.DoneLogicExtrasDelegate doneLogicExtrasDelegate = null)
		{
			MeritTradeScreenManager.Instance._currentMode = 0;
			MeritTradeScreenManager.Instance.OpenInventoryPresentation(new TextObject("{=02c5bQSM}Discard", null));
			MeritTradeScreenManager.Instance._doneLogicExtrasDelegate = doneLogicExtrasDelegate;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0005DCC0 File Offset: 0x0005BEC0
		public static void OpenScreenAsLoot(Dictionary<PartyBase, ItemRoster> itemRostersToLoot)
		{
			ItemRoster leftItemRoster = itemRostersToLoot[PartyBase.MainParty];
			MeritTradeScreenManager.Instance._currentMode = 2;
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(null);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(leftItemRoster, MobileParty.MainParty.ItemRoster, MobileParty.MainParty.MemberRoster, false, true, CharacterObject.PlayerCharacter, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, null, null);
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0005DD60 File Offset: 0x0005BF60
		public static void OpenScreenAsStash(ItemRoster stash)
		{
			MeritTradeScreenManager.Instance._currentMode = 3;
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(null);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(stash, MobileParty.MainParty, false, false, CharacterObject.PlayerCharacter, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, new TextObject("{=nZbaYvVx}Stash", null), null);
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0005DDEC File Offset: 0x0005BFEC
		public static void OpenScreenAsReceiveItems(ItemRoster items, TextObject leftRosterName, MeritTradeScreenManager.DoneLogicExtrasDelegate doneLogicDelegate = null)
		{
			MeritTradeScreenManager.Instance._currentMode = 0;
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(null);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(items, MobileParty.MainParty.ItemRoster, MobileParty.MainParty.MemberRoster, false, true, CharacterObject.PlayerCharacter, MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.GetCurrentMarketData(), false, leftRosterName, null);
			MeritTradeScreenManager.Instance._doneLogicExtrasDelegate = doneLogicDelegate;
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0005DE88 File Offset: 0x0005C088
		public static void OpenTradeWithCaravanOrAlleyParty(MobileParty caravan, MeritTradeScreenManager.InventoryCategoryType merchantItemType = MeritTradeScreenManager.InventoryCategoryType.None)
		{
			MeritTradeScreenManager.Instance._currentMode = 1;
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(caravan.Party);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(caravan.Party.ItemRoster, PartyBase.MainParty.ItemRoster, PartyBase.MainParty.MemberRoster, true, true, CharacterObject.PlayerCharacter, merchantItemType, MeritTradeScreenManager.GetCurrentMarketData(), false, null, null);
			MeritTradeScreenManager.Instance.meritTradeLogic.SetInventoryListener(new MeritTradeScreenManager.CaravanInventoryListener(caravan));
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0005DF3E File Offset: 0x0005C13E
		public static void ActivateTradeWithCurrentSettlement()
		{
			MeritTradeScreenManager.OpenScreenAsTrade(Settlement.CurrentSettlement.ItemRoster, Settlement.CurrentSettlement.SettlementComponent, MeritTradeScreenManager.InventoryCategoryType.None, null);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0005DF60 File Offset: 0x0005C160
		public static void OpenScreenAsTrade(ItemRoster leftRoster, SettlementComponent settlementComponent, MeritTradeScreenManager.InventoryCategoryType merchantItemType = MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.DoneLogicExtrasDelegate doneLogicExtrasDelegate = null)
		{
			MeritTradeScreenManager.Instance._currentMode = 1;
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(settlementComponent.Owner);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(leftRoster, PartyBase.MainParty.ItemRoster, PartyBase.MainParty.MemberRoster, true, true, CharacterObject.PlayerCharacter, merchantItemType, MeritTradeScreenManager.GetCurrentMarketData(), false, null, null);
			MeritTradeScreenManager.Instance.meritTradeLogic.SetInventoryListener(new MeritTradeScreenManager.MerchantInventoryListener(settlementComponent));
			MeritTradeScreenManager.Instance._doneLogicExtrasDelegate = doneLogicExtrasDelegate;
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
			meritTradeState.Handler.FilterInventoryAtOpening(merchantItemType);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0005E024 File Offset: 0x0005C224
		public static void OpenScreenAsMeritTrade(ItemRoster leftRoster, PartyBase meritTradeWithPartyBase, MeritTradeScreenManager.InventoryCategoryType merchantItemType = MeritTradeScreenManager.InventoryCategoryType.None, MeritTradeScreenManager.DoneLogicExtrasDelegate doneLogicExtrasDelegate = null)
		{
			MeritTradeScreenManager.Instance._currentMode = 1;
			MeritTradeScreenManager.Instance.meritTradeLogic = new MeritTradeLogic(MobileParty.MainParty, CharacterObject.PlayerCharacter, meritTradeWithPartyBase);
			MeritTradeScreenManager.Instance.meritTradeLogic.Initialize(leftRoster, PartyBase.MainParty.ItemRoster, PartyBase.MainParty.MemberRoster, true, true, CharacterObject.PlayerCharacter, merchantItemType, MeritTradeScreenManager.GetCurrentMarketData(), false, null, null);
			MeritTradeScreenManager.Instance._doneLogicExtrasDelegate = doneLogicExtrasDelegate;
			MeritTradeState meritTradeState = Game.Current.GameStateManager.CreateState<MeritTradeState>();
			meritTradeState.InitializeLogic(MeritTradeScreenManager.Instance.meritTradeLogic);
			Game.Current.GameStateManager.PushState(meritTradeState, 0);
			meritTradeState.Handler.FilterInventoryAtOpening(merchantItemType);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0005E0D8 File Offset: 0x0005C2D8
		public static InventoryItemType GetInventoryItemTypeOfItem(ItemObject item)
		{
			bool flag = item != null;
			if (flag)
			{
				switch (item.ItemType)
				{
				case 1:
					return 64;
				case 2:
					return 1;
				case 3:
					return 1;
				case 4:
					return 1;
				case 5:
					return 1;
				case 6:
					return 1;
				case 7:
					return 2;
				case 8:
					return 1;
				case 9:
					return 1;
				case 10:
					return 1;
				case 11:
					return 256;
				case 12:
					return 4;
				case 13:
					return 8;
				case 14:
					return 16;
				case 15:
					return 32;
				case 16:
					return 1;
				case 17:
					return 1;
				case 18:
					return 1;
				case 19:
					return 1024;
				case 20:
					return 512;
				case 22:
					return 2048;
				case 23:
					return 128;
				case 24:
					return 4096;
				}
			}
			return 0;
		}

		// Token: 0x04000489 RID: 1161
		private static MeritTradeScreenManager _instance;

		// Token: 0x0400048A RID: 1162
		private InventoryMode _currentMode;

		// Token: 0x0400048B RID: 1163
		private MeritTradeLogic meritTradeLogic;

		// Token: 0x0400048C RID: 1164
		private MeritTradeScreenManager.DoneLogicExtrasDelegate _doneLogicExtrasDelegate;

		// Token: 0x0200031E RID: 798
		public enum InventoryCategoryType
		{
			// Token: 0x04000B42 RID: 2882
			None = -1,
			// Token: 0x04000B43 RID: 2883
			All,
			// Token: 0x04000B44 RID: 2884
			Armors,
			// Token: 0x04000B45 RID: 2885
			Weapon,
			// Token: 0x04000B46 RID: 2886
			Shield,
			// Token: 0x04000B47 RID: 2887
			HorseCategory,
			// Token: 0x04000B48 RID: 2888
			Goods,
			// Token: 0x04000B49 RID: 2889
			CategoryTypeAmount
		}

		// Token: 0x0200031F RID: 799
		// (Invoke) Token: 0x0600173D RID: 5949
		public delegate void DoneLogicExtrasDelegate();

		// Token: 0x02000320 RID: 800
		private class CaravanInventoryListener : InventoryListener
		{
			// Token: 0x06001740 RID: 5952 RVA: 0x000C9372 File Offset: 0x000C7572
			public CaravanInventoryListener(MobileParty caravan)
			{
				this._caravan = caravan;
			}

			// Token: 0x06001741 RID: 5953 RVA: 0x000C9384 File Offset: 0x000C7584
			public override int GetGold()
			{
				return this._caravan.PartyTradeGold;
			}

			// Token: 0x06001742 RID: 5954 RVA: 0x000C93A4 File Offset: 0x000C75A4
			public override TextObject GetTraderName()
			{
				bool flag = this._caravan.LeaderHero == null;
				TextObject name;
				if (flag)
				{
					name = this._caravan.Name;
				}
				else
				{
					name = this._caravan.LeaderHero.Name;
				}
				return name;
			}

			// Token: 0x06001743 RID: 5955 RVA: 0x000C93E7 File Offset: 0x000C75E7
			public override void SetGold(int gold)
			{
				this._caravan.PartyTradeGold = gold;
			}

			// Token: 0x06001744 RID: 5956 RVA: 0x000C93F8 File Offset: 0x000C75F8
			public override PartyBase GetOppositeParty()
			{
				return this._caravan.Party;
			}

			// Token: 0x06001745 RID: 5957 RVA: 0x000C9415 File Offset: 0x000C7615
			public override void OnTransaction()
			{
				throw new NotImplementedException();
			}

			// Token: 0x04000B4A RID: 2890
			private MobileParty _caravan;
		}

		// Token: 0x02000321 RID: 801
		private class MerchantInventoryListener : InventoryListener
		{
			// Token: 0x06001746 RID: 5958 RVA: 0x000C941D File Offset: 0x000C761D
			public MerchantInventoryListener(SettlementComponent settlementComponent)
			{
				this._settlementComponent = settlementComponent;
			}

			// Token: 0x06001747 RID: 5959 RVA: 0x000C9430 File Offset: 0x000C7630
			public override TextObject GetTraderName()
			{
				return this._settlementComponent.Owner.Name;
			}

			// Token: 0x06001748 RID: 5960 RVA: 0x000C9454 File Offset: 0x000C7654
			public override PartyBase GetOppositeParty()
			{
				return this._settlementComponent.Owner;
			}

			// Token: 0x06001749 RID: 5961 RVA: 0x000C9474 File Offset: 0x000C7674
			public override int GetGold()
			{
				return this._settlementComponent.Gold;
			}

			// Token: 0x0600174A RID: 5962 RVA: 0x000C9491 File Offset: 0x000C7691
			public override void SetGold(int gold)
			{
				this._settlementComponent.ChangeGold(gold - this._settlementComponent.Gold);
			}

			// Token: 0x0600174B RID: 5963 RVA: 0x000C94AD File Offset: 0x000C76AD
			public override void OnTransaction()
			{
				throw new NotImplementedException();
			}

			// Token: 0x04000B4B RID: 2891
			private SettlementComponent _settlementComponent;
		}
	}
}
