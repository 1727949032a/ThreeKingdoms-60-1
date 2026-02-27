using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Core.ViewModelCollection.Tutorial;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000158 RID: 344
	public class SGMeritTradeVM : ViewModel, IMeritTradeStateHandler
	{
		// Token: 0x060009D3 RID: 2515 RVA: 0x0005FEDC File Offset: 0x0005E0DC
		public SGMeritTradeVM(MeritTradeLogic inventoryLogic, bool isInCivilianModeByDefault, Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> getItemUsageSetFlags, string fiveStackShortcutkeyText, string entireStackShortcutkeyText)
		{
			this._usageType = MeritTradeScreenManager.Instance.CurrentMode;
			this._meritTradeLogic = inventoryLogic;
			this._viewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();
			this._getItemUsageSetFlags = getItemUsageSetFlags;
			this._fiveStackShortcutkeyText = fiveStackShortcutkeyText;
			this._entireStackShortcutkeyText = entireStackShortcutkeyText;
			this._filters = new Dictionary<SGMeritTradeVM.Filters, List<int>>();
			this._filters.Add(SGMeritTradeVM.Filters.All, this._everyItemType);
			this._filters.Add(SGMeritTradeVM.Filters.Weapons, this._weaponItemTypes);
			this._filters.Add(SGMeritTradeVM.Filters.Armors, this._armorItemTypes);
			this._filters.Add(SGMeritTradeVM.Filters.Mounts, this._mountItemTypes);
			this._filters.Add(SGMeritTradeVM.Filters.ShieldsAndRanged, this._shieldAndRangedItemTypes);
			this._filters.Add(SGMeritTradeVM.Filters.Miscellaneous, this._miscellaneousItemTypes);
			this._equipAfterTransferStack = new Stack<SGEntityVM>();
			this._comparedItemList = new List<EntityVM>();
			this._donationMaxShareableXp = MobilePartyHelper.GetMaximumXpAmountPartyCanGet(MobileParty.MainParty);
			MBTextManager.SetTextVariable("XP_DONATION_LIMIT", this._donationMaxShareableXp);
			bool flag = this._meritTradeLogic != null;
			if (flag)
			{
				this._currentCharacter = this._meritTradeLogic.InitialEquipmentCharacter;
				this._isTrading = inventoryLogic.IsTrading;
				this._meritTradeLogic.AfterReset += this.AfterReset;
				this._meritTradeLogic.TotalAmountChange = (Action<int>)Delegate.Combine(this._meritTradeLogic.TotalAmountChange, new Action<int>(this.OnTotalAmountChange));
				this._meritTradeLogic.DonationXpChange = (Action)Delegate.Combine(this._meritTradeLogic.DonationXpChange, new Action(this.OnDonationXpChange));
				this._meritTradeLogic.AfterTransfer += this.AfterTransfer;
				this._rightTroopRoster = inventoryLogic.RightMemberRoster;
				this._leftTroopRoster = inventoryLogic.LeftMemberRoster;
				this._currentInventoryCharacterIndex = this._rightTroopRoster.FindIndexOfTroop(this._currentCharacter);
				this.OnDonationXpChange();
				this.CompanionExists = this.DoesCompanionExist();
			}
			this.MainCharacter = new HeroViewModel(0);
			this.MainCharacter.FillFrom(this._currentCharacter.HeroObject, -1, false, false);
			this.ItemMenu = new EntityMenuVM(new Action<EntityVM, int>(this.ResetComparedItems), this._meritTradeLogic, this._getItemUsageSetFlags, new Func<EquipmentIndex, SGEntityVM>(this.GetItemFromIndex));
			this.IsRefreshed = false;
			this.RightItemListVM = new MBBindingList<SGEntityVM>();
			this.LeftItemListVM = new MBBindingList<SGEntityVM>();
			this.CharacterHelmSlot = new SGEntityVM();
			this.CharacterCloakSlot = new SGEntityVM();
			this.CharacterTorsoSlot = new SGEntityVM();
			this.CharacterGloveSlot = new SGEntityVM();
			this.CharacterBootSlot = new SGEntityVM();
			this.CharacterMountSlot = new SGEntityVM();
			this.CharacterMountArmorSlot = new SGEntityVM();
			this.CharacterWeapon1Slot = new SGEntityVM();
			this.CharacterWeapon2Slot = new SGEntityVM();
			this.CharacterWeapon3Slot = new SGEntityVM();
			this.CharacterWeapon4Slot = new SGEntityVM();
			this.CharacterBannerSlot = new SGEntityVM();
			this.ProductionTooltip = new BasicTooltipViewModel();
			this.CurrentCharacterSkillsTooltip = new BasicTooltipViewModel(() => CampaignUIHelper.GetInventoryCharacterTooltip(this._currentCharacter.HeroObject));
			this.RefreshCallbacks();
			this._selectedEquipmentIndex = 0;
			this.EquipmentMaxCountHint = new BasicTooltipViewModel();
			this.IsInWarSet = !isInCivilianModeByDefault;
			bool flag2 = this._meritTradeLogic != null;
			if (flag2)
			{
				this.UpdateRightCharacter();
				this.UpdateLeftCharacter();
				this.InitializeInventory();
			}
			this.RightInventoryOwnerGold = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero).Merit;
			this.IsOtherRosterMeritRelevant = false;
			this.PlayerInventorySortController = new SGMeritTradeSortControllerVM(ref this._rightItemListVM);
			this.OtherInventorySortController = new SGMeritTradeSortControllerVM(ref this._leftItemListVM);
			this.PlayerInventorySortController.SortByDefaultState();
			bool flag3 = this._usageType == 2;
			if (flag3)
			{
				this.OtherInventorySortController.CostState = 1;
				this.OtherInventorySortController.ExecuteSortByCost();
			}
			else
			{
				this.OtherInventorySortController.SortByDefaultState();
			}
			Tuple<int, int> tuple = this._viewDataTracker.InventoryGetSortPreference(this._usageType);
			bool flag4 = tuple != null;
			if (flag4)
			{
				this.PlayerInventorySortController.SortByOption((SGMeritTradeSortControllerVM.InventoryItemSortOption)tuple.Item1, (SGMeritTradeSortControllerVM.InventoryItemSortState)tuple.Item2);
			}
			this.ItemPreview = new ItemPreviewVM(new Action(this.OnPreviewClosed));
			this._characterList = new SelectorVM<InventoryCharacterSelectorItemVM>(0, new Action<SelectorVM<InventoryCharacterSelectorItemVM>>(this.OnCharacterSelected));
			this.AddApplicableCharactersToListFromRoster(this._rightTroopRoster.GetTroopRoster());
			bool flag5 = this._meritTradeLogic.IsOtherPartyFromPlayerClan && this._leftTroopRoster != null;
			if (flag5)
			{
				this.AddApplicableCharactersToListFromRoster(this._leftTroopRoster.GetTroopRoster());
			}
			bool flag6 = this._characterList.SelectedIndex == -1 && this._characterList.ItemList.Count > 0;
			if (flag6)
			{
				this._characterList.SelectedIndex = 0;
			}
			Game.Current.EventManager.RegisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChange));
			this.RefreshValues();
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00060630 File Offset: 0x0005E830
		private void AddApplicableCharactersToListFromRoster(List<TroopRosterElement> roster)
		{
			for (int i = 0; i < roster.Count; i++)
			{
				CharacterObject character = roster[i].Character;
				bool flag = character.IsHero && this.CanSelectHero(character.HeroObject);
				if (flag)
				{
					this._characterList.AddItem(new InventoryCharacterSelectorItemVM(character.HeroObject.StringId, character.HeroObject, character.HeroObject.Name));
					bool flag2 = character == this._currentCharacter;
					if (flag2)
					{
						this._characterList.SelectedIndex = this._characterList.ItemList.Count - 1;
					}
				}
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x000606E4 File Offset: 0x0005E8E4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.RightInventoryOwnerName = PartyBase.MainParty.Name.ToString();
			this.DoneLbl = GameTexts.FindText("str_done", null).ToString();
			this.CancelLbl = GameTexts.FindText("str_cancel", null).ToString();
			this.ResetLbl = GameTexts.FindText("str_reset", null).ToString();
			this.TypeText = GameTexts.FindText("str_sort_by_type_label", null).ToString();
			this.NameText = GameTexts.FindText("str_sort_by_name_label", null).ToString();
			this.QuantityText = GameTexts.FindText("str_quantity_sign", null).ToString();
			this.CostText = GameTexts.FindText("str_value", null).ToString();
			this.SearchPlaceholderText = new TextObject("{=tQOPRBFg}Search...", null).ToString();
			this.FilterAllHint = new HintViewModel(GameTexts.FindText("str_inventory_filter_all", null), null);
			this.FilterWeaponHint = new HintViewModel(GameTexts.FindText("str_inventory_filter_weapons", null), null);
			this.FilterArmorHint = new HintViewModel(GameTexts.FindText("str_inventory_filter_armors", null), null);
			this.FilterShieldAndRangedHint = new HintViewModel(GameTexts.FindText("str_inventory_filter_shields_ranged", null), null);
			this.FilterMountAndHarnessHint = new HintViewModel(GameTexts.FindText("str_inventory_filter_mounts", null), null);
			this.FilterMiscHint = new HintViewModel(GameTexts.FindText("str_inventory_filter_other", null), null);
			this.CivilianOutfitHint = new HintViewModel(GameTexts.FindText("str_inventory_civilian_outfit", null), null);
			this.BattleOutfitHint = new HintViewModel(GameTexts.FindText("str_inventory_battle_outfit", null), null);
			this.EquipmentHelmSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_helm_slot", null), null);
			this.EquipmentArmorSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_armor_slot", null), null);
			this.EquipmentBootSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_boot_slot", null), null);
			this.EquipmentCloakSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_cloak_slot", null), null);
			this.EquipmentGloveSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_glove_slot", null), null);
			this.EquipmentHarnessSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_mount_armor_slot", null), null);
			this.EquipmentMountSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_mount_slot", null), null);
			this.EquipmentWeaponSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_filter_weapons", null), null);
			this.EquipmentBannerSlotHint = new HintViewModel(GameTexts.FindText("str_inventory_banner_slot", null), null);
			this.WeightHint = new HintViewModel(GameTexts.FindText("str_inventory_weight_desc", null), null);
			this.ArmArmorHint = new HintViewModel(GameTexts.FindText("str_inventory_arm_armor", null), null);
			this.BodyArmorHint = new HintViewModel(GameTexts.FindText("str_inventory_body_armor", null), null);
			this.HeadArmorHint = new HintViewModel(GameTexts.FindText("str_inventory_head_armor", null), null);
			this.LegArmorHint = new HintViewModel(GameTexts.FindText("str_inventory_leg_armor", null), null);
			this.HorseArmorHint = new HintViewModel(GameTexts.FindText("str_inventory_horse_armor", null), null);
			this.DonationLblHint = new HintViewModel(GameTexts.FindText("str_inventory_donation_label_hint", null), null);
			this.SetPreviousCharacterHint();
			this.SetNextCharacterHint();
			this.PreviewHint = new HintViewModel(GameTexts.FindText("str_inventory_preview", null), null);
			this.EquipHint = new HintViewModel(GameTexts.FindText("str_inventory_equip", null), null);
			this.UnequipHint = new HintViewModel(GameTexts.FindText("str_inventory_unequip", null), null);
			this.ResetHint = new HintViewModel(GameTexts.FindText("str_reset", null), null);
			this.CapacityExceededHint = new HintViewModel(GameTexts.FindText("str_capacity_exceeded_hint", null), null);
			this.CapacityExceededText = GameTexts.FindText("str_capacity_exceeded", null).ToString();
			this.SetBuyAllHint();
			this.SetSellAllHint();
			bool flag = this._usageType == 2 || this._usageType == 3;
			if (flag)
			{
				this.SellHint = new HintViewModel(GameTexts.FindText("str_inventory_give", null), null);
			}
			else
			{
				bool flag2 = this._usageType == 0;
				if (flag2)
				{
					this.SellHint = new HintViewModel(GameTexts.FindText("str_inventory_discard", null), null);
				}
				else
				{
					this.SellHint = new HintViewModel(GameTexts.FindText("str_inventory_sell", null), null);
				}
			}
			this.CharacterHelmSlot.RefreshValues();
			this.CharacterCloakSlot.RefreshValues();
			this.CharacterTorsoSlot.RefreshValues();
			this.CharacterGloveSlot.RefreshValues();
			this.CharacterBootSlot.RefreshValues();
			this.CharacterMountSlot.RefreshValues();
			this.CharacterMountArmorSlot.RefreshValues();
			this.CharacterWeapon1Slot.RefreshValues();
			this.CharacterWeapon2Slot.RefreshValues();
			this.CharacterWeapon3Slot.RefreshValues();
			this.CharacterWeapon4Slot.RefreshValues();
			this.CharacterBannerSlot.RefreshValues();
			SGMeritTradeSortControllerVM playerInventorySortController = this.PlayerInventorySortController;
			bool flag3 = playerInventorySortController != null;
			if (flag3)
			{
				playerInventorySortController.RefreshValues();
			}
			SGMeritTradeSortControllerVM otherInventorySortController = this.OtherInventorySortController;
			bool flag4 = otherInventorySortController == null;
			if (!flag4)
			{
				otherInventorySortController.RefreshValues();
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00060BF0 File Offset: 0x0005EDF0
		public override void OnFinalize()
		{
			EntityVM.ProcessEquipItem = null;
			EntityVM.ProcessUnequipItem = null;
			EntityVM.ProcessPreviewItem = null;
			EntityVM.ProcessBuyItem = null;
			SGEntityVM.ProcessSellItem = null;
			EntityVM.ProcessItemSelect = null;
			EntityVM.ProcessItemTooltip = null;
			SGEntityVM.ProcessItemSlaughter = null;
			SGEntityVM.ProcessItemDonate = null;
			SGEntityVM.OnFocus = null;
			Game.Current.EventManager.UnregisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChange));
			this.ItemPreview.OnFinalize();
			this.ItemPreview = null;
			this.CancelInputKey.OnFinalize();
			this.DoneInputKey.OnFinalize();
			this.ResetInputKey.OnFinalize();
			this.PreviousCharacterInputKey.OnFinalize();
			this.NextCharacterInputKey.OnFinalize();
			this.BuyAllInputKey.OnFinalize();
			this.SellAllInputKey.OnFinalize();
			EntityVM.ProcessEquipItem = null;
			EntityVM.ProcessUnequipItem = null;
			EntityVM.ProcessPreviewItem = null;
			EntityVM.ProcessBuyItem = null;
			SGEntityVM.ProcessLockItem = null;
			SGEntityVM.ProcessSellItem = null;
			EntityVM.ProcessItemSelect = null;
			EntityVM.ProcessItemTooltip = null;
			SGEntityVM.ProcessItemSlaughter = null;
			SGEntityVM.ProcessItemDonate = null;
			SGEntityVM.OnFocus = null;
			this.MainCharacter.OnFinalize();
			base.OnFinalize();
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00060D14 File Offset: 0x0005EF14
		public void RefreshCallbacks()
		{
			EntityVM.ProcessEquipItem = new Action<EntityVM>(this.ProcessEquipItem);
			EntityVM.ProcessUnequipItem = new Action<EntityVM>(this.ProcessUnequipItem);
			EntityVM.ProcessPreviewItem = new Action<EntityVM>(this.ProcessPreviewItem);
			EntityVM.ProcessBuyItem = new Action<EntityVM, bool>(this.ProcessBuyItem);
			SGEntityVM.ProcessLockItem = new Action<SGEntityVM, bool>(this.ProcessLockItem);
			SGEntityVM.ProcessSellItem = new Action<SGEntityVM, bool>(this.ProcessSellItem);
			EntityVM.ProcessItemSelect = new Action<EntityVM>(this.ProcessItemSelect);
			EntityVM.ProcessItemTooltip = new Action<EntityVM>(this.ProcessItemTooltip);
			SGEntityVM.ProcessItemSlaughter = new Action<SGEntityVM>(this.ProcessItemSlaughter);
			SGEntityVM.ProcessItemDonate = new Action<SGEntityVM>(this.ProcessItemDonate);
			SGEntityVM.OnFocus = new Action<SGEntityVM>(this.OnItemFocus);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00060DE0 File Offset: 0x0005EFE0
		private bool CanSelectHero(Hero hero)
		{
			return hero.IsAlive && hero.CanHeroEquipmentBeChanged() && hero.Clan == Clan.PlayerClan && hero.HeroState != 6 && !hero.IsChild;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00060E24 File Offset: 0x0005F024
		private void SetPreviousCharacterHint()
		{
			this.PreviousCharacterHint = new BasicTooltipViewModel(delegate()
			{
				GameTexts.SetVariable("HOTKEY", this.GetPreviousCharacterKeyText());
				GameTexts.SetVariable("TEXT", GameTexts.FindText("str_inventory_prev_char", null));
				return GameTexts.FindText("str_hotkey_with_hint", null).ToString();
			});
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00060E3F File Offset: 0x0005F03F
		private void SetNextCharacterHint()
		{
			this.NextCharacterHint = new BasicTooltipViewModel(delegate()
			{
				GameTexts.SetVariable("HOTKEY", this.GetNextCharacterKeyText());
				GameTexts.SetVariable("TEXT", GameTexts.FindText("str_inventory_next_char", null));
				return GameTexts.FindText("str_hotkey_with_hint", null).ToString();
			});
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00060E5C File Offset: 0x0005F05C
		private void SetBuyAllHint()
		{
			bool flag = this._usageType == 1;
			TextObject buyAllHintText;
			if (flag)
			{
				buyAllHintText = GameTexts.FindText("str_inventory_buy_all", null);
			}
			else
			{
				buyAllHintText = GameTexts.FindText("str_inventory_take_all", null);
			}
			this.BuyAllHint = new BasicTooltipViewModel(delegate()
			{
				GameTexts.SetVariable("HOTKEY", this.GetBuyAllKeyText());
				GameTexts.SetVariable("TEXT", buyAllHintText);
				return GameTexts.FindText("str_hotkey_with_hint", null).ToString();
			});
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00060EC4 File Offset: 0x0005F0C4
		private void SetSellAllHint()
		{
			bool flag = this._usageType == 2 || this._usageType == 3;
			TextObject sellAllHintText;
			if (flag)
			{
				sellAllHintText = GameTexts.FindText("str_inventory_give_all", null);
			}
			else
			{
				bool flag2 = this._usageType == 0;
				if (flag2)
				{
					sellAllHintText = GameTexts.FindText("str_inventory_discard_all", null);
				}
				else
				{
					sellAllHintText = GameTexts.FindText("str_inventory_sell_all", null);
				}
			}
			this.SellAllHint = new BasicTooltipViewModel(delegate()
			{
				GameTexts.SetVariable("HOTKEY", this.GetSellAllKeyText());
				GameTexts.SetVariable("TEXT", sellAllHintText);
				return GameTexts.FindText("str_hotkey_with_hint", null).ToString();
			});
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00060F5C File Offset: 0x0005F15C
		private void OnCharacterSelected(SelectorVM<InventoryCharacterSelectorItemVM> selector)
		{
			bool flag = this._meritTradeLogic == null || selector.SelectedItem == null;
			if (!flag)
			{
				for (int i = 0; i < this._rightTroopRoster.Count; i++)
				{
					bool flag2 = this._rightTroopRoster.GetCharacterAtIndex(i).StringId == selector.SelectedItem.CharacterID;
					if (flag2)
					{
						this.UpdateCurrentCharacterIfPossible(i, true);
						return;
					}
				}
				bool flag3 = this._leftTroopRoster != null;
				if (flag3)
				{
					for (int j = 0; j < this._leftTroopRoster.Count; j++)
					{
						bool flag4 = this._leftTroopRoster.GetCharacterAtIndex(j).StringId == selector.SelectedItem.CharacterID;
						if (flag4)
						{
							this.UpdateCurrentCharacterIfPossible(j, false);
							break;
						}
					}
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x00061044 File Offset: 0x0005F244
		private Equipment ActiveEquipment
		{
			get
			{
				bool flag = !this.IsInWarSet;
				Equipment result;
				if (flag)
				{
					result = this._currentCharacter.FirstCivilianEquipment;
				}
				else
				{
					result = this._currentCharacter.FirstBattleEquipment;
				}
				return result;
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0006107D File Offset: 0x0005F27D
		public void ExecuteShowRecap()
		{
			InformationManager.ShowTooltip(typeof(MeritTradeState), new object[]
			{
				this._meritTradeLogic
			});
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0006109F File Offset: 0x0005F29F
		public void ExecuteCancelRecap()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000610A8 File Offset: 0x0005F2A8
		public void ExecuteRemoveZeroCounts()
		{
			List<SGEntityVM> list = this.LeftItemListVM.ToList<SGEntityVM>();
			for (int i = list.Count - 1; i >= 0; i--)
			{
				bool flag = list[i].ItemCount == 0 && i >= 0 && i < this.LeftItemListVM.Count;
				if (flag)
				{
					this.LeftItemListVM.RemoveAt(i);
				}
			}
			List<SGEntityVM> list2 = this.RightItemListVM.ToList<SGEntityVM>();
			for (int j = list2.Count - 1; j >= 0; j--)
			{
				bool flag2 = list2[j].ItemCount == 0 && j >= 0 && j < this.RightItemListVM.Count;
				if (flag2)
				{
					this.RightItemListVM.RemoveAt(j);
				}
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00061180 File Offset: 0x0005F380
		private void ProcessPreviewItem(EntityVM item)
		{
			this._meritTradeLogic.IsPreviewingItem = true;
			this.ItemPreview.Open(item.ItemRosterElement.EquipmentElement);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000611A6 File Offset: 0x0005F3A6
		public void ClosePreview()
		{
			this.ItemPreview.Close();
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000611B5 File Offset: 0x0005F3B5
		private void OnPreviewClosed()
		{
			this._meritTradeLogic.IsPreviewingItem = false;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000611C4 File Offset: 0x0005F3C4
		private void ProcessEquipItem(EntityVM draggedItem)
		{
			SGEntityVM sgentityVM = draggedItem as SGEntityVM;
			bool flag = !sgentityVM.IsCivilianItem && !this.IsInWarSet;
			if (!flag)
			{
				this.IsRefreshed = false;
				this.EquipEquipment(sgentityVM);
				this.RefreshInformationValues();
				this.ExecuteRemoveZeroCounts();
				this.IsRefreshed = true;
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0006121A File Offset: 0x0005F41A
		private void ProcessUnequipItem(EntityVM draggedItem)
		{
			this.IsRefreshed = false;
			this.UnequipEquipment(draggedItem as SGEntityVM);
			this.RefreshInformationValues();
			this.IsRefreshed = true;
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00061244 File Offset: 0x0005F444
		private void ProcessBuyItem(EntityVM itemBase, bool cameFromTradeData)
		{
			this.IsRefreshed = false;
			MBTextManager.SetTextVariable("ITEM_DESCRIPTION", itemBase.ItemDescription, false);
			MBTextManager.SetTextVariable("ITEM_COST", itemBase.ItemCost);
			SGEntityVM sgentityVM = itemBase as SGEntityVM;
			bool flag = this.IsEntireStackModifierActive && !cameFromTradeData;
			if (flag)
			{
				this.TransactionCount = 0;
			}
			else
			{
				bool flag2 = this.IsFiveStackModifierActive && !cameFromTradeData;
				if (flag2)
				{
					this.TransactionCount = 5;
				}
				else
				{
					this.TransactionCount = ((sgentityVM != null) ? sgentityVM.TransactionCount : 0);
				}
			}
			this.BuyItem(sgentityVM);
			bool flag3 = !cameFromTradeData;
			if (flag3)
			{
				this.ExecuteRemoveZeroCounts();
			}
			this.RefreshInformationValues();
			this.IsRefreshed = true;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00061300 File Offset: 0x0005F500
		private void ProcessSellItem(SGEntityVM item, bool cameFromTradeData)
		{
			this.IsRefreshed = false;
			MBTextManager.SetTextVariable("ITEM_DESCRIPTION", item.ItemDescription, false);
			MBTextManager.SetTextVariable("ITEM_COST", item.ItemCost);
			bool flag = this.IsEntireStackModifierActive && !cameFromTradeData;
			if (flag)
			{
				this.TransactionCount = 0;
			}
			else
			{
				bool flag2 = this.IsFiveStackModifierActive && !cameFromTradeData;
				if (flag2)
				{
					this.TransactionCount = 5;
				}
				else
				{
					this.TransactionCount = item.TransactionCount;
				}
			}
			this.SellItem(item);
			bool flag3 = !cameFromTradeData;
			if (flag3)
			{
				this.ExecuteRemoveZeroCounts();
			}
			this.RefreshInformationValues();
			this.IsRefreshed = true;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x000613B0 File Offset: 0x0005F5B0
		private void ProcessLockItem(SGEntityVM item, bool isLocked)
		{
			bool flag = isLocked && item.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory && !this._lockedItemIDs.Contains(item.StringId);
			if (flag)
			{
				this._lockedItemIDs.Add(item.StringId);
			}
			else
			{
				bool flag2 = !isLocked && item.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory && this._lockedItemIDs.Contains(item.StringId);
				if (flag2)
				{
					this._lockedItemIDs.Remove(item.StringId);
				}
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00061434 File Offset: 0x0005F634
		private EntityVM ProcessCompareItem(EntityVM item, int alternativeUsageIndex = 0)
		{
			this._selectedEquipmentIndex = 0;
			this._comparedItemList.Clear();
			EntityVM entityVM = null;
			bool flag = false;
			EquipmentIndex equipmentIndex = -1;
			SGEntityVM sgentityVM = null;
			bool flag2 = item.ItemType >= 0 && item.ItemType < 4;
			bool flag3 = ((SGEntityVM)item).InventorySide != MeritTradeLogic.InventorySide.Equipment;
			if (flag3)
			{
				bool flag4 = flag2;
				if (flag4)
				{
					for (EquipmentIndex equipmentIndex2 = 0; equipmentIndex2 < 4; equipmentIndex2++)
					{
						EquipmentIndex itemType = equipmentIndex2;
						SGEntityVM itemFromIndex = this.GetItemFromIndex(itemType);
						bool flag5 = itemFromIndex != null && itemFromIndex.ItemRosterElement.EquipmentElement.Item != null && ItemHelper.CheckComparability(item.ItemRosterElement.EquipmentElement.Item, itemFromIndex.ItemRosterElement.EquipmentElement.Item, alternativeUsageIndex);
						if (flag5)
						{
							this._comparedItemList.Add(itemFromIndex);
						}
					}
					bool flag6 = !Extensions.IsEmpty<EntityVM>(this._comparedItemList);
					if (flag6)
					{
						this.SortComparedItems(item);
						entityVM = this._comparedItemList[0];
						this._lastComparedItemIndex = 0;
					}
					bool flag7 = entityVM != null;
					if (flag7)
					{
						equipmentIndex = entityVM.ItemType;
					}
				}
				else
				{
					equipmentIndex = item.ItemType;
				}
			}
			bool flag8 = item.ItemType >= 0 && item.ItemType < 12;
			if (flag8)
			{
				sgentityVM = ((equipmentIndex != -1) ? this.GetItemFromIndex(equipmentIndex) : null);
				flag = (sgentityVM != null && !string.IsNullOrEmpty(sgentityVM.StringId) && item.StringId != sgentityVM.StringId);
			}
			bool flag9 = !this._selectedTooltipItemStringID.Equals(item.StringId) || (flag && !this._comparedTooltipItemStringID.Equals(sgentityVM.StringId));
			if (flag9)
			{
				this._selectedTooltipItemStringID = item.StringId;
				bool flag10 = flag;
				if (flag10)
				{
					this._comparedTooltipItemStringID = sgentityVM.StringId;
				}
			}
			this._selectedEquipmentIndex = equipmentIndex;
			bool flag11 = sgentityVM == null || sgentityVM.ItemRosterElement.IsEmpty;
			EntityVM result;
			if (flag11)
			{
				result = null;
			}
			else
			{
				result = sgentityVM;
			}
			return result;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00061650 File Offset: 0x0005F850
		private void ResetComparedItems(EntityVM item, int alternativeUsageIndex)
		{
			EntityVM comparedItem = this.ProcessCompareItem(item, alternativeUsageIndex);
			this.ItemMenu.SetItem(this._selectedItem, comparedItem, this._currentCharacter, alternativeUsageIndex);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00061684 File Offset: 0x0005F884
		private void SortComparedItems(EntityVM selectedItem)
		{
			List<EntityVM> list = new List<EntityVM>();
			for (int i = 0; i < this._comparedItemList.Count; i++)
			{
				bool flag = selectedItem.StringId == this._comparedItemList[i].StringId && !list.Contains(this._comparedItemList[i]);
				if (flag)
				{
					list.Add(this._comparedItemList[i]);
				}
			}
			for (int j = 0; j < this._comparedItemList.Count; j++)
			{
				bool flag2 = this._comparedItemList[j].ItemRosterElement.EquipmentElement.Item.Type == selectedItem.ItemRosterElement.EquipmentElement.Item.Type && !list.Contains(this._comparedItemList[j]);
				if (flag2)
				{
					list.Add(this._comparedItemList[j]);
				}
			}
			for (int k = 0; k < this._comparedItemList.Count; k++)
			{
				WeaponComponent weaponComponent = this._comparedItemList[k].ItemRosterElement.EquipmentElement.Item.WeaponComponent;
				WeaponComponent weaponComponent2 = selectedItem.ItemRosterElement.EquipmentElement.Item.WeaponComponent;
				bool flag3 = ((weaponComponent2.Weapons.Count > 1 && weaponComponent2.Weapons[1].WeaponClass == weaponComponent.Weapons[0].WeaponClass) || (weaponComponent.Weapons.Count > 1 && weaponComponent.Weapons[1].WeaponClass == weaponComponent2.Weapons[0].WeaponClass) || (weaponComponent2.Weapons.Count > 1 && weaponComponent.Weapons.Count > 1 && weaponComponent2.Weapons[1].WeaponClass == weaponComponent.Weapons[1].WeaponClass)) && !list.Contains(this._comparedItemList[k]);
				if (flag3)
				{
					list.Add(this._comparedItemList[k]);
				}
			}
			bool flag4 = this._comparedItemList.Count != list.Count;
			if (flag4)
			{
				foreach (EntityVM item in this._comparedItemList)
				{
					bool flag5 = !list.Contains(item);
					if (flag5)
					{
						list.Add(item);
					}
				}
			}
			this._comparedItemList = list;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00061970 File Offset: 0x0005FB70
		public void ProcessItemTooltip(EntityVM item)
		{
			bool flag = item == null || string.IsNullOrEmpty(item.StringId);
			if (!flag)
			{
				this._selectedItem = (item as SGEntityVM);
				EntityVM comparedItem = this.ProcessCompareItem(item, 0);
				this.ItemMenu.SetItem(this._selectedItem, comparedItem, this._currentCharacter, 0);
				this.RefreshTransactionCost(1);
				this._selectedItem.UpdateCanBeSlaughtered();
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x000619D9 File Offset: 0x0005FBD9
		public void ResetSelectedItem()
		{
			this._selectedItem = null;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x000619E4 File Offset: 0x0005FBE4
		private void ProcessItemSlaughter(SGEntityVM item)
		{
			this.IsRefreshed = false;
			bool flag = string.IsNullOrEmpty(item.StringId) || !item.CanBeSlaughtered;
			if (!flag)
			{
				this.SlaughterItem(item);
				this.RefreshInformationValues();
				bool flag2 = item.ItemCount == 0;
				if (flag2)
				{
					this.ExecuteRemoveZeroCounts();
				}
				this.IsRefreshed = true;
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00061A48 File Offset: 0x0005FC48
		private void ProcessItemDonate(SGEntityVM item)
		{
			this.IsRefreshed = false;
			bool flag = string.IsNullOrEmpty(item.StringId) || !item.CanBeDonated;
			if (!flag)
			{
				this.DonateItem(item);
				this.RefreshInformationValues();
				bool flag2 = item.ItemCount == 0;
				if (flag2)
				{
					this.ExecuteRemoveZeroCounts();
				}
				this.IsRefreshed = true;
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00061AAB File Offset: 0x0005FCAB
		private void OnItemFocus(SGEntityVM item)
		{
			this.CurrentFocusedItem = item;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00061AB6 File Offset: 0x0005FCB6
		private void ProcessItemSelect(EntityVM item)
		{
			this.ExecuteRemoveZeroCounts();
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00061AC0 File Offset: 0x0005FCC0
		private void RefreshTransactionCost(int transactionCount = 1)
		{
			bool flag = this._selectedItem != null && this.IsTrading;
			if (flag)
			{
				int maxIndividualPrice;
				int itemTotalPrice = this._meritTradeLogic.GetItemTotalPrice(this._selectedItem.ItemRosterElement, transactionCount, out maxIndividualPrice, this._selectedItem.InventorySide == MeritTradeLogic.InventorySide.OtherInventory);
				this.ItemMenu.SetTransactionCost(itemTotalPrice, maxIndividualPrice);
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00061B1C File Offset: 0x0005FD1C
		public void RefreshComparedItem()
		{
			this._lastComparedItemIndex++;
			bool flag = this._lastComparedItemIndex > this._comparedItemList.Count - 1;
			if (flag)
			{
				this._lastComparedItemIndex = 0;
			}
			bool flag2 = !Extensions.IsEmpty<EntityVM>(this._comparedItemList) && this._selectedItem != null && this._comparedItemList[this._lastComparedItemIndex] != null;
			if (flag2)
			{
				this.ItemMenu.SetItem(this._selectedItem, this._comparedItemList[this._lastComparedItemIndex], this._currentCharacter, 0);
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00061BB8 File Offset: 0x0005FDB8
		private void AfterReset(MeritTradeLogic itemRoster, bool fromCancel)
		{
			this._meritTradeLogic = itemRoster;
			bool flag = !fromCancel;
			if (flag)
			{
				switch (this.ActiveFilterIndex)
				{
				case 1:
					this._meritTradeLogic.MerchantItemType = MeritTradeScreenManager.InventoryCategoryType.Weapon;
					break;
				case 2:
					this._meritTradeLogic.MerchantItemType = MeritTradeScreenManager.InventoryCategoryType.Shield;
					break;
				case 3:
					this._meritTradeLogic.MerchantItemType = MeritTradeScreenManager.InventoryCategoryType.Armors;
					break;
				case 4:
					this._meritTradeLogic.MerchantItemType = MeritTradeScreenManager.InventoryCategoryType.HorseCategory;
					break;
				case 5:
					this._meritTradeLogic.MerchantItemType = MeritTradeScreenManager.InventoryCategoryType.Goods;
					break;
				default:
					this._meritTradeLogic.MerchantItemType = MeritTradeScreenManager.InventoryCategoryType.All;
					break;
				}
				this.InitializeInventory();
				this.PlayerInventorySortController = new SGMeritTradeSortControllerVM(ref this._rightItemListVM);
				this.OtherInventorySortController = new SGMeritTradeSortControllerVM(ref this._leftItemListVM);
				this.PlayerInventorySortController.SortByDefaultState();
				this.OtherInventorySortController.SortByDefaultState();
				Tuple<int, int> tuple = this._viewDataTracker.InventoryGetSortPreference(this._usageType);
				bool flag2 = tuple != null;
				if (flag2)
				{
					this.PlayerInventorySortController.SortByOption((SGMeritTradeSortControllerVM.InventoryItemSortOption)tuple.Item1, (SGMeritTradeSortControllerVM.InventoryItemSortState)tuple.Item2);
				}
				this.UpdateRightCharacter();
				this.UpdateLeftCharacter();
				this.RightInventoryOwnerName = PartyBase.MainParty.Name.ToString();
				this.RightInventoryOwnerGold = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero).Merit;
			}
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00061D14 File Offset: 0x0005FF14
		private void OnTotalAmountChange(int newTotalAmount)
		{
			string str = (this._meritTradeLogic.TotalAmount < 0) ? "總計獲得功勛：" : "共計兌換功勛：";
			string str2 = OfficialPositionUtilities.NumToChinese(MathF.Abs(this._meritTradeLogic.TotalAmount)).Trim();
			TextObject textObject = new TextObject(str + str2 + " <img src=\"OfficialPosition\\icon_merit\" extend=\"8\">", null);
			this.TradeLbl = ((this._meritTradeLogic.TotalAmount == 0) ? "" : textObject.ToString());
			TKLog.Instance.Debug(textObject.ToStringWithoutClear());
			this.RightInventoryOwnerGold = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero).Merit - this._meritTradeLogic.TotalAmount;
			InventoryListener inventoryListener = this._meritTradeLogic.InventoryListener;
			this.LeftRosterOwnerMerit = (((inventoryListener != null) ? new int?(inventoryListener.GetGold()) : null) + this._meritTradeLogic.TotalAmount).GetValueOrDefault();
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00061E34 File Offset: 0x00060034
		private void OnDonationXpChange()
		{
			int num = (int)this._meritTradeLogic.XpGainFromDonations;
			bool isDonationXpGainExceedsMax = false;
			bool flag = num > this._donationMaxShareableXp;
			if (flag)
			{
				num = this._donationMaxShareableXp;
				isDonationXpGainExceedsMax = true;
			}
			this.IsDonationXpGainExceedsMax = isDonationXpGainExceedsMax;
			this.HasGainedExperience = (num > 0);
			MBTextManager.SetTextVariable("XP_AMOUNT", num);
			this.ExperienceLbl = ((num == 0) ? "" : GameTexts.FindText("str_inventory_donation_label", null).ToString());
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00061EAC File Offset: 0x000600AC
		private void AfterTransfer(MeritTradeLogic inventoryLogic, List<SGTransferCommandResult> results)
		{
			this._isCharacterEquipmentDirty = false;
			List<SGEntityVM> list = new List<SGEntityVM>();
			HashSet<ItemCategory> hashSet = new HashSet<ItemCategory>();
			for (int num = 0; num != results.Count; num++)
			{
				SGTransferCommandResult sgtransferCommandResult = results[num];
				bool flag = sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.PlayerInventory;
				bool flag2 = sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.OtherInventory || sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.PlayerInventory;
				if (flag2)
				{
					bool flag3 = sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.PlayerInventory && sgtransferCommandResult.EffectedItemRosterElement.EquipmentElement.Item != null && !sgtransferCommandResult.EffectedItemRosterElement.EquipmentElement.Item.IsMountable && !sgtransferCommandResult.EffectedItemRosterElement.EquipmentElement.Item.IsAnimal;
					if (flag3)
					{
						this._equipmentCount += (float)sgtransferCommandResult.EffectedNumber * sgtransferCommandResult.EffectedItemRosterElement.EquipmentElement.GetEquipmentElementWeight();
					}
					bool flag4 = false;
					MBBindingList<SGEntityVM> mbbindingList = (sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.OtherInventory) ? this.LeftItemListVM : this.RightItemListVM;
					for (int i = 0; i < mbbindingList.Count; i++)
					{
						SGEntityVM sgentityVM = mbbindingList[i];
						bool flag5 = sgentityVM != null && sgentityVM.ItemRosterElement.EquipmentElement.IsEqualTo(sgtransferCommandResult.EffectedItemRosterElement.EquipmentElement);
						if (flag5)
						{
							sgentityVM.ItemRosterElement.Amount = sgtransferCommandResult.FinalNumber;
							sgentityVM.ItemCount = sgtransferCommandResult.FinalNumber;
							sgentityVM.ItemCost = this._meritTradeLogic.GetItemPrice(sgentityVM.ItemRosterElement, sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.OtherInventory);
							list.Add(sgentityVM);
							bool flag6 = !hashSet.Contains(ItemObjectExtensions.GetItemCategory(sgentityVM.ItemRosterElement.EquipmentElement.Item));
							if (flag6)
							{
								hashSet.Add(ItemObjectExtensions.GetItemCategory(sgentityVM.ItemRosterElement.EquipmentElement.Item));
							}
							flag4 = true;
							break;
						}
					}
					bool flag7 = !flag4 && sgtransferCommandResult.EffectedNumber > 0 && this._meritTradeLogic != null;
					if (flag7)
					{
						bool flag8 = sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.OtherInventory;
						SGEntityVM sgentityVM2;
						if (flag8)
						{
							sgentityVM2 = new SGEntityVM(this._meritTradeLogic, this.MainCharacter.IsFemale, true, this.CanCharacterUseItemBasedOnSkills(sgtransferCommandResult.EffectedItemRosterElement), this._usageType, sgtransferCommandResult.EffectedItemRosterElement, MeritTradeLogic.InventorySide.OtherInventory, this._fiveStackShortcutkeyText, this._entireStackShortcutkeyText, this._meritTradeLogic.GetCostOfItemRosterElement(sgtransferCommandResult.EffectedItemRosterElement, sgtransferCommandResult.ResultSide), null);
						}
						else
						{
							SGTransferCommand transferCommand = SGTransferCommand.Transfer(1, MeritTradeLogic.InventorySide.PlayerInventory, MeritTradeLogic.InventorySide.OtherInventory, sgtransferCommandResult.EffectedItemRosterElement, -1, -1, null, false);
							bool flag9 = false;
							sgentityVM2 = new SGEntityVM(this._meritTradeLogic, this.MainCharacter.IsFemale, sgtransferCommandResult.IsTransferAllFromOther || this._meritTradeLogic.AllowThisTransfer(transferCommand, out flag9), this.CanCharacterUseItemBasedOnSkills(sgtransferCommandResult.EffectedItemRosterElement), this._usageType, sgtransferCommandResult.EffectedItemRosterElement, MeritTradeLogic.InventorySide.PlayerInventory, this._fiveStackShortcutkeyText, this._entireStackShortcutkeyText, this._meritTradeLogic.GetCostOfItemRosterElement(sgtransferCommandResult.EffectedItemRosterElement, sgtransferCommandResult.ResultSide), null);
						}
						this.UpdateFilteredStatusOfItem(sgentityVM2);
						sgentityVM2.ItemCount = sgtransferCommandResult.FinalNumber;
						sgentityVM2.IsLocked = (sgentityVM2.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory && this._lockedItemIDs.Contains(sgentityVM2.StringId));
						sgentityVM2.IsNew = true;
						mbbindingList.Add(sgentityVM2);
					}
					bool flag10 = sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.OtherInventory;
					if (flag10)
					{
						for (int j = 0; j < this.RightItemListVM.Count; j++)
						{
							SGEntityVM sgentityVM3 = this.RightItemListVM[j];
							bool flag11 = sgentityVM3 != null && sgentityVM3.ItemRosterElement.EquipmentElement.IsEqualTo(sgtransferCommandResult.EffectedItemRosterElement.EquipmentElement);
							if (flag11)
							{
								sgentityVM3.IsDisabled = sgtransferCommandResult.ToDisableFurtherTransfer;
								break;
							}
						}
					}
				}
				else
				{
					bool flag12 = sgtransferCommandResult.ResultSide == MeritTradeLogic.InventorySide.Equipment;
					if (flag12)
					{
						SGEntityVM sgentityVM4 = null;
						bool flag13 = sgtransferCommandResult.FinalNumber > 0;
						if (flag13)
						{
							sgentityVM4 = new SGEntityVM(this._meritTradeLogic, this.MainCharacter.IsFemale, true, this.CanCharacterUseItemBasedOnSkills(sgtransferCommandResult.EffectedItemRosterElement), this._usageType, sgtransferCommandResult.EffectedItemRosterElement, MeritTradeLogic.InventorySide.Equipment, this._fiveStackShortcutkeyText, this._entireStackShortcutkeyText, this._meritTradeLogic.GetCostOfItemRosterElement(sgtransferCommandResult.EffectedItemRosterElement, sgtransferCommandResult.ResultSide), new EquipmentIndex?(sgtransferCommandResult.EffectedEquipmentIndex));
							sgentityVM4.IsNew = true;
						}
						this.UpdateEquipment(sgtransferCommandResult.TransferEquipment, sgentityVM4, sgtransferCommandResult.EffectedEquipmentIndex);
						this._isCharacterEquipmentDirty = true;
					}
				}
			}
			SGEntityVM selectedItem = this._selectedItem;
			bool flag14 = selectedItem != null && selectedItem.ItemCount > 1;
			if (flag14)
			{
				this.ProcessItemTooltip(this._selectedItem);
				this._selectedItem.UpdateCanBeSlaughtered();
			}
			this.CheckEquipAfterTransferStack();
			bool flag15 = !this.ActiveEquipment[11].IsEmpty && this.ActiveEquipment[10].IsEmpty;
			if (flag15)
			{
				this.UnequipEquipment(this.CharacterMountArmorSlot);
			}
			bool flag16 = !this.ActiveEquipment[10].IsEmpty && !this.ActiveEquipment[11].IsEmpty && this.ActiveEquipment[10].Item.HorseComponent.Monster.FamilyType != this.ActiveEquipment[11].Item.ArmorComponent.FamilyType;
			if (flag16)
			{
				this.UnequipEquipment(this.CharacterMountArmorSlot);
			}
			foreach (SGEntityVM sgentityVM5 in list)
			{
				sgentityVM5.UpdateTradeData(true);
				sgentityVM5.UpdateCanBeSlaughtered();
			}
			this.UpdateCostOfItemsInCategory(hashSet);
			bool isMobile = PartyBase.MainParty.IsMobile;
			if (isMobile)
			{
				PartyBase.MainParty.MobileParty.MemberRoster.UpdateVersion();
				PartyBase.MainParty.MobileParty.PrisonRoster.UpdateVersion();
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0006255C File Offset: 0x0006075C
		private void UpdateCostOfItemsInCategory(HashSet<ItemCategory> categories)
		{
			foreach (SGEntityVM sgentityVM in this.LeftItemListVM)
			{
				bool flag = categories.Contains(ItemObjectExtensions.GetItemCategory(sgentityVM.ItemRosterElement.EquipmentElement.Item));
				if (flag)
				{
					sgentityVM.ItemCost = this._meritTradeLogic.GetCostOfItemRosterElement(sgentityVM.ItemRosterElement, MeritTradeLogic.InventorySide.OtherInventory);
				}
			}
			foreach (SGEntityVM sgentityVM2 in this.RightItemListVM)
			{
				bool flag2 = categories.Contains(ItemObjectExtensions.GetItemCategory(sgentityVM2.ItemRosterElement.EquipmentElement.Item));
				if (flag2)
				{
					sgentityVM2.ItemCost = this._meritTradeLogic.GetCostOfItemRosterElement(sgentityVM2.ItemRosterElement, MeritTradeLogic.InventorySide.PlayerInventory);
				}
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00062668 File Offset: 0x00060868
		private void CheckEquipAfterTransferStack()
		{
			while (this._equipAfterTransferStack.Count > 0)
			{
				SGEntityVM sgentityVM = new SGEntityVM();
				sgentityVM.RefreshWith(this._equipAfterTransferStack.Pop(), MeritTradeLogic.InventorySide.PlayerInventory);
				this.EquipEquipment(sgentityVM);
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x000626B0 File Offset: 0x000608B0
		private void RefreshInformationValues()
		{
			int inventoryCapacity = PartyBase.MainParty.InventoryCapacity;
			int num = MathF.Ceiling(this._equipmentCount);
			GameTexts.SetVariable("LEFT", num.ToString());
			GameTexts.SetVariable("RIGHT", inventoryCapacity.ToString());
			MBTextManager.SetTextVariable("newline", "\n", false);
			this.EquipmentCountText = GameTexts.FindText("str_LEFT_over_RIGHT", null).ToString();
			this.EquipmentCountWarned = (num > inventoryCapacity);
			this.NoSaddleText = new TextObject("{=QSPrSsHv}No Saddle!", null).ToString();
			this.NoSaddleHint = new HintViewModel(new TextObject("{=VzCoqt8D}No sadle equipped. -10% penalty to mounted speed and maneuver.", null), null);
			SGEntityVM characterMountSlot = this.CharacterMountSlot;
			bool flag = characterMountSlot != null && !characterMountSlot.ItemRosterElement.IsEmpty;
			bool noSaddleWarned;
			if (flag)
			{
				SGEntityVM characterMountArmorSlot = this.CharacterMountArmorSlot;
				noSaddleWarned = (characterMountArmorSlot != null && characterMountArmorSlot.ItemRosterElement.IsEmpty);
			}
			else
			{
				noSaddleWarned = false;
			}
			this.NoSaddleWarned = noSaddleWarned;
			bool flag2 = Campaign.Current.GameMode == 1;
			if (flag2)
			{
				this.EquipmentMaxCountHint = new BasicTooltipViewModel(() => CampaignUIHelper.GetPartyInventoryCapacityTooltip(MobileParty.MainParty));
			}
			bool isCharacterEquipmentDirty = this._isCharacterEquipmentDirty;
			if (isCharacterEquipmentDirty)
			{
				this.MainCharacter.SetEquipment(this.ActiveEquipment);
				this.UpdateCharacterArmorValues();
				this.RefreshCharacterTotalWeight();
			}
			this._isCharacterEquipmentDirty = false;
			this.UpdateIsDoneDisabled();
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00062824 File Offset: 0x00060A24
		public bool IsItemEquipmentPossible(SGEntityVM itemVM)
		{
			bool flag = itemVM == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = this.TargetEquipmentType == -1;
				if (flag2)
				{
					this.TargetEquipmentType = itemVM.GetItemTypeWithItemObject();
					bool flag3 = this.TargetEquipmentType == -1;
					if (flag3)
					{
						return false;
					}
					bool flag4 = this.TargetEquipmentType == 0;
					if (flag4)
					{
						EquipmentIndex targetEquipmentType = 0;
						bool flag5 = false;
						bool flag6 = false;
						SGEntityVM[] array = new SGEntityVM[]
						{
							this.CharacterWeapon1Slot,
							this.CharacterWeapon2Slot,
							this.CharacterWeapon3Slot,
							this.CharacterWeapon4Slot
						};
						for (int i = 0; i < array.Length; i++)
						{
							bool flag7 = string.IsNullOrEmpty(array[i].StringId);
							if (flag7)
							{
								flag5 = true;
								targetEquipmentType = 0 + i;
								break;
							}
							bool flag8 = array[i].ItemRosterElement.EquipmentElement.Item.Type == itemVM.ItemRosterElement.EquipmentElement.Item.Type;
							if (flag8)
							{
								flag6 = true;
								targetEquipmentType = 0 + i;
								break;
							}
						}
						bool flag9 = flag5 || flag6;
						if (flag9)
						{
							this.TargetEquipmentType = targetEquipmentType;
						}
						else
						{
							this.TargetEquipmentType = 0;
						}
					}
				}
				else
				{
					bool flag10 = itemVM.ItemType != this.TargetEquipmentType && (this.TargetEquipmentType < 0 || this.TargetEquipmentType > 3 || itemVM.ItemType < 0 || itemVM.ItemType > 3);
					if (flag10)
					{
						return false;
					}
				}
				bool flag11 = !this.CanCharacterUseItemBasedOnSkills(itemVM.ItemRosterElement);
				if (flag11)
				{
					TextObject textObject = new TextObject("{=rgqA29b8}You don't have enough {SKILL_NAME} skill to equip this item", null);
					textObject.SetTextVariable("SKILL_NAME", itemVM.ItemRosterElement.EquipmentElement.Item.RelevantSkill.Name);
					MBInformationManager.AddQuickInformation(textObject, 0, null, "");
					result = false;
				}
				else
				{
					bool flag12 = !this.CanCharacterUserItemBasedOnUsability(itemVM.ItemRosterElement);
					if (flag12)
					{
						TextObject textObject2 = new TextObject("{=ITKb4cKv}{ITEM_NAME} is not equippable.", null);
						textObject2.SetTextVariable("ITEM_NAME", itemVM.ItemRosterElement.EquipmentElement.GetModifiedItemName());
						MBInformationManager.AddQuickInformation(textObject2, 0, null, "");
						result = false;
					}
					else
					{
						bool flag13 = !Equipment.IsItemFitsToSlot(this.TargetEquipmentIndex, itemVM.ItemRosterElement.EquipmentElement.Item);
						if (flag13)
						{
							TextObject textObject3 = new TextObject("{=Omjlnsk3}{ITEM_NAME} cannot be equipped on this slot.", null);
							textObject3.SetTextVariable("ITEM_NAME", itemVM.ItemRosterElement.EquipmentElement.GetModifiedItemName());
							MBInformationManager.AddQuickInformation(textObject3, 0, null, "");
							result = false;
						}
						else
						{
							bool flag14 = this.TargetEquipmentType == 11;
							if (flag14)
							{
								bool flag15 = string.IsNullOrEmpty(this.CharacterMountSlot.StringId);
								if (flag15)
								{
									return false;
								}
								bool flag16 = !this.ActiveEquipment[10].IsEmpty && this.ActiveEquipment[10].Item.HorseComponent.Monster.FamilyType != itemVM.ItemRosterElement.EquipmentElement.Item.ArmorComponent.FamilyType;
								if (flag16)
								{
									return false;
								}
							}
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00062B80 File Offset: 0x00060D80
		private bool CanCharacterUserItemBasedOnUsability(ItemRosterElement itemRosterElement)
		{
			return !itemRosterElement.EquipmentElement.Item.HasHorseComponent || itemRosterElement.EquipmentElement.Item.HorseComponent.IsRideable;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00062BC4 File Offset: 0x00060DC4
		private bool CanCharacterUseItemBasedOnSkills(ItemRosterElement itemRosterElement)
		{
			return CharacterHelper.CanUseItemBasedOnSkill(this._currentCharacter, itemRosterElement.EquipmentElement);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00062BE8 File Offset: 0x00060DE8
		private void EquipEquipment(SGEntityVM itemVM)
		{
			bool flag = itemVM == null || string.IsNullOrEmpty(itemVM.StringId);
			if (!flag)
			{
				SGEntityVM sgentityVM = new SGEntityVM();
				sgentityVM.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				bool flag2 = !this.IsItemEquipmentPossible(sgentityVM);
				if (!flag2)
				{
					SGEntityVM itemFromIndex = this.GetItemFromIndex(this.TargetEquipmentType);
					bool flag3 = itemFromIndex != null && itemFromIndex.ItemRosterElement.EquipmentElement.Item == sgentityVM.ItemRosterElement.EquipmentElement.Item && itemFromIndex.ItemRosterElement.EquipmentElement.ItemModifier == sgentityVM.ItemRosterElement.EquipmentElement.ItemModifier;
					if (!flag3)
					{
						bool flag4 = itemFromIndex != null && itemFromIndex.ItemType != -1 && itemVM.InventorySide == MeritTradeLogic.InventorySide.Equipment;
						bool flag5 = !flag4;
						if (flag5)
						{
							EquipmentIndex equipmentIndex = -1;
							bool flag6 = itemVM.ItemRosterElement.EquipmentElement.Item.Type == 7 && itemVM.InventorySide != MeritTradeLogic.InventorySide.Equipment;
							if (flag6)
							{
								for (EquipmentIndex equipmentIndex2 = 0; equipmentIndex2 <= 5; equipmentIndex2++)
								{
									SGEntityVM itemFromIndex2 = this.GetItemFromIndex(equipmentIndex2);
									bool flag7 = itemFromIndex2 == null;
									bool flag8;
									if (flag7)
									{
										flag8 = false;
									}
									else
									{
										ItemObject item = itemFromIndex2.ItemRosterElement.EquipmentElement.Item;
										ItemObject.ItemTypeEnum? itemTypeEnum = (item != null) ? new ItemObject.ItemTypeEnum?(item.Type) : null;
										ItemObject.ItemTypeEnum itemTypeEnum2 = 7;
										flag8 = (itemTypeEnum.GetValueOrDefault() == itemTypeEnum2 & itemTypeEnum != null);
									}
									bool flag9 = flag8;
									if (flag9)
									{
										equipmentIndex = equipmentIndex2;
										break;
									}
								}
							}
							bool flag10 = itemVM != null;
							if (flag10)
							{
								ItemObject item2 = itemVM.ItemRosterElement.EquipmentElement.Item;
								ItemObject.ItemTypeEnum? itemTypeEnum3 = (item2 != null) ? new ItemObject.ItemTypeEnum?(item2.Type) : null;
								ItemObject.ItemTypeEnum itemTypeEnum4 = 7;
								bool flag11 = (itemTypeEnum3.GetValueOrDefault() == itemTypeEnum4 & itemTypeEnum3 != null) && equipmentIndex != -1;
								if (flag11)
								{
									this.TargetEquipmentType = equipmentIndex;
								}
							}
						}
						List<SGTransferCommand> list = new List<SGTransferCommand>();
						SGTransferCommand item3 = SGTransferCommand.Transfer(1, itemVM.InventorySide, MeritTradeLogic.InventorySide.Equipment, sgentityVM.ItemRosterElement, sgentityVM.ItemType, this.TargetEquipmentType, this._currentCharacter, !this.IsInWarSet);
						list.Add(item3);
						bool flag12 = flag4;
						if (flag12)
						{
							SGTransferCommand item4 = SGTransferCommand.Transfer(1, MeritTradeLogic.InventorySide.PlayerInventory, MeritTradeLogic.InventorySide.Equipment, itemFromIndex.ItemRosterElement, -1, sgentityVM.ItemType, this._currentCharacter, !this.IsInWarSet);
							list.Add(item4);
						}
						this._meritTradeLogic.AddTransferCommands(list, false);
					}
				}
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00062EA0 File Offset: 0x000610A0
		private void UnequipEquipment(SGEntityVM itemVM)
		{
			bool flag = itemVM == null || string.IsNullOrEmpty(itemVM.StringId);
			if (!flag)
			{
				SGTransferCommand command = SGTransferCommand.Transfer(1, MeritTradeLogic.InventorySide.Equipment, MeritTradeLogic.InventorySide.PlayerInventory, itemVM.ItemRosterElement, itemVM.ItemType, itemVM.ItemType, this._currentCharacter, !this.IsInWarSet);
				this._meritTradeLogic.AddTransferCommand(command);
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00062F00 File Offset: 0x00061100
		private void UpdateEquipment(Equipment equipment, SGEntityVM itemVM, EquipmentIndex itemType)
		{
			bool flag = this.ActiveEquipment == equipment;
			if (flag)
			{
				this.RefreshEquipment(itemVM, itemType);
			}
			equipment[itemType] = ((itemVM == null) ? default(EquipmentElement) : itemVM.ItemRosterElement.EquipmentElement);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00062F48 File Offset: 0x00061148
		private void UnequipEquipmentWithEquipmentIndex(EquipmentIndex slotType)
		{
			switch (slotType)
			{
			case 0:
				this.UnequipEquipment(this.CharacterWeapon1Slot);
				break;
			case 1:
				this.UnequipEquipment(this.CharacterWeapon2Slot);
				break;
			case 2:
				this.UnequipEquipment(this.CharacterWeapon3Slot);
				break;
			case 3:
				this.UnequipEquipment(this.CharacterWeapon4Slot);
				break;
			case 4:
				this.UnequipEquipment(this.CharacterBannerSlot);
				break;
			case 5:
				this.UnequipEquipment(this.CharacterHelmSlot);
				break;
			case 6:
				this.UnequipEquipment(this.CharacterTorsoSlot);
				break;
			case 7:
				this.UnequipEquipment(this.CharacterBootSlot);
				break;
			case 8:
				this.UnequipEquipment(this.CharacterGloveSlot);
				break;
			case 9:
				this.UnequipEquipment(this.CharacterCloakSlot);
				break;
			case 10:
			{
				this.UnequipEquipment(this.CharacterMountSlot);
				bool flag = !string.IsNullOrEmpty(this.CharacterMountArmorSlot.StringId);
				if (flag)
				{
					this.UnequipEquipment(this.CharacterMountArmorSlot);
				}
				break;
			}
			case 11:
				this.UnequipEquipment(this.CharacterMountArmorSlot);
				break;
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00063090 File Offset: 0x00061290
		protected void RefreshEquipment(SGEntityVM itemVM, EquipmentIndex itemType)
		{
			switch (itemType)
			{
			case 0:
				this.CharacterWeapon1Slot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 1:
				this.CharacterWeapon2Slot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 2:
				this.CharacterWeapon3Slot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 3:
				this.CharacterWeapon4Slot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 4:
				this.CharacterBannerSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 5:
				this.CharacterHelmSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 6:
				this.CharacterTorsoSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 7:
				this.CharacterBootSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 8:
				this.CharacterGloveSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 9:
				this.CharacterCloakSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 10:
				this.CharacterMountSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			case 11:
				this.CharacterMountArmorSlot.RefreshWith(itemVM, MeritTradeLogic.InventorySide.Equipment);
				break;
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x000631B8 File Offset: 0x000613B8
		private bool UpdateCurrentCharacterIfPossible(int characterIndex, bool isFromRightSide)
		{
			CharacterObject character = (isFromRightSide ? this._rightTroopRoster : this._leftTroopRoster).GetElementCopyAtIndex(characterIndex).Character;
			bool isHero = character.IsHero;
			bool result;
			if (isHero)
			{
				bool flag = !character.HeroObject.CanHeroEquipmentBeChanged();
				if (flag)
				{
					Hero mainHero = Hero.MainHero;
					bool flag2 = mainHero == null;
					bool flag3;
					if (flag2)
					{
						flag3 = false;
					}
					else
					{
						Clan clan = mainHero.Clan;
						bool? flag4 = (clan != null) ? new bool?(clan.Lords.Contains(character.HeroObject)) : null;
						bool flag5 = true;
						flag3 = (flag4.GetValueOrDefault() == flag5 & flag4 != null);
					}
					bool flag6 = !flag3;
					if (flag6)
					{
						return false;
					}
				}
				this._currentInventoryCharacterIndex = characterIndex;
				this._currentCharacter = character;
				this.MainCharacter.FillFrom(this._currentCharacter.HeroObject, -1, false, false);
				bool isHero2 = this._currentCharacter.IsHero;
				if (isHero2)
				{
					CharacterViewModel mainCharacter = this.MainCharacter;
					IFaction mapFaction = this._currentCharacter.HeroObject.MapFaction;
					mainCharacter.ArmorColor1 = ((mapFaction != null) ? mapFaction.Color : 0U);
					CharacterViewModel mainCharacter2 = this.MainCharacter;
					IFaction mapFaction2 = this._currentCharacter.HeroObject.MapFaction;
					mainCharacter2.ArmorColor2 = ((mapFaction2 != null) ? mapFaction2.Color2 : 0U);
				}
				this.UpdateRightCharacter();
				this.RefreshInformationValues();
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00063330 File Offset: 0x00061530
		private bool DoesCompanionExist()
		{
			for (int i = 1; i < this._rightTroopRoster.Count; i++)
			{
				CharacterObject character = this._rightTroopRoster.GetElementCopyAtIndex(i).Character;
				bool flag = character.IsHero && !character.HeroObject.CanHeroEquipmentBeChanged() && character.HeroObject != Hero.MainHero;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000633A4 File Offset: 0x000615A4
		private void UpdateLeftCharacter()
		{
			this.IsTradingWithSettlement = false;
			bool flag = this._meritTradeLogic.LeftRosterName != null;
			if (flag)
			{
				this.LeftInventoryOwnerName = this._meritTradeLogic.LeftRosterName.ToString();
			}
			else
			{
				Settlement settlement = this._currentCharacter.HeroObject.CurrentSettlement;
				bool flag2 = settlement != null;
				if (flag2)
				{
					this.LeftInventoryOwnerName = settlement.Name.ToString();
					this.ProductionTooltip = new BasicTooltipViewModel(() => CampaignUIHelper.GetSettlementProductionTooltip(settlement));
					this.IsTradingWithSettlement = !settlement.IsHideout;
					bool flag3 = this._meritTradeLogic.InventoryListener != null;
					if (flag3)
					{
						this.LeftRosterOwnerMerit = this._meritTradeLogic.InventoryListener.GetGold();
					}
				}
				else
				{
					PartyBase oppositePartyFromListener = this._meritTradeLogic.OppositePartyFromListener;
					MobileParty mobileParty = (oppositePartyFromListener != null) ? oppositePartyFromListener.MobileParty : null;
					bool flag4 = mobileParty != null && (mobileParty.IsCaravan || mobileParty.IsVillager);
					if (flag4)
					{
						this.LeftInventoryOwnerName = mobileParty.Name.ToString();
						InventoryListener inventoryListener = this._meritTradeLogic.InventoryListener;
						this.LeftRosterOwnerMerit = ((inventoryListener != null) ? inventoryListener.GetGold() : 0);
					}
					else
					{
						this.LeftInventoryOwnerName = GameTexts.FindText("str_loot", null).ToString();
					}
				}
			}
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0006351C File Offset: 0x0006171C
		private void UpdateRightCharacter()
		{
			this.UpdateCharacterEquipment();
			this.UpdateCharacterArmorValues();
			this.RefreshCharacterTotalWeight();
			this.RefreshCharacterCanUseItem();
			this.CurrentCharacterName = this._currentCharacter.Name.ToString();
			this.RightInventoryOwnerGold = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero).Merit - this._meritTradeLogic.TotalAmount;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0006358C File Offset: 0x0006178C
		private SGEntityVM InitializeCharacterEquipmentSlot(ItemRosterElement itemRosterElement, EquipmentIndex equipmentIndex)
		{
			bool flag = !itemRosterElement.IsEmpty;
			SGEntityVM sgentityVM;
			if (flag)
			{
				sgentityVM = new SGEntityVM(this._meritTradeLogic, this.MainCharacter.IsFemale, false, this.CanCharacterUseItemBasedOnSkills(itemRosterElement), this._usageType, itemRosterElement, MeritTradeLogic.InventorySide.Equipment, this._fiveStackShortcutkeyText, this._entireStackShortcutkeyText, this._meritTradeLogic.GetCostOfItemRosterElement(itemRosterElement, MeritTradeLogic.InventorySide.Equipment), new EquipmentIndex?(equipmentIndex));
			}
			else
			{
				sgentityVM = new SGEntityVM();
				sgentityVM.RefreshWith(null, MeritTradeLogic.InventorySide.Equipment);
			}
			return sgentityVM;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00063608 File Offset: 0x00061808
		private void UpdateCharacterEquipment()
		{
			this.CharacterHelmSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(5), 1), 5);
			this.CharacterCloakSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(9), 1), 9);
			this.CharacterTorsoSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(6), 1), 6);
			this.CharacterGloveSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(8), 1), 8);
			this.CharacterBootSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(7), 1), 7);
			this.CharacterMountSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(10), 1), 10);
			this.CharacterMountArmorSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(11), 1), 11);
			this.CharacterWeapon1Slot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(0), 1), 0);
			this.CharacterWeapon2Slot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(1), 1), 1);
			this.CharacterWeapon3Slot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(2), 1), 2);
			this.CharacterWeapon4Slot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(3), 1), 3);
			this.CharacterBannerSlot = this.InitializeCharacterEquipmentSlot(new ItemRosterElement(this.ActiveEquipment.GetEquipmentFromSlot(4), 1), 4);
			this.MainCharacter.SetEquipment(this.ActiveEquipment);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000637B0 File Offset: 0x000619B0
		private void UpdateCharacterArmorValues()
		{
			this.CurrentCharacterArmArmor = this._currentCharacter.GetArmArmorSum(!this.IsInWarSet);
			this.CurrentCharacterBodyArmor = this._currentCharacter.GetBodyArmorSum(!this.IsInWarSet);
			this.CurrentCharacterHeadArmor = this._currentCharacter.GetHeadArmorSum(!this.IsInWarSet);
			this.CurrentCharacterLegArmor = this._currentCharacter.GetLegArmorSum(!this.IsInWarSet);
			this.CurrentCharacterHorseArmor = this._currentCharacter.GetHorseArmorSum(!this.IsInWarSet);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00063848 File Offset: 0x00061A48
		private void RefreshCharacterTotalWeight()
		{
			CharacterObject currentCharacter = this._currentCharacter;
			float num = (currentCharacter != null && currentCharacter.GetPerkValue(DefaultPerks.Athletics.FormFittingArmor)) ? (1f + DefaultPerks.Athletics.FormFittingArmor.PrimaryBonus / 100f) : 1f;
			this.CurrentCharacterTotalEncumbrance = MathF.Round(this.ActiveEquipment.GetTotalWeightOfWeapons() + this.ActiveEquipment.GetTotalWeightOfArmor(true) * num, 1).ToString("0.0");
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000638C0 File Offset: 0x00061AC0
		private void RefreshCharacterCanUseItem()
		{
			for (int i = 0; i < this.RightItemListVM.Count; i++)
			{
				this.RightItemListVM[i].CanCharacterUseItem = this.CanCharacterUseItemBasedOnSkills(this.RightItemListVM[i].ItemRosterElement);
			}
			for (int j = 0; j < this.LeftItemListVM.Count; j++)
			{
				this.LeftItemListVM[j].CanCharacterUseItem = this.CanCharacterUseItemBasedOnSkills(this.LeftItemListVM[j].ItemRosterElement);
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00063958 File Offset: 0x00061B58
		private void InitializeInventory()
		{
			this.IsRefreshed = false;
			switch (this._meritTradeLogic.MerchantItemType)
			{
			case MeritTradeScreenManager.InventoryCategoryType.Armors:
				this.ActiveFilterIndex = 3;
				break;
			case MeritTradeScreenManager.InventoryCategoryType.Weapon:
				this.ActiveFilterIndex = 1;
				break;
			case MeritTradeScreenManager.InventoryCategoryType.Shield:
				this.ActiveFilterIndex = 2;
				break;
			case MeritTradeScreenManager.InventoryCategoryType.HorseCategory:
				this.ActiveFilterIndex = 4;
				break;
			case MeritTradeScreenManager.InventoryCategoryType.Goods:
				this.ActiveFilterIndex = 5;
				break;
			default:
				this.ActiveFilterIndex = 0;
				break;
			}
			this._equipmentCount = 0f;
			this.RightItemListVM.Clear();
			this.LeftItemListVM.Clear();
			int num = MathF.Max(this._meritTradeLogic.GetElementCountOnSide(MeritTradeLogic.InventorySide.PlayerInventory), this._meritTradeLogic.GetElementCountOnSide(MeritTradeLogic.InventorySide.OtherInventory));
			ItemRosterElement[] array = this._meritTradeLogic.GetElementsInRoster(MeritTradeLogic.InventorySide.PlayerInventory).OrderBy(delegate(ItemRosterElement i)
			{
				ItemRosterElement itemRosterElement3 = i;
				return itemRosterElement3.EquipmentElement.GetModifiedItemName().ToString();
			}).ToArray<ItemRosterElement>();
			ItemRosterElement[] array2 = this._meritTradeLogic.GetElementsInRoster(MeritTradeLogic.InventorySide.OtherInventory).OrderBy(delegate(ItemRosterElement i)
			{
				ItemRosterElement itemRosterElement3 = i;
				return itemRosterElement3.EquipmentElement.GetModifiedItemName().ToString();
			}).ToArray<ItemRosterElement>();
			this._lockedItemIDs = this._viewDataTracker.GetInventoryLocks().ToList<string>();
			for (int j = 0; j < num; j++)
			{
				bool flag = j < array.Length;
				if (flag)
				{
					ItemRosterElement itemRosterElement = array[j];
					SGEntityVM sgentityVM = new SGEntityVM(this._meritTradeLogic, this.MainCharacter.IsFemale, false, this.CanCharacterUseItemBasedOnSkills(itemRosterElement), this._usageType, itemRosterElement, MeritTradeLogic.InventorySide.PlayerInventory, this._fiveStackShortcutkeyText, this._entireStackShortcutkeyText, this._meritTradeLogic.GetCostOfItemRosterElement(itemRosterElement, MeritTradeLogic.InventorySide.PlayerInventory), null);
					this.UpdateFilteredStatusOfItem(sgentityVM);
					sgentityVM.IsLocked = (sgentityVM.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory && this.IsItemLocked(itemRosterElement));
					this.RightItemListVM.Add(sgentityVM);
					bool flag2 = !itemRosterElement.EquipmentElement.Item.IsMountable && !itemRosterElement.EquipmentElement.Item.IsAnimal;
					if (flag2)
					{
						this._equipmentCount += itemRosterElement.GetRosterElementWeight();
					}
				}
				bool flag3 = j < array2.Length;
				if (flag3)
				{
					ItemRosterElement itemRosterElement2 = array2[j];
					SGEntityVM sgentityVM2 = new SGEntityVM(this._meritTradeLogic, this.MainCharacter.IsFemale, true, this.CanCharacterUseItemBasedOnSkills(itemRosterElement2), this._usageType, itemRosterElement2, MeritTradeLogic.InventorySide.OtherInventory, this._fiveStackShortcutkeyText, this._entireStackShortcutkeyText, this._meritTradeLogic.GetCostOfItemRosterElement(itemRosterElement2, MeritTradeLogic.InventorySide.OtherInventory), null);
					this.UpdateFilteredStatusOfItem(sgentityVM2);
					sgentityVM2.IsLocked = (sgentityVM2.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory && this.IsItemLocked(itemRosterElement2));
					this.LeftItemListVM.Add(sgentityVM2);
				}
			}
			this.RefreshInformationValues();
			this.IsRefreshed = true;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00063C54 File Offset: 0x00061E54
		private bool IsItemLocked(ItemRosterElement item)
		{
			string text = item.EquipmentElement.Item.StringId;
			bool flag = item.EquipmentElement.ItemModifier != null;
			if (flag)
			{
				text += item.EquipmentElement.ItemModifier.StringId;
			}
			return this._lockedItemIDs.Contains(text);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00063CBA File Offset: 0x00061EBA
		public void CompareNextItem()
		{
			this.CycleBetweenWeaponSlots();
			this.RefreshComparedItem();
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00063CCC File Offset: 0x00061ECC
		private void BuyItem(SGEntityVM item)
		{
			bool flag = this.TargetEquipmentType != -1 && item.ItemType != this.TargetEquipmentType && (this.TargetEquipmentType < 0 || this.TargetEquipmentType > 4 || item.ItemType < 0 || item.ItemType > 4);
			if (!flag)
			{
				bool flag2 = this.TargetEquipmentType == -1;
				if (flag2)
				{
					this.TargetEquipmentType = item.ItemType;
					bool flag3 = item.ItemType >= 0 && item.ItemType <= 4;
					if (flag3)
					{
						this.TargetEquipmentType = this.ActiveEquipment.GetWeaponPickUpSlotIndex(item.ItemRosterElement.EquipmentElement, false);
					}
				}
				int num = item.ItemCount;
				bool flag4 = item.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory;
				if (flag4)
				{
					ItemRosterElement? itemRosterElement = this._meritTradeLogic.FindItemFromSide(MeritTradeLogic.InventorySide.OtherInventory, item.ItemRosterElement.EquipmentElement);
					bool flag5 = itemRosterElement != null;
					if (flag5)
					{
						num = itemRosterElement.Value.Amount;
					}
				}
				SGTransferCommand command = SGTransferCommand.Transfer(MathF.Min(this.TransactionCount, num), MeritTradeLogic.InventorySide.OtherInventory, MeritTradeLogic.InventorySide.PlayerInventory, item.ItemRosterElement, item.ItemType, this.TargetEquipmentType, this._currentCharacter, !this.IsInWarSet);
				this._meritTradeLogic.AddTransferCommand(command);
				bool equipAfterBuy = this.EquipAfterBuy;
				if (equipAfterBuy)
				{
					this._equipAfterTransferStack.Push(item);
				}
			}
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00063E30 File Offset: 0x00062030
		private void SellItem(SGEntityVM item)
		{
			MeritTradeLogic.InventorySide inventorySide = item.InventorySide;
			int num = item.ItemCount;
			bool flag = inventorySide == MeritTradeLogic.InventorySide.OtherInventory;
			if (flag)
			{
				inventorySide = MeritTradeLogic.InventorySide.PlayerInventory;
				ItemRosterElement? itemRosterElement = this._meritTradeLogic.FindItemFromSide(MeritTradeLogic.InventorySide.PlayerInventory, item.ItemRosterElement.EquipmentElement);
				bool flag2 = itemRosterElement != null;
				if (flag2)
				{
					num = itemRosterElement.Value.Amount;
				}
			}
			SGTransferCommand command = SGTransferCommand.Transfer(MathF.Min(this.TransactionCount, num), inventorySide, MeritTradeLogic.InventorySide.OtherInventory, item.ItemRosterElement, item.ItemType, this.TargetEquipmentType, this._currentCharacter, !this.IsInWarSet);
			this._meritTradeLogic.AddTransferCommand(command);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00063ED4 File Offset: 0x000620D4
		private void SlaughterItem(SGEntityVM item)
		{
			int num = 1;
			bool isFiveStackModifierActive = this.IsFiveStackModifierActive;
			if (isFiveStackModifierActive)
			{
				num = MathF.Min(5, item.ItemCount);
			}
			else
			{
				bool isEntireStackModifierActive = this.IsEntireStackModifierActive;
				if (isEntireStackModifierActive)
				{
					num = item.ItemCount;
				}
			}
			for (int i = 0; i < num; i++)
			{
				this._meritTradeLogic.SlaughterItem(item.ItemRosterElement);
			}
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00063F38 File Offset: 0x00062138
		private void DonateItem(SGEntityVM item)
		{
			bool isFiveStackModifierActive = this.IsFiveStackModifierActive;
			if (isFiveStackModifierActive)
			{
				int itemCount = item.ItemCount;
				for (int i = 0; i < MathF.Min(5, itemCount); i++)
				{
					this._meritTradeLogic.DonateItem(item.ItemRosterElement);
				}
			}
			else
			{
				this._meritTradeLogic.DonateItem(item.ItemRosterElement);
			}
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00063F98 File Offset: 0x00062198
		private void TransferAll(bool isBuy)
		{
			this.IsRefreshed = false;
			List<SGTransferCommand> list = new List<SGTransferCommand>(this.LeftItemListVM.Count);
			MBBindingList<SGEntityVM> mbbindingList = isBuy ? this.LeftItemListVM : this.RightItemListVM;
			List<SGEntityVM> list2 = new List<SGEntityVM>();
			bool flag = !isBuy;
			MobileParty mobileParty;
			if (flag)
			{
				PartyBase oppositePartyFromListener = this._meritTradeLogic.OppositePartyFromListener;
				mobileParty = ((oppositePartyFromListener != null) ? oppositePartyFromListener.MobileParty : null);
			}
			else
			{
				mobileParty = MobileParty.MainParty;
			}
			float num = 0f;
			MobileParty mobileParty2 = mobileParty;
			int? num2 = (mobileParty2 != null) ? new int?(mobileParty2.InventoryCapacity) : null;
			float valueOrDefault = (((num2 != null) ? new float?((float)num2.GetValueOrDefault()) : null) - (isBuy ? this._equipmentCount : 0f)).GetValueOrDefault();
			SGEntityVM sgentityVM = mbbindingList.FirstOrDefault((SGEntityVM x) => !x.IsFiltered && !x.IsLocked);
			float num3 = (sgentityVM != null) ? sgentityVM.ItemRosterElement.EquipmentElement.GetEquipmentElementWeight() : 0f;
			bool flag2 = !isBuy || valueOrDefault <= num3;
			MeritTradeLogic.InventorySide fromSide = isBuy ? MeritTradeLogic.InventorySide.OtherInventory : MeritTradeLogic.InventorySide.PlayerInventory;
			MeritTradeLogic.InventorySide toSide = isBuy ? MeritTradeLogic.InventorySide.PlayerInventory : MeritTradeLogic.InventorySide.OtherInventory;
			for (int i = 0; i < mbbindingList.Count; i++)
			{
				SGEntityVM sgentityVM2 = mbbindingList[i];
				bool flag3 = sgentityVM2 != null && !sgentityVM2.IsFiltered && sgentityVM2 != null && !sgentityVM2.IsLocked && sgentityVM2 != null && sgentityVM2.IsTransferable;
				if (flag3)
				{
					int num4 = sgentityVM2.ItemRosterElement.Amount;
					bool flag4 = !flag2;
					if (flag4)
					{
						float equipmentElementWeight = sgentityVM2.ItemRosterElement.EquipmentElement.GetEquipmentElementWeight();
						float num5 = equipmentElementWeight * (float)num4;
						bool hasHorseComponent = sgentityVM2.ItemRosterElement.EquipmentElement.Item.HasHorseComponent;
						if (hasHorseComponent)
						{
							list2.Add(sgentityVM2);
							goto IL_286;
						}
						num += num5;
						bool flag5 = num4 > 0 && num > valueOrDefault;
						if (flag5)
						{
							num4 = MBMath.ClampInt(num4, 0, num4 - MathF.Ceiling((num - valueOrDefault) / equipmentElementWeight));
							i = mbbindingList.Count;
						}
					}
					bool flag6 = num4 > 0;
					if (flag6)
					{
						SGTransferCommand item = SGTransferCommand.Transfer(num4, fromSide, toSide, sgentityVM2.ItemRosterElement, -1, -1, this._currentCharacter, !this.IsInWarSet);
						list.Add(item);
					}
				}
				IL_286:;
			}
			bool flag7 = num < valueOrDefault;
			if (flag7)
			{
				foreach (SGEntityVM sgentityVM3 in list2)
				{
					SGTransferCommand item2 = SGTransferCommand.Transfer(sgentityVM3.ItemRosterElement.Amount, fromSide, toSide, sgentityVM3.ItemRosterElement, -1, -1, this._currentCharacter, !this.IsInWarSet);
					list.Add(item2);
				}
			}
			this._meritTradeLogic.AddTransferCommands(list, true);
			this.RefreshInformationValues();
			this.ExecuteRemoveZeroCounts();
			this.IsRefreshed = true;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x000642F4 File Offset: 0x000624F4
		public void ExecuteBuyAllItems()
		{
			this.TransferAll(true);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000642FF File Offset: 0x000624FF
		public void ExecuteSellAllItems()
		{
			this.TransferAll(false);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0006430C File Offset: 0x0006250C
		public void ExecuteBuyItemTest()
		{
			this.TransactionCount = 1;
			this.EquipAfterBuy = false;
			int totalGold = Hero.MainHero.Gold;
			IEnumerable<SGEntityVM> leftItemListVM = this.LeftItemListVM;
			Func<SGEntityVM, bool> <>9__0;
			Func<SGEntityVM, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = delegate(SGEntityVM i)
				{
					ItemObject item = i.ItemRosterElement.EquipmentElement.Item;
					return item != null && item.IsFood && i.ItemCost <= totalGold;
				});
			}
			foreach (SGEntityVM sgentityVM in leftItemListVM.Where(predicate))
			{
				bool flag = sgentityVM.ItemCost <= totalGold;
				if (flag)
				{
					this.ProcessBuyItem(sgentityVM, false);
					totalGold -= sgentityVM.ItemCost;
				}
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x000643D8 File Offset: 0x000625D8
		public void ExecuteResetTranstactions()
		{
			this._meritTradeLogic.Reset(false);
			InformationManager.DisplayMessage(new InformationMessage(GameTexts.FindText("str_inventory_reset_message", null).ToString()));
			this.CurrentFocusedItem = null;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0006440C File Offset: 0x0006260C
		public void ExecuteResetAndCompleteTranstactions()
		{
			bool flag = MeritTradeScreenManager.Instance.CurrentMode == 2;
			if (flag)
			{
				InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_leaving_loot_behind", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), delegate()
				{
					this._meritTradeLogic.Reset(true);
					MeritTradeScreenManager.Instance.CloseInventoryPresentation(true);
				}, null, "", 0f, null, null, null), false, false);
			}
			else
			{
				this._meritTradeLogic.Reset(true);
				MeritTradeScreenManager.Instance.CloseInventoryPresentation(true);
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000644A8 File Offset: 0x000626A8
		public void ExecuteCompleteTranstactions()
		{
			bool flag = MeritTradeScreenManager.Instance.CurrentMode == 2 && !this._meritTradeLogic.IsThereAnyChanges() && this._meritTradeLogic.GetElementsInInitialRoster(MeritTradeLogic.InventorySide.OtherInventory).Any<ItemRosterElement>();
			if (flag)
			{
				InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_leaving_loot_behind", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.HandleDone), null, "", 0f, null, null, null), false, false);
			}
			else
			{
				this.HandleDone();
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00064550 File Offset: 0x00062750
		private void HandleDone()
		{
			MBInformationManager.HideInformations();
			bool flag = this._meritTradeLogic.TotalAmount < 0;
			InventoryListener inventoryListener = this._meritTradeLogic.InventoryListener;
			bool flag2 = ((inventoryListener != null) ? inventoryListener.GetGold() : 0) >= MathF.Abs(this._meritTradeLogic.TotalAmount);
			int num = (int)this._meritTradeLogic.XpGainFromDonations;
			int num2 = (this._usageType == null && num == 0 && !Game.Current.CheatMode) ? this._meritTradeLogic.GetElementCountOnSide(MeritTradeLogic.InventorySide.OtherInventory) : 0;
			bool flag3 = flag && !flag2;
			if (flag3)
			{
				InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_trader_doesnt_have_enough_money", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), delegate()
				{
					MeritTradeScreenManager.Instance.CloseInventoryPresentation(false);
				}, null, "", 0f, null, null, null), false, false);
			}
			else
			{
				bool flag4 = num2 > 0;
				if (flag4)
				{
					InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_discarding_items", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), delegate()
					{
						MeritTradeScreenManager.Instance.CloseInventoryPresentation(false);
					}, null, "", 0f, null, null, null), false, false);
				}
				else
				{
					MeritTradeScreenManager.Instance.CloseInventoryPresentation(false);
				}
			}
			this.SaveItemLockStates();
			this.SaveItemSortStates();
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x000646FA File Offset: 0x000628FA
		private void SaveItemLockStates()
		{
			this._viewDataTracker.SetInventoryLocks(this._lockedItemIDs);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00064710 File Offset: 0x00062910
		private void SaveItemSortStates()
		{
			this._viewDataTracker.InventorySetSortPreference(this._usageType, (int)this.PlayerInventorySortController.CurrentSortOption.Value, (int)this.PlayerInventorySortController.CurrentSortState.Value);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00064758 File Offset: 0x00062958
		public void ExecuteTransferWithParameters(SGEntityVM item, int index, string targetTag)
		{
			bool flag = targetTag == "OverCharacter";
			if (flag)
			{
				this.TargetEquipmentIndex = -1;
				bool flag2 = item.InventorySide == MeritTradeLogic.InventorySide.OtherInventory;
				if (flag2)
				{
					item.TransactionCount = 1;
					this.TransactionCount = 1;
					this.ProcessEquipItem(item);
				}
				else
				{
					bool flag3 = item.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory;
					if (flag3)
					{
						this.ProcessEquipItem(item);
					}
				}
			}
			else
			{
				bool flag4 = targetTag == "PlayerInventory";
				if (flag4)
				{
					this.TargetEquipmentIndex = -1;
					bool flag5 = item.InventorySide == MeritTradeLogic.InventorySide.Equipment;
					if (flag5)
					{
						this.ProcessUnequipItem(item);
					}
					else
					{
						bool flag6 = item.InventorySide == MeritTradeLogic.InventorySide.OtherInventory;
						if (flag6)
						{
							item.TransactionCount = item.ItemCount;
							this.TransactionCount = item.ItemCount;
							this.ProcessBuyItem(item, false);
						}
					}
				}
				else
				{
					bool flag7 = targetTag == "OtherInventory";
					if (flag7)
					{
						bool flag8 = item.InventorySide > MeritTradeLogic.InventorySide.OtherInventory;
						if (flag8)
						{
							item.TransactionCount = item.ItemCount;
							this.TransactionCount = item.ItemCount;
							this.ProcessSellItem(item, false);
						}
					}
					else
					{
						bool flag9 = targetTag.StartsWith("Equipment");
						if (flag9)
						{
							this.TargetEquipmentIndex = int.Parse(targetTag.Substring("Equipment".Length + 1));
							bool flag10 = item.InventorySide == MeritTradeLogic.InventorySide.OtherInventory;
							if (flag10)
							{
								item.TransactionCount = 1;
								this.TransactionCount = 1;
								this.ProcessEquipItem(item);
							}
							else
							{
								bool flag11 = item.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory || item.InventorySide == MeritTradeLogic.InventorySide.Equipment;
								if (flag11)
								{
									this.ProcessEquipItem(item);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0006490D File Offset: 0x00062B0D
		private void UpdateIsDoneDisabled()
		{
			this.IsDoneDisabled = !this._meritTradeLogic.CanPlayerCompleteTransaction();
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00064928 File Offset: 0x00062B28
		private void ProcessFilter(SGMeritTradeVM.Filters filterIndex)
		{
			this.ActiveFilterIndex = (int)filterIndex;
			this.IsRefreshed = false;
			foreach (SGEntityVM sgentityVM in this.LeftItemListVM)
			{
				bool flag = sgentityVM != null;
				if (flag)
				{
					this.UpdateFilteredStatusOfItem(sgentityVM);
				}
			}
			foreach (SGEntityVM sgentityVM2 in this.RightItemListVM)
			{
				bool flag2 = sgentityVM2 != null;
				if (flag2)
				{
					this.UpdateFilteredStatusOfItem(sgentityVM2);
				}
			}
			this.IsRefreshed = true;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000649F0 File Offset: 0x00062BF0
		private void UpdateFilteredStatusOfItem(SGEntityVM item)
		{
			bool flag = !this._filters[this._activeFilterIndex].Contains(item.TypeId);
			bool flag2 = false;
			bool flag3 = this.IsSearchAvailable && (item.InventorySide == MeritTradeLogic.InventorySide.OtherInventory || item.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory);
			if (flag3)
			{
				string text = (item.InventorySide == MeritTradeLogic.InventorySide.OtherInventory) ? this.LeftSearchText : this.RightSearchText;
				bool flag4 = text.Length > 1;
				if (flag4)
				{
					flag2 = !item.ItemDescription.ToLower().Contains(text);
				}
			}
			item.IsFiltered = (flag || flag2);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00064A8C File Offset: 0x00062C8C
		private void OnSearchTextChanged(bool isLeft)
		{
			bool isSearchAvailable = this.IsSearchAvailable;
			if (isSearchAvailable)
			{
				(isLeft ? this.LeftItemListVM : this.RightItemListVM).ApplyActionOnAllItems(delegate(SGEntityVM x)
				{
					this.UpdateFilteredStatusOfItem(x);
				});
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00064AC9 File Offset: 0x00062CC9
		public void ExecuteFilterNone()
		{
			this.ProcessFilter(SGMeritTradeVM.Filters.All);
			Game.Current.EventManager.TriggerEvent<MeritTradeFilterChangedEvent>(new MeritTradeFilterChangedEvent(SGMeritTradeVM.Filters.All));
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00064AEA File Offset: 0x00062CEA
		public void ExecuteFilterWeapons()
		{
			this.ProcessFilter(SGMeritTradeVM.Filters.Weapons);
			Game.Current.EventManager.TriggerEvent<MeritTradeFilterChangedEvent>(new MeritTradeFilterChangedEvent(SGMeritTradeVM.Filters.Weapons));
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00064B0B File Offset: 0x00062D0B
		public void ExecuteFilterArmors()
		{
			this.ProcessFilter(SGMeritTradeVM.Filters.Armors);
			Game.Current.EventManager.TriggerEvent<MeritTradeFilterChangedEvent>(new MeritTradeFilterChangedEvent(SGMeritTradeVM.Filters.Armors));
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00064B2C File Offset: 0x00062D2C
		public void ExecuteFilterShieldsAndRanged()
		{
			this.ProcessFilter(SGMeritTradeVM.Filters.ShieldsAndRanged);
			Game.Current.EventManager.TriggerEvent<MeritTradeFilterChangedEvent>(new MeritTradeFilterChangedEvent(SGMeritTradeVM.Filters.ShieldsAndRanged));
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00064B4D File Offset: 0x00062D4D
		public void ExecuteFilterMounts()
		{
			this.ProcessFilter(SGMeritTradeVM.Filters.Mounts);
			Game.Current.EventManager.TriggerEvent<MeritTradeFilterChangedEvent>(new MeritTradeFilterChangedEvent(SGMeritTradeVM.Filters.Mounts));
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00064B6E File Offset: 0x00062D6E
		public void ExecuteFilterMisc()
		{
			this.ProcessFilter(SGMeritTradeVM.Filters.Miscellaneous);
			Game.Current.EventManager.TriggerEvent<MeritTradeFilterChangedEvent>(new MeritTradeFilterChangedEvent(SGMeritTradeVM.Filters.Miscellaneous));
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00064B90 File Offset: 0x00062D90
		public void CycleBetweenWeaponSlots()
		{
			EquipmentIndex selectedEquipmentIndex = this._selectedEquipmentIndex;
			bool flag = selectedEquipmentIndex >= 0 && selectedEquipmentIndex < 5;
			if (flag)
			{
				int selectedEquipmentIndex2 = this._selectedEquipmentIndex;
				do
				{
					bool flag2 = this._selectedEquipmentIndex < 3;
					if (flag2)
					{
						this._selectedEquipmentIndex++;
					}
					else
					{
						this._selectedEquipmentIndex = 0;
					}
				}
				while (this._selectedEquipmentIndex != selectedEquipmentIndex2 && this.GetItemFromIndex(this._selectedEquipmentIndex).ItemRosterElement.EquipmentElement.Item == null);
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00064C1C File Offset: 0x00062E1C
		private SGEntityVM GetItemFromIndex(EquipmentIndex itemType)
		{
			SGEntityVM result;
			switch (itemType)
			{
			case 0:
				result = this.CharacterWeapon1Slot;
				break;
			case 1:
				result = this.CharacterWeapon2Slot;
				break;
			case 2:
				result = this.CharacterWeapon3Slot;
				break;
			case 3:
				result = this.CharacterWeapon4Slot;
				break;
			case 4:
				result = this.CharacterBannerSlot;
				break;
			case 5:
				result = this.CharacterHelmSlot;
				break;
			case 6:
				result = this.CharacterTorsoSlot;
				break;
			case 7:
				result = this.CharacterBootSlot;
				break;
			case 8:
				result = this.CharacterGloveSlot;
				break;
			case 9:
				result = this.CharacterCloakSlot;
				break;
			case 10:
				result = this.CharacterMountSlot;
				break;
			case 11:
				result = this.CharacterMountArmorSlot;
				break;
			default:
				result = null;
				break;
			}
			return result;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00064CD8 File Offset: 0x00062ED8
		private void OnTutorialNotificationElementIDChange(TutorialNotificationElementChangeEvent obj)
		{
			bool flag = obj.NewNotificationElementID != this._latestTutorialElementID;
			if (flag)
			{
				bool flag2 = this._latestTutorialElementID != null;
				if (flag2)
				{
					bool flag3 = obj.NewNotificationElementID != "TransferButtonOnlyFood" && this._isFoodTransferButtonHighlightApplied;
					if (flag3)
					{
						this.SetFoodTransferButtonHighlightState(false);
						this._isFoodTransferButtonHighlightApplied = false;
					}
					bool flag4 = obj.NewNotificationElementID != "InventoryMicsFilter" && this.IsMicsFilterHighlightEnabled;
					if (flag4)
					{
						this.IsMicsFilterHighlightEnabled = false;
					}
					bool flag5 = obj.NewNotificationElementID != "CivilianFilter" && this.IsCivilianFilterHighlightEnabled;
					if (flag5)
					{
						this.IsCivilianFilterHighlightEnabled = false;
					}
				}
				this._latestTutorialElementID = obj.NewNotificationElementID;
				bool flag6 = !string.IsNullOrEmpty(this._latestTutorialElementID);
				if (flag6)
				{
					bool flag7 = !this._isFoodTransferButtonHighlightApplied && this._latestTutorialElementID == "TransferButtonOnlyFood";
					if (flag7)
					{
						this.SetFoodTransferButtonHighlightState(true);
						this._isFoodTransferButtonHighlightApplied = true;
					}
					bool flag8 = !this.IsMicsFilterHighlightEnabled && this._latestTutorialElementID == "InventoryMicsFilter";
					if (flag8)
					{
						this.IsMicsFilterHighlightEnabled = true;
					}
					bool flag9 = !this.IsCivilianFilterHighlightEnabled && this._latestTutorialElementID == "CivilianFilter";
					if (flag9)
					{
						this.IsCivilianFilterHighlightEnabled = true;
					}
				}
				else
				{
					bool isFoodTransferButtonHighlightApplied = this._isFoodTransferButtonHighlightApplied;
					if (isFoodTransferButtonHighlightApplied)
					{
						this.SetFoodTransferButtonHighlightState(false);
						this._isFoodTransferButtonHighlightApplied = false;
					}
					bool isMicsFilterHighlightEnabled = this.IsMicsFilterHighlightEnabled;
					if (isMicsFilterHighlightEnabled)
					{
						this.IsMicsFilterHighlightEnabled = false;
					}
					bool isCivilianFilterHighlightEnabled = this.IsCivilianFilterHighlightEnabled;
					if (isCivilianFilterHighlightEnabled)
					{
						this.IsCivilianFilterHighlightEnabled = false;
					}
				}
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00064E94 File Offset: 0x00063094
		private void SetFoodTransferButtonHighlightState(bool state)
		{
			foreach (SGEntityVM sgentityVM in this.LeftItemListVM)
			{
				bool isFood = sgentityVM.ItemRosterElement.EquipmentElement.Item.IsFood;
				if (isFood)
				{
					sgentityVM.IsTransferButtonHighlighted = state;
				}
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00064F08 File Offset: 0x00063108
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x00064F20 File Offset: 0x00063120
		[DataSourceProperty]
		public HintViewModel ResetHint
		{
			get
			{
				return this._resetHint;
			}
			set
			{
				bool flag = value != this._resetHint;
				if (flag)
				{
					this._resetHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ResetHint");
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00064F54 File Offset: 0x00063154
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x00064F6C File Offset: 0x0006316C
		[DataSourceProperty]
		public string LeftInventoryLabel
		{
			get
			{
				return this._leftInventoryLabel;
			}
			set
			{
				bool flag = value != this._leftInventoryLabel;
				if (flag)
				{
					this._leftInventoryLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "LeftInventoryLabel");
				}
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00064FA0 File Offset: 0x000631A0
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x00064FB8 File Offset: 0x000631B8
		[DataSourceProperty]
		public string RightInventoryLabel
		{
			get
			{
				return this._rightInventoryLabel;
			}
			set
			{
				bool flag = value != this._rightInventoryLabel;
				if (flag)
				{
					this._rightInventoryLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "RightInventoryLabel");
				}
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00064FEC File Offset: 0x000631EC
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00065004 File Offset: 0x00063204
		[DataSourceProperty]
		public string DoneLbl
		{
			get
			{
				return this._doneLbl;
			}
			set
			{
				bool flag = value != this._doneLbl;
				if (flag)
				{
					this._doneLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "DoneLbl");
				}
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00065038 File Offset: 0x00063238
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00065050 File Offset: 0x00063250
		[DataSourceProperty]
		public bool IsDoneDisabled
		{
			get
			{
				return this._isDoneDisabled;
			}
			set
			{
				bool flag = value != this._isDoneDisabled;
				if (flag)
				{
					this._isDoneDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDoneDisabled");
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00065084 File Offset: 0x00063284
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0006509C File Offset: 0x0006329C
		[DataSourceProperty]
		public bool IsSearchAvailable
		{
			get
			{
				return this._isSearchAvailable;
			}
			set
			{
				bool flag = value != this._isSearchAvailable;
				if (flag)
				{
					bool flag2 = !value;
					if (flag2)
					{
						this.LeftSearchText = string.Empty;
						this.RightSearchText = string.Empty;
					}
					this._isSearchAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsSearchAvailable");
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x000650F4 File Offset: 0x000632F4
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x0006510C File Offset: 0x0006330C
		[DataSourceProperty]
		public bool IsOtherRosterMeritRelevant
		{
			get
			{
				return this._isOtherRosterMeritRelevant;
			}
			set
			{
				bool flag = value != this._isOtherRosterMeritRelevant;
				if (flag)
				{
					this._isOtherRosterMeritRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsOtherRosterMeritRelevant");
				}
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00065140 File Offset: 0x00063340
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x00065158 File Offset: 0x00063358
		[DataSourceProperty]
		public string CancelLbl
		{
			get
			{
				return this._cancelLbl;
			}
			set
			{
				bool flag = value != this._cancelLbl;
				if (flag)
				{
					this._cancelLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelLbl");
				}
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0006518C File Offset: 0x0006338C
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x000651A4 File Offset: 0x000633A4
		[DataSourceProperty]
		public string ResetLbl
		{
			get
			{
				return this._resetLbl;
			}
			set
			{
				bool flag = value != this._resetLbl;
				if (flag)
				{
					this._resetLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "ResetLbl");
				}
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x000651D8 File Offset: 0x000633D8
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x000651F0 File Offset: 0x000633F0
		[DataSourceProperty]
		public string TypeText
		{
			get
			{
				return this._typeText;
			}
			set
			{
				bool flag = value != this._typeText;
				if (flag)
				{
					this._typeText = value;
					base.OnPropertyChangedWithValue<string>(value, "TypeText");
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x00065224 File Offset: 0x00063424
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x0006523C File Offset: 0x0006343C
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				bool flag = value != this._nameText;
				if (flag)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00065270 File Offset: 0x00063470
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x00065288 File Offset: 0x00063488
		[DataSourceProperty]
		public string QuantityText
		{
			get
			{
				return this._quantityText;
			}
			set
			{
				bool flag = value != this._quantityText;
				if (flag)
				{
					this._quantityText = value;
					base.OnPropertyChangedWithValue<string>(value, "QuantityText");
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x000652BC File Offset: 0x000634BC
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x000652D4 File Offset: 0x000634D4
		[DataSourceProperty]
		public string CostText
		{
			get
			{
				return this._costText;
			}
			set
			{
				bool flag = value != this._costText;
				if (flag)
				{
					this._costText = value;
					base.OnPropertyChangedWithValue<string>(value, "CostText");
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00065308 File Offset: 0x00063508
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x00065320 File Offset: 0x00063520
		[DataSourceProperty]
		public string SearchPlaceholderText
		{
			get
			{
				return this._searchPlaceholderText;
			}
			set
			{
				bool flag = value != this._searchPlaceholderText;
				if (flag)
				{
					this._searchPlaceholderText = value;
					base.OnPropertyChangedWithValue<string>(value, "SearchPlaceholderText");
				}
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00065354 File Offset: 0x00063554
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x0006536C File Offset: 0x0006356C
		[DataSourceProperty]
		public BasicTooltipViewModel ProductionTooltip
		{
			get
			{
				return this._productionTooltip;
			}
			set
			{
				bool flag = value != this._productionTooltip;
				if (flag)
				{
					this._productionTooltip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "ProductionTooltip");
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000653A0 File Offset: 0x000635A0
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x000653B8 File Offset: 0x000635B8
		[DataSourceProperty]
		public BasicTooltipViewModel EquipmentMaxCountHint
		{
			get
			{
				return this._equipmentMaxCountHint;
			}
			set
			{
				bool flag = value != this._equipmentMaxCountHint;
				if (flag)
				{
					this._equipmentMaxCountHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "EquipmentMaxCountHint");
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x000653EC File Offset: 0x000635EC
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x00065404 File Offset: 0x00063604
		[DataSourceProperty]
		public BasicTooltipViewModel CurrentCharacterSkillsTooltip
		{
			get
			{
				return this._currentCharacterSkillsTooltip;
			}
			set
			{
				bool flag = value != this._currentCharacterSkillsTooltip;
				if (flag)
				{
					this._currentCharacterSkillsTooltip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "CurrentCharacterSkillsTooltip");
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00065438 File Offset: 0x00063638
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x00065450 File Offset: 0x00063650
		[DataSourceProperty]
		public HintViewModel NoSaddleHint
		{
			get
			{
				return this._noSaddleHint;
			}
			set
			{
				bool flag = value != this._noSaddleHint;
				if (flag)
				{
					this._noSaddleHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "NoSaddleHint");
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00065484 File Offset: 0x00063684
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x0006549C File Offset: 0x0006369C
		[DataSourceProperty]
		public HintViewModel DonationLblHint
		{
			get
			{
				return this._donationLblHint;
			}
			set
			{
				bool flag = value != this._donationLblHint;
				if (flag)
				{
					this._donationLblHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DonationLblHint");
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x000654D0 File Offset: 0x000636D0
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x000654E8 File Offset: 0x000636E8
		[DataSourceProperty]
		public HintViewModel ArmArmorHint
		{
			get
			{
				return this._armArmorHint;
			}
			set
			{
				bool flag = value != this._armArmorHint;
				if (flag)
				{
					this._armArmorHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ArmArmorHint");
				}
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0006551C File Offset: 0x0006371C
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00065534 File Offset: 0x00063734
		[DataSourceProperty]
		public HintViewModel BodyArmorHint
		{
			get
			{
				return this._bodyArmorHint;
			}
			set
			{
				bool flag = value != this._bodyArmorHint;
				if (flag)
				{
					this._bodyArmorHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "BodyArmorHint");
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00065568 File Offset: 0x00063768
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00065580 File Offset: 0x00063780
		[DataSourceProperty]
		public HintViewModel HeadArmorHint
		{
			get
			{
				return this._headArmorHint;
			}
			set
			{
				bool flag = value != this._headArmorHint;
				if (flag)
				{
					this._headArmorHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "HeadArmorHint");
				}
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x000655B4 File Offset: 0x000637B4
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x000655CC File Offset: 0x000637CC
		[DataSourceProperty]
		public HintViewModel LegArmorHint
		{
			get
			{
				return this._legArmorHint;
			}
			set
			{
				bool flag = value != this._legArmorHint;
				if (flag)
				{
					this._legArmorHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "LegArmorHint");
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00065600 File Offset: 0x00063800
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x00065618 File Offset: 0x00063818
		[DataSourceProperty]
		public HintViewModel HorseArmorHint
		{
			get
			{
				return this._horseArmorHint;
			}
			set
			{
				bool flag = value != this._horseArmorHint;
				if (flag)
				{
					this._horseArmorHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "HorseArmorHint");
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x0006564C File Offset: 0x0006384C
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x00065664 File Offset: 0x00063864
		[DataSourceProperty]
		public HintViewModel FilterAllHint
		{
			get
			{
				return this._filterAllHint;
			}
			set
			{
				bool flag = value != this._filterAllHint;
				if (flag)
				{
					this._filterAllHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FilterAllHint");
				}
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00065698 File Offset: 0x00063898
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x000656B0 File Offset: 0x000638B0
		[DataSourceProperty]
		public HintViewModel FilterWeaponHint
		{
			get
			{
				return this._filterWeaponHint;
			}
			set
			{
				bool flag = value != this._filterWeaponHint;
				if (flag)
				{
					this._filterWeaponHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FilterWeaponHint");
				}
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x000656E4 File Offset: 0x000638E4
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x000656FC File Offset: 0x000638FC
		[DataSourceProperty]
		public HintViewModel FilterArmorHint
		{
			get
			{
				return this._filterArmorHint;
			}
			set
			{
				bool flag = value != this._filterArmorHint;
				if (flag)
				{
					this._filterArmorHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FilterArmorHint");
				}
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00065730 File Offset: 0x00063930
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x00065748 File Offset: 0x00063948
		[DataSourceProperty]
		public HintViewModel FilterShieldAndRangedHint
		{
			get
			{
				return this._filterShieldAndRangedHint;
			}
			set
			{
				bool flag = value != this._filterShieldAndRangedHint;
				if (flag)
				{
					this._filterShieldAndRangedHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FilterShieldAndRangedHint");
				}
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0006577C File Offset: 0x0006397C
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00065794 File Offset: 0x00063994
		[DataSourceProperty]
		public HintViewModel FilterMountAndHarnessHint
		{
			get
			{
				return this._filterMountAndHarnessHint;
			}
			set
			{
				bool flag = value != this._filterMountAndHarnessHint;
				if (flag)
				{
					this._filterMountAndHarnessHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FilterMountAndHarnessHint");
				}
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x000657C8 File Offset: 0x000639C8
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x000657E0 File Offset: 0x000639E0
		[DataSourceProperty]
		public HintViewModel FilterMiscHint
		{
			get
			{
				return this._filterMiscHint;
			}
			set
			{
				bool flag = value != this._filterMiscHint;
				if (flag)
				{
					this._filterMiscHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "FilterMiscHint");
				}
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00065814 File Offset: 0x00063A14
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0006582C File Offset: 0x00063A2C
		[DataSourceProperty]
		public HintViewModel CivilianOutfitHint
		{
			get
			{
				return this._civilianOutfitHint;
			}
			set
			{
				bool flag = value != this._civilianOutfitHint;
				if (flag)
				{
					this._civilianOutfitHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CivilianOutfitHint");
				}
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00065860 File Offset: 0x00063A60
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x00065878 File Offset: 0x00063A78
		[DataSourceProperty]
		public HintViewModel BattleOutfitHint
		{
			get
			{
				return this._battleOutfitHint;
			}
			set
			{
				bool flag = value != this._battleOutfitHint;
				if (flag)
				{
					this._battleOutfitHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "BattleOutfitHint");
				}
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000658AC File Offset: 0x00063AAC
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x000658C4 File Offset: 0x00063AC4
		[DataSourceProperty]
		public HintViewModel EquipmentHelmSlotHint
		{
			get
			{
				return this._equipmentHelmSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentHelmSlotHint;
				if (flag)
				{
					this._equipmentHelmSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentHelmSlotHint");
				}
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x000658F8 File Offset: 0x00063AF8
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00065910 File Offset: 0x00063B10
		[DataSourceProperty]
		public HintViewModel EquipmentArmorSlotHint
		{
			get
			{
				return this._equipmentArmorSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentArmorSlotHint;
				if (flag)
				{
					this._equipmentArmorSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentArmorSlotHint");
				}
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00065944 File Offset: 0x00063B44
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x0006595C File Offset: 0x00063B5C
		[DataSourceProperty]
		public HintViewModel EquipmentBootSlotHint
		{
			get
			{
				return this._equipmentBootSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentBootSlotHint;
				if (flag)
				{
					this._equipmentBootSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentBootSlotHint");
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00065990 File Offset: 0x00063B90
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x000659A8 File Offset: 0x00063BA8
		[DataSourceProperty]
		public HintViewModel EquipmentCloakSlotHint
		{
			get
			{
				return this._equipmentCloakSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentCloakSlotHint;
				if (flag)
				{
					this._equipmentCloakSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentCloakSlotHint");
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x000659DC File Offset: 0x00063BDC
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x000659F4 File Offset: 0x00063BF4
		[DataSourceProperty]
		public HintViewModel EquipmentGloveSlotHint
		{
			get
			{
				return this._equipmentGloveSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentGloveSlotHint;
				if (flag)
				{
					this._equipmentGloveSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentGloveSlotHint");
				}
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00065A28 File Offset: 0x00063C28
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00065A40 File Offset: 0x00063C40
		[DataSourceProperty]
		public HintViewModel EquipmentHarnessSlotHint
		{
			get
			{
				return this._equipmentHarnessSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentHarnessSlotHint;
				if (flag)
				{
					this._equipmentHarnessSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentHarnessSlotHint");
				}
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00065A74 File Offset: 0x00063C74
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00065A8C File Offset: 0x00063C8C
		[DataSourceProperty]
		public HintViewModel EquipmentMountSlotHint
		{
			get
			{
				return this._equipmentMountSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentMountSlotHint;
				if (flag)
				{
					this._equipmentMountSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentMountSlotHint");
				}
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00065AC0 File Offset: 0x00063CC0
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x00065AD8 File Offset: 0x00063CD8
		[DataSourceProperty]
		public HintViewModel EquipmentWeaponSlotHint
		{
			get
			{
				return this._equipmentWeaponSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentWeaponSlotHint;
				if (flag)
				{
					this._equipmentWeaponSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentWeaponSlotHint");
				}
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00065B0C File Offset: 0x00063D0C
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00065B24 File Offset: 0x00063D24
		[DataSourceProperty]
		public HintViewModel EquipmentBannerSlotHint
		{
			get
			{
				return this._equipmentBannerSlotHint;
			}
			set
			{
				bool flag = value != this._equipmentBannerSlotHint;
				if (flag)
				{
					this._equipmentBannerSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipmentBannerSlotHint");
				}
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00065B58 File Offset: 0x00063D58
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00065B70 File Offset: 0x00063D70
		[DataSourceProperty]
		public BasicTooltipViewModel BuyAllHint
		{
			get
			{
				return this._buyAllHint;
			}
			set
			{
				bool flag = value != this._buyAllHint;
				if (flag)
				{
					this._buyAllHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "BuyAllHint");
				}
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00065BA4 File Offset: 0x00063DA4
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x00065BBC File Offset: 0x00063DBC
		[DataSourceProperty]
		public BasicTooltipViewModel SellAllHint
		{
			get
			{
				return this._sellAllHint;
			}
			set
			{
				bool flag = value != this._sellAllHint;
				if (flag)
				{
					this._sellAllHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "SellAllHint");
				}
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00065BF0 File Offset: 0x00063DF0
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00065C08 File Offset: 0x00063E08
		[DataSourceProperty]
		public BasicTooltipViewModel PreviousCharacterHint
		{
			get
			{
				return this._previousCharacterHint;
			}
			set
			{
				bool flag = value != this._previousCharacterHint;
				if (flag)
				{
					this._previousCharacterHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "PreviousCharacterHint");
				}
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00065C3C File Offset: 0x00063E3C
		// (set) Token: 0x06000A86 RID: 2694 RVA: 0x00065C54 File Offset: 0x00063E54
		[DataSourceProperty]
		public BasicTooltipViewModel NextCharacterHint
		{
			get
			{
				return this._nextCharacterHint;
			}
			set
			{
				bool flag = value != this._nextCharacterHint;
				if (flag)
				{
					this._nextCharacterHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "NextCharacterHint");
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00065C88 File Offset: 0x00063E88
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x00065CA0 File Offset: 0x00063EA0
		[DataSourceProperty]
		public HintViewModel WeightHint
		{
			get
			{
				return this._weightHint;
			}
			set
			{
				bool flag = value != this._weightHint;
				if (flag)
				{
					this._weightHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "WeightHint");
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00065CD4 File Offset: 0x00063ED4
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x00065CEC File Offset: 0x00063EEC
		[DataSourceProperty]
		public HintViewModel PreviewHint
		{
			get
			{
				return this._previewHint;
			}
			set
			{
				bool flag = value != this._previewHint;
				if (flag)
				{
					this._previewHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "PreviewHint");
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00065D20 File Offset: 0x00063F20
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x00065D38 File Offset: 0x00063F38
		[DataSourceProperty]
		public HintViewModel EquipHint
		{
			get
			{
				return this._equipHint;
			}
			set
			{
				bool flag = value != this._equipHint;
				if (flag)
				{
					this._equipHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "EquipHint");
				}
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00065D6C File Offset: 0x00063F6C
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x00065D84 File Offset: 0x00063F84
		[DataSourceProperty]
		public HintViewModel UnequipHint
		{
			get
			{
				return this._unequipHint;
			}
			set
			{
				bool flag = value != this._unequipHint;
				if (flag)
				{
					this._unequipHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "UnequipHint");
				}
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00065DB8 File Offset: 0x00063FB8
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x00065DD0 File Offset: 0x00063FD0
		[DataSourceProperty]
		public HintViewModel SellHint
		{
			get
			{
				return this._sellHint;
			}
			set
			{
				bool flag = value != this._sellHint;
				if (flag)
				{
					this._sellHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "SellHint");
				}
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00065E04 File Offset: 0x00064004
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x00065E1C File Offset: 0x0006401C
		[DataSourceProperty]
		public HintViewModel CapacityExceededHint
		{
			get
			{
				return this._capacityExceededHint;
			}
			set
			{
				bool flag = value != this._capacityExceededHint;
				if (flag)
				{
					this._capacityExceededHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CapacityExceededHint");
				}
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00065E50 File Offset: 0x00064050
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x00065E68 File Offset: 0x00064068
		[DataSourceProperty]
		public SelectorVM<InventoryCharacterSelectorItemVM> CharacterList
		{
			get
			{
				return this._characterList;
			}
			set
			{
				bool flag = value != this._characterList;
				if (flag)
				{
					this._characterList = value;
					base.OnPropertyChangedWithValue<SelectorVM<InventoryCharacterSelectorItemVM>>(value, "CharacterList");
				}
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x00065E9C File Offset: 0x0006409C
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x00065EB4 File Offset: 0x000640B4
		[DataSourceProperty]
		public SGMeritTradeSortControllerVM PlayerInventorySortController
		{
			get
			{
				return this._playerInventorySortController;
			}
			set
			{
				bool flag = value != this._playerInventorySortController;
				if (flag)
				{
					this._playerInventorySortController = value;
					base.OnPropertyChangedWithValue<SGMeritTradeSortControllerVM>(value, "PlayerInventorySortController");
				}
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x00065EE8 File Offset: 0x000640E8
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x00065F00 File Offset: 0x00064100
		[DataSourceProperty]
		public SGMeritTradeSortControllerVM OtherInventorySortController
		{
			get
			{
				return this._otherInventorySortController;
			}
			set
			{
				bool flag = value != this._otherInventorySortController;
				if (flag)
				{
					this._otherInventorySortController = value;
					base.OnPropertyChangedWithValue<SGMeritTradeSortControllerVM>(value, "OtherInventorySortController");
				}
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00065F34 File Offset: 0x00064134
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00065F4C File Offset: 0x0006414C
		[DataSourceProperty]
		public ItemPreviewVM ItemPreview
		{
			get
			{
				return this._itemPreview;
			}
			set
			{
				bool flag = value != this._itemPreview;
				if (flag)
				{
					this._itemPreview = value;
					base.OnPropertyChangedWithValue<ItemPreviewVM>(value, "ItemPreview");
				}
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00065F80 File Offset: 0x00064180
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x00065F98 File Offset: 0x00064198
		[DataSourceProperty]
		public int ActiveFilterIndex
		{
			get
			{
				return (int)this._activeFilterIndex;
			}
			set
			{
				bool flag = value != (int)this._activeFilterIndex;
				if (flag)
				{
					this._activeFilterIndex = (SGMeritTradeVM.Filters)value;
					base.OnPropertyChangedWithValue(value, "ActiveFilterIndex");
				}
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00065FCC File Offset: 0x000641CC
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00065FE4 File Offset: 0x000641E4
		[DataSourceProperty]
		public bool CompanionExists
		{
			get
			{
				return this._companionExists;
			}
			set
			{
				bool flag = value != this._companionExists;
				if (flag)
				{
					this._companionExists = value;
					base.OnPropertyChangedWithValue(value, "CompanionExists");
				}
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00066018 File Offset: 0x00064218
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00066030 File Offset: 0x00064230
		[DataSourceProperty]
		public bool IsTradingWithSettlement
		{
			get
			{
				return this._isTradingWithSettlement;
			}
			set
			{
				bool flag = value != this._isTradingWithSettlement;
				if (flag)
				{
					this._isTradingWithSettlement = value;
					base.OnPropertyChangedWithValue(value, "IsTradingWithSettlement");
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00066064 File Offset: 0x00064264
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x0006607C File Offset: 0x0006427C
		[DataSourceProperty]
		public bool IsInWarSet
		{
			get
			{
				return this._isInWarSet;
			}
			set
			{
				bool flag = value != this._isInWarSet;
				if (flag)
				{
					this._isInWarSet = value;
					base.OnPropertyChangedWithValue(value, "IsInWarSet");
					this.UpdateRightCharacter();
					Game.Current.EventManager.TriggerEvent<InventoryEquipmentTypeChangedEvent>(new InventoryEquipmentTypeChangedEvent(value));
				}
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x000660D0 File Offset: 0x000642D0
		// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x000660E8 File Offset: 0x000642E8
		[DataSourceProperty]
		public bool IsMicsFilterHighlightEnabled
		{
			get
			{
				return this._isMicsFilterHighlightEnabled;
			}
			set
			{
				bool flag = value != this._isMicsFilterHighlightEnabled;
				if (flag)
				{
					this._isMicsFilterHighlightEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsMicsFilterHighlightEnabled");
				}
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0006611C File Offset: 0x0006431C
		// (set) Token: 0x06000AA6 RID: 2726 RVA: 0x00066134 File Offset: 0x00064334
		[DataSourceProperty]
		public bool IsCivilianFilterHighlightEnabled
		{
			get
			{
				return this._isCivilianFilterHighlightEnabled;
			}
			set
			{
				bool flag = value != this._isCivilianFilterHighlightEnabled;
				if (flag)
				{
					this._isCivilianFilterHighlightEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsCivilianFilterHighlightEnabled");
				}
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00066168 File Offset: 0x00064368
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x00066180 File Offset: 0x00064380
		[DataSourceProperty]
		public EntityMenuVM ItemMenu
		{
			get
			{
				return this._itemMenu;
			}
			set
			{
				bool flag = value != this._itemMenu;
				if (flag)
				{
					this._itemMenu = value;
					base.OnPropertyChangedWithValue<EntityMenuVM>(value, "ItemMenu");
				}
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x000661B4 File Offset: 0x000643B4
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x000661CC File Offset: 0x000643CC
		[DataSourceProperty]
		public string CapacityExceededText
		{
			get
			{
				return this._capacityExceededText;
			}
			set
			{
				bool flag = value != this._capacityExceededText;
				if (flag)
				{
					this._capacityExceededText = value;
					base.OnPropertyChangedWithValue<string>(value, "CapacityExceededText");
				}
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00066200 File Offset: 0x00064400
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x00066218 File Offset: 0x00064418
		[DataSourceProperty]
		public string LeftSearchText
		{
			get
			{
				return this._leftSearchText;
			}
			set
			{
				bool flag = value != this._leftSearchText;
				if (flag)
				{
					this._leftSearchText = value;
					base.OnPropertyChangedWithValue<string>(value, "LeftSearchText");
					this.OnSearchTextChanged(true);
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x00066254 File Offset: 0x00064454
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x0006626C File Offset: 0x0006446C
		[DataSourceProperty]
		public string RightSearchText
		{
			get
			{
				return this._rightSearchText;
			}
			set
			{
				bool flag = value != this._rightSearchText;
				if (flag)
				{
					this._rightSearchText = value;
					base.OnPropertyChangedWithValue<string>(value, "RightSearchText");
					this.OnSearchTextChanged(false);
				}
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x000662A8 File Offset: 0x000644A8
		// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x000662C0 File Offset: 0x000644C0
		[DataSourceProperty]
		public bool HasGainedExperience
		{
			get
			{
				return this._hasGainedExperience;
			}
			set
			{
				bool flag = value != this._hasGainedExperience;
				if (flag)
				{
					this._hasGainedExperience = value;
					base.OnPropertyChangedWithValue(value, "HasGainedExperience");
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x000662F4 File Offset: 0x000644F4
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x0006630C File Offset: 0x0006450C
		[DataSourceProperty]
		public bool IsDonationXpGainExceedsMax
		{
			get
			{
				return this._isDonationXpGainExceedsMax;
			}
			set
			{
				bool flag = value != this._isDonationXpGainExceedsMax;
				if (flag)
				{
					this._isDonationXpGainExceedsMax = value;
					base.OnPropertyChangedWithValue(value, "IsDonationXpGainExceedsMax");
				}
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00066340 File Offset: 0x00064540
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x00066358 File Offset: 0x00064558
		[DataSourceProperty]
		public bool EquipmentCountWarned
		{
			get
			{
				return this._equipmentCountWarned;
			}
			set
			{
				bool flag = value != this._equipmentCountWarned;
				if (flag)
				{
					this._equipmentCountWarned = value;
					base.OnPropertyChangedWithValue(value, "EquipmentCountWarned");
				}
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0006638C File Offset: 0x0006458C
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x000663A4 File Offset: 0x000645A4
		[DataSourceProperty]
		public bool NoSaddleWarned
		{
			get
			{
				return this._noSaddleWarned;
			}
			set
			{
				bool flag = value != this._noSaddleWarned;
				if (flag)
				{
					this._noSaddleWarned = value;
					base.OnPropertyChangedWithValue(value, "NoSaddleWarned");
				}
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x000663D8 File Offset: 0x000645D8
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x000663F0 File Offset: 0x000645F0
		[DataSourceProperty]
		public string EquipmentCountText
		{
			get
			{
				return this._equipmentCountText;
			}
			set
			{
				bool flag = value != this._equipmentCountText;
				if (flag)
				{
					this._equipmentCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "EquipmentCountText");
				}
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00066424 File Offset: 0x00064624
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x0006643C File Offset: 0x0006463C
		[DataSourceProperty]
		public string NoSaddleText
		{
			get
			{
				return this._noSaddleText;
			}
			set
			{
				bool flag = value != this._noSaddleText;
				if (flag)
				{
					this._noSaddleText = value;
					base.OnPropertyChangedWithValue<string>(value, "NoSaddleText");
				}
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00066470 File Offset: 0x00064670
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x00066488 File Offset: 0x00064688
		[DataSourceProperty]
		public int TargetEquipmentIndex
		{
			get
			{
				return this._targetEquipmentIndex;
			}
			set
			{
				bool flag = value != this._targetEquipmentIndex;
				if (flag)
				{
					this._targetEquipmentIndex = value;
					base.OnPropertyChangedWithValue(value, "TargetEquipmentIndex");
				}
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x000664BC File Offset: 0x000646BC
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x000664D4 File Offset: 0x000646D4
		public EquipmentIndex TargetEquipmentType
		{
			get
			{
				return this._targetEquipmentIndex;
			}
			set
			{
				bool flag = value != this._targetEquipmentIndex;
				if (flag)
				{
					this._targetEquipmentIndex = value;
					base.OnPropertyChanged("TargetEquipmentIndex");
				}
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00066508 File Offset: 0x00064708
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x00066520 File Offset: 0x00064720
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
				}
				this.RefreshTransactionCost(value);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0006655C File Offset: 0x0006475C
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x00066574 File Offset: 0x00064774
		[DataSourceProperty]
		public bool IsTrading
		{
			get
			{
				return this._isTrading;
			}
			set
			{
				bool flag = value != this._isTrading;
				if (flag)
				{
					this._isTrading = value;
					base.OnPropertyChangedWithValue(value, "IsTrading");
				}
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x000665A8 File Offset: 0x000647A8
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x000665C0 File Offset: 0x000647C0
		[DataSourceProperty]
		public bool EquipAfterBuy
		{
			get
			{
				return this._equipAfterBuy;
			}
			set
			{
				bool flag = value != this._equipAfterBuy;
				if (flag)
				{
					this._equipAfterBuy = value;
					base.OnPropertyChangedWithValue(value, "EquipAfterBuy");
				}
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x000665F4 File Offset: 0x000647F4
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0006660C File Offset: 0x0006480C
		[DataSourceProperty]
		public string TradeLbl
		{
			get
			{
				return this._tradeLbl;
			}
			set
			{
				bool flag = value != this._tradeLbl;
				if (flag)
				{
					this._tradeLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "TradeLbl");
				}
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00066640 File Offset: 0x00064840
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x00066658 File Offset: 0x00064858
		[DataSourceProperty]
		public string ExperienceLbl
		{
			get
			{
				return this._experienceLbl;
			}
			set
			{
				bool flag = value != this._experienceLbl;
				if (flag)
				{
					this._experienceLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "ExperienceLbl");
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x0006668C File Offset: 0x0006488C
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x000666A4 File Offset: 0x000648A4
		[DataSourceProperty]
		public string CurrentCharacterName
		{
			get
			{
				return this._currentCharacterName;
			}
			set
			{
				bool flag = value != this._currentCharacterName;
				if (flag)
				{
					this._currentCharacterName = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentCharacterName");
				}
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x000666D8 File Offset: 0x000648D8
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x000666F0 File Offset: 0x000648F0
		[DataSourceProperty]
		public string RightInventoryOwnerName
		{
			get
			{
				return this._rightInventoryOwnerName;
			}
			set
			{
				bool flag = value != this._rightInventoryOwnerName;
				if (flag)
				{
					this._rightInventoryOwnerName = value;
					base.OnPropertyChangedWithValue<string>(value, "RightInventoryOwnerName");
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00066724 File Offset: 0x00064924
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x0006673C File Offset: 0x0006493C
		[DataSourceProperty]
		public string LeftInventoryOwnerName
		{
			get
			{
				return this._leftInventoryOwnerName;
			}
			set
			{
				bool flag = value != this._leftInventoryOwnerName;
				if (flag)
				{
					this._leftInventoryOwnerName = value;
					base.OnPropertyChangedWithValue<string>(value, "LeftInventoryOwnerName");
				}
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00066770 File Offset: 0x00064970
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00066788 File Offset: 0x00064988
		[DataSourceProperty]
		public int RightInventoryOwnerGold
		{
			get
			{
				return this._rightInventoryOwnerGold;
			}
			set
			{
				bool flag = value != this._rightInventoryOwnerGold;
				if (flag)
				{
					this._rightInventoryOwnerGold = value;
					base.OnPropertyChangedWithValue(value, "RightInventoryOwnerGold");
				}
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x000667BC File Offset: 0x000649BC
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x000667D4 File Offset: 0x000649D4
		[DataSourceProperty]
		public int LeftRosterOwnerMerit
		{
			get
			{
				return this._leftRosterOwnerMerit;
			}
			set
			{
				bool flag = value != this._leftRosterOwnerMerit;
				if (flag)
				{
					this._leftRosterOwnerMerit = value;
					base.OnPropertyChangedWithValue(value, "LeftRosterOwnerMerit");
				}
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00066808 File Offset: 0x00064A08
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x00066820 File Offset: 0x00064A20
		[DataSourceProperty]
		public int ItemCountToBuy
		{
			get
			{
				return this._itemCountToBuy;
			}
			set
			{
				bool flag = value != this._itemCountToBuy;
				if (flag)
				{
					this._itemCountToBuy = value;
					base.OnPropertyChangedWithValue(value, "ItemCountToBuy");
				}
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x00066854 File Offset: 0x00064A54
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0006686C File Offset: 0x00064A6C
		[DataSourceProperty]
		public string CurrentCharacterTotalEncumbrance
		{
			get
			{
				return this._currentCharacterTotalEncumbrance;
			}
			set
			{
				bool flag = value != this._currentCharacterTotalEncumbrance;
				if (flag)
				{
					this._currentCharacterTotalEncumbrance = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentCharacterTotalEncumbrance");
				}
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x000668A0 File Offset: 0x00064AA0
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x000668B8 File Offset: 0x00064AB8
		[DataSourceProperty]
		public float CurrentCharacterLegArmor
		{
			get
			{
				return this._currentCharacterLegArmor;
			}
			set
			{
				bool flag = MathF.Abs(value - this._currentCharacterLegArmor) > 0.01f;
				if (flag)
				{
					this._currentCharacterLegArmor = value;
					base.OnPropertyChangedWithValue(value, "CurrentCharacterLegArmor");
				}
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x000668F4 File Offset: 0x00064AF4
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x0006690C File Offset: 0x00064B0C
		[DataSourceProperty]
		public float CurrentCharacterHeadArmor
		{
			get
			{
				return this._currentCharacterHeadArmor;
			}
			set
			{
				bool flag = MathF.Abs(value - this._currentCharacterHeadArmor) > 0.01f;
				if (flag)
				{
					this._currentCharacterHeadArmor = value;
					base.OnPropertyChangedWithValue(value, "CurrentCharacterHeadArmor");
				}
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00066948 File Offset: 0x00064B48
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x00066960 File Offset: 0x00064B60
		[DataSourceProperty]
		public float CurrentCharacterBodyArmor
		{
			get
			{
				return this._currentCharacterBodyArmor;
			}
			set
			{
				bool flag = MathF.Abs(value - this._currentCharacterBodyArmor) > 0.01f;
				if (flag)
				{
					this._currentCharacterBodyArmor = value;
					base.OnPropertyChangedWithValue(value, "CurrentCharacterBodyArmor");
				}
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0006699C File Offset: 0x00064B9C
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x000669B4 File Offset: 0x00064BB4
		[DataSourceProperty]
		public float CurrentCharacterArmArmor
		{
			get
			{
				return this._currentCharacterArmArmor;
			}
			set
			{
				bool flag = MathF.Abs(value - this._currentCharacterArmArmor) > 0.01f;
				if (flag)
				{
					this._currentCharacterArmArmor = value;
					base.OnPropertyChangedWithValue(value, "CurrentCharacterArmArmor");
				}
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x000669F0 File Offset: 0x00064BF0
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00066A08 File Offset: 0x00064C08
		[DataSourceProperty]
		public float CurrentCharacterHorseArmor
		{
			get
			{
				return this._currentCharacterHorseArmor;
			}
			set
			{
				bool flag = MathF.Abs(value - this._currentCharacterHorseArmor) > 0.01f;
				if (flag)
				{
					this._currentCharacterHorseArmor = value;
					base.OnPropertyChangedWithValue(value, "CurrentCharacterHorseArmor");
				}
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00066A44 File Offset: 0x00064C44
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x00066A5C File Offset: 0x00064C5C
		[DataSourceProperty]
		public bool IsRefreshed
		{
			get
			{
				return this._isRefreshed;
			}
			set
			{
				bool flag = this._isRefreshed != value;
				if (flag)
				{
					this._isRefreshed = value;
					base.OnPropertyChangedWithValue(value, "IsRefreshed");
				}
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00066A90 File Offset: 0x00064C90
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x00066AA8 File Offset: 0x00064CA8
		[DataSourceProperty]
		public bool IsExtendedEquipmentControlsEnabled
		{
			get
			{
				return this._isExtendedEquipmentControlsEnabled;
			}
			set
			{
				bool flag = value != this._isExtendedEquipmentControlsEnabled;
				if (flag)
				{
					this._isExtendedEquipmentControlsEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsExtendedEquipmentControlsEnabled");
				}
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00066ADC File Offset: 0x00064CDC
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x00066AF4 File Offset: 0x00064CF4
		[DataSourceProperty]
		public bool IsFocusedOnItemList
		{
			get
			{
				return this._isFocusedOnItemList;
			}
			set
			{
				bool flag = value != this._isFocusedOnItemList;
				if (flag)
				{
					this._isFocusedOnItemList = value;
					base.OnPropertyChangedWithValue(value, "IsFocusedOnItemList");
				}
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00066B28 File Offset: 0x00064D28
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x00066B40 File Offset: 0x00064D40
		[DataSourceProperty]
		public SGEntityVM CurrentFocusedItem
		{
			get
			{
				return this._currentFocusedItem;
			}
			set
			{
				bool flag = value != this._currentFocusedItem;
				if (flag)
				{
					this._currentFocusedItem = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CurrentFocusedItem");
				}
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00066B74 File Offset: 0x00064D74
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x00066B8C File Offset: 0x00064D8C
		[DataSourceProperty]
		public SGEntityVM CharacterHelmSlot
		{
			get
			{
				return this._characterHelmSlot;
			}
			set
			{
				bool flag = value != this._characterHelmSlot;
				if (flag)
				{
					this._characterHelmSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterHelmSlot");
				}
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00066BC0 File Offset: 0x00064DC0
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x00066BD8 File Offset: 0x00064DD8
		[DataSourceProperty]
		public SGEntityVM CharacterCloakSlot
		{
			get
			{
				return this._characterCloakSlot;
			}
			set
			{
				bool flag = value != this._characterCloakSlot;
				if (flag)
				{
					this._characterCloakSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterCloakSlot");
				}
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00066C0C File Offset: 0x00064E0C
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x00066C24 File Offset: 0x00064E24
		[DataSourceProperty]
		public SGEntityVM CharacterTorsoSlot
		{
			get
			{
				return this._characterTorsoSlot;
			}
			set
			{
				bool flag = value != this._characterTorsoSlot;
				if (flag)
				{
					this._characterTorsoSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterTorsoSlot");
				}
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00066C58 File Offset: 0x00064E58
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x00066C70 File Offset: 0x00064E70
		[DataSourceProperty]
		public SGEntityVM CharacterGloveSlot
		{
			get
			{
				return this._characterGloveSlot;
			}
			set
			{
				bool flag = value != this._characterGloveSlot;
				if (flag)
				{
					this._characterGloveSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterGloveSlot");
				}
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00066CA4 File Offset: 0x00064EA4
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00066CBC File Offset: 0x00064EBC
		[DataSourceProperty]
		public SGEntityVM CharacterBootSlot
		{
			get
			{
				return this._characterBootSlot;
			}
			set
			{
				bool flag = value != this._characterBootSlot;
				if (flag)
				{
					this._characterBootSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterBootSlot");
				}
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00066CF0 File Offset: 0x00064EF0
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x00066D08 File Offset: 0x00064F08
		[DataSourceProperty]
		public SGEntityVM CharacterMountSlot
		{
			get
			{
				return this._characterMountSlot;
			}
			set
			{
				bool flag = value != this._characterMountSlot;
				if (flag)
				{
					this._characterMountSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterMountSlot");
				}
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00066D3C File Offset: 0x00064F3C
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x00066D54 File Offset: 0x00064F54
		[DataSourceProperty]
		public SGEntityVM CharacterMountArmorSlot
		{
			get
			{
				return this._characterMountArmorSlot;
			}
			set
			{
				bool flag = value != this._characterMountArmorSlot;
				if (flag)
				{
					this._characterMountArmorSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterMountArmorSlot");
				}
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00066D88 File Offset: 0x00064F88
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x00066DA0 File Offset: 0x00064FA0
		[DataSourceProperty]
		public SGEntityVM CharacterWeapon1Slot
		{
			get
			{
				return this._characterWeapon1Slot;
			}
			set
			{
				bool flag = value != this._characterWeapon1Slot;
				if (flag)
				{
					this._characterWeapon1Slot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterWeapon1Slot");
				}
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x00066DD4 File Offset: 0x00064FD4
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x00066DEC File Offset: 0x00064FEC
		[DataSourceProperty]
		public SGEntityVM CharacterWeapon2Slot
		{
			get
			{
				return this._characterWeapon2Slot;
			}
			set
			{
				bool flag = value != this._characterWeapon2Slot;
				if (flag)
				{
					this._characterWeapon2Slot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterWeapon2Slot");
				}
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00066E20 File Offset: 0x00065020
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x00066E38 File Offset: 0x00065038
		[DataSourceProperty]
		public SGEntityVM CharacterWeapon3Slot
		{
			get
			{
				return this._characterWeapon3Slot;
			}
			set
			{
				bool flag = value != this._characterWeapon3Slot;
				if (flag)
				{
					this._characterWeapon3Slot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterWeapon3Slot");
				}
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00066E6C File Offset: 0x0006506C
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00066E84 File Offset: 0x00065084
		[DataSourceProperty]
		public SGEntityVM CharacterWeapon4Slot
		{
			get
			{
				return this._characterWeapon4Slot;
			}
			set
			{
				bool flag = value != this._characterWeapon4Slot;
				if (flag)
				{
					this._characterWeapon4Slot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterWeapon4Slot");
				}
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00066EB8 File Offset: 0x000650B8
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00066ED0 File Offset: 0x000650D0
		[DataSourceProperty]
		public SGEntityVM CharacterBannerSlot
		{
			get
			{
				return this._characterBannerSlot;
			}
			set
			{
				bool flag = value != this._characterBannerSlot;
				if (flag)
				{
					this._characterBannerSlot = value;
					base.OnPropertyChangedWithValue<SGEntityVM>(value, "CharacterBannerSlot");
				}
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00066F04 File Offset: 0x00065104
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x00066F1C File Offset: 0x0006511C
		[DataSourceProperty]
		public HeroViewModel MainCharacter
		{
			get
			{
				return this._mainCharacter;
			}
			set
			{
				bool flag = value != this._mainCharacter;
				if (flag)
				{
					this._mainCharacter = value;
					base.OnPropertyChangedWithValue<HeroViewModel>(value, "MainCharacter");
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x00066F50 File Offset: 0x00065150
		// (set) Token: 0x06000B04 RID: 2820 RVA: 0x00066F68 File Offset: 0x00065168
		[DataSourceProperty]
		public MBBindingList<SGEntityVM> RightItemListVM
		{
			get
			{
				return this._rightItemListVM;
			}
			set
			{
				bool flag = value != this._rightItemListVM;
				if (flag)
				{
					this._rightItemListVM = value;
					base.OnPropertyChangedWithValue<MBBindingList<SGEntityVM>>(value, "RightItemListVM");
				}
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x00066F9C File Offset: 0x0006519C
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x00066FB4 File Offset: 0x000651B4
		[DataSourceProperty]
		public MBBindingList<SGEntityVM> LeftItemListVM
		{
			get
			{
				return this._leftItemListVM;
			}
			set
			{
				bool flag = value != this._leftItemListVM;
				if (flag)
				{
					this._leftItemListVM = value;
					base.OnPropertyChangedWithValue<MBBindingList<SGEntityVM>>(value, "LeftItemListVM");
				}
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00066FE8 File Offset: 0x000651E8
		private TextObject GetPreviousCharacterKeyText()
		{
			bool flag = this.PreviousCharacterInputKey == null || this._getKeyTextFromKeyId == null;
			TextObject result;
			if (flag)
			{
				result = TextObject.Empty;
			}
			else
			{
				result = this._getKeyTextFromKeyId(this.PreviousCharacterInputKey.KeyID);
			}
			return result;
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00067034 File Offset: 0x00065234
		private TextObject GetNextCharacterKeyText()
		{
			bool flag = this.NextCharacterInputKey == null || this._getKeyTextFromKeyId == null;
			TextObject result;
			if (flag)
			{
				result = TextObject.Empty;
			}
			else
			{
				result = this._getKeyTextFromKeyId(this.NextCharacterInputKey.KeyID);
			}
			return result;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00067080 File Offset: 0x00065280
		private TextObject GetBuyAllKeyText()
		{
			bool flag = this.BuyAllInputKey == null || this._getKeyTextFromKeyId == null;
			TextObject result;
			if (flag)
			{
				result = TextObject.Empty;
			}
			else
			{
				result = this._getKeyTextFromKeyId(this.BuyAllInputKey.KeyID);
			}
			return result;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x000670CC File Offset: 0x000652CC
		private TextObject GetSellAllKeyText()
		{
			bool flag = this.SellAllInputKey == null || this._getKeyTextFromKeyId == null;
			TextObject result;
			if (flag)
			{
				result = TextObject.Empty;
			}
			else
			{
				result = this._getKeyTextFromKeyId(this.SellAllInputKey.KeyID);
			}
			return result;
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00067115 File Offset: 0x00065315
		public void SetResetInputKey(HotKey hotkey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00067126 File Offset: 0x00065326
		public void SetCancelInputKey(HotKey gameKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(gameKey, true);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00067137 File Offset: 0x00065337
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00067148 File Offset: 0x00065348
		public void SetPreviousCharacterInputKey(HotKey hotKey)
		{
			this.PreviousCharacterInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.SetPreviousCharacterHint();
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00067160 File Offset: 0x00065360
		public void SetNextCharacterInputKey(HotKey hotKey)
		{
			this.NextCharacterInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.SetNextCharacterHint();
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00067178 File Offset: 0x00065378
		public void SetBuyAllInputKey(HotKey hotKey)
		{
			this.BuyAllInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.SetBuyAllHint();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00067190 File Offset: 0x00065390
		public void SetSellAllInputKey(HotKey hotKey)
		{
			this.SellAllInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.SetSellAllHint();
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x000671A8 File Offset: 0x000653A8
		public void SetGetKeyTextFromKeyIDFunc(Func<string, TextObject> getKeyTextFromKeyId)
		{
			this._getKeyTextFromKeyId = getKeyTextFromKeyId;
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x000671B4 File Offset: 0x000653B4
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x000671CC File Offset: 0x000653CC
		[DataSourceProperty]
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				bool flag = value != this._resetInputKey;
				if (flag)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x00067200 File Offset: 0x00065400
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x00067218 File Offset: 0x00065418
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				bool flag = value != this._cancelInputKey;
				if (flag)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x0006724C File Offset: 0x0006544C
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x00067264 File Offset: 0x00065464
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				bool flag = value != this._doneInputKey;
				if (flag)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00067298 File Offset: 0x00065498
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x000672B0 File Offset: 0x000654B0
		[DataSourceProperty]
		public InputKeyItemVM PreviousCharacterInputKey
		{
			get
			{
				return this._previousCharacterInputKey;
			}
			set
			{
				bool flag = value != this._previousCharacterInputKey;
				if (flag)
				{
					this._previousCharacterInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "PreviousCharacterInputKey");
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x000672E4 File Offset: 0x000654E4
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x000672FC File Offset: 0x000654FC
		[DataSourceProperty]
		public InputKeyItemVM NextCharacterInputKey
		{
			get
			{
				return this._nextCharacterInputKey;
			}
			set
			{
				bool flag = value != this._nextCharacterInputKey;
				if (flag)
				{
					this._nextCharacterInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "NextCharacterInputKey");
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00067330 File Offset: 0x00065530
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00067348 File Offset: 0x00065548
		[DataSourceProperty]
		public InputKeyItemVM BuyAllInputKey
		{
			get
			{
				return this._buyAllInputKey;
			}
			set
			{
				bool flag = value != this._buyAllInputKey;
				if (flag)
				{
					this._buyAllInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "BuyAllInputKey");
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0006737C File Offset: 0x0006557C
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00067394 File Offset: 0x00065594
		[DataSourceProperty]
		public InputKeyItemVM SellAllInputKey
		{
			get
			{
				return this._sellAllInputKey;
			}
			set
			{
				bool flag = value != this._sellAllInputKey;
				if (flag)
				{
					this._sellAllInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SellAllInputKey");
				}
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000673C8 File Offset: 0x000655C8
		void IMeritTradeStateHandler.ExecuteLootingScript()
		{
			this.ExecuteBuyAllItems();
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000673D2 File Offset: 0x000655D2
		void IMeritTradeStateHandler.ExecuteBuyConsumableItem()
		{
			this.ExecuteBuyItemTest();
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000673DC File Offset: 0x000655DC
		void IMeritTradeStateHandler.ExecuteSellAllLoot()
		{
			for (int i = this.RightItemListVM.Count - 1; i >= 0; i--)
			{
				SGEntityVM sgentityVM = this.RightItemListVM[i];
				bool flag = sgentityVM.GetItemTypeWithItemObject() != -1;
				if (flag)
				{
					this.SellItem(sgentityVM);
				}
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00067434 File Offset: 0x00065634
		void IMeritTradeStateHandler.FilterInventoryAtOpening(MeritTradeScreenManager.InventoryCategoryType inventoryCategoryType)
		{
			switch (inventoryCategoryType)
			{
			case MeritTradeScreenManager.InventoryCategoryType.Armors:
				this.ExecuteFilterArmors();
				break;
			case MeritTradeScreenManager.InventoryCategoryType.Weapon:
				this.ExecuteFilterWeapons();
				break;
			case MeritTradeScreenManager.InventoryCategoryType.HorseCategory:
				this.ExecuteFilterMounts();
				break;
			case MeritTradeScreenManager.InventoryCategoryType.Goods:
				this.ExecuteFilterMisc();
				break;
			}
		}

		// Token: 0x040004BD RID: 1213
		private readonly IViewDataTracker _viewDataTracker;

		// Token: 0x040004BE RID: 1214
		public bool DoNotSync;

		// Token: 0x040004BF RID: 1215
		private TroopRoster _rightTroopRoster;

		// Token: 0x040004C0 RID: 1216
		private TroopRoster _leftTroopRoster;

		// Token: 0x040004C1 RID: 1217
		public bool IsFiveStackModifierActive;

		// Token: 0x040004C2 RID: 1218
		public bool IsEntireStackModifierActive;

		// Token: 0x040004C3 RID: 1219
		private readonly int _donationMaxShareableXp;

		// Token: 0x040004C4 RID: 1220
		private readonly Stack<SGEntityVM> _equipAfterTransferStack;

		// Token: 0x040004C5 RID: 1221
		private bool _isTrading;

		// Token: 0x040004C6 RID: 1222
		private MeritTradeLogic _meritTradeLogic;

		// Token: 0x040004C7 RID: 1223
		private bool _isCharacterEquipmentDirty;

		// Token: 0x040004C8 RID: 1224
		private CharacterObject _currentCharacter;

		// Token: 0x040004C9 RID: 1225
		private int _currentInventoryCharacterIndex;

		// Token: 0x040004CA RID: 1226
		private string _selectedTooltipItemStringID = "";

		// Token: 0x040004CB RID: 1227
		private string _comparedTooltipItemStringID = "";

		// Token: 0x040004CC RID: 1228
		private SGEntityVM _selectedItem;

		// Token: 0x040004CD RID: 1229
		private int _lastComparedItemIndex;

		// Token: 0x040004CE RID: 1230
		private float _equipmentCount;

		// Token: 0x040004CF RID: 1231
		private readonly Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> _getItemUsageSetFlags;

		// Token: 0x040004D0 RID: 1232
		private List<EntityVM> _comparedItemList;

		// Token: 0x040004D1 RID: 1233
		private Func<string, TextObject> _getKeyTextFromKeyId;

		// Token: 0x040004D2 RID: 1234
		private InventoryMode _usageType = 1;

		// Token: 0x040004D3 RID: 1235
		private string _fiveStackShortcutkeyText;

		// Token: 0x040004D4 RID: 1236
		private string _entireStackShortcutkeyText;

		// Token: 0x040004D5 RID: 1237
		private List<string> _lockedItemIDs;

		// Token: 0x040004D6 RID: 1238
		private readonly List<int> _everyItemType = new List<int>
		{
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11,
			12,
			13,
			14,
			15,
			16,
			17,
			18,
			19,
			20,
			21,
			22,
			23,
			24
		};

		// Token: 0x040004D7 RID: 1239
		private readonly List<int> _weaponItemTypes = new List<int>
		{
			2,
			3,
			4
		};

		// Token: 0x040004D8 RID: 1240
		private readonly List<int> _armorItemTypes = new List<int>
		{
			12,
			13,
			14,
			15,
			21,
			22
		};

		// Token: 0x040004D9 RID: 1241
		private readonly List<int> _mountItemTypes = new List<int>
		{
			1,
			23
		};

		// Token: 0x040004DA RID: 1242
		private readonly List<int> _shieldAndRangedItemTypes = new List<int>
		{
			7,
			5,
			6,
			8,
			9,
			10,
			16,
			17,
			18
		};

		// Token: 0x040004DB RID: 1243
		private readonly List<int> _miscellaneousItemTypes = new List<int>
		{
			11,
			19,
			20,
			24
		};

		// Token: 0x040004DC RID: 1244
		private readonly Dictionary<SGMeritTradeVM.Filters, List<int>> _filters;

		// Token: 0x040004DD RID: 1245
		private int _selectedEquipmentIndex;

		// Token: 0x040004DE RID: 1246
		private bool _isFoodTransferButtonHighlightApplied;

		// Token: 0x040004DF RID: 1247
		private string _latestTutorialElementID;

		// Token: 0x040004E0 RID: 1248
		private string _leftInventoryLabel;

		// Token: 0x040004E1 RID: 1249
		private string _rightInventoryLabel;

		// Token: 0x040004E2 RID: 1250
		private bool _isDoneDisabled;

		// Token: 0x040004E3 RID: 1251
		private bool _isSearchAvailable;

		// Token: 0x040004E4 RID: 1252
		private bool _isOtherRosterMeritRelevant;

		// Token: 0x040004E5 RID: 1253
		private string _doneLbl;

		// Token: 0x040004E6 RID: 1254
		private string _cancelLbl;

		// Token: 0x040004E7 RID: 1255
		private string _resetLbl;

		// Token: 0x040004E8 RID: 1256
		private string _typeText;

		// Token: 0x040004E9 RID: 1257
		private string _nameText;

		// Token: 0x040004EA RID: 1258
		private string _quantityText;

		// Token: 0x040004EB RID: 1259
		private string _costText;

		// Token: 0x040004EC RID: 1260
		private string _searchPlaceholderText;

		// Token: 0x040004ED RID: 1261
		private HintViewModel _resetHint;

		// Token: 0x040004EE RID: 1262
		private HintViewModel _filterAllHint;

		// Token: 0x040004EF RID: 1263
		private HintViewModel _filterWeaponHint;

		// Token: 0x040004F0 RID: 1264
		private HintViewModel _filterArmorHint;

		// Token: 0x040004F1 RID: 1265
		private HintViewModel _filterShieldAndRangedHint;

		// Token: 0x040004F2 RID: 1266
		private HintViewModel _filterMountAndHarnessHint;

		// Token: 0x040004F3 RID: 1267
		private HintViewModel _filterMiscHint;

		// Token: 0x040004F4 RID: 1268
		private HintViewModel _civilianOutfitHint;

		// Token: 0x040004F5 RID: 1269
		private HintViewModel _battleOutfitHint;

		// Token: 0x040004F6 RID: 1270
		private HintViewModel _equipmentHelmSlotHint;

		// Token: 0x040004F7 RID: 1271
		private HintViewModel _equipmentArmorSlotHint;

		// Token: 0x040004F8 RID: 1272
		private HintViewModel _equipmentBootSlotHint;

		// Token: 0x040004F9 RID: 1273
		private HintViewModel _equipmentCloakSlotHint;

		// Token: 0x040004FA RID: 1274
		private HintViewModel _equipmentGloveSlotHint;

		// Token: 0x040004FB RID: 1275
		private HintViewModel _equipmentHarnessSlotHint;

		// Token: 0x040004FC RID: 1276
		private HintViewModel _equipmentMountSlotHint;

		// Token: 0x040004FD RID: 1277
		private HintViewModel _equipmentWeaponSlotHint;

		// Token: 0x040004FE RID: 1278
		private HintViewModel _equipmentBannerSlotHint;

		// Token: 0x040004FF RID: 1279
		private BasicTooltipViewModel _buyAllHint;

		// Token: 0x04000500 RID: 1280
		private BasicTooltipViewModel _sellAllHint;

		// Token: 0x04000501 RID: 1281
		private BasicTooltipViewModel _previousCharacterHint;

		// Token: 0x04000502 RID: 1282
		private BasicTooltipViewModel _nextCharacterHint;

		// Token: 0x04000503 RID: 1283
		private HintViewModel _weightHint;

		// Token: 0x04000504 RID: 1284
		private HintViewModel _armArmorHint;

		// Token: 0x04000505 RID: 1285
		private HintViewModel _bodyArmorHint;

		// Token: 0x04000506 RID: 1286
		private HintViewModel _headArmorHint;

		// Token: 0x04000507 RID: 1287
		private HintViewModel _legArmorHint;

		// Token: 0x04000508 RID: 1288
		private HintViewModel _horseArmorHint;

		// Token: 0x04000509 RID: 1289
		private HintViewModel _previewHint;

		// Token: 0x0400050A RID: 1290
		private HintViewModel _equipHint;

		// Token: 0x0400050B RID: 1291
		private HintViewModel _unequipHint;

		// Token: 0x0400050C RID: 1292
		private HintViewModel _sellHint;

		// Token: 0x0400050D RID: 1293
		private HintViewModel _capacityExceededHint;

		// Token: 0x0400050E RID: 1294
		private HintViewModel _noSaddleHint;

		// Token: 0x0400050F RID: 1295
		private HintViewModel _donationLblHint;

		// Token: 0x04000510 RID: 1296
		private BasicTooltipViewModel _equipmentMaxCountHint;

		// Token: 0x04000511 RID: 1297
		private BasicTooltipViewModel _currentCharacterSkillsTooltip;

		// Token: 0x04000512 RID: 1298
		private BasicTooltipViewModel _productionTooltip;

		// Token: 0x04000513 RID: 1299
		private HeroViewModel _mainCharacter;

		// Token: 0x04000514 RID: 1300
		private bool _isExtendedEquipmentControlsEnabled;

		// Token: 0x04000515 RID: 1301
		private bool _isFocusedOnItemList;

		// Token: 0x04000516 RID: 1302
		private SGEntityVM _currentFocusedItem;

		// Token: 0x04000517 RID: 1303
		private bool _equipAfterBuy;

		// Token: 0x04000518 RID: 1304
		private MBBindingList<SGEntityVM> _leftItemListVM;

		// Token: 0x04000519 RID: 1305
		private MBBindingList<SGEntityVM> _rightItemListVM;

		// Token: 0x0400051A RID: 1306
		private EntityMenuVM _itemMenu;

		// Token: 0x0400051B RID: 1307
		private SGEntityVM _characterHelmSlot;

		// Token: 0x0400051C RID: 1308
		private SGEntityVM _characterCloakSlot;

		// Token: 0x0400051D RID: 1309
		private SGEntityVM _characterTorsoSlot;

		// Token: 0x0400051E RID: 1310
		private SGEntityVM _characterGloveSlot;

		// Token: 0x0400051F RID: 1311
		private SGEntityVM _characterBootSlot;

		// Token: 0x04000520 RID: 1312
		private SGEntityVM _characterMountSlot;

		// Token: 0x04000521 RID: 1313
		private SGEntityVM _characterMountArmorSlot;

		// Token: 0x04000522 RID: 1314
		private SGEntityVM _characterWeapon1Slot;

		// Token: 0x04000523 RID: 1315
		private SGEntityVM _characterWeapon2Slot;

		// Token: 0x04000524 RID: 1316
		private SGEntityVM _characterWeapon3Slot;

		// Token: 0x04000525 RID: 1317
		private SGEntityVM _characterWeapon4Slot;

		// Token: 0x04000526 RID: 1318
		private SGEntityVM _characterBannerSlot;

		// Token: 0x04000527 RID: 1319
		private EquipmentIndex _targetEquipmentIndex = -1;

		// Token: 0x04000528 RID: 1320
		private int _transactionCount = -1;

		// Token: 0x04000529 RID: 1321
		private bool _isRefreshed;

		// Token: 0x0400052A RID: 1322
		private string _tradeLbl = "";

		// Token: 0x0400052B RID: 1323
		private string _experienceLbl = "";

		// Token: 0x0400052C RID: 1324
		private bool _hasGainedExperience;

		// Token: 0x0400052D RID: 1325
		private bool _isDonationXpGainExceedsMax;

		// Token: 0x0400052E RID: 1326
		private bool _equipmentCountWarned;

		// Token: 0x0400052F RID: 1327
		private bool _noSaddleWarned;

		// Token: 0x04000530 RID: 1328
		private bool _isTradingWithSettlement;

		// Token: 0x04000531 RID: 1329
		private string _equipmentCountText;

		// Token: 0x04000532 RID: 1330
		private string _noSaddleText;

		// Token: 0x04000533 RID: 1331
		private string _capacityExceededText;

		// Token: 0x04000534 RID: 1332
		private string _leftSearchText = "";

		// Token: 0x04000535 RID: 1333
		private string _rightSearchText = "";

		// Token: 0x04000536 RID: 1334
		private bool _isInWarSet = true;

		// Token: 0x04000537 RID: 1335
		private bool _companionExists;

		// Token: 0x04000538 RID: 1336
		private SGMeritTradeVM.Filters _activeFilterIndex;

		// Token: 0x04000539 RID: 1337
		private bool _isMicsFilterHighlightEnabled;

		// Token: 0x0400053A RID: 1338
		private bool _isCivilianFilterHighlightEnabled;

		// Token: 0x0400053B RID: 1339
		private ItemPreviewVM _itemPreview;

		// Token: 0x0400053C RID: 1340
		private SelectorVM<InventoryCharacterSelectorItemVM> _characterList;

		// Token: 0x0400053D RID: 1341
		private SGMeritTradeSortControllerVM _otherInventorySortController;

		// Token: 0x0400053E RID: 1342
		private SGMeritTradeSortControllerVM _playerInventorySortController;

		// Token: 0x0400053F RID: 1343
		private string _leftInventoryOwnerName;

		// Token: 0x04000540 RID: 1344
		private int _leftRosterOwnerMerit;

		// Token: 0x04000541 RID: 1345
		private string _rightInventoryOwnerName;

		// Token: 0x04000542 RID: 1346
		private string _currentCharacterName;

		// Token: 0x04000543 RID: 1347
		private int _rightInventoryOwnerGold;

		// Token: 0x04000544 RID: 1348
		private int _itemCountToBuy;

		// Token: 0x04000545 RID: 1349
		private float _currentCharacterArmArmor;

		// Token: 0x04000546 RID: 1350
		private float _currentCharacterBodyArmor;

		// Token: 0x04000547 RID: 1351
		private float _currentCharacterHeadArmor;

		// Token: 0x04000548 RID: 1352
		private float _currentCharacterLegArmor;

		// Token: 0x04000549 RID: 1353
		private float _currentCharacterHorseArmor;

		// Token: 0x0400054A RID: 1354
		private string _currentCharacterTotalEncumbrance;

		// Token: 0x0400054B RID: 1355
		private InputKeyItemVM _resetInputKey;

		// Token: 0x0400054C RID: 1356
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x0400054D RID: 1357
		private InputKeyItemVM _doneInputKey;

		// Token: 0x0400054E RID: 1358
		private InputKeyItemVM _previousCharacterInputKey;

		// Token: 0x0400054F RID: 1359
		private InputKeyItemVM _nextCharacterInputKey;

		// Token: 0x04000550 RID: 1360
		private InputKeyItemVM _buyAllInputKey;

		// Token: 0x04000551 RID: 1361
		private InputKeyItemVM _sellAllInputKey;

		// Token: 0x0200032B RID: 811
		public enum Filters
		{
			// Token: 0x04000B65 RID: 2917
			All,
			// Token: 0x04000B66 RID: 2918
			Weapons,
			// Token: 0x04000B67 RID: 2919
			ShieldsAndRanged,
			// Token: 0x04000B68 RID: 2920
			Armors,
			// Token: 0x04000B69 RID: 2921
			Mounts,
			// Token: 0x04000B6A RID: 2922
			Miscellaneous
		}
	}
}
