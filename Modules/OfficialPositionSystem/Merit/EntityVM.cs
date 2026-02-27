using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x0200014F RID: 335
	public class EntityVM : ViewModel
	{
		// Token: 0x060008AC RID: 2220 RVA: 0x0005A1F4 File Offset: 0x000583F4
		public EntityVM()
		{
			this.RefreshValues();
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0005A213 File Offset: 0x00058413
		public override void RefreshValues()
		{
			base.RefreshValues();
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0005A220 File Offset: 0x00058420
		[DataSourceProperty]
		public EquipmentIndex ItemType
		{
			get
			{
				bool flag = this._itemType == -1;
				EquipmentIndex result;
				if (flag)
				{
					result = this.GetItemTypeWithItemObject();
				}
				else
				{
					result = this._itemType;
				}
				return result;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0005A250 File Offset: 0x00058450
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x0005A268 File Offset: 0x00058468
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

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0005A29C File Offset: 0x0005849C
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x0005A2B4 File Offset: 0x000584B4
		[DataSourceProperty]
		public string StringId
		{
			get
			{
				return this._stringId;
			}
			set
			{
				bool flag = value != this._stringId;
				if (flag)
				{
					this._stringId = value;
					base.OnPropertyChangedWithValue<string>(value, "StringId");
				}
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0005A2E8 File Offset: 0x000584E8
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0005A300 File Offset: 0x00058500
		[DataSourceProperty]
		public string ItemDescription
		{
			get
			{
				return this._itemDescription;
			}
			set
			{
				bool flag = value != this._itemDescription;
				if (flag)
				{
					this._itemDescription = value;
					base.OnPropertyChangedWithValue<string>(value, "ItemDescription");
				}
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0005A334 File Offset: 0x00058534
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0005A34C File Offset: 0x0005854C
		[DataSourceProperty]
		public bool IsFiltered
		{
			get
			{
				return this._isFiltered;
			}
			set
			{
				bool flag = value != this._isFiltered;
				if (flag)
				{
					this._isFiltered = value;
					base.OnPropertyChangedWithValue(value, "IsFiltered");
				}
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x0005A380 File Offset: 0x00058580
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x0005A398 File Offset: 0x00058598
		[DataSourceProperty]
		public int ItemCost
		{
			get
			{
				return this._itemCost;
			}
			set
			{
				bool flag = value != this._itemCost;
				if (flag)
				{
					this._itemCost = value;
					base.OnPropertyChangedWithValue(value, "ItemCost");
				}
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0005A3CC File Offset: 0x000585CC
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x0005A3E4 File Offset: 0x000585E4
		[DataSourceProperty]
		public int TypeId
		{
			get
			{
				return this._typeId;
			}
			set
			{
				bool flag = value != this._typeId;
				if (flag)
				{
					this._typeId = value;
					base.OnPropertyChangedWithValue(value, "TypeId");
				}
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0005A418 File Offset: 0x00058618
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x0005A430 File Offset: 0x00058630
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

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0005A464 File Offset: 0x00058664
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0005A47C File Offset: 0x0005867C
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0005A4B0 File Offset: 0x000586B0
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0005A4C8 File Offset: 0x000586C8
		[DataSourceProperty]
		public BasicTooltipViewModel SlaughterHint
		{
			get
			{
				return this._slaughterHint;
			}
			set
			{
				bool flag = value != this._slaughterHint;
				if (flag)
				{
					this._slaughterHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "SlaughterHint");
				}
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0005A4FC File Offset: 0x000586FC
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0005A514 File Offset: 0x00058714
		[DataSourceProperty]
		public BasicTooltipViewModel DonateHint
		{
			get
			{
				return this._donateHint;
			}
			set
			{
				bool flag = value != this._donateHint;
				if (flag)
				{
					this._donateHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "DonateHint");
				}
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0005A548 File Offset: 0x00058748
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x0005A560 File Offset: 0x00058760
		[DataSourceProperty]
		public BasicTooltipViewModel BuyAndEquipHint
		{
			get
			{
				return this._buyAndEquip;
			}
			set
			{
				bool flag = value != this._buyAndEquip;
				if (flag)
				{
					this._buyAndEquip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "BuyAndEquipHint");
				}
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0005A594 File Offset: 0x00058794
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x0005A5AC File Offset: 0x000587AC
		[DataSourceProperty]
		public BasicTooltipViewModel SellHint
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
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "SellHint");
				}
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0005A5E0 File Offset: 0x000587E0
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x0005A5F8 File Offset: 0x000587F8
		[DataSourceProperty]
		public BasicTooltipViewModel BuyHint
		{
			get
			{
				return this._buyHint;
			}
			set
			{
				bool flag = value != this._buyHint;
				if (flag)
				{
					this._buyHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "BuyHint");
				}
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0005A62C File Offset: 0x0005882C
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x0005A644 File Offset: 0x00058844
		[DataSourceProperty]
		public HintViewModel LockHint
		{
			get
			{
				return this._lockHint;
			}
			set
			{
				bool flag = value != this._lockHint;
				if (flag)
				{
					this._lockHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "LockHint");
				}
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0005A678 File Offset: 0x00058878
		public void ExecutePreviewItem()
		{
			bool flag = !UiStringHelper.IsStringNoneOrEmptyForUi(this.StringId);
			if (flag)
			{
				EntityVM.ProcessPreviewItem(this);
			}
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0005A6A8 File Offset: 0x000588A8
		public void ExecuteUnequipItem()
		{
			bool flag = !UiStringHelper.IsStringNoneOrEmptyForUi(this.StringId);
			if (flag)
			{
				EntityVM.ProcessUnequipItem(this);
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0005A6D8 File Offset: 0x000588D8
		public void ExecuteEquipItem()
		{
			bool flag = !UiStringHelper.IsStringNoneOrEmptyForUi(this.StringId);
			if (flag)
			{
				EntityVM.ProcessEquipItem(this);
			}
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0005A706 File Offset: 0x00058906
		public static void ReleaseStaticContent()
		{
			EntityVM.ProcessEquipItem = null;
			EntityVM.ProcessPreviewItem = null;
			EntityVM.ProcessUnequipItem = null;
			EntityVM.ProcessBuyItem = null;
			EntityVM.ProcessItemSelect = null;
			EntityVM.ProcessItemTooltip = null;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0005A730 File Offset: 0x00058930
		public void ExecuteRefreshTooltip()
		{
			bool flag = EntityVM.ProcessItemTooltip != null && !UiStringHelper.IsStringNoneOrEmptyForUi(this.StringId);
			if (flag)
			{
				EntityVM.ProcessItemTooltip(this);
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0005A768 File Offset: 0x00058968
		public void ExecuteCancelTooltip()
		{
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0005A76C File Offset: 0x0005896C
		public void ExecuteBuyItem()
		{
			bool flag = !UiStringHelper.IsStringNoneOrEmptyForUi(this.StringId);
			if (flag)
			{
				EntityVM.ProcessBuyItem(this, false);
			}
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0005A79C File Offset: 0x0005899C
		public void ExecuteSelectItem()
		{
			bool flag = !UiStringHelper.IsStringNoneOrEmptyForUi(this.StringId);
			if (flag)
			{
				EntityVM.ProcessItemSelect(this);
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0005A7CC File Offset: 0x000589CC
		public EquipmentIndex GetItemTypeWithItemObject()
		{
			bool flag = this.ItemRosterElement.EquipmentElement.Item == null;
			EquipmentIndex result;
			if (flag)
			{
				result = -1;
			}
			else
			{
				ItemObject.ItemTypeEnum type = this.ItemRosterElement.EquipmentElement.Item.Type;
				switch (type)
				{
				case 1:
					return 10;
				case 2:
				case 3:
				case 4:
				case 8:
				case 9:
				case 10:
				case 11:
					break;
				case 5:
					return 0;
				case 6:
					return 0;
				case 7:
				{
					bool flag2 = this._typeId == 0;
					if (flag2)
					{
						this._typeId = 1;
					}
					return 0;
				}
				case 12:
					return 5;
				case 13:
					return 6;
				case 14:
					return 7;
				case 15:
					return 8;
				default:
					switch (type)
					{
					case 22:
						return 9;
					case 23:
						return 11;
					case 24:
						return 4;
					}
					break;
				}
				bool flag3 = this.ItemRosterElement.EquipmentElement.Item.WeaponComponent != null;
				if (flag3)
				{
					result = 0;
				}
				else
				{
					result = -1;
				}
			}
			return result;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0005A904 File Offset: 0x00058B04
		protected void SetItemTypeId()
		{
			this.TypeId = this.ItemRosterElement.EquipmentElement.Item.Type;
		}

		// Token: 0x0400044D RID: 1101
		public static Action<EntityVM> ProcessEquipItem;

		// Token: 0x0400044E RID: 1102
		public static Action<EntityVM> ProcessPreviewItem;

		// Token: 0x0400044F RID: 1103
		public static Action<EntityVM> ProcessUnequipItem;

		// Token: 0x04000450 RID: 1104
		public static Action<EntityVM, bool> ProcessBuyItem;

		// Token: 0x04000451 RID: 1105
		public static Action<EntityVM> ProcessItemSelect;

		// Token: 0x04000452 RID: 1106
		public static Action<EntityVM> ProcessItemTooltip;

		// Token: 0x04000453 RID: 1107
		private int _typeId;

		// Token: 0x04000454 RID: 1108
		private int _itemCost = -1;

		// Token: 0x04000455 RID: 1109
		private bool _isFiltered;

		// Token: 0x04000456 RID: 1110
		private string _itemDescription;

		// Token: 0x04000457 RID: 1111
		public ItemRosterElement ItemRosterElement;

		// Token: 0x04000458 RID: 1112
		public EquipmentIndex _itemType = -1;

		// Token: 0x04000459 RID: 1113
		private ImageIdentifierVM _imageIdentifier;

		// Token: 0x0400045A RID: 1114
		private HintViewModel _previewHint;

		// Token: 0x0400045B RID: 1115
		private HintViewModel _equipHint;

		// Token: 0x0400045C RID: 1116
		private BasicTooltipViewModel _buyAndEquip;

		// Token: 0x0400045D RID: 1117
		private BasicTooltipViewModel _sellHint;

		// Token: 0x0400045E RID: 1118
		private BasicTooltipViewModel _buyHint;

		// Token: 0x0400045F RID: 1119
		private HintViewModel _lockHint;

		// Token: 0x04000460 RID: 1120
		private BasicTooltipViewModel _slaughterHint;

		// Token: 0x04000461 RID: 1121
		private BasicTooltipViewModel _donateHint;

		// Token: 0x04000462 RID: 1122
		private string _stringId;
	}
}
