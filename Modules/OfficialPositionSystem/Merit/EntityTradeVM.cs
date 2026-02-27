using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x0200014E RID: 334
	public class EntityTradeVM : ViewModel
	{
		// Token: 0x0600087D RID: 2173 RVA: 0x000597B4 File Offset: 0x000579B4
		public EntityTradeVM(MeritTradeLogic meritTradeLogic, ItemRosterElement itemRosterElement, MeritTradeLogic.InventorySide side, Action<int, bool> onApplyTransaction)
		{
			this._inventoryLogic = meritTradeLogic;
			this._referenceItemRosterElement = itemRosterElement;
			this._isPlayerItem = (side == MeritTradeLogic.InventorySide.PlayerInventory);
			this._onApplyTransaction = onApplyTransaction;
			this.PieceLbl = this._pieceLblSingular;
			this.IsTrading = (this._inventoryLogic != null && this._inventoryLogic.IsTrading);
			this.UpdateItemData(itemRosterElement, side, true);
			this.RefreshValues();
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00059834 File Offset: 0x00057A34
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ThisStockLbl = GameTexts.FindText("str_inventory_this_stock", null).ToString();
			this.OtherStockLbl = GameTexts.FindText("str_inventory_total_stock", null).ToString();
			this.AveragePriceLbl = GameTexts.FindText("str_inventory_average_price", null).ToString();
			this._pieceLblSingular = GameTexts.FindText("str_inventory_piece", null).ToString();
			this._pieceLblPlural = GameTexts.FindText("str_inventory_pieces", null).ToString();
			this.ApplyExchangeHint = new HintViewModel(GameTexts.FindText("str_party_apply_exchange", null), null);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x000598D4 File Offset: 0x00057AD4
		public void UpdateItemData(ItemRosterElement itemRoster, MeritTradeLogic.InventorySide side, bool forceUpdate = true)
		{
			bool flag = side != MeritTradeLogic.InventorySide.OtherInventory && side != MeritTradeLogic.InventorySide.PlayerInventory;
			if (!flag)
			{
				ItemRosterElement? itemRosterElement = new ItemRosterElement?(itemRoster);
				ItemRosterElement? itemRosterElement2 = null;
				bool flag2 = side == MeritTradeLogic.InventorySide.PlayerInventory;
				if (flag2)
				{
					itemRosterElement2 = this.FindItemFromSide(itemRoster.EquipmentElement, MeritTradeLogic.InventorySide.OtherInventory);
				}
				else
				{
					bool flag3 = side == MeritTradeLogic.InventorySide.OtherInventory;
					if (flag3)
					{
						itemRosterElement2 = this.FindItemFromSide(itemRoster.EquipmentElement, MeritTradeLogic.InventorySide.PlayerInventory);
					}
				}
				if (forceUpdate)
				{
					this.InitialThisStock = ((itemRosterElement != null) ? itemRosterElement.GetValueOrDefault().Amount : 0);
					this.InitialOtherStock = ((itemRosterElement2 != null) ? itemRosterElement2.GetValueOrDefault().Amount : 0);
					this.TotalStock = this.InitialThisStock + this.InitialOtherStock;
					this.ThisStock = this.InitialThisStock;
					this.OtherStock = this.InitialOtherStock;
					this.ThisStockUpdated();
				}
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x000599C4 File Offset: 0x00057BC4
		private ItemRosterElement? FindItemFromSide(EquipmentElement item, MeritTradeLogic.InventorySide side)
		{
			return this._inventoryLogic.FindItemFromSide(side, item);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000599E4 File Offset: 0x00057BE4
		private void ThisStockUpdated()
		{
			this.ExecuteApplyTransaction();
			this.OtherStock = this.TotalStock - this.ThisStock;
			this.IsThisStockIncreasable = (this.OtherStock > 0);
			this.IsOtherStockIncreasable = (this.OtherStock < this.TotalStock);
			this.UpdateProperties();
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00059A3C File Offset: 0x00057C3C
		private void UpdateProperties()
		{
			int num = this.ThisStock - this.InitialThisStock;
			bool flag = num >= 0;
			int num2 = flag ? num : (-num);
			bool flag2 = num2 == 0;
			if (flag2)
			{
				this.PieceChange = num2.ToString();
				this.PriceChange = "0";
				this.AveragePrice = "0";
				this.IsExchangeAvailable = false;
			}
			else
			{
				int lastPrice;
				int itemTotalPrice = this._inventoryLogic.GetItemTotalPrice(this._referenceItemRosterElement, num2, out lastPrice, flag);
				this.PieceChange = (flag ? "+" : "-") + num2.ToString();
				this.PriceChange = (flag ? "-" : "+") + (itemTotalPrice * num2).ToString();
				this.AveragePrice = this.GetAveragePrice(itemTotalPrice, lastPrice, flag);
				this.IsExchangeAvailable = true;
			}
			this.PieceLbl = ((num2 <= 1) ? this._pieceLblSingular : this._pieceLblPlural);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00059B3C File Offset: 0x00057D3C
		public string GetAveragePrice(int totalPrice, int lastPrice, bool isBuying)
		{
			MeritTradeLogic.InventorySide side = isBuying ? MeritTradeLogic.InventorySide.OtherInventory : MeritTradeLogic.InventorySide.PlayerInventory;
			int costOfItemRosterElement = this._inventoryLogic.GetCostOfItemRosterElement(this._referenceItemRosterElement, side);
			bool flag = costOfItemRosterElement == lastPrice;
			string result;
			if (flag)
			{
				result = costOfItemRosterElement.ToString();
			}
			else
			{
				bool flag2 = costOfItemRosterElement < lastPrice;
				if (flag2)
				{
					result = costOfItemRosterElement.ToString() + " - " + lastPrice.ToString();
				}
				else
				{
					result = lastPrice.ToString() + " - " + costOfItemRosterElement.ToString();
				}
			}
			return result;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00059BBC File Offset: 0x00057DBC
		public void ExecuteIncreaseThisStock()
		{
			bool flag = this.ThisStock < this.TotalStock;
			if (flag)
			{
				int thisStock = this.ThisStock;
				this.ThisStock = thisStock + 1;
			}
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00059BF0 File Offset: 0x00057DF0
		public void ExecuteIncreaseOtherStock()
		{
			bool flag = this.ThisStock > 0;
			if (flag)
			{
				int thisStock = this.ThisStock;
				this.ThisStock = thisStock - 1;
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00059C1E File Offset: 0x00057E1E
		public void ExecuteReset()
		{
			this.ThisStock = this.InitialThisStock;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00059C30 File Offset: 0x00057E30
		public void ExecuteApplyTransaction()
		{
			int num = this.ThisStock - this.InitialThisStock;
			bool flag = num == 0 || this._onApplyTransaction == null;
			if (!flag)
			{
				bool flag2 = num >= 0;
				int arg = flag2 ? num : (-num);
				bool arg2 = this._isPlayerItem ? flag2 : (!flag2);
				this._onApplyTransaction(arg, arg2);
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00059C94 File Offset: 0x00057E94
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x00059CAC File Offset: 0x00057EAC
		[DataSourceProperty]
		public string ThisStockLbl
		{
			get
			{
				return this._thisStockLbl;
			}
			set
			{
				bool flag = value != this._thisStockLbl;
				if (flag)
				{
					this._thisStockLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "ThisStockLbl");
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00059CE0 File Offset: 0x00057EE0
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x00059CF8 File Offset: 0x00057EF8
		[DataSourceProperty]
		public string OtherStockLbl
		{
			get
			{
				return this._otherStockLbl;
			}
			set
			{
				bool flag = value != this._otherStockLbl;
				if (flag)
				{
					this._otherStockLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "OtherStockLbl");
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00059D2C File Offset: 0x00057F2C
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00059D44 File Offset: 0x00057F44
		[DataSourceProperty]
		public string PieceLbl
		{
			get
			{
				return this._pieceLbl;
			}
			set
			{
				bool flag = value != this._pieceLbl;
				if (flag)
				{
					this._pieceLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "PieceLbl");
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x00059D78 File Offset: 0x00057F78
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x00059D90 File Offset: 0x00057F90
		[DataSourceProperty]
		public string AveragePriceLbl
		{
			get
			{
				return this._averagePriceLbl;
			}
			set
			{
				bool flag = value != this._averagePriceLbl;
				if (flag)
				{
					this._averagePriceLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "AveragePriceLbl");
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x00059DC4 File Offset: 0x00057FC4
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x00059DDC File Offset: 0x00057FDC
		[DataSourceProperty]
		public HintViewModel ApplyExchangeHint
		{
			get
			{
				return this._applyExchangeHint;
			}
			set
			{
				bool flag = value != this._applyExchangeHint;
				if (flag)
				{
					this._applyExchangeHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ApplyExchangeHint");
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x00059E10 File Offset: 0x00058010
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x00059E28 File Offset: 0x00058028
		[DataSourceProperty]
		public bool IsExchangeAvailable
		{
			get
			{
				return this._isExchangeAvailable;
			}
			set
			{
				bool flag = value != this._isExchangeAvailable;
				if (flag)
				{
					this._isExchangeAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsExchangeAvailable");
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00059E5C File Offset: 0x0005805C
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00059E74 File Offset: 0x00058074
		[DataSourceProperty]
		public string PriceChange
		{
			get
			{
				return this._priceChange;
			}
			set
			{
				bool flag = value != this._priceChange;
				if (flag)
				{
					this._priceChange = value;
					base.OnPropertyChangedWithValue<string>(value, "PriceChange");
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00059EA8 File Offset: 0x000580A8
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x00059EC0 File Offset: 0x000580C0
		[DataSourceProperty]
		public string PieceChange
		{
			get
			{
				return this._pieceChange;
			}
			set
			{
				bool flag = value != this._pieceChange;
				if (flag)
				{
					this._pieceChange = value;
					base.OnPropertyChangedWithValue<string>(value, "PieceChange");
				}
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00059EF4 File Offset: 0x000580F4
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00059F0C File Offset: 0x0005810C
		[DataSourceProperty]
		public string AveragePrice
		{
			get
			{
				return this._averagePrice;
			}
			set
			{
				bool flag = value != this._averagePrice;
				if (flag)
				{
					this._averagePrice = value;
					base.OnPropertyChangedWithValue<string>(value, "AveragePrice");
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00059F40 File Offset: 0x00058140
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x00059F58 File Offset: 0x00058158
		[DataSourceProperty]
		public int ThisStock
		{
			get
			{
				return this._thisStock;
			}
			set
			{
				bool flag = value != this._thisStock;
				if (flag)
				{
					this._thisStock = value;
					base.OnPropertyChangedWithValue(value, "ThisStock");
					this.ThisStockUpdated();
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00059F94 File Offset: 0x00058194
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x00059FAC File Offset: 0x000581AC
		[DataSourceProperty]
		public int InitialThisStock
		{
			get
			{
				return this._initialThisStock;
			}
			set
			{
				bool flag = value != this._initialThisStock;
				if (flag)
				{
					this._initialThisStock = value;
					base.OnPropertyChangedWithValue(value, "InitialThisStock");
				}
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00059FE0 File Offset: 0x000581E0
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x00059FF8 File Offset: 0x000581F8
		[DataSourceProperty]
		public int OtherStock
		{
			get
			{
				return this._otherStock;
			}
			set
			{
				bool flag = value != this._otherStock;
				if (flag)
				{
					this._otherStock = value;
					base.OnPropertyChangedWithValue(value, "OtherStock");
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0005A02C File Offset: 0x0005822C
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0005A044 File Offset: 0x00058244
		[DataSourceProperty]
		public int InitialOtherStock
		{
			get
			{
				return this._initialOtherStock;
			}
			set
			{
				bool flag = value != this._initialOtherStock;
				if (flag)
				{
					this._initialOtherStock = value;
					base.OnPropertyChangedWithValue(value, "InitialOtherStock");
				}
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x0005A078 File Offset: 0x00058278
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x0005A090 File Offset: 0x00058290
		[DataSourceProperty]
		public int TotalStock
		{
			get
			{
				return this._totalStock;
			}
			set
			{
				bool flag = value != this._totalStock;
				if (flag)
				{
					this._totalStock = value;
					base.OnPropertyChangedWithValue(value, "TotalStock");
				}
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x0005A0C4 File Offset: 0x000582C4
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x0005A0DC File Offset: 0x000582DC
		[DataSourceProperty]
		public bool IsThisStockIncreasable
		{
			get
			{
				return this._isThisStockIncreasable;
			}
			set
			{
				bool flag = value != this._isThisStockIncreasable;
				if (flag)
				{
					this._isThisStockIncreasable = value;
					base.OnPropertyChangedWithValue(value, "IsThisStockIncreasable");
				}
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0005A110 File Offset: 0x00058310
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x0005A128 File Offset: 0x00058328
		[DataSourceProperty]
		public bool IsOtherStockIncreasable
		{
			get
			{
				return this._isOtherStockIncreasable;
			}
			set
			{
				bool flag = value != this._isOtherStockIncreasable;
				if (flag)
				{
					this._isOtherStockIncreasable = value;
					base.OnPropertyChangedWithValue(value, "IsOtherStockIncreasable");
				}
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x0005A15C File Offset: 0x0005835C
		// (set) Token: 0x060008A9 RID: 2217 RVA: 0x0005A174 File Offset: 0x00058374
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

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x0005A1A8 File Offset: 0x000583A8
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x0005A1C0 File Offset: 0x000583C0
		[DataSourceProperty]
		public bool IsTradeable
		{
			get
			{
				return this._isTradeable;
			}
			set
			{
				bool flag = value != this._isTradeable;
				if (flag)
				{
					this._isTradeable = value;
					base.OnPropertyChangedWithValue(value, "IsTradeable");
				}
			}
		}

		// Token: 0x04000435 RID: 1077
		private MeritTradeLogic _inventoryLogic;

		// Token: 0x04000436 RID: 1078
		private ItemRosterElement _referenceItemRosterElement;

		// Token: 0x04000437 RID: 1079
		private Action<int, bool> _onApplyTransaction;

		// Token: 0x04000438 RID: 1080
		private string _pieceLblSingular;

		// Token: 0x04000439 RID: 1081
		private string _pieceLblPlural;

		// Token: 0x0400043A RID: 1082
		private bool _isPlayerItem;

		// Token: 0x0400043B RID: 1083
		private string _thisStockLbl;

		// Token: 0x0400043C RID: 1084
		private string _otherStockLbl;

		// Token: 0x0400043D RID: 1085
		private string _averagePriceLbl;

		// Token: 0x0400043E RID: 1086
		private string _pieceLbl;

		// Token: 0x0400043F RID: 1087
		private HintViewModel _applyExchangeHint;

		// Token: 0x04000440 RID: 1088
		private bool _isExchangeAvailable;

		// Token: 0x04000441 RID: 1089
		private string _averagePrice;

		// Token: 0x04000442 RID: 1090
		private string _pieceChange;

		// Token: 0x04000443 RID: 1091
		private string _priceChange;

		// Token: 0x04000444 RID: 1092
		private int _thisStock = -1;

		// Token: 0x04000445 RID: 1093
		private int _initialThisStock;

		// Token: 0x04000446 RID: 1094
		private int _otherStock = -1;

		// Token: 0x04000447 RID: 1095
		private int _initialOtherStock;

		// Token: 0x04000448 RID: 1096
		private int _totalStock;

		// Token: 0x04000449 RID: 1097
		private bool _isThisStockIncreasable;

		// Token: 0x0400044A RID: 1098
		private bool _isOtherStockIncreasable;

		// Token: 0x0400044B RID: 1099
		private bool _isTrading;

		// Token: 0x0400044C RID: 1100
		private bool _isTradeable;
	}
}
