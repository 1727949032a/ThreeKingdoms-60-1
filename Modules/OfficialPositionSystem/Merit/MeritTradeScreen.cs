using System;
using System.Collections.Generic;
using SandBox.View;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000153 RID: 339
	[GameStateScreen(typeof(MeritTradeState))]
	public class MeritTradeScreen : ScreenBase, IMeritTradeStateHandler, IGameStateListener, IChangeableScreen
	{
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0005CDD0 File Offset: 0x0005AFD0
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x0005CDD8 File Offset: 0x0005AFD8
		public MeritTradeState MeritTradeState { get; private set; }

		// Token: 0x06000939 RID: 2361 RVA: 0x0005CDE4 File Offset: 0x0005AFE4
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			bool flag = !this._closed;
			if (flag)
			{
				LoadingWindow.DisableGlobalLoadingWindow();
			}
			this._dataSource.IsFiveStackModifierActive = this._gauntletLayer.Input.IsHotKeyDown("FiveStackModifier");
			this._dataSource.IsEntireStackModifierActive = this._gauntletLayer.Input.IsHotKeyDown("EntireStackModifier");
			bool flag2 = !this._dataSource.IsSearchAvailable || !this._gauntletLayer.IsFocusedOnInput();
			if (flag2)
			{
				bool flag3 = this._gauntletLayer.Input.IsHotKeyReleased("SwitchAlternative") && this._dataSource != null;
				if (flag3)
				{
					this._dataSource.CompareNextItem();
				}
				else
				{
					bool flag4 = this._gauntletLayer.Input.IsHotKeyDownAndReleased("Exit") || this._gauntletLayer.Input.IsGameKeyDownAndReleased(38);
					if (flag4)
					{
						this.ExecuteCancel();
					}
					else
					{
						bool flag5 = this._gauntletLayer.Input.IsHotKeyDownAndReleased("Confirm");
						if (flag5)
						{
							this.ExecuteConfirm();
						}
						else
						{
							bool flag6 = this._gauntletLayer.Input.IsHotKeyDownAndReleased("Reset");
							if (flag6)
							{
								this.HandleResetInput();
							}
							else
							{
								bool flag7 = this._gauntletLayer.Input.IsHotKeyPressed("SwitchToPreviousTab");
								if (flag7)
								{
									bool flag8 = !this._dataSource.IsFocusedOnItemList || !Input.IsGamepadActive;
									if (flag8)
									{
										this.ExecuteSwitchToPreviousTab();
									}
									else
									{
										bool flag9 = this._dataSource.CurrentFocusedItem != null && this._dataSource.CurrentFocusedItem.IsTransferable && this._dataSource.CurrentFocusedItem.InventorySide == MeritTradeLogic.InventorySide.OtherInventory;
										if (flag9)
										{
											this._dataSource.CurrentFocusedItem.ExecuteBuySingle();
										}
									}
								}
								else
								{
									bool flag10 = this._gauntletLayer.Input.IsHotKeyPressed("SwitchToNextTab");
									if (flag10)
									{
										bool flag11 = !this._dataSource.IsFocusedOnItemList || !Input.IsGamepadActive;
										if (flag11)
										{
											this.ExecuteSwitchToNextTab();
										}
										else
										{
											bool flag12 = this._dataSource.CurrentFocusedItem != null && this._dataSource.CurrentFocusedItem.IsTransferable && this._dataSource.CurrentFocusedItem.InventorySide == MeritTradeLogic.InventorySide.PlayerInventory;
											if (flag12)
											{
												this._dataSource.CurrentFocusedItem.ExecuteSellSingle();
											}
										}
									}
									else
									{
										bool flag13 = this._gauntletLayer.Input.IsHotKeyPressed("TakeAll");
										if (flag13)
										{
											this.ExecuteTakeAll();
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0005D09B File Offset: 0x0005B29B
		public MeritTradeScreen(MeritTradeState inventoryState)
		{
			this.MeritTradeState = inventoryState;
			this.MeritTradeState.Handler = this;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0005D0BC File Offset: 0x0005B2BC
		protected override void OnInitialize()
		{
			SpriteData spriteData = UIResourceManager.SpriteData;
			TwoDimensionEngineResourceContext resourceContext = UIResourceManager.ResourceContext;
			ResourceDepot uiresourceDepot = UIResourceManager.UIResourceDepot;
			this._inventoryCategory = spriteData.SpriteCategories["ui_inventory"];
			this._inventoryCategory.Load(resourceContext, uiresourceDepot);
			MeritTradeLogic meritTradeLogic = this.MeritTradeState.MeritTradeLogic;
			Mission mission = Mission.Current;
			this._dataSource = new SGMeritTradeVM(meritTradeLogic, mission != null && mission.DoesMissionRequireCivilianEquipment, new Func<WeaponComponentData, ItemObject.ItemUsageSetFlags>(this.GetItemUsageSetFlag), this.GetFiveStackShortcutkeyText(), this.GetEntireStackShortcutkeyText());
			this._dataSource.SetGetKeyTextFromKeyIDFunc(new Func<string, TextObject>(Game.Current.GameTextManager.GetHotKeyGameTextFromKeyID));
			this._dataSource.SetResetInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Reset"));
			this._dataSource.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
			this._dataSource.SetDoneInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
			this._dataSource.SetPreviousCharacterInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("SwitchToPreviousTab"));
			this._dataSource.SetNextCharacterInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("SwitchToNextTab"));
			this._dataSource.SetBuyAllInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("TakeAll"));
			this._dataSource.SetSellAllInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("GiveAll"));
			this._gauntletLayer = new GauntletLayer(15, "GauntletLayer", true)
			{
				IsFocusLayer = true
			};
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, 7);
			base.AddLayer(this._gauntletLayer);
			ScreenManager.TrySetFocus(this._gauntletLayer);
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("InventoryHotKeyCategory"));
			this._gauntletMovie = this._gauntletLayer.LoadMovie("MeritTrade", this._dataSource);
			this._openedFromMission = (this.MeritTradeState.Predecessor is MissionState);
			InformationManager.ClearAllMessages();
			SoundEvent.PlaySound2D("event:/ui/panels/panel_inventory_open");
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0005D324 File Offset: 0x0005B524
		private string GetFiveStackShortcutkeyText()
		{
			bool flag = !Input.IsControllerConnected || Input.IsMouseActive;
			string result;
			if (flag)
			{
				result = Module.CurrentModule.GlobalTextManager.FindText("str_game_key_text", "anyshift").ToString();
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0005D370 File Offset: 0x0005B570
		private string GetEntireStackShortcutkeyText()
		{
			bool flag = !Input.IsControllerConnected || Input.IsMouseActive;
			string result;
			if (flag)
			{
				result = Module.CurrentModule.GlobalTextManager.FindText("str_game_key_text", "anycontrol").ToString();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0005D3B8 File Offset: 0x0005B5B8
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this._closed = true;
			MBInformationManager.HideInformations();
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0005D3D0 File Offset: 0x0005B5D0
		protected override void OnActivate()
		{
			base.OnActivate();
			SGMeritTradeVM dataSource = this._dataSource;
			bool flag = dataSource != null;
			if (flag)
			{
				dataSource.RefreshCallbacks();
			}
			bool flag2 = this._gauntletLayer != null;
			if (flag2)
			{
				ScreenManager.TrySetFocus(this._gauntletLayer);
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0005D418 File Offset: 0x0005B618
		protected override void OnFinalize()
		{
			base.OnFinalize();
			this._gauntletMovie = null;
			this._inventoryCategory.Unload();
			this._dataSource.OnFinalize();
			this._dataSource = null;
			this._gauntletLayer = null;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0005D44F File Offset: 0x0005B64F
		void IGameStateListener.OnActivate()
		{
			Game.Current.EventManager.TriggerEvent<TutorialContextChangedEvent>(new TutorialContextChangedEvent(2));
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0005D468 File Offset: 0x0005B668
		void IGameStateListener.OnDeactivate()
		{
			Game.Current.EventManager.TriggerEvent<TutorialContextChangedEvent>(new TutorialContextChangedEvent(0));
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0005D481 File Offset: 0x0005B681
		void IGameStateListener.OnInitialize()
		{
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0005D484 File Offset: 0x0005B684
		void IGameStateListener.OnFinalize()
		{
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0005D488 File Offset: 0x0005B688
		void IMeritTradeStateHandler.FilterInventoryAtOpening(MeritTradeScreenManager.InventoryCategoryType inventoryCategoryType)
		{
			switch (inventoryCategoryType)
			{
			case MeritTradeScreenManager.InventoryCategoryType.Armors:
				this._dataSource.ExecuteFilterArmors();
				break;
			case MeritTradeScreenManager.InventoryCategoryType.Weapon:
				this._dataSource.ExecuteFilterWeapons();
				break;
			case MeritTradeScreenManager.InventoryCategoryType.HorseCategory:
				this._dataSource.ExecuteFilterMounts();
				break;
			case MeritTradeScreenManager.InventoryCategoryType.Goods:
				this._dataSource.ExecuteFilterMisc();
				break;
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0005D4F4 File Offset: 0x0005B6F4
		public void ExecuteLootingScript()
		{
			this._dataSource.ExecuteBuyAllItems();
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0005D503 File Offset: 0x0005B703
		public void ExecuteSellAllLoot()
		{
			this._dataSource.ExecuteSellAllItems();
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0005D514 File Offset: 0x0005B714
		private void HandleResetInput()
		{
			bool flag = !this._dataSource.ItemPreview.IsSelected;
			if (flag)
			{
				this._dataSource.ExecuteResetTranstactions();
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0005D548 File Offset: 0x0005B748
		public void ExecuteCancel()
		{
			bool isSelected = this._dataSource.ItemPreview.IsSelected;
			if (isSelected)
			{
				this._dataSource.ClosePreview();
			}
			else
			{
				bool isExtendedEquipmentControlsEnabled = this._dataSource.IsExtendedEquipmentControlsEnabled;
				if (isExtendedEquipmentControlsEnabled)
				{
					this._dataSource.IsExtendedEquipmentControlsEnabled = false;
				}
				else
				{
					this._dataSource.ExecuteResetAndCompleteTranstactions();
				}
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0005D5A4 File Offset: 0x0005B7A4
		public void ExecuteConfirm()
		{
			bool flag = !this._dataSource.ItemPreview.IsSelected;
			if (flag)
			{
				this._dataSource.ExecuteCompleteTranstactions();
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0005D5D8 File Offset: 0x0005B7D8
		public void ExecuteSwitchToPreviousTab()
		{
			bool flag = !this._dataSource.ItemPreview.IsSelected;
			if (flag)
			{
				this._dataSource.CharacterList.ExecuteSelectPreviousItem();
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0005D610 File Offset: 0x0005B810
		public void ExecuteSwitchToNextTab()
		{
			bool flag = !this._dataSource.ItemPreview.IsSelected;
			if (flag)
			{
				this._dataSource.CharacterList.ExecuteSelectNextItem();
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0005D648 File Offset: 0x0005B848
		public void ExecuteTakeAll()
		{
			bool flag = !this._dataSource.ItemPreview.IsSelected;
			if (flag)
			{
				this._dataSource.ExecuteBuyAllItems();
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0005D67B File Offset: 0x0005B87B
		public void ExecuteBuyConsumableItem()
		{
			this._dataSource.ExecuteBuyItemTest();
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0005D68C File Offset: 0x0005B88C
		private ItemObject.ItemUsageSetFlags GetItemUsageSetFlag(WeaponComponentData item)
		{
			bool flag = !string.IsNullOrEmpty(item.ItemUsage);
			ItemObject.ItemUsageSetFlags result;
			if (flag)
			{
				result = MBItem.GetItemUsageSetFlags(item.ItemUsage);
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0005D6C0 File Offset: 0x0005B8C0
		private void CloseInventoryScreen()
		{
			MeritTradeScreenManager.Instance.CloseInventoryPresentation(false);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0005D6D0 File Offset: 0x0005B8D0
		bool IChangeableScreen.AnyUnsavedChanges()
		{
			return this.MeritTradeState.MeritTradeLogic.IsThereAnyChanges();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0005D6F4 File Offset: 0x0005B8F4
		bool IChangeableScreen.CanChangesBeApplied()
		{
			return this.MeritTradeState.MeritTradeLogic.CanPlayerCompleteTransaction();
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0005D716 File Offset: 0x0005B916
		void IChangeableScreen.ApplyChanges()
		{
			this._dataSource.ItemPreview.Close();
			this.MeritTradeState.MeritTradeLogic.DoneLogic();
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0005D73B File Offset: 0x0005B93B
		void IChangeableScreen.ResetChanges()
		{
			this.MeritTradeState.MeritTradeLogic.Reset(true);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0005D750 File Offset: 0x0005B950
		[CommandLineFunctionality.CommandLineArgumentFunction("set_merit_trade_search_enabled", "ui")]
		public static string SetInventorySearchEnabled(List<string> args)
		{
			string text = "Format is \"ui.set_merit_trade_search_enabled [1/0]\".";
			MeritTradeScreen meritTradeScreen;
			bool flag = (meritTradeScreen = (ScreenManager.TopScreen as MeritTradeScreen)) == null;
			string result;
			if (flag)
			{
				result = "Merit-Trade screen is not open!";
			}
			else
			{
				bool flag2 = args.Count != 1;
				if (flag2)
				{
					result = text;
				}
				else
				{
					int num;
					bool flag3 = int.TryParse(args[0], out num) && (num == 1 || num == 0);
					if (flag3)
					{
						meritTradeScreen._dataSource.IsSearchAvailable = (num == 1);
						result = "Success.";
					}
					else
					{
						result = text;
					}
				}
			}
			return result;
		}

		// Token: 0x04000482 RID: 1154
		private const string _panelOpenSound = "event:/ui/panels/panel_inventory_open";

		// Token: 0x04000483 RID: 1155
		private IGauntletMovie _gauntletMovie;

		// Token: 0x04000484 RID: 1156
		private SGMeritTradeVM _dataSource;

		// Token: 0x04000485 RID: 1157
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000486 RID: 1158
		private bool _closed;

		// Token: 0x04000487 RID: 1159
		private bool _openedFromMission;

		// Token: 0x04000488 RID: 1160
		private SpriteCategory _inventoryCategory;
	}
}
