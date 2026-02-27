using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000152 RID: 338
	public class MeritTradeLogic
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0005A954 File Offset: 0x00058B54
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x0005A95C File Offset: 0x00058B5C
		public bool DisableNetwork { get; set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x0005A965 File Offset: 0x00058B65
		// (set) Token: 0x060008DF RID: 2271 RVA: 0x0005A96D File Offset: 0x00058B6D
		public Action<int> TotalAmountChange { get; set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0005A976 File Offset: 0x00058B76
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x0005A97E File Offset: 0x00058B7E
		public Action DonationXpChange { get; set; }

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060008E2 RID: 2274 RVA: 0x0005A988 File Offset: 0x00058B88
		// (remove) Token: 0x060008E3 RID: 2275 RVA: 0x0005A9C0 File Offset: 0x00058BC0
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event MeritTradeLogic.AfterResetDelegate AfterReset;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060008E4 RID: 2276 RVA: 0x0005A9F8 File Offset: 0x00058BF8
		// (remove) Token: 0x060008E5 RID: 2277 RVA: 0x0005AA30 File Offset: 0x00058C30
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event MeritTradeLogic.ProcessResultListDelegate AfterTransfer;

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0005AA65 File Offset: 0x00058C65
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x0005AA6D File Offset: 0x00058C6D
		public TroopRoster RightMemberRoster { get; private set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0005AA76 File Offset: 0x00058C76
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0005AA7E File Offset: 0x00058C7E
		public TroopRoster LeftMemberRoster { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x0005AA87 File Offset: 0x00058C87
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x0005AA8F File Offset: 0x00058C8F
		public CharacterObject InitialEquipmentCharacter { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x0005AA98 File Offset: 0x00058C98
		// (set) Token: 0x060008ED RID: 2285 RVA: 0x0005AAA0 File Offset: 0x00058CA0
		public bool IsTrading { get; private set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x0005AAA9 File Offset: 0x00058CA9
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x0005AAB1 File Offset: 0x00058CB1
		public bool IsSpecialActionsPermitted { get; private set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x0005AABA File Offset: 0x00058CBA
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x0005AAC2 File Offset: 0x00058CC2
		public CharacterObject OwnerCharacter { get; private set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x0005AACB File Offset: 0x00058CCB
		// (set) Token: 0x060008F3 RID: 2291 RVA: 0x0005AAD3 File Offset: 0x00058CD3
		public MobileParty OwnerParty { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0005AADC File Offset: 0x00058CDC
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0005AAE4 File Offset: 0x00058CE4
		public PartyBase OtherParty { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0005AAED File Offset: 0x00058CED
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x0005AAF5 File Offset: 0x00058CF5
		public IMarketData MarketData { get; private set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0005AAFE File Offset: 0x00058CFE
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0005AB06 File Offset: 0x00058D06
		public TextObject LeftRosterName { get; private set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0005AB0F File Offset: 0x00058D0F
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0005AB17 File Offset: 0x00058D17
		public bool IsDiscardDonating { get; private set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0005AB20 File Offset: 0x00058D20
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0005AB28 File Offset: 0x00058D28
		public bool IsOtherPartyFromPlayerClan { get; private set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0005AB31 File Offset: 0x00058D31
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0005AB39 File Offset: 0x00058D39
		public InventoryListener InventoryListener { get; private set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0005AB44 File Offset: 0x00058D44
		public int TotalAmount
		{
			get
			{
				return this.TransactionDebt;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0005AB5C File Offset: 0x00058D5C
		public PartyBase OppositePartyFromListener
		{
			get
			{
				return this.InventoryListener.GetOppositeParty();
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0005AB7C File Offset: 0x00058D7C
		public SettlementComponent CurrentSettlementComponent
		{
			get
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				bool flag = currentSettlement == null;
				SettlementComponent result;
				if (flag)
				{
					result = null;
				}
				else
				{
					result = currentSettlement.SettlementComponent;
				}
				return result;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0005ABA8 File Offset: 0x00058DA8
		public MobileParty CurrentMobileParty
		{
			get
			{
				bool flag = PlayerEncounter.Current != null;
				MobileParty result;
				if (flag)
				{
					result = PlayerEncounter.EncounteredParty.MobileParty;
				}
				else
				{
					MapEvent mapEvent = PartyBase.MainParty.MapEvent;
					bool flag2 = mapEvent == null;
					bool flag3;
					if (flag2)
					{
						flag3 = false;
					}
					else
					{
						PartyBase leaderParty = mapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide);
						flag3 = (((leaderParty != null) ? leaderParty.MobileParty : null) != null);
					}
					bool flag4 = flag3;
					if (flag4)
					{
						result = PartyBase.MainParty.MapEvent.GetLeaderParty(PartyBase.MainParty.OpponentSide).MobileParty;
					}
					else
					{
						result = null;
					}
				}
				return result;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0005AC40 File Offset: 0x00058E40
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x0005AC58 File Offset: 0x00058E58
		public int TransactionDebt
		{
			get
			{
				return this._transactionDebt;
			}
			private set
			{
				bool flag = value != this._transactionDebt;
				if (flag)
				{
					this._transactionDebt = value;
					this.TotalAmountChange(this._transactionDebt);
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0005AC94 File Offset: 0x00058E94
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0005ACAC File Offset: 0x00058EAC
		public float XpGainFromDonations
		{
			get
			{
				return this._xpGainFromDonations;
			}
			private set
			{
				bool flag = value != this._xpGainFromDonations;
				if (flag)
				{
					this._xpGainFromDonations = value;
					bool flag2 = this._xpGainFromDonations < 0f;
					if (flag2)
					{
						this._xpGainFromDonations = 0f;
					}
					Action donationXpChange = this.DonationXpChange;
					bool flag3 = donationXpChange == null;
					if (!flag3)
					{
						donationXpChange();
					}
				}
			}
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0005AD0C File Offset: 0x00058F0C
		public MeritTradeLogic(MobileParty ownerParty, CharacterObject ownerCharacter, PartyBase merchantParty)
		{
			this._rosters = new ItemRoster[2];
			this._rostersBackup = new ItemRoster[2];
			this.OwnerParty = ownerParty;
			this.OwnerCharacter = ownerCharacter;
			this.OtherParty = merchantParty;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0005AD6E File Offset: 0x00058F6E
		public MeritTradeLogic(PartyBase merchantParty) : this(MobileParty.MainParty, CharacterObject.PlayerCharacter, merchantParty)
		{
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0005AD84 File Offset: 0x00058F84
		public void Initialize(ItemRoster leftItemRoster, MobileParty party, bool isTrading, bool isSpecialActionsPermitted, CharacterObject initialCharacterOfRightRoster, MeritTradeScreenManager.InventoryCategoryType merchantItemType, IMarketData marketData, bool useBasePrices, TextObject leftRosterName = null, TroopRoster leftMemberRoster = null)
		{
			this.Initialize(leftItemRoster, party.ItemRoster, party.MemberRoster, isTrading, isSpecialActionsPermitted, initialCharacterOfRightRoster, merchantItemType, marketData, useBasePrices, leftRosterName, leftMemberRoster);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0005ADB8 File Offset: 0x00058FB8
		public void Initialize(ItemRoster leftItemRoster, ItemRoster rightItemRoster, TroopRoster rightMemberRoster, bool isTrading, bool isSpecialActionsPermitted, CharacterObject initialCharacterOfRightRoster, MeritTradeScreenManager.InventoryCategoryType merchantItemType, IMarketData marketData, bool useBasePrices, TextObject leftRosterName = null, TroopRoster leftMemberRoster = null)
		{
			this.MarketData = marketData;
			this.TransactionDebt = 0;
			this.MerchantItemType = merchantItemType;
			this.InventoryListener = new FakeInventoryListener();
			this._useBasePrices = useBasePrices;
			this.LeftRosterName = leftRosterName;
			this.IsTrading = isTrading;
			this.IsSpecialActionsPermitted = isSpecialActionsPermitted;
			this.InitializeRosters(leftItemRoster, rightItemRoster, rightMemberRoster, initialCharacterOfRightRoster, leftMemberRoster);
			this._transactionHistory.Clear();
			this.InitializeCategoryAverages();
			this.IsDiscardDonating = ((MeritTradeScreenManager.Instance.CurrentMode == null && !Game.Current.CheatMode) || MeritTradeScreenManager.Instance.CurrentMode == 2);
			this.InitializeXpGainFromDonations();
			PartyBase otherParty = this.OtherParty;
			bool flag = otherParty == null;
			Clan clan;
			if (flag)
			{
				clan = null;
			}
			else
			{
				MobileParty mobileParty = otherParty.MobileParty;
				clan = ((mobileParty != null) ? mobileParty.ActualClan : null);
			}
			bool flag2 = clan == Hero.MainHero.Clan;
			if (flag2)
			{
				this.IsOtherPartyFromPlayerClan = true;
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0005AEAD File Offset: 0x000590AD
		private void InitializeRosters(ItemRoster leftItemRoster, ItemRoster rightItemRoster, TroopRoster rightMemberRoster, CharacterObject initialCharacterOfRightRoster, TroopRoster leftMemberRoster = null)
		{
			this._rosters[0] = leftItemRoster;
			this._rosters[1] = rightItemRoster;
			this.RightMemberRoster = rightMemberRoster;
			this.LeftMemberRoster = leftMemberRoster;
			this.InitialEquipmentCharacter = initialCharacterOfRightRoster;
			this.SetCurrentStateAsInitial();
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0005AEE4 File Offset: 0x000590E4
		public int GetItemTotalPrice(ItemRosterElement itemRosterElement, int absStockChange, out int lastPrice, bool isBuying)
		{
			lastPrice = this.GetItemPrice(itemRosterElement, isBuying);
			return lastPrice;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0005AF03 File Offset: 0x00059103
		public void SetPlayerAcceptTraderOffer()
		{
			this._playerAcceptsTraderOffer = true;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0005AF10 File Offset: 0x00059110
		public bool DoneLogic()
		{
			bool isPreviewingItem = this.IsPreviewingItem;
			bool result;
			if (isPreviewingItem)
			{
				result = false;
			}
			else
			{
				SettlementComponent currentSettlementComponent = this.CurrentSettlementComponent;
				MobileParty currentMobileParty = this.CurrentMobileParty;
				PartyBase partyBase = null;
				bool flag = currentMobileParty != null;
				if (flag)
				{
					partyBase = currentMobileParty.Party;
				}
				else
				{
					bool flag2 = currentSettlementComponent != null;
					if (flag2)
					{
						partyBase = currentSettlementComponent.Owner;
					}
				}
				bool flag3 = !this._playerAcceptsTraderOffer;
				if (flag3)
				{
					InventoryListener inventoryListener = this.InventoryListener;
					int? num = ((inventoryListener != null) ? new int?(inventoryListener.GetGold()) : null) + this.TotalAmount;
					int num2 = 0;
					bool flag4 = num.GetValueOrDefault() < num2 & num != null;
				}
				int merit = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero).Merit;
				bool flag5 = this.InventoryListener != null && this.IsTrading && merit - this.TotalAmount < 0;
				if (flag5)
				{
					MBInformationManager.AddQuickInformation(new TextObject("你的功勛值不足", null), 0, null, "");
					result = false;
				}
				else
				{
					bool playerAcceptsTraderOffer = this._playerAcceptsTraderOffer;
					if (playerAcceptsTraderOffer)
					{
						this._playerAcceptsTraderOffer = false;
						bool flag6 = this.InventoryListener != null;
						if (flag6)
						{
							int gold = this.InventoryListener.GetGold();
							this.TransactionDebt = -gold;
						}
					}
					bool flag7 = this.OwnerCharacter != null && this.OwnerCharacter.HeroObject != null && this.IsTrading;
					if (flag7)
					{
						bool flag8 = this.TotalAmount != 0;
						if (flag8)
						{
							HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
							heroActiveOfficialPosition.ApplyMeritChange(-this.TotalAmount);
							MBInformationManager.AddQuickInformation(new TextObject(string.Format("使用了 {0} 點功勛,從軍需官處兌換了軍備物資。", Math.Abs(this.TotalAmount)), null), 0, null, "");
						}
						bool flag9 = currentSettlementComponent != null && currentSettlementComponent.IsTown && this.OwnerCharacter.GetPerkValue(DefaultPerks.Trade.TrickleDown);
						if (flag9)
						{
							int num3 = 0;
							List<ValueTuple<ItemRosterElement, int>> boughtItems = this._transactionHistory.GetBoughtItems();
							int num4 = 0;
							while (boughtItems != null && num4 < boughtItems.Count)
							{
								ItemObject item = boughtItems[num4].Item1.EquipmentElement.Item;
								bool flag10 = item != null && item.IsTradeGood;
								if (flag10)
								{
									num3 += boughtItems[num4].Item2;
								}
								num4++;
							}
							bool flag11 = num3 >= 10000;
							if (flag11)
							{
								for (int i = 0; i < currentSettlementComponent.Settlement.Notables.Count; i++)
								{
									bool isMerchant = currentSettlementComponent.Settlement.Notables[i].IsMerchant;
									if (isMerchant)
									{
										ChangeRelationAction.ApplyRelationChangeBetweenHeroes(currentSettlementComponent.Settlement.Notables[i], this.OwnerCharacter.HeroObject, MathF.Floor(DefaultPerks.Trade.TrickleDown.PrimaryBonus), true);
									}
								}
							}
						}
					}
					bool isDiscardDonating = this.IsDiscardDonating;
					if (isDiscardDonating)
					{
						CampaignEventDispatcher.Instance.OnItemsDiscardedByPlayer(this._rosters[0]);
					}
					CampaignEventDispatcher.Instance.OnPlayerInventoryExchange(this._transactionHistory.GetBoughtItems(), this._transactionHistory.GetSoldItems(), this.IsTrading);
					bool flag12 = currentSettlementComponent != null && this.InventoryListener != null && this.IsTrading;
					if (flag12)
					{
						this.InventoryListener.SetGold(this.InventoryListener.GetGold() + this.TotalAmount);
					}
					else
					{
						bool flag13 = ((currentMobileParty != null) ? currentMobileParty.Party.LeaderHero : null) != null && this.IsTrading;
						if (flag13)
						{
							GiveGoldAction.ApplyBetweenCharacters(null, this.CurrentMobileParty.Party.LeaderHero, this.TotalAmount, false);
							bool flag14 = this.CurrentMobileParty.Party.LeaderHero.CompanionOf != null;
							if (flag14)
							{
								this.CurrentMobileParty.AddTaxGold((int)((float)this.TotalAmount * 0.1f));
							}
						}
						else
						{
							bool flag15 = partyBase != null && partyBase.LeaderHero == null && this.IsTrading;
							if (flag15)
							{
								GiveGoldAction.ApplyForCharacterToParty(null, partyBase, this.TotalAmount, false);
							}
						}
					}
					this._partyInitialEquipment = new MeritTradeLogic.PartyEquipment(this.OwnerParty);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0005B390 File Offset: 0x00059590
		public List<ValueTuple<ItemRosterElement, int>> GetBoughtItems()
		{
			return this._transactionHistory.GetBoughtItems();
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0005B3B0 File Offset: 0x000595B0
		public List<ValueTuple<ItemRosterElement, int>> GetSoldItems()
		{
			return this._transactionHistory.GetSoldItems();
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0005B3D0 File Offset: 0x000595D0
		private void InitializeCategoryAverages()
		{
			bool flag = Campaign.Current != null && Settlement.CurrentSettlement != null;
			if (flag)
			{
				Town town = Settlement.CurrentSettlement.IsVillage ? Settlement.CurrentSettlement.Village.Bound.Town : Settlement.CurrentSettlement.Town;
				foreach (ItemCategory itemCategory in ItemCategories.All)
				{
					float num = 0f;
					for (int i = 0; i < Town.AllTowns.Count; i++)
					{
						bool flag2 = Town.AllTowns[i] != town;
						if (flag2)
						{
							num += Town.AllTowns[i].MarketData.GetPriceFactor(itemCategory);
						}
					}
					float num2 = num / (float)(Town.AllTowns.Count - 1);
					this._itemCategoryAverages.Add(itemCategory, num2);
					Debug.Print(string.Format("Average value of {0} : {1}", itemCategory.GetName(), num2), 0, 12, 17592186044416UL);
				}
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0005B518 File Offset: 0x00059718
		private void InitializeXpGainFromDonations()
		{
			this.XpGainFromDonations = 0f;
			bool flag = PerkHelper.PlayerHasAnyItemDonationPerk();
			bool flag2 = MeritTradeScreenManager.Instance.CurrentMode == 2;
			bool flag3 = flag && flag2;
			if (flag3)
			{
				this.XpGainFromDonations = (float)Campaign.Current.Models.ItemDiscardModel.GetXpBonusForDiscardingItems(this._rosters[0]);
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0005B574 File Offset: 0x00059774
		private void HandleDonationOnTransferItem(ItemRosterElement rosterElement, int amount, bool isBuying, bool isSelling)
		{
			ItemObject item = rosterElement.EquipmentElement.Item;
			ItemDiscardModel itemDiscardModel = Campaign.Current.Models.ItemDiscardModel;
			bool flag = this.IsDiscardDonating && (isSelling || isBuying) && item != null;
			if (flag)
			{
				this.XpGainFromDonations += (float)(itemDiscardModel.GetXpBonusForDiscardingItem(item, amount) * (isSelling ? 1 : -1));
			}
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0005B5E0 File Offset: 0x000597E0
		public float GetAveragePriceFactorItemCategory(ItemCategory category)
		{
			bool flag = this._itemCategoryAverages.ContainsKey(category);
			float result;
			if (flag)
			{
				result = this._itemCategoryAverages[category];
			}
			else
			{
				result = -99f;
			}
			return result;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0005B618 File Offset: 0x00059818
		public bool IsThereAnyChanges()
		{
			return this.IsThereAnyChangeBetweenRosters(this._rosters[1], this._rostersBackup[1]) || !this._partyInitialEquipment.IsEqual(new MeritTradeLogic.PartyEquipment(this.OwnerParty));
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0005B660 File Offset: 0x00059860
		private bool IsThereAnyChangeBetweenRosters(ItemRoster roster1, ItemRoster roster2)
		{
			bool flag = roster1.Count != roster2.Count;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				using (IEnumerator<ItemRosterElement> enumerator = roster1.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ItemRosterElement item = enumerator.Current;
						bool flag2 = !roster2.Any((ItemRosterElement e) => e.IsEqualTo(item));
						if (flag2)
						{
							return true;
						}
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0005B6F8 File Offset: 0x000598F8
		public void Reset(bool fromCancel)
		{
			this.ResetLogic(fromCancel);
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0005B704 File Offset: 0x00059904
		private void ResetLogic(bool fromCancel)
		{
			Debug.Print("MeritTradeLogic::Reset", 0, 12, 17592186044416UL);
			for (int i = 0; i < 2; i++)
			{
				this._rosters[i].Clear();
				this._rosters[i].Add(this._rostersBackup[i]);
			}
			this.TransactionDebt = 0;
			this._transactionHistory.Clear();
			this.InitializeXpGainFromDonations();
			this._partyInitialEquipment.ResetEquipment(this.OwnerParty);
			MeritTradeLogic.AfterResetDelegate afterReset = this.AfterReset;
			bool flag = afterReset != null;
			if (flag)
			{
				afterReset(this, fromCancel);
			}
			List<SGTransferCommandResult> resultList = new List<SGTransferCommandResult>();
			bool flag2 = !fromCancel;
			if (flag2)
			{
				this.OnAfterTransfer(resultList);
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0005B7C4 File Offset: 0x000599C4
		public bool CanPlayerCompleteTransaction()
		{
			return !this.IsPreviewingItem || !this.IsTrading || this.TotalAmount <= 0 || (this.TotalAmount >= 0 && this.OwnerCharacter.HeroObject.Gold - this.TotalAmount >= 0);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0005B81C File Offset: 0x00059A1C
		public bool CanSlaughterItem(ItemRosterElement element, MeritTradeLogic.InventorySide sideOfItem)
		{
			return (!this.IsTrading || this._transactionHistory.IsEmpty) && this.IsSpecialActionsPermitted && this.IsSlaughterable(element.EquipmentElement.Item) && sideOfItem == MeritTradeLogic.InventorySide.PlayerInventory && element.Amount > 0 && !this._transactionHistory.GetBoughtItems().Any((ValueTuple<ItemRosterElement, int> i) => i.Item1.EquipmentElement.Item == element.EquipmentElement.Item);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0005B8A8 File Offset: 0x00059AA8
		public bool IsSlaughterable(ItemObject item)
		{
			return item.Type == 19 || item.Type == 1;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0005B8D0 File Offset: 0x00059AD0
		public bool CanDonateItem(ItemRosterElement element, MeritTradeLogic.InventorySide sideOfItem)
		{
			return Game.Current.IsDevelopmentMode && this.IsSpecialActionsPermitted && element.Amount > 0 && this.IsDonatable(element.EquipmentElement.Item) && sideOfItem == MeritTradeLogic.InventorySide.PlayerInventory;
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0005B920 File Offset: 0x00059B20
		public bool IsDonatable(ItemObject item)
		{
			return item.Type == 5 || item.Type == 13 || item.Type == 6 || item.Type == 8 || item.Type == 18 || item.Type == 22 || item.Type == 21 || item.Type == 9 || item.Type == 15 || item.Type == 12 || item.Type == 23 || item.Type == 14 || item.Type == 17 || item.Type == 2 || item.Type == 16 || item.Type == 4 || item.Type == 7 || item.Type == 10 || item.Type == 3;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0005B9FE File Offset: 0x00059BFE
		public void SetInventoryListener(InventoryListener inventoryListener)
		{
			this.InventoryListener = inventoryListener;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0005BA0C File Offset: 0x00059C0C
		public int GetItemPrice(ItemRosterElement itemRosterElement, bool isBuying = false)
		{
			TKBodyguardMarketData tkbodyguardMarketData = new TKBodyguardMarketData();
			int price = tkbodyguardMarketData.GetPrice(itemRosterElement.EquipmentElement, null, false, null);
			return price / 10 * 3;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0005BA3C File Offset: 0x00059C3C
		public int GetCostOfItemRosterElement(ItemRosterElement itemRosterElement, MeritTradeLogic.InventorySide side)
		{
			bool isBuying = side == MeritTradeLogic.InventorySide.OtherInventory && this.IsTrading;
			return this.GetItemPrice(itemRosterElement, isBuying);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0005BA64 File Offset: 0x00059C64
		private void OnAfterTransfer(List<SGTransferCommandResult> resultList)
		{
			MeritTradeLogic.ProcessResultListDelegate afterTransfer = this.AfterTransfer;
			bool flag = afterTransfer != null;
			if (flag)
			{
				afterTransfer(this, resultList);
			}
			foreach (SGTransferCommandResult sgtransferCommandResult in resultList)
			{
				bool flag2 = sgtransferCommandResult.EffectedNumber > 0;
				if (flag2)
				{
					Game.Current.EventManager.TriggerEvent<InventoryTransferItemEvent>(new InventoryTransferItemEvent(sgtransferCommandResult.EffectedItemRosterElement.EquipmentElement.Item, sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.PlayerInventory));
				}
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0005BB14 File Offset: 0x00059D14
		public void AddTransferCommand(SGTransferCommand command)
		{
			bool whetherToDisableFurtherTransfer = true;
			bool flag = this.AllowThisTransfer(command, out whetherToDisableFurtherTransfer);
			if (flag)
			{
				this.ProcessTransferCommand(command, false, whetherToDisableFurtherTransfer);
			}
			else
			{
				MBInformationManager.AddQuickInformation(new TextObject("無法在【兌換功勛】處，售賣自身物品來獲得功勛。", null), 0, null, "");
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0005BB5C File Offset: 0x00059D5C
		public void AddTransferCommands(IEnumerable<SGTransferCommand> commands, bool isTransferAllFromOther = false)
		{
			foreach (SGTransferCommand command in commands)
			{
				this.ProcessTransferCommand(command, isTransferAllFromOther, false);
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0005BBAC File Offset: 0x00059DAC
		public bool CheckItemRosterHasElement(MeritTradeLogic.InventorySide side, ItemRosterElement rosterElement, int number)
		{
			int num = this._rosters[(int)side].FindIndexOfElement(rosterElement.EquipmentElement);
			return num != -1 && this._rosters[(int)side].GetElementCopyAtIndex(num).Amount >= number;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0005BBF8 File Offset: 0x00059DF8
		private void ProcessTransferCommand(SGTransferCommand command, bool isTransferAllFromOther = false, bool whetherToDisableFurtherTransfer = false)
		{
			List<SGTransferCommandResult> resultList = this.TransferItem(ref command, isTransferAllFromOther, whetherToDisableFurtherTransfer);
			this.OnAfterTransfer(resultList);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0005BC1C File Offset: 0x00059E1C
		private List<SGTransferCommandResult> TransferItem(ref SGTransferCommand transferCommand, bool isTransferAllFromOther = false, bool whetherToDisableFurtherTransfer = false)
		{
			List<SGTransferCommandResult> list = new List<SGTransferCommandResult>();
			Debug.Print(string.Format("TransferItem Name: {0} | From: {1} To: {2} | Amount: {3}", new object[]
			{
				transferCommand.ElementToTransfer.EquipmentElement.Item.Name.ToString(),
				transferCommand.FromSide,
				transferCommand.ToSide,
				transferCommand.Amount
			}), 0, 12, 17592186044416UL);
			bool flag = transferCommand.ElementToTransfer.EquipmentElement.Item != null && MeritTradeLogic.TransferIsMovementValid(ref transferCommand) && this.DoesTransferItemExist(ref transferCommand);
			if (flag)
			{
				int num = 0;
				bool flag2 = false;
				bool flag3 = transferCommand.FromSide != MeritTradeLogic.InventorySide.Equipment && transferCommand.FromSide != MeritTradeLogic.InventorySide.None;
				if (flag3)
				{
					int num2 = this._rosters[(int)transferCommand.FromSide].FindIndexOfElement(transferCommand.ElementToTransfer.EquipmentElement);
					ItemRosterElement elementCopyAtIndex = this._rosters[(int)transferCommand.FromSide].GetElementCopyAtIndex(num2);
					flag2 = (transferCommand.Amount == elementCopyAtIndex.Amount);
				}
				bool flag4 = this.IsSell(transferCommand.FromSide, transferCommand.ToSide);
				bool flag5 = this.IsBuy(transferCommand.FromSide, transferCommand.ToSide);
				for (int i = 0; i < transferCommand.Amount; i++)
				{
					bool flag6 = transferCommand.ToSide == MeritTradeLogic.InventorySide.Equipment && transferCommand.CharacterEquipment[transferCommand.ToEquipmentIndex].Item != null;
					if (flag6)
					{
						SGTransferCommand sgtransferCommand = SGTransferCommand.Transfer(1, MeritTradeLogic.InventorySide.Equipment, MeritTradeLogic.InventorySide.PlayerInventory, new ItemRosterElement(transferCommand.CharacterEquipment[transferCommand.ToEquipmentIndex], 1), transferCommand.ToEquipmentIndex, -1, transferCommand.Character, transferCommand.IsCivilianEquipment);
						list.AddRange(this.TransferItem(ref sgtransferCommand, isTransferAllFromOther, whetherToDisableFurtherTransfer));
					}
					ItemRosterElement elementToTransfer = transferCommand.ElementToTransfer;
					int itemPrice = this.GetItemPrice(transferCommand.ElementToTransfer, flag5);
					bool flag7 = flag5 || flag4;
					if (flag7)
					{
						this._transactionHistory.RecordTransaction(transferCommand.ElementToTransfer, flag4, itemPrice);
					}
					bool isTrading = this.IsTrading;
					if (isTrading)
					{
						bool flag8 = flag5;
						if (flag8)
						{
							num += itemPrice;
						}
						else
						{
							bool flag9 = flag4;
							if (flag9)
							{
								num -= itemPrice;
							}
						}
					}
					bool flag10 = transferCommand.FromSide == MeritTradeLogic.InventorySide.Equipment;
					if (flag10)
					{
						ItemRosterElement itemRosterElement;
						itemRosterElement..ctor(transferCommand.CharacterEquipment[transferCommand.FromEquipmentIndex], transferCommand.Amount);
						int amount = itemRosterElement.Amount;
						itemRosterElement.Amount = amount - 1;
						transferCommand.CharacterEquipment[transferCommand.FromEquipmentIndex] = itemRosterElement.EquipmentElement;
					}
					else
					{
						bool flag11 = transferCommand.FromSide == MeritTradeLogic.InventorySide.PlayerInventory || transferCommand.FromSide == MeritTradeLogic.InventorySide.OtherInventory;
						if (flag11)
						{
							this._rosters[(int)transferCommand.FromSide].AddToCounts(transferCommand.ElementToTransfer.EquipmentElement, -1);
						}
					}
					bool flag12 = transferCommand.ToSide == MeritTradeLogic.InventorySide.Equipment;
					if (flag12)
					{
						ItemRosterElement elementToTransfer2 = transferCommand.ElementToTransfer;
						elementToTransfer2.Amount = 1;
						transferCommand.CharacterEquipment[transferCommand.ToEquipmentIndex] = elementToTransfer2.EquipmentElement;
					}
					else
					{
						bool flag13 = transferCommand.ToSide == MeritTradeLogic.InventorySide.PlayerInventory || transferCommand.ToSide == MeritTradeLogic.InventorySide.OtherInventory;
						if (flag13)
						{
							this._rosters[(int)transferCommand.ToSide].AddToCounts(transferCommand.ElementToTransfer.EquipmentElement, 1);
						}
					}
				}
				bool flag14 = transferCommand.FromSide == MeritTradeLogic.InventorySide.Equipment;
				if (flag14)
				{
					ItemRosterElement effectedItemRosterElement;
					effectedItemRosterElement..ctor(transferCommand.CharacterEquipment[transferCommand.FromEquipmentIndex], transferCommand.Amount);
					int amount2 = effectedItemRosterElement.Amount;
					effectedItemRosterElement.Amount = amount2 - 1;
					list.Add(new SGTransferCommandResult(transferCommand.FromSide, effectedItemRosterElement, -transferCommand.Amount, effectedItemRosterElement.Amount, transferCommand.FromEquipmentIndex, transferCommand.Character, transferCommand.IsCivilianEquipment, isTransferAllFromOther, whetherToDisableFurtherTransfer));
				}
				else
				{
					bool flag15 = transferCommand.FromSide == MeritTradeLogic.InventorySide.PlayerInventory || transferCommand.FromSide == MeritTradeLogic.InventorySide.OtherInventory;
					if (flag15)
					{
						bool flag16 = flag2;
						if (flag16)
						{
							list.Add(new SGTransferCommandResult(transferCommand.FromSide, new ItemRosterElement(transferCommand.ElementToTransfer.EquipmentElement, 0), -transferCommand.Amount, 0, transferCommand.FromEquipmentIndex, transferCommand.Character, transferCommand.IsCivilianEquipment, isTransferAllFromOther, whetherToDisableFurtherTransfer));
						}
						else
						{
							int num3 = this._rosters[(int)transferCommand.FromSide].FindIndexOfElement(transferCommand.ElementToTransfer.EquipmentElement);
							ItemRosterElement elementCopyAtIndex2 = this._rosters[(int)transferCommand.FromSide].GetElementCopyAtIndex(num3);
							list.Add(new SGTransferCommandResult(transferCommand.FromSide, elementCopyAtIndex2, -transferCommand.Amount, elementCopyAtIndex2.Amount, transferCommand.FromEquipmentIndex, transferCommand.Character, transferCommand.IsCivilianEquipment, isTransferAllFromOther, whetherToDisableFurtherTransfer));
						}
					}
				}
				bool flag17 = transferCommand.ToSide == MeritTradeLogic.InventorySide.Equipment;
				if (flag17)
				{
					ItemRosterElement elementToTransfer3 = transferCommand.ElementToTransfer;
					elementToTransfer3.Amount = 1;
					list.Add(new SGTransferCommandResult(transferCommand.ToSide, elementToTransfer3, 1, 1, transferCommand.ToEquipmentIndex, transferCommand.Character, transferCommand.IsCivilianEquipment, isTransferAllFromOther, whetherToDisableFurtherTransfer));
				}
				else
				{
					bool flag18 = transferCommand.ToSide == MeritTradeLogic.InventorySide.PlayerInventory || transferCommand.ToSide == MeritTradeLogic.InventorySide.OtherInventory;
					if (flag18)
					{
						int num4 = this._rosters[(int)transferCommand.ToSide].FindIndexOfElement(transferCommand.ElementToTransfer.EquipmentElement);
						ItemRosterElement elementCopyAtIndex3 = this._rosters[(int)transferCommand.ToSide].GetElementCopyAtIndex(num4);
						list.Add(new SGTransferCommandResult(transferCommand.ToSide, elementCopyAtIndex3, transferCommand.Amount, elementCopyAtIndex3.Amount, transferCommand.ToEquipmentIndex, transferCommand.Character, transferCommand.IsCivilianEquipment, isTransferAllFromOther, whetherToDisableFurtherTransfer));
					}
				}
				this.HandleDonationOnTransferItem(transferCommand.ElementToTransfer, transferCommand.Amount, flag5, flag4);
				this.TransactionDebt += num;
			}
			return list;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0005C1F0 File Offset: 0x0005A3F0
		private bool IsSell(MeritTradeLogic.InventorySide fromSide, MeritTradeLogic.InventorySide toSide)
		{
			return toSide == MeritTradeLogic.InventorySide.OtherInventory && (fromSide == MeritTradeLogic.InventorySide.Equipment || fromSide == MeritTradeLogic.InventorySide.PlayerInventory);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0005C214 File Offset: 0x0005A414
		private bool IsBuy(MeritTradeLogic.InventorySide fromSide, MeritTradeLogic.InventorySide toSide)
		{
			return fromSide == MeritTradeLogic.InventorySide.OtherInventory && (toSide == MeritTradeLogic.InventorySide.Equipment || toSide == MeritTradeLogic.InventorySide.PlayerInventory);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0005C238 File Offset: 0x0005A438
		public void SlaughterItem(ItemRosterElement itemRosterElement)
		{
			List<SGTransferCommandResult> list = new List<SGTransferCommandResult>();
			EquipmentElement equipmentElement = itemRosterElement.EquipmentElement;
			int meatCount = equipmentElement.Item.HorseComponent.MeatCount;
			int hideCount = equipmentElement.Item.HorseComponent.HideCount;
			int num = this._rosters[1].AddToCounts(DefaultItems.Meat, meatCount);
			ItemRosterElement elementCopyAtIndex = this._rosters[1].GetElementCopyAtIndex(num);
			bool flag = itemRosterElement.Amount == 1;
			int num2 = this._rosters[1].AddToCounts(itemRosterElement.EquipmentElement, -1);
			bool flag2 = flag;
			if (flag2)
			{
				list.Add(new SGTransferCommandResult(MeritTradeLogic.InventorySide.PlayerInventory, new ItemRosterElement(equipmentElement, 0), -1, 0, -1, null, equipmentElement.Item.IsCivilian, false, false));
			}
			else
			{
				ItemRosterElement elementCopyAtIndex2 = this._rosters[1].GetElementCopyAtIndex(num2);
				list.Add(new SGTransferCommandResult(MeritTradeLogic.InventorySide.PlayerInventory, elementCopyAtIndex2, -1, elementCopyAtIndex2.Amount, -1, null, elementCopyAtIndex2.EquipmentElement.Item.IsCivilian, false, false));
			}
			list.Add(new SGTransferCommandResult(MeritTradeLogic.InventorySide.PlayerInventory, elementCopyAtIndex, meatCount, elementCopyAtIndex.Amount, -1, null, elementCopyAtIndex.EquipmentElement.Item.IsCivilian, false, false));
			bool flag3 = hideCount > 0;
			if (flag3)
			{
				int num3 = this._rosters[1].AddToCounts(DefaultItems.Hides, hideCount);
				ItemRosterElement elementCopyAtIndex3 = this._rosters[1].GetElementCopyAtIndex(num3);
				list.Add(new SGTransferCommandResult(MeritTradeLogic.InventorySide.PlayerInventory, elementCopyAtIndex3, hideCount, elementCopyAtIndex3.Amount, -1, null, elementCopyAtIndex3.EquipmentElement.Item.IsCivilian, false, false));
			}
			this.SetCurrentStateAsInitial();
			this.OnAfterTransfer(list);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0005C3D8 File Offset: 0x0005A5D8
		public void DonateItem(ItemRosterElement itemRosterElement)
		{
			bool flag = itemRosterElement.IsEmpty || itemRosterElement.EquipmentElement.Item == null;
			if (flag)
			{
				TKLog.Instance.Debug("DonateItem：捐献物品为空或无效，跳过");
			}
			else
			{
				List<SGTransferCommandResult> list = new List<SGTransferCommandResult>();
				MeritTradeLogic.InventorySide inventorySide = MeritTradeLogic.InventorySide.PlayerInventory;
				int tier = itemRosterElement.EquipmentElement.Item.Tier;
				int num = 100 * (tier + 1);
				bool flag2 = this._rosters == null || inventorySide >= (MeritTradeLogic.InventorySide)this._rosters.Length;
				if (flag2)
				{
					TKLog.Instance.Error("DonateItem：玩家物品名册为空或索引越界，跳过物品扣除");
				}
				else
				{
					int num2 = this._rosters[(int)inventorySide].AddToCounts(itemRosterElement.EquipmentElement, -1);
					bool flag3 = num2 < 0;
					if (flag3)
					{
						TKLog.Instance.Debug(string.Format("DonateItem：物品{0}扣除失败，索引={1}", itemRosterElement.EquipmentElement.Item.Name, num2));
					}
					else
					{
						ItemRoster itemRoster = this._rosters[(int)inventorySide];
						bool flag4 = itemRoster == null || num2 >= itemRoster.Count;
						if (flag4)
						{
							TKLog.Instance.Error(string.Format("DonateItem：物品名册索引越界，索引={0}，总数={1}", num2, (itemRoster != null) ? itemRoster.Count : 0));
						}
						else
						{
							ItemRosterElement elementCopyAtIndex = itemRoster.GetElementCopyAtIndex(num2);
							ItemObject item = elementCopyAtIndex.EquipmentElement.Item;
							bool isCivilianEquipment = item != null && item.IsCivilian;
							list.Add(new SGTransferCommandResult(inventorySide, elementCopyAtIndex, -1, elementCopyAtIndex.Amount, -1, null, isCivilianEquipment, false, false));
							bool flag5 = num > 0;
							if (flag5)
							{
								bool flag6 = PartyBase.MainParty == null || PartyBase.MainParty.MemberRoster == null;
								if (flag6)
								{
									TKLog.Instance.Debug("DonateItem：主队伍/成员名册为空，跳过经验分配");
									return;
								}
								MBList<TroopRosterElement> troopRoster = PartyBase.MainParty.MemberRoster.GetTroopRoster();
								List<TroopRosterElement> list2;
								if (troopRoster == null)
								{
									list2 = null;
								}
								else
								{
									list2 = troopRoster.Where(delegate(TroopRosterElement m)
									{
										CharacterObject character = m.Character;
										if (character != null && !character.IsHero)
										{
											CharacterObject[] upgradeTargets = character.UpgradeTargets;
											if (upgradeTargets != null && upgradeTargets.Length > 0)
											{
												return m.Character.StringId != TKCharacterObjectHelper.BodyguardCharacterId;
											}
										}
										return false;
									}).ToList<TroopRosterElement>();
								}
								List<TroopRosterElement> list3 = list2 ?? new List<TroopRosterElement>();
								bool flag7 = list3.Count == 0;
								if (flag7)
								{
									TKLog.Instance.Debug("DonateItem：无有效可升级部队，跳过经验分配");
									return;
								}
								TroopRosterElement randomElement = Extensions.GetRandomElement<TroopRosterElement>(list3);
								bool flag8 = randomElement.Character != null;
								if (flag8)
								{
									PartyBase.MainParty.MemberRoster.AddXpToTroop(num, randomElement.Character);
									TextObject name = randomElement.Character.Name;
									string text = (name != null) ? name.ToString() : null;
									bool flag9 = text == null;
									if (flag9)
									{
										return;
									}
									TextObject textObject = new TextObject("{=Kwja0a4s}Added {XPAMOUNT} amount of xp to {TROOPNAME}", null);
									textObject.SetTextVariable("XPAMOUNT", num);
									textObject.SetTextVariable("TROOPNAME", text);
									Debug.Print(textObject.ToString(), 0, 12, 17592186044416UL);
									MBInformationManager.AddQuickInformation(textObject, 0, null, "");
									TKLog.Instance.Debug(string.Format("DonateItem：为{0}分配{1}经验值", text, num));
								}
							}
							this.SetCurrentStateAsInitial();
							this.OnAfterTransfer(list);
							TKLog.Instance.Debug(string.Format("DonateItem：物品{0}捐献成功", itemRosterElement.EquipmentElement.Item.Name));
						}
					}
				}
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0005C738 File Offset: 0x0005A938
		private static bool TransferIsMovementValid(ref SGTransferCommand transferCommand)
		{
			bool isQuestItem = transferCommand.ElementToTransfer.EquipmentElement.IsQuestItem;
			if (isQuestItem)
			{
				BannerComponent bannerComponent = transferCommand.ElementToTransfer.EquipmentElement.Item.BannerComponent;
				bool flag = ((bannerComponent != null) ? bannerComponent.BannerEffect : null) == null || ((transferCommand.FromSide != MeritTradeLogic.InventorySide.PlayerInventory || transferCommand.ToSide != MeritTradeLogic.InventorySide.Equipment) && (transferCommand.FromSide != MeritTradeLogic.InventorySide.Equipment || transferCommand.ToSide != MeritTradeLogic.InventorySide.PlayerInventory));
				if (flag)
				{
					return false;
				}
			}
			bool result = false;
			bool flag2 = transferCommand.ToSide == MeritTradeLogic.InventorySide.Equipment;
			if (flag2)
			{
				InventoryItemType inventoryItemTypeOfItem = MeritTradeScreenManager.GetInventoryItemTypeOfItem(transferCommand.ElementToTransfer.EquipmentElement.Item);
				switch (transferCommand.ToEquipmentIndex)
				{
				case 0:
				case 1:
				case 2:
				case 3:
					result = (inventoryItemTypeOfItem == 1 || inventoryItemTypeOfItem == 2);
					break;
				case 4:
					result = (inventoryItemTypeOfItem == 4096);
					break;
				case 5:
					result = (inventoryItemTypeOfItem == 4);
					break;
				case 6:
					result = (inventoryItemTypeOfItem == 8);
					break;
				case 7:
					result = (inventoryItemTypeOfItem == 16);
					break;
				case 8:
					result = (inventoryItemTypeOfItem == 32);
					break;
				case 9:
					result = (inventoryItemTypeOfItem == 2048);
					break;
				case 10:
					result = (inventoryItemTypeOfItem == 64);
					break;
				case 11:
					result = (inventoryItemTypeOfItem == 128);
					break;
				}
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0005C8B4 File Offset: 0x0005AAB4
		private bool DoesTransferItemExist(ref SGTransferCommand transferCommand)
		{
			bool flag = transferCommand.FromSide == MeritTradeLogic.InventorySide.OtherInventory || transferCommand.FromSide == MeritTradeLogic.InventorySide.PlayerInventory;
			bool result;
			if (flag)
			{
				result = this.CheckItemRosterHasElement(transferCommand.FromSide, transferCommand.ElementToTransfer, transferCommand.Amount);
			}
			else
			{
				result = (transferCommand.FromSide == MeritTradeLogic.InventorySide.Equipment && transferCommand.CharacterEquipment[transferCommand.FromEquipmentIndex].Item != null && transferCommand.ElementToTransfer.EquipmentElement.IsEqualTo(transferCommand.CharacterEquipment[transferCommand.FromEquipmentIndex]));
			}
			return result;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0005C948 File Offset: 0x0005AB48
		public void TransferOne(ItemRosterElement itemRosterElement)
		{
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0005C94C File Offset: 0x0005AB4C
		public int GetElementCountOnSide(MeritTradeLogic.InventorySide side)
		{
			return this._rosters[(int)side].Count;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0005C96C File Offset: 0x0005AB6C
		public IEnumerable<ItemRosterElement> GetElementsInRoster(MeritTradeLogic.InventorySide side)
		{
			return this._rosters[(int)side];
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0005C988 File Offset: 0x0005AB88
		private void SetCurrentStateAsInitial()
		{
			for (int i = 0; i < this._rostersBackup.Length; i++)
			{
				this._rostersBackup[i] = new ItemRoster(this._rosters[i]);
			}
			this._partyInitialEquipment = new MeritTradeLogic.PartyEquipment(this.OwnerParty);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0005C9D8 File Offset: 0x0005ABD8
		public bool AllowThisTransfer(SGTransferCommand transferCommand, out bool whetherToDisableFurtherTransfer)
		{
			bool flag = transferCommand.ToSide == MeritTradeLogic.InventorySide.OtherInventory;
			bool result;
			if (flag)
			{
				ItemRosterElement elementToTransfer = transferCommand.ElementToTransfer;
				int num = 0;
				ItemRoster itemRosterToSearchFrom = this._rosters[1];
				num += this.GetItemCountFromItemRoster(itemRosterToSearchFrom, elementToTransfer);
				MeritTradeLogic.PartyEquipment partyEquipment = new MeritTradeLogic.PartyEquipment(this.OwnerParty);
				num += this.GetItemCountFromPartyEquipment(partyEquipment, elementToTransfer);
				int num2 = 0;
				ItemRoster itemRosterToSearchFrom2 = this._rostersBackup[1];
				num2 += this.GetItemCountFromItemRoster(itemRosterToSearchFrom2, elementToTransfer);
				num2 += this.GetItemCountFromPartyEquipment(this._partyInitialEquipment, elementToTransfer);
				bool flag2 = num - transferCommand.Amount < num2;
				if (flag2)
				{
					whetherToDisableFurtherTransfer = false;
					result = false;
				}
				else
				{
					bool flag3 = num - transferCommand.Amount == num2;
					if (flag3)
					{
						whetherToDisableFurtherTransfer = true;
					}
					else
					{
						whetherToDisableFurtherTransfer = false;
					}
					result = true;
				}
			}
			else
			{
				whetherToDisableFurtherTransfer = false;
				result = true;
			}
			return result;
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0005CAA8 File Offset: 0x0005ACA8
		private int GetItemCountFromItemRoster(ItemRoster itemRosterToSearchFrom, ItemRosterElement itemToSearch)
		{
			int result = 0;
			foreach (ItemRosterElement itemRosterElement in itemRosterToSearchFrom)
			{
				TKLog.Instance.Debug(string.Format("轉移物品時，物品欄物品={0}，待轉移物品={1}", itemRosterElement.EquipmentElement.GetModifiedItemName(), itemToSearch.EquipmentElement.GetModifiedItemName()));
				bool flag = itemRosterElement.EquipmentElement.IsEqualTo(itemToSearch.EquipmentElement);
				if (flag)
				{
					result = itemRosterElement.Amount;
					TKLog.Instance.Debug(string.Format("轉移物品時，發現相同物品欄物品={0} 數量={1}", itemRosterElement.EquipmentElement.GetModifiedItemName(), itemRosterElement.Amount));
					break;
				}
			}
			return result;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0005CB88 File Offset: 0x0005AD88
		private int GetItemCountFromPartyEquipment(MeritTradeLogic.PartyEquipment partyEquipment, ItemRosterElement itemToSearch)
		{
			int num = 0;
			foreach (KeyValuePair<CharacterObject, Equipment[]> keyValuePair in partyEquipment.CharacterEquipments)
			{
				CharacterObject key = keyValuePair.Key;
				Equipment[] value = keyValuePair.Value;
				Equipment equipment = value[0];
				bool flag = equipment != null;
				if (flag)
				{
					for (int i = 0; i < 12; i++)
					{
						EquipmentElement equipmentElement = equipment[i];
						bool flag2 = equipmentElement.Item != null;
						if (flag2)
						{
							TKLog.Instance.Debug(string.Format("轉移物品時，角色={0} 戰鬥裝備欄物品={1}", key.Name, equipmentElement.GetModifiedItemName()));
							bool flag3 = equipmentElement.IsEqualTo(itemToSearch.EquipmentElement);
							if (flag3)
							{
								num++;
								TKLog.Instance.Debug(string.Format("轉移物品時，發現相同裝備欄物品={0} 數量={1}", equipmentElement.GetModifiedItemName(), 1));
							}
						}
					}
				}
				Equipment equipment2 = value[1];
				bool flag4 = equipment2 != null;
				if (flag4)
				{
					for (int j = 0; j < 12; j++)
					{
						EquipmentElement equipmentElement2 = equipment2[j];
						bool flag5 = equipmentElement2.Item != null;
						if (flag5)
						{
							TKLog.Instance.Debug(string.Format("轉移物品時，角色={0} 平民裝備欄物品={1}", key.Name, equipmentElement2.GetModifiedItemName()));
							bool flag6 = equipmentElement2.IsEqualTo(itemToSearch.EquipmentElement);
							if (flag6)
							{
								num++;
								TKLog.Instance.Debug(string.Format("轉移物品時，發現相同裝備欄物品={0} 數量={1}", equipmentElement2.GetModifiedItemName(), 1));
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0005CD68 File Offset: 0x0005AF68
		public IEnumerable<ItemRosterElement> GetElementsInInitialRoster(MeritTradeLogic.InventorySide side)
		{
			return this._rostersBackup[(int)side];
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0005CD84 File Offset: 0x0005AF84
		public ItemRosterElement? FindItemFromSide(MeritTradeLogic.InventorySide side, EquipmentElement item)
		{
			int num = this._rosters[(int)side].FindIndexOfElement(item);
			bool flag = num >= 0;
			ItemRosterElement? result;
			if (flag)
			{
				result = new ItemRosterElement?(this._rosters[(int)side].ElementAt(num));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x04000476 RID: 1142
		private ItemRoster[] _rosters;

		// Token: 0x04000477 RID: 1143
		private ItemRoster[] _rostersBackup;

		// Token: 0x04000478 RID: 1144
		public bool IsPreviewingItem;

		// Token: 0x04000479 RID: 1145
		private MeritTradeLogic.PartyEquipment _partyInitialEquipment;

		// Token: 0x0400047A RID: 1146
		private float _xpGainFromDonations;

		// Token: 0x0400047B RID: 1147
		private int _transactionDebt;

		// Token: 0x0400047C RID: 1148
		private bool _playerAcceptsTraderOffer;

		// Token: 0x0400047D RID: 1149
		private MeritTradeLogic.TransactionHistory _transactionHistory = new MeritTradeLogic.TransactionHistory();

		// Token: 0x0400047E RID: 1150
		private Dictionary<ItemCategory, float> _itemCategoryAverages = new Dictionary<ItemCategory, float>();

		// Token: 0x0400047F RID: 1151
		private bool _useBasePrices;

		// Token: 0x04000480 RID: 1152
		public MeritTradeScreenManager.InventoryCategoryType MerchantItemType = MeritTradeScreenManager.InventoryCategoryType.None;

		// Token: 0x02000313 RID: 787
		public enum TransferType
		{
			// Token: 0x04000B31 RID: 2865
			Neutral,
			// Token: 0x04000B32 RID: 2866
			Sell,
			// Token: 0x04000B33 RID: 2867
			Buy
		}

		// Token: 0x02000314 RID: 788
		public enum InventorySide
		{
			// Token: 0x04000B35 RID: 2869
			OtherInventory,
			// Token: 0x04000B36 RID: 2870
			PlayerInventory,
			// Token: 0x04000B37 RID: 2871
			Equipment,
			// Token: 0x04000B38 RID: 2872
			None = -1
		}

		// Token: 0x02000315 RID: 789
		// (Invoke) Token: 0x06001712 RID: 5906
		public delegate void AfterResetDelegate(MeritTradeLogic MeritTradeLogic, bool fromCancel);

		// Token: 0x02000316 RID: 790
		// (Invoke) Token: 0x06001716 RID: 5910
		public delegate void TotalAmountChangeDelegate(int newTotalAmount);

		// Token: 0x02000317 RID: 791
		// (Invoke) Token: 0x0600171A RID: 5914
		public delegate void ProcessResultListDelegate(MeritTradeLogic MeritTradeLogic, List<SGTransferCommandResult> results);

		// Token: 0x02000318 RID: 792
		private class PartyEquipment
		{
			// Token: 0x17000403 RID: 1027
			// (get) Token: 0x0600171D RID: 5917 RVA: 0x000C8C9B File Offset: 0x000C6E9B
			// (set) Token: 0x0600171E RID: 5918 RVA: 0x000C8CA3 File Offset: 0x000C6EA3
			public Dictionary<CharacterObject, Equipment[]> CharacterEquipments { get; private set; }

			// Token: 0x0600171F RID: 5919 RVA: 0x000C8CAC File Offset: 0x000C6EAC
			public PartyEquipment(MobileParty party)
			{
				this.CharacterEquipments = new Dictionary<CharacterObject, Equipment[]>();
				this.InitializeCopyFrom(party);
			}

			// Token: 0x06001720 RID: 5920 RVA: 0x000C8CCC File Offset: 0x000C6ECC
			public void InitializeCopyFrom(MobileParty party)
			{
				this.CharacterEquipments = new Dictionary<CharacterObject, Equipment[]>();
				for (int i = 0; i < party.MemberRoster.Count; i++)
				{
					CharacterObject character = party.MemberRoster.GetElementCopyAtIndex(i).Character;
					bool isHero = character.IsHero;
					if (isHero)
					{
						this.CharacterEquipments.Add(character, new Equipment[]
						{
							new Equipment(character.Equipment),
							new Equipment(character.FirstCivilianEquipment)
						});
					}
				}
			}

			// Token: 0x06001721 RID: 5921 RVA: 0x000C8D50 File Offset: 0x000C6F50
			internal void ResetEquipment(MobileParty ownerParty)
			{
				foreach (KeyValuePair<CharacterObject, Equipment[]> keyValuePair in this.CharacterEquipments)
				{
					keyValuePair.Key.Equipment.FillFrom(keyValuePair.Value[0], true);
					keyValuePair.Key.FirstCivilianEquipment.FillFrom(keyValuePair.Value[1], true);
				}
			}

			// Token: 0x06001722 RID: 5922 RVA: 0x000C8DDC File Offset: 0x000C6FDC
			public void SetReference(MeritTradeLogic.PartyEquipment partyEquipment)
			{
				this.CharacterEquipments.Clear();
				this.CharacterEquipments = partyEquipment.CharacterEquipments;
			}

			// Token: 0x06001723 RID: 5923 RVA: 0x000C8DF8 File Offset: 0x000C6FF8
			public bool IsEqual(MeritTradeLogic.PartyEquipment partyEquipment)
			{
				bool flag = partyEquipment.CharacterEquipments.Keys.Count != this.CharacterEquipments.Keys.Count;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					foreach (CharacterObject characterObject in partyEquipment.CharacterEquipments.Keys)
					{
						bool flag2 = !this.CharacterEquipments.Keys.Contains(characterObject);
						if (flag2)
						{
							return false;
						}
						Equipment[] array;
						bool flag3 = !this.CharacterEquipments.TryGetValue(characterObject, out array);
						if (flag3)
						{
							return false;
						}
						Equipment[] array2;
						bool flag4 = !partyEquipment.CharacterEquipments.TryGetValue(characterObject, out array2) || array2.Length != array.Length;
						if (flag4)
						{
							return false;
						}
						for (int i = 0; i < array.Length; i++)
						{
							bool flag5 = !array[i].IsEquipmentEqualTo(array2[i]);
							if (flag5)
							{
								return false;
							}
						}
					}
					result = true;
				}
				return result;
			}
		}

		// Token: 0x02000319 RID: 793
		private class ItemLog : IReadOnlyCollection<int>, IEnumerable<int>, IEnumerable
		{
			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06001724 RID: 5924 RVA: 0x000C8F30 File Offset: 0x000C7130
			public bool IsSelling
			{
				get
				{
					return this._isSelling;
				}
			}

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x06001725 RID: 5925 RVA: 0x000C8F48 File Offset: 0x000C7148
			public int Count
			{
				get
				{
					return ((IReadOnlyCollection<int>)this._transactions).Count;
				}
			}

			// Token: 0x06001726 RID: 5926 RVA: 0x000C8F68 File Offset: 0x000C7168
			private void AddTransaction(int price, bool isSelling)
			{
				bool flag = Extensions.IsEmpty<int>(this._transactions);
				if (flag)
				{
					this._isSelling = isSelling;
				}
				this._transactions.Add(price);
			}

			// Token: 0x06001727 RID: 5927 RVA: 0x000C8F9C File Offset: 0x000C719C
			private void RemoveLastTransaction()
			{
				bool flag = !Extensions.IsEmpty<int>(this._transactions);
				if (flag)
				{
					this._transactions.RemoveAt(this._transactions.Count - 1);
				}
				else
				{
					Debug.FailedAssert("false", "C:\\Develop\\MB3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Inventory\\MeritTradeLogic.cs", "RemoveLastTransaction", 1141);
				}
			}

			// Token: 0x06001728 RID: 5928 RVA: 0x000C8FF4 File Offset: 0x000C71F4
			public void RecordTransaction(int price, bool isSelling)
			{
				bool flag = !Extensions.IsEmpty<int>(this._transactions) && isSelling != this._isSelling;
				if (flag)
				{
					this.RemoveLastTransaction();
				}
				else
				{
					this.AddTransaction(price, isSelling);
				}
			}

			// Token: 0x06001729 RID: 5929 RVA: 0x000C9038 File Offset: 0x000C7238
			public bool GetLastTransaction(out int price, out bool isSelling)
			{
				bool flag = Extensions.IsEmpty<int>(this._transactions);
				bool result;
				if (flag)
				{
					price = 0;
					isSelling = false;
					result = false;
				}
				else
				{
					price = this._transactions[this._transactions.Count - 1];
					isSelling = this._isSelling;
					result = true;
				}
				return result;
			}

			// Token: 0x0600172A RID: 5930 RVA: 0x000C9088 File Offset: 0x000C7288
			public IEnumerator<int> GetEnumerator()
			{
				return ((IEnumerable<int>)this._transactions).GetEnumerator();
			}

			// Token: 0x0600172B RID: 5931 RVA: 0x000C90A8 File Offset: 0x000C72A8
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<int>)this._transactions).GetEnumerator();
			}

			// Token: 0x04000B3A RID: 2874
			private List<int> _transactions = new List<int>();

			// Token: 0x04000B3B RID: 2875
			private bool _isSelling;
		}

		// Token: 0x0200031A RID: 794
		private class TransactionHistory
		{
			// Token: 0x0600172D RID: 5933 RVA: 0x000C90DC File Offset: 0x000C72DC
			internal void RecordTransaction(ItemRosterElement elementToTransfer, bool isSelling, int price)
			{
				MeritTradeLogic.ItemLog itemLog;
				bool flag = !this._transactionLogs.TryGetValue(elementToTransfer, out itemLog);
				if (flag)
				{
					itemLog = new MeritTradeLogic.ItemLog();
					this._transactionLogs[elementToTransfer] = itemLog;
				}
				itemLog.RecordTransaction(price, isSelling);
			}

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x0600172E RID: 5934 RVA: 0x000C9120 File Offset: 0x000C7320
			public bool IsEmpty
			{
				get
				{
					return Extensions.IsEmpty<KeyValuePair<ItemRosterElement, MeritTradeLogic.ItemLog>>(this._transactionLogs);
				}
			}

			// Token: 0x0600172F RID: 5935 RVA: 0x000C913D File Offset: 0x000C733D
			public void Clear()
			{
				this._transactionLogs.Clear();
			}

			// Token: 0x06001730 RID: 5936 RVA: 0x000C914C File Offset: 0x000C734C
			public bool GetLastTransfer(ItemRosterElement itemRosterElement, out int lastPrice, out bool lastIsSelling)
			{
				MeritTradeLogic.ItemLog itemLog;
				bool flag = this._transactionLogs.TryGetValue(itemRosterElement, out itemLog);
				lastPrice = 0;
				lastIsSelling = false;
				return flag && itemLog.GetLastTransaction(out lastPrice, out lastIsSelling);
			}

			// Token: 0x06001731 RID: 5937 RVA: 0x000C9184 File Offset: 0x000C7384
			internal List<ValueTuple<ItemRosterElement, int>> GetTransferredItems(bool isSelling)
			{
				List<ValueTuple<ItemRosterElement, int>> list = new List<ValueTuple<ItemRosterElement, int>>();
				foreach (KeyValuePair<ItemRosterElement, MeritTradeLogic.ItemLog> keyValuePair in this._transactionLogs)
				{
					bool flag = keyValuePair.Value.Count > 0 && !keyValuePair.Value.IsSelling == isSelling;
					if (flag)
					{
						int item = keyValuePair.Value.Sum();
						list.Add(new ValueTuple<ItemRosterElement, int>(new ItemRosterElement(keyValuePair.Key.EquipmentElement.Item, keyValuePair.Value.Count, keyValuePair.Key.EquipmentElement.ItemModifier), item));
					}
				}
				return list;
			}

			// Token: 0x06001732 RID: 5938 RVA: 0x000C9274 File Offset: 0x000C7474
			internal List<ValueTuple<ItemRosterElement, int>> GetBoughtItems()
			{
				return this.GetTransferredItems(true);
			}

			// Token: 0x06001733 RID: 5939 RVA: 0x000C9290 File Offset: 0x000C7490
			internal List<ValueTuple<ItemRosterElement, int>> GetSoldItems()
			{
				return this.GetTransferredItems(false);
			}

			// Token: 0x04000B3C RID: 2876
			private Dictionary<ItemRosterElement, MeritTradeLogic.ItemLog> _transactionLogs = new Dictionary<ItemRosterElement, MeritTradeLogic.ItemLog>();
		}
	}
}
