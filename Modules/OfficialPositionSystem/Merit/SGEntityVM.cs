using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000156 RID: 342
	public class SGEntityVM : EntityVM
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0005E246 File Offset: 0x0005C446
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0005E24E File Offset: 0x0005C44E
		public MeritTradeLogic.InventorySide InventorySide { get; private set; }

		// Token: 0x06000974 RID: 2420 RVA: 0x0005E257 File Offset: 0x0005C457
		public SGEntityVM()
		{
			base.StringId = "";
			base.ImageIdentifier = new ImageIdentifierVM(0);
			this._itemType = -1;
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0005E28C File Offset: 0x0005C48C
		public SGEntityVM(MeritTradeLogic inventoryLogic, bool isHeroFemale, bool enableTransfer, bool canCharacterUseItem, InventoryMode usageType, ItemRosterElement newItem, MeritTradeLogic.InventorySide inventorySide, string fiveStackShortcutKeyText, string entireStackShortcutKeyText, int itemCost = 0, EquipmentIndex? itemType = -1)
		{
			bool flag = newItem.EquipmentElement.Item == null;
			if (!flag)
			{
				this._fiveStackShortcutKeyText = fiveStackShortcutKeyText;
				this._entireStackShortcutKeyText = entireStackShortcutKeyText;
				this._usageType = usageType;
				this._tradeGoodConceptObj = Concept.All.SingleOrDefault((Concept c) => c.StringId == "str_game_objects_trade_goods");
				this._itemConceptObj = Concept.All.SingleOrDefault((Concept c) => c.StringId == "str_game_objects_item");
				this._inventoryLogic = inventoryLogic;
				this.ItemRosterElement = new ItemRosterElement(newItem.EquipmentElement, newItem.Amount);
				base.ItemCost = itemCost;
				this.ItemCount = newItem.Amount;
				this.TransactionCount = 1;
				this.ItemLevel = newItem.EquipmentElement.Item.Difficulty;
				this.InventorySide = inventorySide;
				bool flag2 = itemType != null;
				if (flag2)
				{
					EquipmentIndex? equipmentIndex = itemType;
					EquipmentIndex equipmentIndex2 = -1;
					bool flag3 = !(equipmentIndex.GetValueOrDefault() == equipmentIndex2 & equipmentIndex != null);
					if (flag3)
					{
						this._itemType = itemType.Value;
					}
				}
				base.SetItemTypeId();
				base.ItemDescription = newItem.EquipmentElement.GetModifiedItemName().ToString();
				base.StringId = CampaignUIHelper.GetItemLockStringID(newItem.EquipmentElement);
				ItemObject item = newItem.EquipmentElement.Item;
				Clan playerClan = Clan.PlayerClan;
				base.ImageIdentifier = new ImageIdentifierVM(item, (playerClan != null) ? playerClan.Banner.Serialize() : null);
				this.IsCivilianItem = Extensions.HasAnyFlag<ItemFlags>(newItem.EquipmentElement.Item.ItemFlags, 4194304);
				this.IsGenderDifferent = ((isHeroFemale && Extensions.HasAnyFlag<ItemFlags>(this.ItemRosterElement.EquipmentElement.Item.ItemFlags, 1024)) || (!isHeroFemale && Extensions.HasAnyFlag<ItemFlags>(this.ItemRosterElement.EquipmentElement.Item.ItemFlags, 2048)));
				this.CanCharacterUseItem = canCharacterUseItem;
				this.IsArtifact = newItem.EquipmentElement.Item.IsUniqueItem;
				this.UpdateCanBeSlaughtered();
				this.UpdateHintTexts();
				this.CanBeDonated = (this._inventoryLogic != null && this._inventoryLogic.CanDonateItem(this.ItemRosterElement, this.InventorySide));
				this.TradeData = new EntityTradeVM(this._inventoryLogic, this.ItemRosterElement, inventorySide, new Action<int, bool>(this.OnTradeApplyTransaction));
				this.IsTransferable = !this.ItemRosterElement.EquipmentElement.IsQuestItem;
				this.IsDisabled = !enableTransfer;
				this.TradeData.IsTradeable = this.IsTransferable;
				this.IsEquipableItem = ((MeritTradeScreenManager.GetInventoryItemTypeOfItem(newItem.EquipmentElement.Item) & 6399) > 0);
				this.UpdateProfitType();
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0005E5AC File Offset: 0x0005C7AC
		public override void RefreshValues()
		{
			base.RefreshValues();
			bool flag = this.ItemRosterElement.EquipmentElement.Item != null;
			if (flag)
			{
				TextObject modifiedItemName = this.ItemRosterElement.EquipmentElement.GetModifiedItemName();
				base.ItemDescription = (((modifiedItemName != null) ? modifiedItemName.ToString() : null) ?? "");
			}
			else
			{
				base.ItemDescription = "";
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0005E61C File Offset: 0x0005C81C
		public void RefreshWith(SGEntityVM entityVM, MeritTradeLogic.InventorySide inventorySide)
		{
			this.InventorySide = inventorySide;
			bool flag = entityVM == null;
			if (flag)
			{
				this.Reset();
			}
			else
			{
				base.ItemDescription = entityVM.ItemDescription;
				base.ItemCost = entityVM.ItemCost;
				base.TypeId = entityVM.TypeId;
				this._itemType = entityVM.ItemType;
				this.ItemCount = entityVM.ItemCount;
				this.TransactionCount = entityVM.TransactionCount;
				this.ItemLevel = entityVM.ItemLevel;
				base.StringId = entityVM.StringId;
				base.ImageIdentifier = entityVM.ImageIdentifier.Clone();
				this.ItemRosterElement = entityVM.ItemRosterElement;
				this.IsCivilianItem = entityVM.IsCivilianItem;
				this.IsGenderDifferent = entityVM.IsGenderDifferent;
				this.IsEquipableItem = entityVM.IsEquipableItem;
				this.CanCharacterUseItem = this.CanCharacterUseItem;
				this.IsArtifact = entityVM.IsArtifact;
				this.UpdateCanBeSlaughtered();
				this.UpdateHintTexts();
				MeritTradeLogic inventoryLogic = this._inventoryLogic;
				this.CanBeDonated = (inventoryLogic != null && inventoryLogic.CanDonateItem(this.ItemRosterElement, this.InventorySide));
				this.TradeData = new EntityTradeVM(this._inventoryLogic, entityVM.ItemRosterElement, inventorySide, new Action<int, bool>(this.OnTradeApplyTransaction));
				this.UpdateProfitType();
			}
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0005E770 File Offset: 0x0005C970
		private void Reset()
		{
			base.ItemDescription = "";
			base.ItemCost = 0;
			base.TypeId = 0;
			this._itemType = -1;
			this.ItemCount = 0;
			this.TransactionCount = 0;
			this.ItemLevel = 0;
			base.StringId = "";
			base.ImageIdentifier = new ImageIdentifierVM(0);
			this.ItemRosterElement = default(ItemRosterElement);
			this.ProfitType = 0;
			this.IsCivilianItem = true;
			this.IsGenderDifferent = false;
			this.IsEquipableItem = true;
			this.IsArtifact = false;
			this.TradeData = new EntityTradeVM(this._inventoryLogic, this.ItemRosterElement, MeritTradeLogic.InventorySide.None, new Action<int, bool>(this.OnTradeApplyTransaction));
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0005E82C File Offset: 0x0005CA2C
		private void UpdateProfitType()
		{
			this.ProfitType = 0;
			bool flag = Campaign.Current != null;
			if (flag)
			{
				bool flag2 = this.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory;
				if (flag2)
				{
					Hero mainHero = Hero.MainHero;
					bool flag3 = mainHero == null || !mainHero.GetPerkValue(DefaultPerks.Trade.Appraiser);
					if (flag3)
					{
						Hero mainHero2 = Hero.MainHero;
						bool flag4 = mainHero2 == null || !mainHero2.GetPerkValue(DefaultPerks.Trade.WholeSeller);
						if (flag4)
						{
							return;
						}
					}
					IPlayerTradeBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IPlayerTradeBehavior>();
					bool flag5 = campaignBehavior != null;
					if (flag5)
					{
						int num = -campaignBehavior.GetProjectedProfit(this.ItemRosterElement, base.ItemCost) + base.ItemCost;
						this.ProfitType = (int)SGEntityVM.GetProfitTypeFromDiff((float)num, (float)base.ItemCost);
					}
				}
				else
				{
					bool flag6 = this.InventorySide == MeritTradeLogic.InventorySide.OtherInventory && Settlement.CurrentSettlement != null && (Settlement.CurrentSettlement.IsFortification || Settlement.CurrentSettlement.IsVillage);
					if (flag6)
					{
						Hero mainHero3 = Hero.MainHero;
						bool flag7 = mainHero3 == null || !mainHero3.GetPerkValue(DefaultPerks.Trade.CaravanMaster);
						if (flag7)
						{
							Hero mainHero4 = Hero.MainHero;
							bool flag8 = mainHero4 == null || !mainHero4.GetPerkValue(DefaultPerks.Trade.MarketDealer);
							if (flag8)
							{
								return;
							}
						}
						float averagePriceFactorItemCategory = this._inventoryLogic.GetAveragePriceFactorItemCategory(this.ItemRosterElement.EquipmentElement.Item.ItemCategory);
						Town town = Settlement.CurrentSettlement.IsVillage ? Settlement.CurrentSettlement.Village.Bound.Town : Settlement.CurrentSettlement.Town;
						bool flag9 = averagePriceFactorItemCategory != -99f;
						if (flag9)
						{
							this.ProfitType = (int)SGEntityVM.GetProfitTypeFromDiff(town.MarketData.GetPriceFactor(this.ItemRosterElement.EquipmentElement.Item.ItemCategory), averagePriceFactorItemCategory);
						}
					}
				}
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0005EA21 File Offset: 0x0005CC21
		public void ExecuteBuySingle()
		{
			this.TransactionCount = 1;
			EntityVM.ProcessBuyItem(this, false);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0005EA39 File Offset: 0x0005CC39
		public void ExecuteSellSingle()
		{
			this.TransactionCount = 1;
			SGEntityVM.ProcessSellItem(this, false);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0005EA54 File Offset: 0x0005CC54
		private void OnTradeApplyTransaction(int amount, bool isBuying)
		{
			this.TransactionCount = amount;
			if (isBuying)
			{
				EntityVM.ProcessBuyItem(this, true);
			}
			else
			{
				SGEntityVM.ProcessSellItem(this, true);
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0005EA8C File Offset: 0x0005CC8C
		public void ExecuteSellItem()
		{
			SGEntityVM.ProcessSellItem(this, false);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0005EA9C File Offset: 0x0005CC9C
		public void ExecuteConcept()
		{
			bool flag = this._tradeGoodConceptObj != null;
			if (flag)
			{
				ItemObject item = this.ItemRosterElement.EquipmentElement.Item;
				bool flag2 = item != null && item.Type == 11;
				if (flag2)
				{
					Campaign.Current.EncyclopediaManager.GoToLink(this._tradeGoodConceptObj.EncyclopediaLink);
					return;
				}
			}
			bool flag3 = this._itemConceptObj != null;
			if (flag3)
			{
				Campaign.Current.EncyclopediaManager.GoToLink(this._itemConceptObj.EncyclopediaLink);
			}
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0005EB2B File Offset: 0x0005CD2B
		public void ExecuteResetTrade()
		{
			this.TradeData.ExecuteReset();
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0005EB3C File Offset: 0x0005CD3C
		private void UpdateTotalCost()
		{
			bool flag = this.TransactionCount <= 0 || this._inventoryLogic == null || this.InventorySide == MeritTradeLogic.InventorySide.Equipment;
			if (!flag)
			{
				int num;
				this.TotalCost = this._inventoryLogic.GetItemTotalPrice(this.ItemRosterElement, this.TransactionCount, out num, this.InventorySide == MeritTradeLogic.InventorySide.OtherInventory);
			}
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0005EB98 File Offset: 0x0005CD98
		public void UpdateTradeData(bool forceUpdateAmounts)
		{
			EntityTradeVM tradeData = this.TradeData;
			bool flag = tradeData != null;
			if (flag)
			{
				tradeData.UpdateItemData(this.ItemRosterElement, this.InventorySide, forceUpdateAmounts);
			}
			this.UpdateProfitType();
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0005EBD4 File Offset: 0x0005CDD4
		public void ExecuteSlaughterItem()
		{
			bool canBeSlaughtered = this.CanBeSlaughtered;
			if (canBeSlaughtered)
			{
				SGEntityVM.ProcessItemSlaughter(this);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0005EBFC File Offset: 0x0005CDFC
		public void ExecuteDonateItem()
		{
			bool canBeDonated = this.CanBeDonated;
			if (canBeDonated)
			{
				SGEntityVM.ProcessItemDonate(this);
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0005EC24 File Offset: 0x0005CE24
		public void ExecuteSetFocused()
		{
			this.IsFocused = true;
			Action<SGEntityVM> onFocus = SGEntityVM.OnFocus;
			bool flag = onFocus == null;
			if (!flag)
			{
				onFocus(this);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0005EC54 File Offset: 0x0005CE54
		public void ExecuteSetUnfocused()
		{
			this.IsFocused = false;
			Action<SGEntityVM> onFocus = SGEntityVM.OnFocus;
			bool flag = onFocus == null;
			if (!flag)
			{
				onFocus(null);
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0005EC84 File Offset: 0x0005CE84
		public void UpdateCanBeSlaughtered()
		{
			MeritTradeLogic inventoryLogic = this._inventoryLogic;
			this.CanBeSlaughtered = (inventoryLogic != null && inventoryLogic.CanSlaughterItem(this.ItemRosterElement, this.InventorySide) && !this.ItemRosterElement.EquipmentElement.IsQuestItem);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0005ECD0 File Offset: 0x0005CED0
		private string GetStackModifierString()
		{
			GameTexts.SetVariable("newline", "\n");
			GameTexts.SetVariable("STR1", "");
			GameTexts.SetVariable("STR2", "");
			bool flag = !string.IsNullOrEmpty(this._entireStackShortcutKeyText);
			if (flag)
			{
				GameTexts.SetVariable("KEY_NAME", this._entireStackShortcutKeyText);
				string text = (this.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory) ? GameTexts.FindText("str_entire_stack_shortcut_discard_items", null).ToString() : GameTexts.FindText("str_entire_stack_shortcut_take_items", null).ToString();
				GameTexts.SetVariable("STR1", text);
				GameTexts.SetVariable("STR2", "");
				bool flag2 = this.ItemCount >= 5 && !string.IsNullOrEmpty(this._fiveStackShortcutKeyText);
				if (flag2)
				{
					GameTexts.SetVariable("KEY_NAME", this._fiveStackShortcutKeyText);
					string text2 = (this.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory) ? GameTexts.FindText("str_five_stack_shortcut_discard_items", null).ToString() : GameTexts.FindText("str_five_stack_shortcut_take_items", null).ToString();
					GameTexts.SetVariable("STR2", text2);
				}
			}
			return GameTexts.FindText("str_string_newline_string", null).ToString();
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0005EE00 File Offset: 0x0005D000
		public void UpdateHintTexts()
		{
			base.SlaughterHint = new BasicTooltipViewModel(delegate()
			{
				string stackModifierString = this.GetStackModifierString();
				GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_slaughter", null));
				GameTexts.SetVariable("STR2", stackModifierString);
				return GameTexts.FindText("str_string_newline_string", null).ToString();
			});
			base.DonateHint = new BasicTooltipViewModel(delegate()
			{
				string stackModifierString = this.GetStackModifierString();
				GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_donate", null));
				GameTexts.SetVariable("STR2", stackModifierString);
				return GameTexts.FindText("str_string_newline_string", null).ToString();
			});
			base.PreviewHint = new HintViewModel(GameTexts.FindText("str_inventory_preview", null), null);
			base.EquipHint = new HintViewModel(GameTexts.FindText("str_inventory_equip", null), null);
			base.LockHint = new HintViewModel(GameTexts.FindText("str_inventory_lock", null), null);
			bool flag = this._usageType == 2 || this._usageType == 3;
			if (flag)
			{
				base.BuyAndEquipHint = new BasicTooltipViewModel(() => GameTexts.FindText("str_inventory_take_and_equip", null).ToString());
				base.SellHint = new BasicTooltipViewModel(delegate()
				{
					string stackModifierString = this.GetStackModifierString();
					GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_give", null));
					GameTexts.SetVariable("STR2", stackModifierString);
					return GameTexts.FindText("str_string_newline_string", null).ToString();
				});
				base.BuyHint = new BasicTooltipViewModel(delegate()
				{
					string stackModifierString = this.GetStackModifierString();
					GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_take", null));
					GameTexts.SetVariable("STR2", stackModifierString);
					return GameTexts.FindText("str_string_newline_string", null).ToString();
				});
			}
			else
			{
				bool flag2 = this._usageType == 0;
				if (flag2)
				{
					base.BuyAndEquipHint = new BasicTooltipViewModel(() => GameTexts.FindText("str_inventory_take_and_equip", null).ToString());
					base.SellHint = new BasicTooltipViewModel(delegate()
					{
						string stackModifierString = this.GetStackModifierString();
						GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_discard", null));
						GameTexts.SetVariable("STR2", stackModifierString);
						return GameTexts.FindText("str_string_newline_string", null).ToString();
					});
					base.BuyHint = new BasicTooltipViewModel(delegate()
					{
						string stackModifierString = this.GetStackModifierString();
						GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_take", null));
						GameTexts.SetVariable("STR2", stackModifierString);
						return GameTexts.FindText("str_string_newline_string", null).ToString();
					});
				}
				else
				{
					base.BuyAndEquipHint = new BasicTooltipViewModel(() => GameTexts.FindText("str_inventory_buy_and_equip", null).ToString());
					base.SellHint = new BasicTooltipViewModel(delegate()
					{
						GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_sell", null));
						GameTexts.SetVariable("STR2", string.Empty);
						return GameTexts.FindText("str_string_newline_string", null).ToString();
					});
					base.BuyHint = new BasicTooltipViewModel(delegate()
					{
						GameTexts.SetVariable("STR1", GameTexts.FindText("str_inventory_buy", null));
						GameTexts.SetVariable("STR2", string.Empty);
						return GameTexts.FindText("str_string_newline_string", null).ToString();
					});
				}
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0005EFF0 File Offset: 0x0005D1F0
		public static SGEntityVM.ProfitTypes GetProfitTypeFromDiff(float averageValue, float currentValue)
		{
			bool flag = averageValue == 0f;
			SGEntityVM.ProfitTypes result;
			if (flag)
			{
				result = SGEntityVM.ProfitTypes.Default;
			}
			else
			{
				bool flag2 = averageValue < currentValue * 0.8f;
				if (flag2)
				{
					result = SGEntityVM.ProfitTypes.HighProfit;
				}
				else
				{
					bool flag3 = averageValue < currentValue * 0.95f;
					if (flag3)
					{
						result = SGEntityVM.ProfitTypes.Profit;
					}
					else
					{
						bool flag4 = averageValue > currentValue * 1.05f;
						if (flag4)
						{
							result = SGEntityVM.ProfitTypes.Loss;
						}
						else
						{
							bool flag5 = averageValue > currentValue * 1.2f;
							if (flag5)
							{
								result = SGEntityVM.ProfitTypes.HighLoss;
							}
							else
							{
								result = SGEntityVM.ProfitTypes.Default;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0005F068 File Offset: 0x0005D268
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x0005F080 File Offset: 0x0005D280
		[DataSourceProperty]
		public bool IsFocused
		{
			get
			{
				return this._isFocused;
			}
			set
			{
				bool flag = value != this._isFocused;
				if (flag)
				{
					this._isFocused = value;
					base.OnPropertyChangedWithValue(value, "IsFocused");
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0005F0B4 File Offset: 0x0005D2B4
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x0005F0CC File Offset: 0x0005D2CC
		[DataSourceProperty]
		public bool IsArtifact
		{
			get
			{
				return this._isArtifact;
			}
			set
			{
				bool flag = value != this._isArtifact;
				if (flag)
				{
					this._isArtifact = value;
					base.OnPropertyChangedWithValue(value, "IsArtifact");
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0005F100 File Offset: 0x0005D300
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x0005F118 File Offset: 0x0005D318
		[DataSourceProperty]
		public bool IsTransferable
		{
			get
			{
				return this._isTransferable;
			}
			set
			{
				bool flag = value != this._isTransferable;
				if (flag)
				{
					this._isTransferable = value;
					base.OnPropertyChangedWithValue(value, "IsTransferable");
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0005F14C File Offset: 0x0005D34C
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0005F164 File Offset: 0x0005D364
		[DataSourceProperty]
		public bool IsTransferButtonHighlighted
		{
			get
			{
				return this._isTransferButtonHighlighted;
			}
			set
			{
				bool flag = value != this._isTransferButtonHighlighted;
				if (flag)
				{
					this._isTransferButtonHighlighted = value;
					base.OnPropertyChangedWithValue(value, "IsTransferButtonHighlighted");
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0005F198 File Offset: 0x0005D398
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0005F1B0 File Offset: 0x0005D3B0
		[DataSourceProperty]
		public bool IsCivilianItem
		{
			get
			{
				return this._isCivilianItem;
			}
			set
			{
				bool flag = value != this._isCivilianItem;
				if (flag)
				{
					this._isCivilianItem = value;
					base.OnPropertyChangedWithValue(value, "IsCivilianItem");
				}
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0005F1E4 File Offset: 0x0005D3E4
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x0005F1FC File Offset: 0x0005D3FC
		[DataSourceProperty]
		public bool IsNew
		{
			get
			{
				return this._isNew;
			}
			set
			{
				bool flag = value != this._isNew;
				if (flag)
				{
					this._isNew = value;
					base.OnPropertyChangedWithValue(value, "IsNew");
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0005F230 File Offset: 0x0005D430
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x0005F248 File Offset: 0x0005D448
		[DataSourceProperty]
		public bool IsGenderDifferent
		{
			get
			{
				return this._isGenderDifferent;
			}
			set
			{
				bool flag = value != this._isGenderDifferent;
				if (flag)
				{
					this._isGenderDifferent = value;
					base.OnPropertyChangedWithValue(value, "IsGenderDifferent");
				}
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0005F27C File Offset: 0x0005D47C
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x0005F294 File Offset: 0x0005D494
		[DataSourceProperty]
		public bool CanBeSlaughtered
		{
			get
			{
				return this._canBeSlaughtered;
			}
			set
			{
				bool flag = value != this._canBeSlaughtered;
				if (flag)
				{
					this._canBeSlaughtered = value;
					base.OnPropertyChangedWithValue(value, "CanBeSlaughtered");
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0005F2C8 File Offset: 0x0005D4C8
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		[DataSourceProperty]
		public bool CanBeDonated
		{
			get
			{
				return this._canBeDonated;
			}
			set
			{
				bool flag = value != this._canBeDonated;
				if (flag)
				{
					this._canBeDonated = value;
					base.OnPropertyChangedWithValue(value, "CanBeDonated");
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0005F314 File Offset: 0x0005D514
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x0005F32C File Offset: 0x0005D52C
		[DataSourceProperty]
		public bool IsEquipableItem
		{
			get
			{
				return this._isEquipableItem;
			}
			set
			{
				bool flag = value != this._isEquipableItem;
				if (flag)
				{
					this._isEquipableItem = value;
					base.OnPropertyChangedWithValue(value, "IsEquipableItem");
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0005F360 File Offset: 0x0005D560
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x0005F378 File Offset: 0x0005D578
		[DataSourceProperty]
		public bool CanCharacterUseItem
		{
			get
			{
				return this._canCharacterUseItem;
			}
			set
			{
				bool flag = value != this._canCharacterUseItem;
				if (flag)
				{
					this._canCharacterUseItem = value;
					base.OnPropertyChangedWithValue(value, "CanCharacterUseItem");
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0005F3AC File Offset: 0x0005D5AC
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0005F3C4 File Offset: 0x0005D5C4
		[DataSourceProperty]
		public bool IsLocked
		{
			get
			{
				return this._isLocked;
			}
			set
			{
				bool flag = value != this._isLocked;
				if (flag)
				{
					this._isLocked = value;
					base.OnPropertyChangedWithValue(value, "IsLocked");
					SGEntityVM.ProcessLockItem(this, value);
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0005F408 File Offset: 0x0005D608
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x0005F420 File Offset: 0x0005D620
		[DataSourceProperty]
		public int ItemCount
		{
			get
			{
				return this._count;
			}
			set
			{
				bool flag = value != this._count;
				if (flag)
				{
					this._count = value;
					base.OnPropertyChangedWithValue(value, "ItemCount");
					this.UpdateTotalCost();
					this.UpdateTradeData(false);
				}
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0005F464 File Offset: 0x0005D664
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x0005F47C File Offset: 0x0005D67C
		[DataSourceProperty]
		public int ItemLevel
		{
			get
			{
				return this._level;
			}
			set
			{
				bool flag = value != this._level;
				if (flag)
				{
					this._level = value;
					base.OnPropertyChangedWithValue(value, "ItemLevel");
				}
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x0005F4B0 File Offset: 0x0005D6B0
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x0005F4C8 File Offset: 0x0005D6C8
		[DataSourceProperty]
		public int ProfitType
		{
			get
			{
				return this._profitType;
			}
			set
			{
				bool flag = value != this._profitType;
				if (flag)
				{
					this._profitType = value;
					base.OnPropertyChangedWithValue(value, "ProfitType");
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0005F4FC File Offset: 0x0005D6FC
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0005F514 File Offset: 0x0005D714
		[DataSourceProperty]
		public int TransactionCount
		{
			get
			{
				return this._transactionCount;
			}
			set
			{
				bool flag = value != this._transactionCount;
				if (flag)
				{
					this._transactionCount = value;
					base.OnPropertyChangedWithValue(value, "TransactionCount");
					this.UpdateTotalCost();
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0005F550 File Offset: 0x0005D750
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0005F568 File Offset: 0x0005D768
		[DataSourceProperty]
		public int TotalCost
		{
			get
			{
				return this._totalCost;
			}
			set
			{
				bool flag = value != this._totalCost;
				if (flag)
				{
					this._totalCost = value;
					base.OnPropertyChangedWithValue(value, "TotalCost");
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0005F59C File Offset: 0x0005D79C
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x0005F5B4 File Offset: 0x0005D7B4
		[DataSourceProperty]
		public EntityTradeVM TradeData
		{
			get
			{
				return this._tradeData;
			}
			set
			{
				bool flag = value != this._tradeData;
				if (flag)
				{
					this._tradeData = value;
					base.OnPropertyChangedWithValue<EntityTradeVM>(value, "TradeData");
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0005F5E8 File Offset: 0x0005D7E8
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0005F600 File Offset: 0x0005D800
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				bool flag = value != this._isDisabled;
				if (flag)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x04000490 RID: 1168
		public static Action<SGEntityVM> OnFocus;

		// Token: 0x04000491 RID: 1169
		public static Action<SGEntityVM, bool> ProcessSellItem;

		// Token: 0x04000492 RID: 1170
		public static Action<SGEntityVM> ProcessItemSlaughter;

		// Token: 0x04000493 RID: 1171
		public static Action<SGEntityVM> ProcessItemDonate;

		// Token: 0x04000494 RID: 1172
		public static Action<SGEntityVM, bool> ProcessLockItem;

		// Token: 0x04000495 RID: 1173
		private readonly string _fiveStackShortcutKeyText;

		// Token: 0x04000496 RID: 1174
		private readonly string _entireStackShortcutKeyText;

		// Token: 0x04000497 RID: 1175
		private readonly InventoryMode _usageType;

		// Token: 0x04000498 RID: 1176
		private Concept _tradeGoodConceptObj;

		// Token: 0x04000499 RID: 1177
		private Concept _itemConceptObj;

		// Token: 0x0400049A RID: 1178
		private MeritTradeLogic _inventoryLogic;

		// Token: 0x0400049B RID: 1179
		private bool _isFocused;

		// Token: 0x0400049C RID: 1180
		private int _level;

		// Token: 0x0400049D RID: 1181
		private bool _isTransferable;

		// Token: 0x0400049E RID: 1182
		private bool _isCivilianItem;

		// Token: 0x0400049F RID: 1183
		private bool _isGenderDifferent;

		// Token: 0x040004A0 RID: 1184
		private bool _isEquipableItem;

		// Token: 0x040004A1 RID: 1185
		private bool _canCharacterUseItem;

		// Token: 0x040004A2 RID: 1186
		private bool _isLocked;

		// Token: 0x040004A3 RID: 1187
		private bool _isArtifact;

		// Token: 0x040004A4 RID: 1188
		private bool _canBeSlaughtered;

		// Token: 0x040004A5 RID: 1189
		private bool _canBeDonated;

		// Token: 0x040004A6 RID: 1190
		private int _count;

		// Token: 0x040004A7 RID: 1191
		private int _profitType = -5;

		// Token: 0x040004A8 RID: 1192
		private int _transactionCount;

		// Token: 0x040004A9 RID: 1193
		private int _totalCost;

		// Token: 0x040004AA RID: 1194
		private bool _isTransferButtonHighlighted;

		// Token: 0x040004AB RID: 1195
		private bool _isNew;

		// Token: 0x040004AC RID: 1196
		private bool _isDisabled;

		// Token: 0x040004AD RID: 1197
		private EntityTradeVM _tradeData;

		// Token: 0x02000322 RID: 802
		public enum ProfitTypes
		{
			// Token: 0x04000B4D RID: 2893
			HighLoss = -2,
			// Token: 0x04000B4E RID: 2894
			Loss,
			// Token: 0x04000B4F RID: 2895
			Default,
			// Token: 0x04000B50 RID: 2896
			Profit,
			// Token: 0x04000B51 RID: 2897
			HighProfit
		}
	}
}
