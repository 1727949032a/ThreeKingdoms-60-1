using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000027 RID: 39
	public class GameObjectPatch
	{
		// Token: 0x020002B4 RID: 692
		public static class CharacterObjectFilterPatch
		{
			// Token: 0x020003F7 RID: 1015
			public static class CampaignOnNewCampaignStartPatch
			{
				// Token: 0x06001AD7 RID: 6871 RVA: 0x000D51A8 File Offset: 0x000D33A8
				[HarmonyPostfix]
				private static void Postfix()
				{
					GameObjectUtils.FilterCharacterObjects();
				}
			}

			// Token: 0x020003F8 RID: 1016
			public static class CampaignOnGameLoadedPatch
			{
				// Token: 0x06001AD8 RID: 6872 RVA: 0x000D51B1 File Offset: 0x000D33B1
				[HarmonyPostfix]
				private static void Postfix()
				{
					GameObjectUtils.FilterCharacterObjects();
				}
			}

			// Token: 0x020003F9 RID: 1017
			public static class CampaignInitializeCachedListsPatch
			{
				// Token: 0x06001AD9 RID: 6873 RVA: 0x000D51BA File Offset: 0x000D33BA
				[HarmonyPostfix]
				private static void Postfix()
				{
					GameObjectUtils.FilterCharacterObjects();
				}
			}
		}

		// Token: 0x020002B5 RID: 693
		public static class ItemObjectFilterPatch
		{
			// Token: 0x020003FA RID: 1018
			public static class CampaignOnNewCampaignStartPatch
			{
				// Token: 0x06001ADA RID: 6874 RVA: 0x000D51C3 File Offset: 0x000D33C3
				[HarmonyPostfix]
				private static void Postfix()
				{
					GameObjectUtils.FilterItems();
				}
			}

			// Token: 0x020003FB RID: 1019
			public static class CampaignOnGameLoadedPatch
			{
				// Token: 0x06001ADB RID: 6875 RVA: 0x000D51CC File Offset: 0x000D33CC
				[HarmonyPostfix]
				private static void Postfix()
				{
					GameObjectUtils.FilterItems();
				}
			}

			// Token: 0x020003FC RID: 1020
			public static class CampaignInitializeCachedListsPatch
			{
				// Token: 0x06001ADC RID: 6876 RVA: 0x000D51D5 File Offset: 0x000D33D5
				[HarmonyPostfix]
				private static void Postfix()
				{
					GameObjectUtils.FilterItems();
				}
			}
		}

		// Token: 0x020002B6 RID: 694
		[HarmonyPatch(typeof(InventoryManager), "OpenInventoryPresentation")]
		public static class InventoryManagerPatch
		{
			// Token: 0x060015DA RID: 5594 RVA: 0x000C6824 File Offset: 0x000C4A24
			[HarmonyPrefix]
			private static bool Prefix(TextObject leftRosterName)
			{
				Game game = Game.Current;
				bool flag = game == null || !game.CheatMode;
				bool result;
				if (flag)
				{
					result = true;
				}
				else
				{
					try
					{
						ItemRoster itemRoster = new ItemRoster();
						MBReadOnlyList<ItemObject> objectTypeList = Game.Current.ObjectManager.GetObjectTypeList<ItemObject>();
						foreach (ItemObject itemObject in objectTypeList)
						{
							bool flag2 = !TroopItemBlockUtils.ShouldBlockItem(itemObject);
							if (flag2)
							{
								itemRoster.AddToCounts(itemObject, 10);
							}
						}
						MethodInfo getCurrentMarketDataMethod = GameObjectPatch.InventoryManagerPatch.GetCurrentMarketDataMethod;
						IMarketData marketData = ((getCurrentMarketDataMethod != null) ? getCurrentMarketDataMethod.Invoke(null, null) : null) as IMarketData;
						InventoryLogic inventoryLogic = new InventoryLogic(null);
						inventoryLogic.Initialize(itemRoster, MobileParty.MainParty, false, true, CharacterObject.PlayerCharacter, -1, marketData, false, leftRosterName, null, null);
						FieldInfo field = InventoryManager.Instance.GetType().GetField("_inventoryLogic", BindingFlags.Instance | BindingFlags.NonPublic);
						if (field != null)
						{
							field.SetValue(InventoryManager.Instance, inventoryLogic);
						}
						InventoryState inventoryState = Game.Current.GameStateManager.CreateState<InventoryState>();
						inventoryState.InitializeLogic(inventoryLogic);
						Game.Current.GameStateManager.PushState(inventoryState, 0);
						result = false;
					}
					catch (Exception arg)
					{
						TKLog.Instance.Debug(string.Format("InventoryManagerPatch error: {0}", arg));
						result = true;
					}
				}
				return result;
			}

			// Token: 0x04000A31 RID: 2609
			private static readonly MethodInfo GetCurrentMarketDataMethod = typeof(InventoryManager).GetMethod("GetCurrentMarketData", BindingFlags.Static | BindingFlags.NonPublic);
		}
	}
}
