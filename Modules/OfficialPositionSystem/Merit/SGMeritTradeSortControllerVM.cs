using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000157 RID: 343
	public class SGMeritTradeSortControllerVM : ViewModel
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0005F7FB File Offset: 0x0005D9FB
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x0005F803 File Offset: 0x0005DA03
		public SGMeritTradeSortControllerVM.InventoryItemSortOption? CurrentSortOption { get; private set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0005F80C File Offset: 0x0005DA0C
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x0005F814 File Offset: 0x0005DA14
		public SGMeritTradeSortControllerVM.InventoryItemSortState? CurrentSortState { get; private set; }

		// Token: 0x060009BA RID: 2490 RVA: 0x0005F820 File Offset: 0x0005DA20
		public SGMeritTradeSortControllerVM(ref MBBindingList<SGEntityVM> listToControl)
		{
			this._listToControl = listToControl;
			this._typeComparer = new SGMeritTradeSortControllerVM.ItemTypeComparer();
			this._nameComparer = new SGMeritTradeSortControllerVM.ItemNameComparer();
			this._quantityComparer = new SGMeritTradeSortControllerVM.ItemQuantityComparer();
			this._costComparer = new SGMeritTradeSortControllerVM.ItemCostComparer();
			this.RefreshValues();
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0005F870 File Offset: 0x0005DA70
		public void SortByOption(SGMeritTradeSortControllerVM.InventoryItemSortOption sortOption, SGMeritTradeSortControllerVM.InventoryItemSortState sortState)
		{
			this.SetAllStates((sortState == SGMeritTradeSortControllerVM.InventoryItemSortState.Ascending) ? SGMeritTradeSortControllerVM.InventoryItemSortState.Descending : SGMeritTradeSortControllerVM.InventoryItemSortState.Ascending);
			bool flag = sortOption == SGMeritTradeSortControllerVM.InventoryItemSortOption.Type;
			if (flag)
			{
				this.ExecuteSortByType();
			}
			else
			{
				bool flag2 = sortOption == SGMeritTradeSortControllerVM.InventoryItemSortOption.Name;
				if (flag2)
				{
					this.ExecuteSortByName();
				}
				else
				{
					bool flag3 = sortOption == SGMeritTradeSortControllerVM.InventoryItemSortOption.Quantity;
					if (flag3)
					{
						this.ExecuteSortByQuantity();
					}
					else
					{
						bool flag4 = sortOption == SGMeritTradeSortControllerVM.InventoryItemSortOption.Cost;
						if (flag4)
						{
							this.ExecuteSortByCost();
						}
					}
				}
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0005F8D4 File Offset: 0x0005DAD4
		public void SortByDefaultState()
		{
			this.ExecuteSortByType();
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0005F8E0 File Offset: 0x0005DAE0
		public void SortByCurrentState()
		{
			bool isTypeSelected = this.IsTypeSelected;
			if (isTypeSelected)
			{
				this._listToControl.Sort(this._typeComparer);
				this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Type);
			}
			else
			{
				bool isNameSelected = this.IsNameSelected;
				if (isNameSelected)
				{
					this._listToControl.Sort(this._nameComparer);
					this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Name);
				}
				else
				{
					bool isQuantitySelected = this.IsQuantitySelected;
					if (isQuantitySelected)
					{
						this._listToControl.Sort(this._quantityComparer);
						this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Quantity);
					}
					else
					{
						bool isCostSelected = this.IsCostSelected;
						if (isCostSelected)
						{
							this._listToControl.Sort(this._costComparer);
							this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Cost);
						}
					}
				}
			}
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0005F9A0 File Offset: 0x0005DBA0
		public void ExecuteSortByName()
		{
			int nameState = this.NameState;
			this.SetAllStates(SGMeritTradeSortControllerVM.InventoryItemSortState.Default);
			this.NameState = (nameState + 1) % 3;
			bool flag = this.NameState == 0;
			if (flag)
			{
				int nameState2 = this.NameState;
				this.NameState = nameState2 + 1;
			}
			this._nameComparer.SetSortMode(this.NameState == 1);
			this.CurrentSortState = new SGMeritTradeSortControllerVM.InventoryItemSortState?((this.NameState == 1) ? SGMeritTradeSortControllerVM.InventoryItemSortState.Ascending : SGMeritTradeSortControllerVM.InventoryItemSortState.Descending);
			this._listToControl.Sort(this._nameComparer);
			this.IsNameSelected = true;
			this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Name);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0005FA40 File Offset: 0x0005DC40
		public void ExecuteSortByType()
		{
			int typeState = this.TypeState;
			this.SetAllStates(SGMeritTradeSortControllerVM.InventoryItemSortState.Default);
			this.TypeState = (typeState + 1) % 3;
			bool flag = this.TypeState == 0;
			if (flag)
			{
				int typeState2 = this.TypeState;
				this.TypeState = typeState2 + 1;
			}
			this._typeComparer.SetSortMode(this.TypeState == 1);
			this.CurrentSortState = new SGMeritTradeSortControllerVM.InventoryItemSortState?((this.TypeState == 1) ? SGMeritTradeSortControllerVM.InventoryItemSortState.Ascending : SGMeritTradeSortControllerVM.InventoryItemSortState.Descending);
			this._listToControl.Sort(this._typeComparer);
			this.IsTypeSelected = true;
			this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Type);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0005FAE0 File Offset: 0x0005DCE0
		public void ExecuteSortByQuantity()
		{
			int quantityState = this.QuantityState;
			this.SetAllStates(SGMeritTradeSortControllerVM.InventoryItemSortState.Default);
			this.QuantityState = (quantityState + 1) % 3;
			bool flag = this.QuantityState == 0;
			if (flag)
			{
				int quantityState2 = this.QuantityState;
				this.QuantityState = quantityState2 + 1;
			}
			this._quantityComparer.SetSortMode(this.QuantityState == 1);
			this.CurrentSortState = new SGMeritTradeSortControllerVM.InventoryItemSortState?((this.QuantityState == 1) ? SGMeritTradeSortControllerVM.InventoryItemSortState.Ascending : SGMeritTradeSortControllerVM.InventoryItemSortState.Descending);
			this._listToControl.Sort(this._quantityComparer);
			this.IsQuantitySelected = true;
			this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Quantity);
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0005FB80 File Offset: 0x0005DD80
		public void ExecuteSortByCost()
		{
			int costState = this.CostState;
			this.SetAllStates(SGMeritTradeSortControllerVM.InventoryItemSortState.Default);
			this.CostState = (costState + 1) % 3;
			bool flag = this.CostState == 0;
			if (flag)
			{
				int costState2 = this.CostState;
				this.CostState = costState2 + 1;
			}
			this._costComparer.SetSortMode(this.CostState == 1);
			this.CurrentSortState = new SGMeritTradeSortControllerVM.InventoryItemSortState?((this.CostState == 1) ? SGMeritTradeSortControllerVM.InventoryItemSortState.Ascending : SGMeritTradeSortControllerVM.InventoryItemSortState.Descending);
			this._listToControl.Sort(this._costComparer);
			this.IsCostSelected = true;
			this.CurrentSortOption = new SGMeritTradeSortControllerVM.InventoryItemSortOption?(SGMeritTradeSortControllerVM.InventoryItemSortOption.Cost);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0005FC20 File Offset: 0x0005DE20
		private void SetAllStates(SGMeritTradeSortControllerVM.InventoryItemSortState state)
		{
			this.TypeState = (int)state;
			this.NameState = (int)state;
			this.QuantityState = (int)state;
			this.CostState = (int)state;
			this.IsTypeSelected = false;
			this.IsNameSelected = false;
			this.IsQuantitySelected = false;
			this.IsCostSelected = false;
			this.CurrentSortState = new SGMeritTradeSortControllerVM.InventoryItemSortState?(state);
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0005FC7C File Offset: 0x0005DE7C
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x0005FC94 File Offset: 0x0005DE94
		[DataSourceProperty]
		public int TypeState
		{
			get
			{
				return this._typeState;
			}
			set
			{
				bool flag = value != this._typeState;
				if (flag)
				{
					this._typeState = value;
					base.OnPropertyChangedWithValue(value, "TypeState");
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0005FCC8 File Offset: 0x0005DEC8
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x0005FCE0 File Offset: 0x0005DEE0
		[DataSourceProperty]
		public int NameState
		{
			get
			{
				return this._nameState;
			}
			set
			{
				bool flag = value != this._nameState;
				if (flag)
				{
					this._nameState = value;
					base.OnPropertyChangedWithValue(value, "NameState");
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0005FD14 File Offset: 0x0005DF14
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x0005FD2C File Offset: 0x0005DF2C
		[DataSourceProperty]
		public int QuantityState
		{
			get
			{
				return this._quantityState;
			}
			set
			{
				bool flag = value != this._quantityState;
				if (flag)
				{
					this._quantityState = value;
					base.OnPropertyChangedWithValue(value, "QuantityState");
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0005FD60 File Offset: 0x0005DF60
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x0005FD78 File Offset: 0x0005DF78
		[DataSourceProperty]
		public int CostState
		{
			get
			{
				return this._costState;
			}
			set
			{
				bool flag = value != this._costState;
				if (flag)
				{
					this._costState = value;
					base.OnPropertyChangedWithValue(value, "CostState");
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0005FDAC File Offset: 0x0005DFAC
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x0005FDC4 File Offset: 0x0005DFC4
		[DataSourceProperty]
		public bool IsTypeSelected
		{
			get
			{
				return this._isTypeSelected;
			}
			set
			{
				bool flag = value != this._isTypeSelected;
				if (flag)
				{
					this._isTypeSelected = value;
					base.OnPropertyChangedWithValue(value, "IsTypeSelected");
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x0005FDF8 File Offset: 0x0005DFF8
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x0005FE10 File Offset: 0x0005E010
		[DataSourceProperty]
		public bool IsNameSelected
		{
			get
			{
				return this._isNameSelected;
			}
			set
			{
				bool flag = value != this._isNameSelected;
				if (flag)
				{
					this._isNameSelected = value;
					base.OnPropertyChangedWithValue(value, "IsNameSelected");
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x0005FE44 File Offset: 0x0005E044
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x0005FE5C File Offset: 0x0005E05C
		[DataSourceProperty]
		public bool IsQuantitySelected
		{
			get
			{
				return this._isQuantitySelected;
			}
			set
			{
				bool flag = value != this._isQuantitySelected;
				if (flag)
				{
					this._isQuantitySelected = value;
					base.OnPropertyChangedWithValue(value, "IsQuantitySelected");
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0005FE90 File Offset: 0x0005E090
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x0005FEA8 File Offset: 0x0005E0A8
		[DataSourceProperty]
		public bool IsCostSelected
		{
			get
			{
				return this._isCostSelected;
			}
			set
			{
				bool flag = value != this._isCostSelected;
				if (flag)
				{
					this._isCostSelected = value;
					base.OnPropertyChangedWithValue(value, "IsCostSelected");
				}
			}
		}

		// Token: 0x040004B0 RID: 1200
		private MBBindingList<SGEntityVM> _listToControl;

		// Token: 0x040004B1 RID: 1201
		private SGMeritTradeSortControllerVM.ItemTypeComparer _typeComparer;

		// Token: 0x040004B2 RID: 1202
		private SGMeritTradeSortControllerVM.ItemNameComparer _nameComparer;

		// Token: 0x040004B3 RID: 1203
		private SGMeritTradeSortControllerVM.ItemQuantityComparer _quantityComparer;

		// Token: 0x040004B4 RID: 1204
		private SGMeritTradeSortControllerVM.ItemCostComparer _costComparer;

		// Token: 0x040004B5 RID: 1205
		private int _typeState;

		// Token: 0x040004B6 RID: 1206
		private int _nameState;

		// Token: 0x040004B7 RID: 1207
		private int _quantityState;

		// Token: 0x040004B8 RID: 1208
		private int _costState;

		// Token: 0x040004B9 RID: 1209
		private bool _isTypeSelected;

		// Token: 0x040004BA RID: 1210
		private bool _isNameSelected;

		// Token: 0x040004BB RID: 1211
		private bool _isQuantitySelected;

		// Token: 0x040004BC RID: 1212
		private bool _isCostSelected;

		// Token: 0x02000324 RID: 804
		public enum InventoryItemSortState
		{
			// Token: 0x04000B5B RID: 2907
			Default,
			// Token: 0x04000B5C RID: 2908
			Ascending,
			// Token: 0x04000B5D RID: 2909
			Descending
		}

		// Token: 0x02000325 RID: 805
		public enum InventoryItemSortOption
		{
			// Token: 0x04000B5F RID: 2911
			Type,
			// Token: 0x04000B60 RID: 2912
			Name,
			// Token: 0x04000B61 RID: 2913
			Quantity,
			// Token: 0x04000B62 RID: 2914
			Cost
		}

		// Token: 0x02000326 RID: 806
		public abstract class ItemComparer : IComparer<SGEntityVM>
		{
			// Token: 0x06001755 RID: 5973 RVA: 0x000C95B4 File Offset: 0x000C77B4
			public void SetSortMode(bool isAscending)
			{
				this._isAscending = isAscending;
			}

			// Token: 0x06001756 RID: 5974
			public abstract int Compare(SGEntityVM x, SGEntityVM y);

			// Token: 0x06001757 RID: 5975 RVA: 0x000C95C0 File Offset: 0x000C77C0
			protected int ResolveEquality(SGEntityVM x, SGEntityVM y)
			{
				return x.ItemDescription.CompareTo(y.ItemDescription);
			}

			// Token: 0x04000B63 RID: 2915
			protected bool _isAscending;
		}

		// Token: 0x02000327 RID: 807
		public class ItemTypeComparer : SGMeritTradeSortControllerVM.ItemComparer
		{
			// Token: 0x06001759 RID: 5977 RVA: 0x000C95EC File Offset: 0x000C77EC
			public override int Compare(SGEntityVM x, SGEntityVM y)
			{
				int itemObjectTypeSortIndex = CampaignUIHelper.GetItemObjectTypeSortIndex(x.ItemRosterElement.EquipmentElement.Item);
				int num = CampaignUIHelper.GetItemObjectTypeSortIndex(y.ItemRosterElement.EquipmentElement.Item).CompareTo(itemObjectTypeSortIndex);
				bool flag = num != 0;
				int result;
				if (flag)
				{
					result = num * (this._isAscending ? -1 : 1);
				}
				else
				{
					num = x.ItemCost.CompareTo(y.ItemCost);
					bool flag2 = num != 0;
					if (flag2)
					{
						result = num;
					}
					else
					{
						result = base.ResolveEquality(x, y);
					}
				}
				return result;
			}
		}

		// Token: 0x02000328 RID: 808
		public class ItemNameComparer : SGMeritTradeSortControllerVM.ItemComparer
		{
			// Token: 0x0600175B RID: 5979 RVA: 0x000C9690 File Offset: 0x000C7890
			public override int Compare(SGEntityVM x, SGEntityVM y)
			{
				bool isAscending = this._isAscending;
				int result;
				if (isAscending)
				{
					result = y.ItemDescription.CompareTo(x.ItemDescription) * -1;
				}
				else
				{
					result = y.ItemDescription.CompareTo(x.ItemDescription);
				}
				return result;
			}
		}

		// Token: 0x02000329 RID: 809
		public class ItemQuantityComparer : SGMeritTradeSortControllerVM.ItemComparer
		{
			// Token: 0x0600175D RID: 5981 RVA: 0x000C96E0 File Offset: 0x000C78E0
			public override int Compare(SGEntityVM x, SGEntityVM y)
			{
				int num = y.ItemCount.CompareTo(x.ItemCount);
				bool flag = num != 0;
				int result;
				if (flag)
				{
					result = num * (this._isAscending ? -1 : 1);
				}
				else
				{
					result = base.ResolveEquality(x, y);
				}
				return result;
			}
		}

		// Token: 0x0200032A RID: 810
		public class ItemCostComparer : SGMeritTradeSortControllerVM.ItemComparer
		{
			// Token: 0x0600175F RID: 5983 RVA: 0x000C9734 File Offset: 0x000C7934
			public override int Compare(SGEntityVM x, SGEntityVM y)
			{
				int num = y.ItemCost.CompareTo(x.ItemCost);
				bool flag = num != 0;
				int result;
				if (flag)
				{
					result = num * (this._isAscending ? -1 : 1);
				}
				else
				{
					result = base.ResolveEquality(x, y);
				}
				return result;
			}
		}
	}
}
