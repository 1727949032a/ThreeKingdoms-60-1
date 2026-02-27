using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x0200014D RID: 333
	public class EntityMenuVM : ViewModel
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x00055DAC File Offset: 0x00053FAC
		public EntityMenuVM(Action<EntityVM, int> resetComparedItems, MeritTradeLogic inventoryLogic, Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> getItemUsageSetFlags, Func<EquipmentIndex, SGEntityVM> getEquipmentAtIndex)
		{
			this._resetComparedItems = resetComparedItems;
			this._inventoryLogic = inventoryLogic;
			this._comparedItemProperties = new MBBindingList<ItemMenuTooltipPropertyVM>();
			this._targetItemProperties = new MBBindingList<ItemMenuTooltipPropertyVM>();
			this._getItemUsageSetFlags = getItemUsageSetFlags;
			this._getEquipmentAtIndex = getEquipmentAtIndex;
			this.TargetItemFlagList = new MBBindingList<ItemFlagVM>();
			this.ComparedItemFlagList = new MBBindingList<ItemFlagVM>();
			this.AlternativeUsages = new MBBindingList<StringItemWithHintVM>();
			this._tradeRumorsBehavior = Campaign.Current.GetCampaignBehavior<ITradeRumorCampaignBehavior>();
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0005609C File Offset: 0x0005429C
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x000560B4 File Offset: 0x000542B4
		[DataSourceProperty]
		public bool IsComparing
		{
			get
			{
				return this._isComparing;
			}
			set
			{
				bool flag = value != this._isComparing;
				if (flag)
				{
					this._isComparing = value;
					base.OnPropertyChangedWithValue(value, "IsComparing");
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x000560E8 File Offset: 0x000542E8
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x00056100 File Offset: 0x00054300
		[DataSourceProperty]
		public bool IsPlayerItem
		{
			get
			{
				return this._isPlayerItem;
			}
			set
			{
				bool flag = value != this._isPlayerItem;
				if (flag)
				{
					this._isPlayerItem = value;
					base.OnPropertyChangedWithValue(value, "IsPlayerItem");
				}
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00056134 File Offset: 0x00054334
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x0005614C File Offset: 0x0005434C
		[DataSourceProperty]
		public ImageIdentifierVM ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				bool flag = value != this._imageIdentifier;
				if (flag)
				{
					this._imageIdentifier = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00056180 File Offset: 0x00054380
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00056198 File Offset: 0x00054398
		[DataSourceProperty]
		public ImageIdentifierVM ComparedImageIdentifier
		{
			get
			{
				return this._comparedImageIdentifier;
			}
			set
			{
				bool flag = value != this._comparedImageIdentifier;
				if (flag)
				{
					this._comparedImageIdentifier = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "ComparedImageIdentifier");
				}
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x000561CC File Offset: 0x000543CC
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x000561E4 File Offset: 0x000543E4
		[DataSourceProperty]
		public int TransactionTotalCost
		{
			get
			{
				return this._transactionTotalCost;
			}
			set
			{
				bool flag = value != this._transactionTotalCost;
				if (flag)
				{
					this._transactionTotalCost = value;
					base.OnPropertyChangedWithValue(value, "TransactionTotalCost");
				}
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00056218 File Offset: 0x00054418
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00056230 File Offset: 0x00054430
		[DataSourceProperty]
		public bool IsInitializationOver
		{
			get
			{
				return this._isInitializationOver;
			}
			set
			{
				bool flag = value != this._isInitializationOver;
				if (flag)
				{
					this._isInitializationOver = value;
					base.OnPropertyChangedWithValue(value, "IsInitializationOver");
				}
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00056264 File Offset: 0x00054464
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x0005627C File Offset: 0x0005447C
		[DataSourceProperty]
		public string ItemName
		{
			get
			{
				return this._itemName;
			}
			set
			{
				bool flag = value != this._itemName;
				if (flag)
				{
					this._itemName = value;
					base.OnPropertyChangedWithValue<string>(value, "ItemName");
				}
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x000562B0 File Offset: 0x000544B0
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x000562C8 File Offset: 0x000544C8
		[DataSourceProperty]
		public string ComparedItemName
		{
			get
			{
				return this._comparedItemName;
			}
			set
			{
				bool flag = value != this._comparedItemName;
				if (flag)
				{
					this._comparedItemName = value;
					base.OnPropertyChangedWithValue<string>(value, "ComparedItemName");
				}
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x000562FC File Offset: 0x000544FC
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x00056314 File Offset: 0x00054514
		[DataSourceProperty]
		public MBBindingList<ItemMenuTooltipPropertyVM> TargetItemProperties
		{
			get
			{
				return this._targetItemProperties;
			}
			set
			{
				bool flag = value != this._targetItemProperties;
				if (flag)
				{
					this._targetItemProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<ItemMenuTooltipPropertyVM>>(value, "TargetItemProperties");
				}
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00056348 File Offset: 0x00054548
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x00056360 File Offset: 0x00054560
		[DataSourceProperty]
		public MBBindingList<ItemMenuTooltipPropertyVM> ComparedItemProperties
		{
			get
			{
				return this._comparedItemProperties;
			}
			set
			{
				bool flag = value != this._comparedItemProperties;
				if (flag)
				{
					this._comparedItemProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<ItemMenuTooltipPropertyVM>>(value, "ComparedItemProperties");
				}
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00056394 File Offset: 0x00054594
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x000563AC File Offset: 0x000545AC
		[DataSourceProperty]
		public MBBindingList<ItemFlagVM> TargetItemFlagList
		{
			get
			{
				return this._targetItemFlagList;
			}
			set
			{
				bool flag = value != this._targetItemFlagList;
				if (flag)
				{
					this._targetItemFlagList = value;
					base.OnPropertyChangedWithValue<MBBindingList<ItemFlagVM>>(value, "TargetItemFlagList");
				}
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x000563E0 File Offset: 0x000545E0
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x000563F8 File Offset: 0x000545F8
		[DataSourceProperty]
		public MBBindingList<ItemFlagVM> ComparedItemFlagList
		{
			get
			{
				return this._comparedItemFlagList;
			}
			set
			{
				bool flag = value != this._comparedItemFlagList;
				if (flag)
				{
					this._comparedItemFlagList = value;
					base.OnPropertyChangedWithValue<MBBindingList<ItemFlagVM>>(value, "ComparedItemFlagList");
				}
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x0005642C File Offset: 0x0005462C
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x00056444 File Offset: 0x00054644
		[DataSourceProperty]
		public int AlternativeUsageIndex
		{
			get
			{
				return this._alternativeUsageIndex;
			}
			set
			{
				bool flag = value != this._alternativeUsageIndex;
				if (flag)
				{
					this._alternativeUsageIndex = value;
					base.OnPropertyChangedWithValue(value, "AlternativeUsageIndex");
					this.AlternativeUsageIndexUpdated();
				}
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00056480 File Offset: 0x00054680
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x00056498 File Offset: 0x00054698
		[DataSourceProperty]
		public MBBindingList<StringItemWithHintVM> AlternativeUsages
		{
			get
			{
				return this._alternativeUsages;
			}
			set
			{
				bool flag = value != this._alternativeUsages;
				if (flag)
				{
					this._alternativeUsages = value;
					base.OnPropertyChangedWithValue<MBBindingList<StringItemWithHintVM>>(value, "AlternativeUsages");
				}
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x000564CC File Offset: 0x000546CC
		public void SetItem(SGEntityVM item, EntityVM comparedItem = null, BasicCharacterObject character = null, int alternativeUsageIndex = 0)
		{
			bool flag = item == null || item.ItemRosterElement.EquipmentElement.IsEmpty;
			if (flag)
			{
				this.IsInitializationOver = true;
			}
			else
			{
				this.IsInitializationOver = false;
				this._targetItem = item;
				this._comparedItem = comparedItem;
				bool isComparing;
				if (comparedItem != null)
				{
					ItemRosterElement itemRosterElement = comparedItem.ItemRosterElement;
					isComparing = !itemRosterElement.EquipmentElement.IsEmpty;
				}
				else
				{
					isComparing = false;
				}
				this.IsComparing = isComparing;
				this.IsPlayerItem = (item.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory);
				this._character = character;
				this.ImageIdentifier = item.ImageIdentifier;
				this.ComparedImageIdentifier = ((comparedItem != null) ? comparedItem.ImageIdentifier : null);
				this.ItemName = item.ItemDescription;
				string comparedItemName;
				if (comparedItem != null)
				{
					ItemRosterElement itemRosterElement = comparedItem.ItemRosterElement;
					if (!itemRosterElement.EquipmentElement.IsEmpty)
					{
						comparedItemName = comparedItem.ItemRosterElement.EquipmentElement.GetModifiedItemName().ToString();
						goto IL_E5;
					}
				}
				comparedItemName = null;
				IL_E5:
				this.ComparedItemName = comparedItemName;
				this.TargetItemProperties.Clear();
				this.ComparedItemProperties.Clear();
				this.TargetItemFlagList.Clear();
				this.ComparedItemFlagList.Clear();
				this.AlternativeUsages.Clear();
				this.SetGeneralComponentTooltip(true);
				Town town = this._inventoryLogic.CurrentSettlementComponent as Town;
				bool flag2 = town != null && Game.Current.IsDevelopmentMode;
				if (flag2)
				{
					EquipmentElement equipmentElement = item.ItemRosterElement.EquipmentElement;
					ItemObject item2 = equipmentElement.Item;
					bool flag3 = item2 != null && item2.ItemCategory != null;
					if (flag3)
					{
						this.CreateProperty(this.TargetItemProperties, "Category:", equipmentElement.Item.ItemCategory.GetName().ToString(), 0, null);
						this.CreateProperty(this.TargetItemProperties, "Supply:", town.MarketData.GetSupply(equipmentElement.Item.ItemCategory).ToString(), 0, null);
						this.CreateProperty(this.TargetItemProperties, "Demand:", town.MarketData.GetDemand(equipmentElement.Item.ItemCategory).ToString(), 0, null);
						this.CreateProperty(this.TargetItemProperties, "Price Index:", town.MarketData.GetPriceFactor(equipmentElement.Item.ItemCategory).ToString(), 0, null);
					}
				}
				EquipmentElement equipmentElement2 = item.ItemRosterElement.EquipmentElement;
				bool flag4 = equipmentElement2.Item != null;
				if (flag4)
				{
					bool hasArmorComponent = equipmentElement2.Item.HasArmorComponent;
					if (hasArmorComponent)
					{
						this.SetArmorComponentTooltip();
					}
					else
					{
						bool flag5 = equipmentElement2.Item.WeaponComponent != null;
						if (flag5)
						{
							this.SetWeaponComponentTooltip(equipmentElement2, alternativeUsageIndex, EquipmentElement.Invalid, -1, true);
						}
						else
						{
							bool hasHorseComponent = equipmentElement2.Item.HasHorseComponent;
							if (hasHorseComponent)
							{
								this.SetHorseComponentTooltip();
							}
							else
							{
								bool isFood = equipmentElement2.Item.IsFood;
								if (isFood)
								{
									this.SetFoodTooltip();
								}
							}
						}
					}
					bool flag6 = InventoryManager.GetInventoryItemTypeOfItem(equipmentElement2.Item) == 256;
					if (flag6)
					{
						this.SetMerchandiseComponentTooltip();
					}
				}
				equipmentElement2 = item.ItemRosterElement.EquipmentElement;
				bool hasArmorComponent2 = equipmentElement2.Item.HasArmorComponent;
				if (hasArmorComponent2)
				{
					this.SetArmorComponentTooltip();
				}
				else
				{
					equipmentElement2 = item.ItemRosterElement.EquipmentElement;
					bool flag7 = equipmentElement2.Item.WeaponComponent != null;
					if (flag7)
					{
						equipmentElement2 = this._targetItem.ItemRosterElement.EquipmentElement;
						this.SetWeaponComponentTooltip(equipmentElement2, alternativeUsageIndex, EquipmentElement.Invalid, -1, true);
					}
					else
					{
						equipmentElement2 = item.ItemRosterElement.EquipmentElement;
						bool hasHorseComponent2 = equipmentElement2.Item.HasHorseComponent;
						if (hasHorseComponent2)
						{
							this.SetHorseComponentTooltip();
						}
						else
						{
							equipmentElement2 = item.ItemRosterElement.EquipmentElement;
							bool isFood2 = equipmentElement2.Item.IsFood;
							if (isFood2)
							{
								this.SetFoodTooltip();
							}
						}
					}
				}
				equipmentElement2 = item.ItemRosterElement.EquipmentElement;
				bool flag8 = InventoryManager.GetInventoryItemTypeOfItem(equipmentElement2.Item) == 256;
				if (flag8)
				{
					this.SetMerchandiseComponentTooltip();
				}
				bool flag9 = this.IsComparing && !Input.IsGamepadActive;
				if (flag9)
				{
					for (EquipmentIndex equipmentIndex = this._comparedItem.ItemType + 1; equipmentIndex != this._comparedItem.ItemType; equipmentIndex = (EquipmentIndex)Enum.Parse(typeof(EquipmentIndex), ((equipmentIndex + 1) % 12).ToString()))
					{
						SGEntityVM sgentityVM = this._getEquipmentAtIndex(equipmentIndex);
						bool flag10 = sgentityVM != null;
						if (flag10)
						{
							equipmentElement2 = sgentityVM.ItemRosterElement.EquipmentElement;
							ItemObject item3 = equipmentElement2.Item;
							equipmentElement2 = comparedItem.ItemRosterElement.EquipmentElement;
							bool flag11 = ItemHelper.CheckComparability(item3, equipmentElement2.Item);
							if (flag11)
							{
								TextObject textObject = new TextObject("{=8fqFGxD9}Press {KEY} to compare with: {ITEM}", null);
								textObject.SetTextVariable("KEY", GameTexts.FindText("str_game_key_text", "anyalt"));
								textObject.SetTextVariable("ITEM", sgentityVM.ItemDescription);
								this.CreateProperty(this.TargetItemProperties, "", textObject.ToString(), 0, null);
								this.CreateProperty(this.ComparedItemProperties, "", "", 0, null);
								break;
							}
						}
					}
				}
				this.IsInitializationOver = true;
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00056A30 File Offset: 0x00054C30
		private int CompareValues(float currentValue, float comparedValue)
		{
			int num = (int)(currentValue * 10f);
			int num2 = (int)(comparedValue * 10f);
			bool flag = (num != 0 && (float)MathF.Abs(num) <= MathF.Abs(currentValue)) || (num2 != 0 && (float)MathF.Abs(num2) <= MathF.Abs(comparedValue));
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = this.CompareValues(num, num2);
			}
			return result;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00056A94 File Offset: 0x00054C94
		private int CompareValues(int currentValue, int comparedValue)
		{
			bool flag = this._comparedItem == null || currentValue == comparedValue;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				bool flag2 = currentValue <= comparedValue;
				if (flag2)
				{
					result = -1;
				}
				else
				{
					result = 1;
				}
			}
			return result;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00056AD0 File Offset: 0x00054CD0
		private void AlternativeUsageIndexUpdated()
		{
			bool flag = this.AlternativeUsageIndex < 0 || !this.IsInitializationOver;
			if (!flag)
			{
				EquipmentElement equipmentElement = this._targetItem.ItemRosterElement.EquipmentElement;
				bool flag2 = equipmentElement.Item.WeaponComponent != null;
				if (flag2)
				{
					equipmentElement = this._targetItem.ItemRosterElement.EquipmentElement;
					WeaponComponentData weaponComponentData = equipmentElement.Item.Weapons[this.AlternativeUsageIndex];
					EquipmentElement comparedWeapon;
					int comparedWeaponUsageIndex;
					this.GetComparedWeapon(weaponComponentData.WeaponDescriptionId, out comparedWeapon, out comparedWeaponUsageIndex);
					bool flag3 = !comparedWeapon.IsEmpty;
					if (flag3)
					{
						this.TargetItemProperties.Clear();
						this.ComparedItemProperties.Clear();
						this.SetGeneralComponentTooltip(false);
						equipmentElement = this._targetItem.ItemRosterElement.EquipmentElement;
						this.SetWeaponComponentTooltip(equipmentElement, this.AlternativeUsageIndex, comparedWeapon, comparedWeaponUsageIndex, false);
						this.TargetItemFlagList.Clear();
						this.ComparedItemFlagList.Clear();
						this.AddWeaponItemFlags(this.TargetItemFlagList, weaponComponentData);
						this.AddWeaponItemFlags(this.ComparedItemFlagList, weaponComponentData);
					}
					else
					{
						this._resetComparedItems(this._targetItem, this.AlternativeUsageIndex);
					}
				}
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00056C04 File Offset: 0x00054E04
		private void GetComparedWeapon(string weaponUsageId, out EquipmentElement comparedWeapon, out int comparedUsageIndex)
		{
			comparedWeapon = EquipmentElement.Invalid;
			comparedUsageIndex = -1;
			int num;
			bool flag = this.IsComparing && this._comparedItem != null && ItemHelper.IsWeaponComparableWithUsage(this._comparedItem.ItemRosterElement.EquipmentElement.Item, weaponUsageId, ref num);
			if (flag)
			{
				comparedWeapon = this._comparedItem.ItemRosterElement.EquipmentElement;
				comparedUsageIndex = num;
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00056C74 File Offset: 0x00054E74
		private void SetGeneralComponentTooltip(bool isInit = true)
		{
			bool flag = this._targetItem.ItemCost >= 0;
			if (flag)
			{
				bool flag2 = this._targetItem.ItemRosterElement.EquipmentElement.Item.Type == 11;
				if (flag2)
				{
					GameTexts.SetVariable("PERCENTAGE", (int)MathF.Abs((float)(this._targetItem.ItemCost - this._targetItem.ItemRosterElement.EquipmentElement.Item.Value) / (float)this._targetItem.ItemRosterElement.EquipmentElement.Item.Value * 100f));
					ItemCategory itemCategory = this._targetItem.ItemRosterElement.EquipmentElement.Item.ItemCategory;
					float num = 0f;
					float num2 = 0f;
					bool flag3 = Town.AllTowns != null;
					if (flag3)
					{
						foreach (Town town in Town.AllTowns)
						{
							num += town.GetItemCategoryPriceIndex(itemCategory);
							num2 += 1f;
						}
					}
					num /= num2;
					bool flag4 = (float)this._targetItem.ItemCost / (float)this._targetItem.ItemRosterElement.EquipmentElement.Item.Value > num * 1.3f;
					if (flag4)
					{
						this._costProperty = this.CreateColoredProperty(this.TargetItemProperties, "", this._targetItem.ItemCost.ToString() + this.GoldIcon, UIColors.NegativeIndicator, 1, new HintViewModel(GameTexts.FindText("str_inventory_cost_higher", null), null), 2048);
					}
					else
					{
						bool flag5 = (float)this._targetItem.ItemCost / (float)this._targetItem.ItemRosterElement.EquipmentElement.Item.Value < num * 0.8f;
						if (flag5)
						{
							this._costProperty = this.CreateColoredProperty(this.TargetItemProperties, "", this._targetItem.ItemCost.ToString() + this.GoldIcon, UIColors.PositiveIndicator, 1, new HintViewModel(GameTexts.FindText("str_inventory_cost_lower", null), null), 2048);
						}
						else
						{
							this._costProperty = this.CreateColoredProperty(this.TargetItemProperties, "", this._targetItem.ItemCost.ToString() + this.GoldIcon, UIColors.Gold, 1, new HintViewModel(GameTexts.FindText("str_inventory_cost_normal", null), null), 2048);
						}
					}
				}
				else
				{
					this._costProperty = this.CreateColoredProperty(this.TargetItemProperties, "", this._targetItem.ItemCost.ToString() + this.GoldIcon, UIColors.Gold, 1, null, 2048);
				}
			}
			bool isComparing = this.IsComparing;
			if (isComparing)
			{
				this.CreateColoredProperty(this.ComparedItemProperties, "", this._comparedItem.ItemCost.ToString() + this.GoldIcon, UIColors.Gold, 2, null, 2048);
			}
			bool isDevelopmentMode = Game.Current.IsDevelopmentMode;
			if (isDevelopmentMode)
			{
				bool flag6 = this._targetItem.ItemRosterElement.EquipmentElement.Item.Culture != null;
				if (flag6)
				{
					this.CreateColoredProperty(this.TargetItemProperties, "Culture: ", this._targetItem.ItemRosterElement.EquipmentElement.Item.Culture.StringId, UIColors.Gold, 0, null, 0);
				}
				else
				{
					this.CreateColoredProperty(this.TargetItemProperties, "Culture: ", "No Culture", UIColors.Gold, 0, null, 0);
				}
				this.CreateColoredProperty(this.TargetItemProperties, "ID: ", this._targetItem.ItemRosterElement.EquipmentElement.Item.StringId, UIColors.Gold, 0, null, 0);
			}
			float equipmentWeightMultiplier = 1f;
			CharacterObject characterObject;
			bool flag7 = (characterObject = (this._character as CharacterObject)) != null && characterObject.GetPerkValue(DefaultPerks.Athletics.FormFittingArmor);
			SGEntityVM sgentityVM = this._getEquipmentAtIndex(this._targetItem.ItemType);
			bool flag8 = sgentityVM != null && sgentityVM.ItemType != -1 && sgentityVM.ItemType != 11 && this._targetItem.ItemRosterElement.EquipmentElement.Item.HasArmorComponent;
			bool flag9 = flag7 && flag8;
			if (flag9)
			{
				equipmentWeightMultiplier += DefaultPerks.Athletics.FormFittingArmor.PrimaryBonus / 100f;
			}
			this.AddFloatProperty(this._weightText, (EquipmentElement x) => x.GetEquipmentElementWeight() * equipmentWeightMultiplier, true);
			ItemObject item = this._targetItem.ItemRosterElement.EquipmentElement.Item;
			bool flag10 = item.RelevantSkill != null && (item.Difficulty > 0 || (this.IsComparing && this._comparedItem.ItemRosterElement.EquipmentElement.Item.Difficulty > 0));
			if (flag10)
			{
				this.AddSkillRequirement(this._targetItem, this.TargetItemProperties, false);
				bool isComparing2 = this.IsComparing;
				if (isComparing2)
				{
					this.AddSkillRequirement(this._comparedItem, this.ComparedItemProperties, true);
				}
			}
			if (isInit)
			{
				this.AddGeneralItemFlags(this.TargetItemFlagList, item);
				bool isComparing3 = this.IsComparing;
				if (isComparing3)
				{
					this.AddGeneralItemFlags(this.ComparedItemFlagList, this._comparedItem.ItemRosterElement.EquipmentElement.Item);
				}
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0005725C File Offset: 0x0005545C
		private void AddSkillRequirement(EntityVM itemVm, MBBindingList<ItemMenuTooltipPropertyVM> itemProperties, bool isComparison)
		{
			ItemObject item = itemVm.ItemRosterElement.EquipmentElement.Item;
			string text = "";
			bool flag = item.Difficulty > 0;
			if (flag)
			{
				text = item.RelevantSkill.Name.ToString();
				text += " ";
				text += item.Difficulty.ToString();
			}
			string definition = "";
			bool flag2 = !isComparison;
			if (flag2)
			{
				definition = this._requiresText.ToString();
			}
			this.CreateColoredProperty(itemProperties, definition, text, this.GetColorFromBool(this._character == null || CharacterHelper.CanUseItemBasedOnSkill(this._character, itemVm.ItemRosterElement.EquipmentElement)), 0, null, 0);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0005731C File Offset: 0x0005551C
		private void AddGeneralItemFlags(MBBindingList<ItemFlagVM> list, ItemObject item)
		{
			bool isUniqueItem = item.IsUniqueItem;
			if (isUniqueItem)
			{
				list.Add(new ItemFlagVM("GeneralFlagIcons\\unique", GameTexts.FindText("str_inventory_flag_unique", null)));
			}
			bool isCivilian = item.IsCivilian;
			if (isCivilian)
			{
				list.Add(new ItemFlagVM("GeneralFlagIcons\\civillian", GameTexts.FindText("str_inventory_flag_civillian", null)));
			}
			bool flag = Extensions.HasAnyFlag<ItemFlags>(item.ItemFlags, 1024);
			if (flag)
			{
				list.Add(new ItemFlagVM("GeneralFlagIcons\\male_only", GameTexts.FindText("str_inventory_flag_male_only", null)));
			}
			bool flag2 = Extensions.HasAnyFlag<ItemFlags>(item.ItemFlags, 2048);
			if (flag2)
			{
				list.Add(new ItemFlagVM("GeneralFlagIcons\\female_only", GameTexts.FindText("str_inventory_flag_female_only", null)));
			}
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x000573DE File Offset: 0x000555DE
		private void AddFoodItemFlags(MBBindingList<ItemFlagVM> list, ItemObject item)
		{
			list.Add(new ItemFlagVM("GoodsFlagIcons\\consumable", GameTexts.FindText("str_inventory_flag_consumable", null)));
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00057400 File Offset: 0x00055600
		private void AddWeaponItemFlags(MBBindingList<ItemFlagVM> list, WeaponComponentData weapon)
		{
			bool flag = weapon == null;
			if (flag)
			{
				Debug.FailedAssert("Trying to add flags for a null weapon", "C:\\Develop\\MB3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem.ViewModelCollection\\Inventory\\ItemMenuVM.cs", "AddWeaponItemFlags", 637);
			}
			else
			{
				ItemObject.ItemUsageSetFlags itemUsageSetFlags = this._getItemUsageSetFlags(weapon);
				foreach (ValueTuple<string, TextObject> valueTuple in CampaignUIHelper.GetFlagDetailsForWeapon(weapon, itemUsageSetFlags, this._character as CharacterObject))
				{
					list.Add(new ItemFlagVM(valueTuple.Item1, valueTuple.Item2));
				}
			}
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000574A8 File Offset: 0x000556A8
		private Color GetColorFromBool(bool booleanValue)
		{
			bool flag = !booleanValue;
			Color result;
			if (flag)
			{
				result = UIColors.NegativeIndicator;
			}
			else
			{
				result = UIColors.PositiveIndicator;
			}
			return result;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x000574D0 File Offset: 0x000556D0
		private void SetFoodTooltip()
		{
			this.CreateColoredProperty(this.TargetItemProperties, "", this._foodText.ToString(), this.ConsumableColor, 1, null, 0);
			this.AddFoodItemFlags(this.TargetItemFlagList, this._targetItem.ItemRosterElement.EquipmentElement.Item);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0005752C File Offset: 0x0005572C
		private void SetHorseComponentTooltip()
		{
			HorseComponent horseComponent = this._targetItem.ItemRosterElement.EquipmentElement.Item.HorseComponent;
			HorseComponent horse = this.IsComparing ? this._comparedItem.ItemRosterElement.EquipmentElement.Item.HorseComponent : null;
			MBBindingList<ItemMenuTooltipPropertyVM> targetItemProperties = this.TargetItemProperties;
			string definition = this._typeText.ToString();
			string str = "str_inventory_type_";
			int type = this._targetItem.ItemRosterElement.EquipmentElement.Item.Type;
			this.CreateProperty(targetItemProperties, definition, GameTexts.FindText(str + type.ToString(), null).ToString(), 0, null);
			this.AddHorseItemFlags(this.TargetItemFlagList, this._targetItem.ItemRosterElement.EquipmentElement.Item, horseComponent);
			bool isComparing = this.IsComparing;
			if (isComparing)
			{
				MBBindingList<ItemMenuTooltipPropertyVM> comparedItemProperties = this.ComparedItemProperties;
				string definition2 = " ";
				string str2 = "str_inventory_type_";
				type = this._comparedItem.ItemRosterElement.EquipmentElement.Item.Type;
				this.CreateProperty(comparedItemProperties, definition2, GameTexts.FindText(str2 + type.ToString(), null).ToString(), 0, null);
				this.AddHorseItemFlags(this.ComparedItemFlagList, this._comparedItem.ItemRosterElement.EquipmentElement.Item, horse);
			}
			bool isMountable = this._targetItem.ItemRosterElement.EquipmentElement.Item.IsMountable;
			if (isMountable)
			{
				this.AddIntProperty(this._horseTierText, this._targetItem.ItemRosterElement.EquipmentElement.Item.Tier + 1, (this.IsComparing && this._comparedItem != null) ? new int?(this._comparedItem.ItemRosterElement.EquipmentElement.Item.Tier + 1) : null);
				this.AddIntProperty(this._chargeDamageText, this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedMountCharge(ref EquipmentElement.Invalid), (this.IsComparing && this._comparedItem != null) ? new int?(this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedMountCharge(ref EquipmentElement.Invalid)) : null);
				this.AddIntProperty(this._speedText, this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedMountSpeed(ref EquipmentElement.Invalid), (this.IsComparing && this._comparedItem != null) ? new int?(this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedMountSpeed(ref EquipmentElement.Invalid)) : null);
				this.AddIntProperty(this._maneuverText, this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedMountManeuver(ref EquipmentElement.Invalid), (this.IsComparing && this._comparedItem != null) ? new int?(this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedMountManeuver(ref EquipmentElement.Invalid)) : null);
				this.AddIntProperty(this._hitPointsText, this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedMountHitPoints(), (this.IsComparing && this._comparedItem != null) ? new int?(this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedMountHitPoints()) : null);
				bool flag = this._targetItem.ItemRosterElement.EquipmentElement.Item.HasHorseComponent && this._targetItem.ItemRosterElement.EquipmentElement.Item.HorseComponent.IsMount;
				if (flag)
				{
					this.AddComparableStringProperty(this._horseTypeText, (EquipmentElement x) => x.Item.ItemCategory.GetName().ToString(), (EquipmentElement x) => this.GetHorseCategoryValue(x.Item.ItemCategory));
				}
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0005792C File Offset: 0x00055B2C
		private void AddHorseItemFlags(MBBindingList<ItemFlagVM> list, ItemObject item, HorseComponent horse)
		{
			bool flag = !horse.IsLiveStock;
			if (flag)
			{
				bool flag2 = item.ItemCategory == DefaultItemCategories.PackAnimal;
				if (flag2)
				{
					list.Add(new ItemFlagVM("MountFlagIcons\\weight_carrying_mount", GameTexts.FindText("str_inventory_flag_carrying_mount", null)));
				}
				else
				{
					list.Add(new ItemFlagVM("MountFlagIcons\\speed_mount", GameTexts.FindText("str_inventory_flag_speed_mount", null)));
				}
			}
			bool flag3 = this._inventoryLogic.IsSlaughterable(item);
			if (flag3)
			{
				list.Add(new ItemFlagVM("MountFlagIcons\\slaughterable", GameTexts.FindText("str_inventory_flag_slaughterable", null)));
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x000579C8 File Offset: 0x00055BC8
		private void SetMerchandiseComponentTooltip()
		{
			bool flag = Campaign.Current.GameMode != 1 || this._tradeRumorsBehavior == null;
			if (!flag)
			{
				IEnumerable<TradeRumor> tradeRumors = this._tradeRumorsBehavior.TradeRumors;
				bool flag2 = tradeRumors == null;
				if (!flag2)
				{
					bool flag3 = true;
					IMarketData marketData = this._inventoryLogic.MarketData;
					bool flag4 = marketData == null;
					if (!flag4)
					{
						EntityVM targetItem = this._targetItem;
						EquipmentElement? equipmentElement = (targetItem != null) ? new EquipmentElement?(targetItem.ItemRosterElement.EquipmentElement) : null;
						bool flag5 = equipmentElement == null || equipmentElement.Value.Item == null || equipmentElement.Value.Item.ItemCategory == null;
						if (!flag5)
						{
							foreach (TradeRumor tradeRumor in from x in tradeRumors
							orderby x.SellPrice descending, x.BuyPrice descending
							select x)
							{
								bool flag6 = tradeRumor.ItemCategory == null;
								if (!flag6)
								{
									bool flag7 = false;
									bool flag8 = false;
									bool flag9 = equipmentElement.Value.Item.ItemCategory == tradeRumor.ItemCategory.ItemCategory;
									if (flag9)
									{
										float num = (float)marketData.GetPrice(tradeRumor.ItemCategory, MobileParty.MainParty, true, this._inventoryLogic.OtherParty);
										float num2 = (float)marketData.GetPrice(tradeRumor.ItemCategory, MobileParty.MainParty, false, this._inventoryLogic.OtherParty);
										bool flag10 = num > 0f && (float)tradeRumor.BuyPrice < 0.9f * num;
										if (flag10)
										{
											flag8 = true;
										}
										bool flag11 = num2 > 0f && (float)tradeRumor.SellPrice > 1.1f * num2;
										if (flag11)
										{
											flag7 = true;
										}
										bool flag12 = (Settlement.CurrentSettlement == null || Settlement.CurrentSettlement != tradeRumor.Settlement) && (flag8 || flag7);
										if (flag12)
										{
											bool flag13 = flag3;
											if (flag13)
											{
												this.CreateColoredProperty(this.TargetItemProperties, "", this._tradeRumorsText.ToString(), this.TitleColor, 1, null, 0);
												bool isComparing = this.IsComparing;
												if (isComparing)
												{
													this.CreateProperty(this.ComparedItemProperties, "", "", 0, null);
													this.CreateProperty(this.ComparedItemProperties, "", "", 0, null);
												}
												flag3 = false;
											}
											MBTextManager.SetTextVariable("SETTLEMENT_NAME", tradeRumor.Settlement.Name, false);
											MBTextManager.SetTextVariable("SELL_PRICE", tradeRumor.SellPrice);
											MBTextManager.SetTextVariable("BUY_PRICE", tradeRumor.BuyPrice);
											float num3 = this.CalculateTradeRumorOldnessFactor(tradeRumor);
											Color color;
											color..ctor(this.TitleColor.Red, this.TitleColor.Green, this.TitleColor.Blue, num3);
											TextObject textObject = flag8 ? GameTexts.FindText("str_trade_rumors_text_buy", null) : GameTexts.FindText("str_trade_rumors_text_sell", null);
											this.CreateColoredProperty(this.TargetItemProperties, "", textObject.ToString(), color, 0, null, 0);
											bool isComparing2 = this.IsComparing;
											if (isComparing2)
											{
												this.CreateProperty(this.ComparedItemProperties, "", "", 0, null);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00057D7C File Offset: 0x00055F7C
		private float CalculateTradeRumorOldnessFactor(TradeRumor rumor)
		{
			return MathF.Clamp((float)((int)rumor.RumorEndTime.RemainingDaysFromNow) / 5f, 0.5f, 1f);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00057DB4 File Offset: 0x00055FB4
		private void SetWeaponComponentTooltip(in EquipmentElement targetWeapon, int targetWeaponUsageIndex, EquipmentElement comparedWeapon, int comparedWeaponUsageIndex, bool isInit)
		{
			EquipmentElement equipmentElement = targetWeapon;
			WeaponComponentData weaponWithUsageIndex = equipmentElement.Item.GetWeaponWithUsageIndex(targetWeaponUsageIndex);
			bool flag = this.IsComparing && this._comparedItem != null && comparedWeapon.IsEmpty;
			if (flag)
			{
				this.GetComparedWeapon(weaponWithUsageIndex.WeaponDescriptionId, out comparedWeapon, out comparedWeaponUsageIndex);
			}
			WeaponComponentData weaponComponentData = comparedWeapon.IsEmpty ? null : comparedWeapon.Item.GetWeaponWithUsageIndex(comparedWeaponUsageIndex);
			if (isInit)
			{
				this.AddWeaponItemFlags(this.TargetItemFlagList, weaponWithUsageIndex);
				bool isComparing = this.IsComparing;
				if (isComparing)
				{
					this.AddWeaponItemFlags(this.ComparedItemFlagList, weaponComponentData);
				}
				bool flag2 = targetWeaponUsageIndex == 0;
				if (flag2)
				{
					this.AlternativeUsageIndex = -1;
				}
				equipmentElement = targetWeapon;
				foreach (WeaponComponentData weaponComponentData2 in equipmentElement.Item.Weapons)
				{
					bool flag3 = CampaignUIHelper.IsItemUsageApplicable(weaponComponentData2);
					if (flag3)
					{
						this.AlternativeUsages.Add(new StringItemWithHintVM(GameTexts.FindText("str_weapon_usage", weaponComponentData2.WeaponDescriptionId).ToString(), GameTexts.FindText("str_inventory_alternative_usage_hint", null)));
					}
				}
				this.AlternativeUsageIndex = targetWeaponUsageIndex;
			}
			this.CreateProperty(this.TargetItemProperties, this._classText.ToString(), GameTexts.FindText("str_inventory_weapon", weaponWithUsageIndex.WeaponClass.ToString()).ToString(), 0, null);
			bool flag4 = !comparedWeapon.IsEmpty;
			if (flag4)
			{
				this.CreateProperty(this.ComparedItemProperties, " ", GameTexts.FindText("str_inventory_weapon", weaponWithUsageIndex.WeaponClass.ToString()).ToString(), 0, null);
			}
			else
			{
				bool isComparing2 = this.IsComparing;
				if (isComparing2)
				{
					this.CreateProperty(this.ComparedItemProperties, "", "", 0, null);
				}
			}
			equipmentElement = targetWeapon;
			bool flag5 = equipmentElement.Item.BannerComponent == null;
			if (flag5)
			{
				int value = 0;
				bool flag6 = !comparedWeapon.IsEmpty;
				if (flag6)
				{
					value = comparedWeapon.Item.Tier + 1;
				}
				TextObject weaponTierText = this._weaponTierText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(weaponTierText, equipmentElement.Item.Tier + 1, new int?(value));
			}
			ItemObject.ItemTypeEnum itemTypeFromWeaponClass = WeaponComponentData.GetItemTypeFromWeaponClass(weaponWithUsageIndex.WeaponClass);
			ItemObject.ItemTypeEnum itemTypeEnum = (!comparedWeapon.IsEmpty) ? WeaponComponentData.GetItemTypeFromWeaponClass(weaponWithUsageIndex.WeaponClass) : 0;
			bool flag7 = itemTypeFromWeaponClass == 2 || itemTypeFromWeaponClass == 3 || itemTypeFromWeaponClass == 4 || itemTypeEnum == 2 || itemTypeEnum == 3 || itemTypeEnum == 4;
			if (flag7)
			{
				bool flag8 = weaponWithUsageIndex.SwingDamageType != -1;
				if (flag8)
				{
					TextObject swingSpeedText = this._swingSpeedText;
					equipmentElement = targetWeapon;
					this.AddIntProperty(swingSpeedText, equipmentElement.GetModifiedSwingSpeedForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?(comparedWeapon.GetModifiedSwingSpeedForUsage(comparedWeaponUsageIndex)));
					this.AddSwingDamageProperty(this._swingDamageText, targetWeapon, targetWeaponUsageIndex, comparedWeapon, comparedWeaponUsageIndex);
				}
				bool flag9 = weaponWithUsageIndex.ThrustDamageType != -1;
				if (flag9)
				{
					TextObject thrustSpeedText = this._thrustSpeedText;
					equipmentElement = targetWeapon;
					this.AddIntProperty(thrustSpeedText, equipmentElement.GetModifiedThrustSpeedForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?(comparedWeapon.GetModifiedThrustSpeedForUsage(comparedWeaponUsageIndex)));
					this.AddThrustDamageProperty(this._thrustDamageText, targetWeapon, targetWeaponUsageIndex, comparedWeapon, comparedWeaponUsageIndex);
				}
				this.AddIntProperty(this._lengthText, weaponWithUsageIndex.WeaponLength, (weaponComponentData != null) ? new int?(weaponComponentData.WeaponLength) : null);
				TextObject handlingText = this._handlingText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(handlingText, equipmentElement.GetModifiedHandlingForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?(comparedWeapon.GetModifiedHandlingForUsage(comparedWeaponUsageIndex)));
			}
			bool flag10 = itemTypeFromWeaponClass == 10 || itemTypeEnum == 10;
			if (flag10)
			{
				this.AddIntProperty(this._weaponLengthText, weaponWithUsageIndex.WeaponLength, (weaponComponentData != null) ? new int?(weaponComponentData.WeaponLength) : null);
				this.AddMissileDamageProperty(this._damageText, targetWeapon, targetWeaponUsageIndex, comparedWeapon, comparedWeaponUsageIndex);
				TextObject missileSpeedText = this._missileSpeedText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(missileSpeedText, equipmentElement.GetModifiedMissileSpeedForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?(comparedWeapon.GetModifiedMissileSpeedForUsage(comparedWeaponUsageIndex)));
				this.AddIntProperty(this._accuracyText, weaponWithUsageIndex.Accuracy, (weaponComponentData != null) ? new int?(weaponComponentData.Accuracy) : null);
				TextObject stackAmountText = this._stackAmountText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(stackAmountText, (int)equipmentElement.GetModifiedStackCountForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?((int)comparedWeapon.GetModifiedStackCountForUsage(comparedWeaponUsageIndex)));
			}
			bool flag11 = itemTypeFromWeaponClass == 7 || itemTypeEnum == 7;
			if (flag11)
			{
				TextObject speedText = this._speedText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(speedText, equipmentElement.GetModifiedSwingSpeedForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?(comparedWeapon.GetModifiedSwingSpeedForUsage(comparedWeaponUsageIndex)));
				TextObject hitPointsText = this._hitPointsText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(hitPointsText, (int)equipmentElement.GetModifiedMaximumHitPointsForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?((int)comparedWeapon.GetModifiedMaximumHitPointsForUsage(comparedWeaponUsageIndex)));
			}
			bool flag12 = itemTypeFromWeaponClass == 8 || itemTypeFromWeaponClass == 9 || itemTypeEnum == 8 || itemTypeEnum == 9;
			if (flag12)
			{
				TextObject speedText2 = this._speedText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(speedText2, equipmentElement.GetModifiedSwingSpeedForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?(comparedWeapon.GetModifiedSwingSpeedForUsage(comparedWeaponUsageIndex)));
				this.AddThrustDamageProperty(this._damageText, targetWeapon, targetWeaponUsageIndex, comparedWeapon, comparedWeaponUsageIndex);
				this.AddIntProperty(this._accuracyText, weaponWithUsageIndex.Accuracy, (weaponComponentData != null) ? new int?(weaponComponentData.Accuracy) : null);
				TextObject missileSpeedText2 = this._missileSpeedText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(missileSpeedText2, equipmentElement.GetModifiedMissileSpeedForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?(comparedWeapon.GetModifiedMissileSpeedForUsage(comparedWeaponUsageIndex)));
				bool flag13 = itemTypeFromWeaponClass == 9 || itemTypeEnum == 9;
				if (flag13)
				{
					TextObject ammoLimitText = this._ammoLimitText;
					int maxDataValue = (int)weaponWithUsageIndex.MaxDataValue;
					short? num = (weaponComponentData != null) ? new short?(weaponComponentData.MaxDataValue) : null;
					this.AddIntProperty(ammoLimitText, maxDataValue, (num != null) ? new int?((int)num.GetValueOrDefault()) : null);
				}
			}
			bool flag14 = weaponWithUsageIndex.IsAmmo || (weaponComponentData != null && weaponComponentData.IsAmmo);
			if (flag14)
			{
				bool flag15 = (itemTypeFromWeaponClass != 5 && itemTypeFromWeaponClass != 6) || (weaponComponentData != null && itemTypeEnum != 5 && itemTypeEnum != 6);
				if (flag15)
				{
					this.AddIntProperty(this._accuracyText, weaponWithUsageIndex.Accuracy, (weaponComponentData != null) ? new int?(weaponComponentData.Accuracy) : null);
				}
				this.AddThrustDamageProperty(this._damageText, targetWeapon, targetWeaponUsageIndex, comparedWeapon, comparedWeaponUsageIndex);
				TextObject stackAmountText2 = this._stackAmountText;
				equipmentElement = targetWeapon;
				this.AddIntProperty(stackAmountText2, (int)equipmentElement.GetModifiedStackCountForUsage(targetWeaponUsageIndex), comparedWeapon.IsEmpty ? null : new int?((int)comparedWeapon.GetModifiedStackCountForUsage(comparedWeaponUsageIndex)));
			}
			equipmentElement = targetWeapon;
			ItemObject item = equipmentElement.Item;
			bool flag16 = item == null || !item.HasBannerComponent;
			if (flag16)
			{
				ItemObject item2 = comparedWeapon.Item;
				bool flag17 = item2 == null || !item2.HasBannerComponent;
				if (flag17)
				{
					goto IL_833;
				}
			}
			Func<EquipmentElement, string> valueAsStringFunc = delegate(EquipmentElement x)
			{
				ItemObject item3 = x.Item;
				bool flag18 = item3 == null;
				bool flag19;
				if (flag18)
				{
					flag19 = false;
				}
				else
				{
					BannerComponent bannerComponent = item3.BannerComponent;
					flag19 = (((bannerComponent != null) ? bannerComponent.BannerEffect : null) != null);
				}
				bool flag20 = flag19;
				string result;
				if (flag20)
				{
					GameTexts.SetVariable("RANK", x.Item.BannerComponent.BannerEffect.Name);
					GameTexts.SetVariable("NUMBER", x.Item.BannerComponent.GetBannerEffectBonus().ToString());
					result = GameTexts.FindText("str_RANK_with_NUM_between_parenthesis", null).ToString();
				}
				else
				{
					result = this._noneText.ToString();
				}
				return result;
			};
			this.AddComparableStringProperty(this._bannerEffectText, valueAsStringFunc, (EquipmentElement x) => 0);
			IL_833:
			this.AddDonationXpTooltip();
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0005860C File Offset: 0x0005680C
		private void AddIntProperty(TextObject description, int targetValue, int? comparedValue)
		{
			string value = targetValue.ToString();
			bool flag = this.IsComparing && comparedValue != null;
			if (flag)
			{
				string value2 = comparedValue.Value.ToString();
				int result = this.CompareValues(targetValue, comparedValue.Value);
				this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(result, false), 0, null, 0);
				this.CreateColoredProperty(this.ComparedItemProperties, " ", value2, this.GetColorFromComparison(result, true), 0, null, 0);
			}
			else
			{
				this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(0, false), 0, null, 0);
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x000586B8 File Offset: 0x000568B8
		private void AddFloatProperty(TextObject description, Func<EquipmentElement, float> func, bool reversedCompare = false)
		{
			float targetValue = func(this._targetItem.ItemRosterElement.EquipmentElement);
			float? comparedValue = null;
			bool flag = this.IsComparing && this._comparedItem != null;
			if (flag)
			{
				comparedValue = new float?(func(this._comparedItem.ItemRosterElement.EquipmentElement));
			}
			this.AddFloatProperty(description, targetValue, comparedValue, reversedCompare);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00058728 File Offset: 0x00056928
		private void AddFloatProperty(TextObject description, float targetValue, float? comparedValue, bool reversedCompare = false)
		{
			string value = targetValue.ToString("0.0");
			bool flag = this.IsComparing && comparedValue != null;
			if (flag)
			{
				string value2 = comparedValue.Value.ToString("0.0");
				int num = this.CompareValues(targetValue, comparedValue.Value);
				if (reversedCompare)
				{
					num *= -1;
				}
				this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(num, false), 0, null, 0);
				this.CreateColoredProperty(this.ComparedItemProperties, " ", value2, this.GetColorFromComparison(num, true), 0, null, 0);
			}
			else
			{
				this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(0, false), 0, null, 0);
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x000587EC File Offset: 0x000569EC
		private void AddComparableStringProperty(TextObject description, Func<EquipmentElement, string> valueAsStringFunc, Func<EquipmentElement, int> valueAsIntFunc)
		{
			string value = valueAsStringFunc(this._targetItem.ItemRosterElement.EquipmentElement);
			int currentValue = valueAsIntFunc(this._targetItem.ItemRosterElement.EquipmentElement);
			bool flag = this.IsComparing && this._comparedItem != null;
			if (flag)
			{
				int comparedValue = valueAsIntFunc(this._comparedItem.ItemRosterElement.EquipmentElement);
				int result = this.CompareValues(currentValue, comparedValue);
				this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(result, false), 0, null, 0);
				this.CreateColoredProperty(this.ComparedItemProperties, " ", valueAsStringFunc(this._comparedItem.ItemRosterElement.EquipmentElement), this.GetColorFromComparison(result, true), 0, null, 0);
			}
			else
			{
				this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(0, false), 0, null, 0);
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000588D8 File Offset: 0x00056AD8
		private void AddSwingDamageProperty(TextObject description, in EquipmentElement targetWeapon, int targetWeaponUsageIndex, in EquipmentElement comparedWeapon, int comparedWeaponUsageIndex)
		{
			EquipmentElement equipmentElement = targetWeapon;
			int modifiedSwingDamageForUsage = equipmentElement.GetModifiedSwingDamageForUsage(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			WeaponComponentData weaponWithUsageIndex = equipmentElement.Item.GetWeaponWithUsageIndex(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			string value = ItemHelper.GetSwingDamageText(weaponWithUsageIndex, equipmentElement.ItemModifier).ToString();
			bool isComparing = this.IsComparing;
			if (isComparing)
			{
				equipmentElement = comparedWeapon;
				bool flag = !equipmentElement.IsEmpty;
				if (flag)
				{
					equipmentElement = comparedWeapon;
					int modifiedSwingDamageForUsage2 = equipmentElement.GetModifiedSwingDamageForUsage(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					WeaponComponentData weaponWithUsageIndex2 = equipmentElement.Item.GetWeaponWithUsageIndex(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					string value2 = ItemHelper.GetSwingDamageText(weaponWithUsageIndex2, equipmentElement.ItemModifier).ToString();
					int result = this.CompareValues(modifiedSwingDamageForUsage, modifiedSwingDamageForUsage2);
					this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(result, false), 0, null, 0);
					this.CreateColoredProperty(this.ComparedItemProperties, " ", value2, this.GetColorFromComparison(result, true), 0, null, 0);
					return;
				}
			}
			this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(0, true), 0, null, 0);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00058A08 File Offset: 0x00056C08
		private void AddMissileDamageProperty(TextObject description, in EquipmentElement targetWeapon, int targetWeaponUsageIndex, in EquipmentElement comparedWeapon, int comparedWeaponUsageIndex)
		{
			EquipmentElement equipmentElement = targetWeapon;
			int modifiedMissileDamageForUsage = equipmentElement.GetModifiedMissileDamageForUsage(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			WeaponComponentData weaponWithUsageIndex = equipmentElement.Item.GetWeaponWithUsageIndex(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			string value = ItemHelper.GetMissileDamageText(weaponWithUsageIndex, equipmentElement.ItemModifier).ToString();
			bool isComparing = this.IsComparing;
			if (isComparing)
			{
				equipmentElement = comparedWeapon;
				bool flag = !equipmentElement.IsEmpty;
				if (flag)
				{
					equipmentElement = comparedWeapon;
					int modifiedMissileDamageForUsage2 = equipmentElement.GetModifiedMissileDamageForUsage(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					WeaponComponentData weaponWithUsageIndex2 = equipmentElement.Item.GetWeaponWithUsageIndex(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					string value2 = ItemHelper.GetMissileDamageText(weaponWithUsageIndex2, equipmentElement.ItemModifier).ToString();
					int result = this.CompareValues(modifiedMissileDamageForUsage, modifiedMissileDamageForUsage2);
					this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(result, false), 0, null, 0);
					this.CreateColoredProperty(this.ComparedItemProperties, " ", value2, this.GetColorFromComparison(result, true), 0, null, 0);
					return;
				}
			}
			this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(0, true), 0, null, 0);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00058B38 File Offset: 0x00056D38
		private void AddThrustDamageProperty(TextObject description, in EquipmentElement targetWeapon, int targetWeaponUsageIndex, in EquipmentElement comparedWeapon, int comparedWeaponUsageIndex)
		{
			EquipmentElement equipmentElement = targetWeapon;
			int modifiedThrustDamageForUsage = equipmentElement.GetModifiedThrustDamageForUsage(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			WeaponComponentData weaponWithUsageIndex = equipmentElement.Item.GetWeaponWithUsageIndex(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			string value = ItemHelper.GetThrustDamageText(weaponWithUsageIndex, equipmentElement.ItemModifier).ToString();
			bool isComparing = this.IsComparing;
			if (isComparing)
			{
				equipmentElement = comparedWeapon;
				bool flag = !equipmentElement.IsEmpty;
				if (flag)
				{
					equipmentElement = comparedWeapon;
					int modifiedThrustDamageForUsage2 = equipmentElement.GetModifiedThrustDamageForUsage(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					WeaponComponentData weaponWithUsageIndex2 = equipmentElement.Item.GetWeaponWithUsageIndex(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					string value2 = ItemHelper.GetThrustDamageText(weaponWithUsageIndex2, equipmentElement.ItemModifier).ToString();
					int result = this.CompareValues(modifiedThrustDamageForUsage, modifiedThrustDamageForUsage2);
					this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(result, false), 0, null, 0);
					this.CreateColoredProperty(this.ComparedItemProperties, " ", value2, this.GetColorFromComparison(result, true), 0, null, 0);
					return;
				}
			}
			this.CreateColoredProperty(this.TargetItemProperties, description.ToString(), value, this.GetColorFromComparison(0, true), 0, null, 0);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00058C68 File Offset: 0x00056E68
		private void SetArmorComponentTooltip()
		{
			int value = 0;
			bool flag = this._comparedItem != null && this._comparedItem.ItemRosterElement.EquipmentElement.Item != null;
			if (flag)
			{
				value = this._comparedItem.ItemRosterElement.EquipmentElement.Item.Tier + 1;
			}
			this.AddIntProperty(this._armorTierText, this._targetItem.ItemRosterElement.EquipmentElement.Item.Tier + 1, new int?(value));
			MBBindingList<ItemMenuTooltipPropertyVM> targetItemProperties = this.TargetItemProperties;
			string definition = this._typeText.ToString();
			string str = "str_inventory_type_";
			int type = this._targetItem.ItemRosterElement.EquipmentElement.Item.Type;
			this.CreateProperty(targetItemProperties, definition, GameTexts.FindText(str + type.ToString(), null).ToString(), 0, null);
			bool isComparing = this.IsComparing;
			if (isComparing)
			{
				MBBindingList<ItemMenuTooltipPropertyVM> comparedItemProperties = this.ComparedItemProperties;
				string definition2 = " ";
				string str2 = "str_inventory_type_";
				type = this._targetItem.ItemRosterElement.EquipmentElement.Item.Type;
				this.CreateProperty(comparedItemProperties, definition2, GameTexts.FindText(str2 + type.ToString(), null).ToString(), 0, null);
			}
			ArmorComponent armorComponent = this._targetItem.ItemRosterElement.EquipmentElement.Item.ArmorComponent;
			ArmorComponent armorComponent2 = this.IsComparing ? this._comparedItem.ItemRosterElement.EquipmentElement.Item.ArmorComponent : null;
			bool flag2 = armorComponent.HeadArmor != 0 || (this.IsComparing && armorComponent2.HeadArmor != 0);
			if (flag2)
			{
				int result = this.IsComparing ? this.CompareValues(this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedHeadArmor(), this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedHeadArmor()) : 0;
				this.CreateColoredProperty(this.TargetItemProperties, this._headArmorText.ToString(), this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedHeadArmor().ToString(), this.GetColorFromComparison(result, false), 0, null, 0);
				bool isComparing2 = this.IsComparing;
				if (isComparing2)
				{
					this.CreateColoredProperty(this.ComparedItemProperties, " ", this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedHeadArmor().ToString(), this.GetColorFromComparison(result, true), 0, null, 0);
				}
			}
			bool flag3 = armorComponent.BodyArmor != 0 || (this.IsComparing && this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedBodyArmor() != 0);
			if (flag3)
			{
				bool flag4 = this._targetItem.ItemType == 11;
				if (flag4)
				{
					int result2 = this.IsComparing ? this.CompareValues(this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedMountBodyArmor(), this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedMountBodyArmor()) : 0;
					this.CreateColoredProperty(this.TargetItemProperties, this._horseArmorText.ToString(), this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedMountBodyArmor().ToString(), this.GetColorFromComparison(result2, false), 0, null, 0);
					bool isComparing3 = this.IsComparing;
					if (isComparing3)
					{
						this.CreateColoredProperty(this.ComparedItemProperties, " ", this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedMountBodyArmor().ToString(), this.GetColorFromComparison(result2, true), 0, null, 0);
					}
				}
				else
				{
					int result3 = this.IsComparing ? this.CompareValues(this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedBodyArmor(), this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedBodyArmor()) : 0;
					this.CreateColoredProperty(this.TargetItemProperties, this._bodyArmorText.ToString(), this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedBodyArmor().ToString(), this.GetColorFromComparison(result3, false), 0, null, 0);
					bool isComparing4 = this.IsComparing;
					if (isComparing4)
					{
						this.CreateColoredProperty(this.ComparedItemProperties, " ", this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedBodyArmor().ToString(), this.GetColorFromComparison(result3, true), 0, null, 0);
					}
				}
			}
			bool flag5 = this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedLegArmor() != 0 || (this.IsComparing && this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedLegArmor() != 0);
			if (flag5)
			{
				int result4 = this.IsComparing ? this.CompareValues(this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedLegArmor(), this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedLegArmor()) : 0;
				this.CreateColoredProperty(this.TargetItemProperties, this._legArmorText.ToString(), this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedLegArmor().ToString(), this.GetColorFromComparison(result4, false), 0, null, 0);
				bool isComparing5 = this.IsComparing;
				if (isComparing5)
				{
					this.CreateColoredProperty(this.ComparedItemProperties, " ", this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedLegArmor().ToString(), this.GetColorFromComparison(result4, true), 0, null, 0);
				}
			}
			bool flag6 = this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedArmArmor() != 0 || (this.IsComparing && this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedArmArmor() != 0);
			if (flag6)
			{
				int result5 = this.IsComparing ? this.CompareValues(this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedArmArmor(), this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedArmArmor()) : 0;
				this.CreateColoredProperty(this.TargetItemProperties, this._armArmorText.ToString(), this._targetItem.ItemRosterElement.EquipmentElement.GetModifiedArmArmor().ToString(), this.GetColorFromComparison(result5, false), 0, null, 0);
				bool isComparing6 = this.IsComparing;
				if (isComparing6)
				{
					this.CreateColoredProperty(this.ComparedItemProperties, " ", this._comparedItem.ItemRosterElement.EquipmentElement.GetModifiedArmArmor().ToString(), this.GetColorFromComparison(result5, true), 0, null, 0);
				}
			}
			this.AddDonationXpTooltip();
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00059364 File Offset: 0x00057564
		private void AddDonationXpTooltip()
		{
			ItemDiscardModel itemDiscardModel = Campaign.Current.Models.ItemDiscardModel;
			int xpBonusForDiscardingItem = itemDiscardModel.GetXpBonusForDiscardingItem(this._targetItem.ItemRosterElement.EquipmentElement.Item, 1);
			int num = this.IsComparing ? itemDiscardModel.GetXpBonusForDiscardingItem(this._comparedItem.ItemRosterElement.EquipmentElement.Item, 1) : 0;
			bool flag = xpBonusForDiscardingItem > 0 || (this.IsComparing && num > 0);
			if (flag)
			{
				MeritTradeLogic inventoryLogic = this._inventoryLogic;
				bool flag2 = inventoryLogic != null && inventoryLogic.IsDiscardDonating;
				if (flag2)
				{
					MBTextManager.SetTextVariable("LEFT", GameTexts.FindText("str_inventory_donation_item_hint", null).ToString(), false);
					int result = this.IsComparing ? this.CompareValues(xpBonusForDiscardingItem, num) : 0;
					this.CreateColoredProperty(this.TargetItemProperties, GameTexts.FindText("str_LEFT_colon", null).ToString(), xpBonusForDiscardingItem.ToString(), this.GetColorFromComparison(result, false), 0, null, 0);
					bool isComparing = this.IsComparing;
					if (isComparing)
					{
						this.CreateColoredProperty(this.ComparedItemProperties, " ", num.ToString(), this.GetColorFromComparison(result, true), 0, null, 0);
					}
				}
			}
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x000594A4 File Offset: 0x000576A4
		private Color GetColorFromComparison(int result, bool isCompared)
		{
			bool flag = result != -1;
			Color result2;
			if (flag)
			{
				bool flag2 = result != 1;
				if (flag2)
				{
					result2 = Colors.Black;
				}
				else
				{
					bool flag3 = !isCompared;
					if (flag3)
					{
						result2 = UIColors.PositiveIndicator;
					}
					else
					{
						result2 = UIColors.NegativeIndicator;
					}
				}
			}
			else
			{
				bool flag4 = !isCompared;
				if (flag4)
				{
					result2 = UIColors.NegativeIndicator;
				}
				else
				{
					result2 = UIColors.PositiveIndicator;
				}
			}
			return result2;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00059508 File Offset: 0x00057708
		private int GetHorseCategoryValue(ItemCategory itemCategory)
		{
			bool flag = itemCategory == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				bool isAnimal = itemCategory.IsAnimal;
				if (isAnimal)
				{
					bool flag2 = itemCategory == DefaultItemCategories.PackAnimal;
					if (flag2)
					{
						return 1;
					}
					bool flag3 = itemCategory == DefaultItemCategories.Horse;
					if (flag3)
					{
						return 2;
					}
					bool flag4 = itemCategory == DefaultItemCategories.WarHorse;
					if (flag4)
					{
						return 3;
					}
					bool flag5 = itemCategory == DefaultItemCategories.NobleHorse;
					if (flag5)
					{
						return 4;
					}
				}
				result = 0;
			}
			return result;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00059580 File Offset: 0x00057780
		private ItemMenuTooltipPropertyVM CreateProperty(MBBindingList<ItemMenuTooltipPropertyVM> targetList, string definition, string value, int textHeight = 0, HintViewModel hint = null)
		{
			ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM = new ItemMenuTooltipPropertyVM(definition, value, textHeight, false, hint);
			targetList.Add(itemMenuTooltipPropertyVM);
			return itemMenuTooltipPropertyVM;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x000595A8 File Offset: 0x000577A8
		private ItemMenuTooltipPropertyVM CreateColoredProperty(MBBindingList<ItemMenuTooltipPropertyVM> targetList, string definition, string value, Color color, int textHeight = 0, HintViewModel hint = null, TooltipProperty.TooltipPropertyFlags propertyFlags = 0)
		{
			bool flag = color == Colors.Black;
			ItemMenuTooltipPropertyVM result;
			if (flag)
			{
				this.CreateProperty(targetList, definition, value, textHeight, hint);
				result = null;
			}
			else
			{
				ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM = new ItemMenuTooltipPropertyVM(definition, value, textHeight, color, false, hint, propertyFlags);
				targetList.Add(itemMenuTooltipPropertyVM);
				result = itemMenuTooltipPropertyVM;
			}
			return result;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x000595F8 File Offset: 0x000577F8
		public void SetTransactionCost(int getItemTotalPrice, int maxIndividualPrice)
		{
			this.TransactionTotalCost = getItemTotalPrice;
			bool flag = this._targetItem.ItemCost == maxIndividualPrice;
			if (flag)
			{
				this._costProperty.ValueLabel = this._targetItem.ItemCost.ToString() + this.GoldIcon;
			}
			else
			{
				bool flag2 = this._targetItem.ItemCost < maxIndividualPrice;
				if (flag2)
				{
					this._costProperty.ValueLabel = string.Concat(new object[]
					{
						this._targetItem.ItemCost,
						" - ",
						maxIndividualPrice,
						this.GoldIcon
					});
				}
				else
				{
					this._costProperty.ValueLabel = string.Concat(new object[]
					{
						maxIndividualPrice,
						" - ",
						this._targetItem.ItemCost,
						this.GoldIcon
					});
				}
			}
		}

		// Token: 0x040003F9 RID: 1017
		private readonly TextObject _swingDamageText = GameTexts.FindText("str_swing_damage", null);

		// Token: 0x040003FA RID: 1018
		private readonly TextObject _swingSpeedText = new TextObject("{=345a87fcc69f626ae3916939ef2fc135}Swing Speed: ", null);

		// Token: 0x040003FB RID: 1019
		private readonly TextObject _weaponTierText = new TextObject("{=weaponTier}Weapon Tier: ", null);

		// Token: 0x040003FC RID: 1020
		private readonly TextObject _armorTierText = new TextObject("{=armorTier}Armor Tier: ", null);

		// Token: 0x040003FD RID: 1021
		private readonly TextObject _horseTierText = new TextObject("{=mountTier}Mount Tier: ", null);

		// Token: 0x040003FE RID: 1022
		private readonly TextObject _horseTypeText = new TextObject("{=9sxECG6e}Mount Type: ", null);

		// Token: 0x040003FF RID: 1023
		private readonly TextObject _chargeDamageText = new TextObject("{=c7638a0869219ae845de0f660fd57a9d}Charge Damage: ", null);

		// Token: 0x04000400 RID: 1024
		private readonly TextObject _hitPointsText = GameTexts.FindText("str_hit_points", null);

		// Token: 0x04000401 RID: 1025
		private readonly TextObject _speedText = new TextObject("{=74dc1908cb0b990e80fb977b5a0ef10d}Speed: ", null);

		// Token: 0x04000402 RID: 1026
		private readonly TextObject _maneuverText = new TextObject("{=3025020b83b218707499f0de3135ed0a}Maneuver: ", null);

		// Token: 0x04000403 RID: 1027
		private readonly TextObject _thrustSpeedText = GameTexts.FindText("str_thrust_speed", null);

		// Token: 0x04000404 RID: 1028
		private readonly TextObject _thrustDamageText = GameTexts.FindText("str_thrust_damage", null);

		// Token: 0x04000405 RID: 1029
		private readonly TextObject _lengthText = new TextObject("{=c6e4c8588ca9e42f6e1b47b11f0f367b}Length: ", null);

		// Token: 0x04000406 RID: 1030
		private readonly TextObject _weightText = GameTexts.FindText("str_weight_text", null);

		// Token: 0x04000407 RID: 1031
		private readonly TextObject _handlingText = new TextObject("{=ca8b1e8956057b831dfc665f54bae4b0}Handling: ", null);

		// Token: 0x04000408 RID: 1032
		private readonly TextObject _weaponLengthText = new TextObject("{=5fa36d2798479803b4518a64beb4d732}Weapon Length: ", null);

		// Token: 0x04000409 RID: 1033
		private readonly TextObject _damageText = new TextObject("{=c9c5dfed2ca6bcb7a73d905004c97b23}Damage: ", null);

		// Token: 0x0400040A RID: 1034
		private readonly TextObject _missileSpeedText = GameTexts.FindText("str_missile_speed", null);

		// Token: 0x0400040B RID: 1035
		private readonly TextObject _accuracyText = new TextObject("{=5dec16fa0be433ade3c4cb0074ef366d}Accuracy: ", null);

		// Token: 0x0400040C RID: 1036
		private readonly TextObject _stackAmountText = new TextObject("{=05fdfc6e238429753ef282f2ce97c1f8}Stack Amount: ", null);

		// Token: 0x0400040D RID: 1037
		private readonly TextObject _ammoLimitText = new TextObject("{=6adabc1f82216992571c3e22abc164d7}Ammo Limit: ", null);

		// Token: 0x0400040E RID: 1038
		private readonly TextObject _requiresText = new TextObject("{=154a34f8caccfc833238cc89d38861e8}Requires: ", null);

		// Token: 0x0400040F RID: 1039
		private readonly TextObject _foodText = new TextObject("{=qSi4DlT4}Food", null);

		// Token: 0x04000410 RID: 1040
		private readonly TextObject _partyMoraleText = new TextObject("{=a241aacb1780599430c79fd9f667b67f}Party Morale: ", null);

		// Token: 0x04000411 RID: 1041
		private readonly TextObject _typeText = new TextObject("{=08abd5af7774d311cadc3ed900b47754}Type: ", null);

		// Token: 0x04000412 RID: 1042
		private readonly TextObject _tradeRumorsText = new TextObject("{=f2971dc587a9777223ad2d7be236fb05}Trade Rumors", null);

		// Token: 0x04000413 RID: 1043
		private readonly TextObject _classText = new TextObject("{=8cad4a279770f269c4bb0dc7a357ee1e}Class: ", null);

		// Token: 0x04000414 RID: 1044
		private readonly TextObject _headArmorText = GameTexts.FindText("str_head_armor", null);

		// Token: 0x04000415 RID: 1045
		private readonly TextObject _horseArmorText = new TextObject("{=305cf7f98458b22e9af72b60a131714f}Horse Armor: ", null);

		// Token: 0x04000416 RID: 1046
		private readonly TextObject _bodyArmorText = GameTexts.FindText("str_body_armor", null);

		// Token: 0x04000417 RID: 1047
		private readonly TextObject _legArmorText = GameTexts.FindText("str_leg_armor", null);

		// Token: 0x04000418 RID: 1048
		private readonly TextObject _armArmorText = new TextObject("{=cf61cce254c7dca65be9bebac7fb9bf5}Arm Armor: ", null);

		// Token: 0x04000419 RID: 1049
		private readonly TextObject _bannerEffectText = new TextObject("{=DbXZjPdf}Banner Effect: ", null);

		// Token: 0x0400041A RID: 1050
		private readonly TextObject _noneText = new TextObject("{=koX9okuG}None", null);

		// Token: 0x0400041B RID: 1051
		private readonly string GoldIcon = "<img src=\"General\\Icons\\Coin@2x\" extend=\"8\"/>";

		// Token: 0x0400041C RID: 1052
		private readonly Color ConsumableColor = Color.FromUint(4290873921U);

		// Token: 0x0400041D RID: 1053
		private readonly Color TitleColor = Color.FromUint(4293446041U);

		// Token: 0x0400041E RID: 1054
		private TooltipProperty _costProperty;

		// Token: 0x0400041F RID: 1055
		private MeritTradeLogic _inventoryLogic;

		// Token: 0x04000420 RID: 1056
		private Action<EntityVM, int> _resetComparedItems;

		// Token: 0x04000421 RID: 1057
		private readonly Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> _getItemUsageSetFlags;

		// Token: 0x04000422 RID: 1058
		private readonly Func<EquipmentIndex, SGEntityVM> _getEquipmentAtIndex;

		// Token: 0x04000423 RID: 1059
		private bool _isComparing;

		// Token: 0x04000424 RID: 1060
		private bool _isPlayerItem;

		// Token: 0x04000425 RID: 1061
		private ImageIdentifierVM _imageIdentifier;

		// Token: 0x04000426 RID: 1062
		private ImageIdentifierVM _comparedImageIdentifier;

		// Token: 0x04000427 RID: 1063
		private string _itemName;

		// Token: 0x04000428 RID: 1064
		private string _comparedItemName;

		// Token: 0x04000429 RID: 1065
		private MBBindingList<ItemMenuTooltipPropertyVM> _comparedItemProperties;

		// Token: 0x0400042A RID: 1066
		private MBBindingList<ItemMenuTooltipPropertyVM> _targetItemProperties;

		// Token: 0x0400042B RID: 1067
		private bool _isInitializationOver;

		// Token: 0x0400042C RID: 1068
		private int _transactionTotalCost = -1;

		// Token: 0x0400042D RID: 1069
		private MBBindingList<ItemFlagVM> _targetItemFlagList;

		// Token: 0x0400042E RID: 1070
		private MBBindingList<ItemFlagVM> _comparedItemFlagList;

		// Token: 0x0400042F RID: 1071
		private int _alternativeUsageIndex;

		// Token: 0x04000430 RID: 1072
		private MBBindingList<StringItemWithHintVM> _alternativeUsages;

		// Token: 0x04000431 RID: 1073
		private ITradeRumorCampaignBehavior _tradeRumorsBehavior;

		// Token: 0x04000432 RID: 1074
		private EntityVM _targetItem;

		// Token: 0x04000433 RID: 1075
		private EntityVM _comparedItem;

		// Token: 0x04000434 RID: 1076
		private BasicCharacterObject _character;
	}
}
