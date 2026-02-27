using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001DF RID: 479
	[HarmonyPatch]
	public class ItemConsumptionBehavior_MakeConsumption_Patch
	{
		// Token: 0x06000F11 RID: 3857 RVA: 0x0008D548 File Offset: 0x0008B748
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ItemConsumptionBehavior), "MakeConsumption")]
		[HarmonyPrefix]
		public static bool Prefix(Town town, Dictionary<ItemCategory, float> categoryDemand, Dictionary<ItemCategory, int> saleLog)
		{
			bool flag;
			if (town != null && categoryDemand != null && saleLog != null && town.MarketData != null)
			{
				PartyBase owner = town.Owner;
				flag = (((owner != null) ? owner.ItemRoster : null) == null);
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			bool result;
			if (flag2)
			{
				result = true;
			}
			else
			{
				saleLog.Clear();
				TownMarketData marketData = town.MarketData;
				ItemRoster itemRoster = town.Owner.ItemRoster;
				for (int i = itemRoster.Count - 1; i >= 0; i--)
				{
					ItemRosterElement elementCopyAtIndex = itemRoster.GetElementCopyAtIndex(i);
					EquipmentElement equipmentElement = elementCopyAtIndex.EquipmentElement;
					bool flag3 = equipmentElement.IsEmpty || equipmentElement.Item == null;
					if (!flag3)
					{
						ItemObject item = equipmentElement.Item;
						bool flag4 = false;
						bool flag5 = SoliderConstants.SoliderListItemCategory != null;
						if (flag5)
						{
							foreach (string text in SoliderConstants.SoliderListItemCategory)
							{
								ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(text);
								bool flag6 = @object != null && @object == item;
								if (flag6)
								{
									flag4 = true;
									break;
								}
							}
						}
						bool flag7 = flag4;
						if (!flag7)
						{
							int amount = elementCopyAtIndex.Amount;
							ItemCategory itemCategory = ItemObjectExtensions.GetItemCategory(item);
							bool flag8 = itemCategory == null;
							if (!flag8)
							{
								float demand;
								bool flag9 = categoryDemand.TryGetValue(itemCategory, out demand);
								if (flag9)
								{
									float num = ItemConsumptionBehavior_MakeConsumption_Patch.CalculateBudget(town, demand, itemCategory);
									bool flag10 = num > 0.01f;
									if (flag10)
									{
										int price = marketData.GetPrice(equipmentElement, null, false, null);
										bool flag11 = price <= 0;
										if (!flag11)
										{
											float num2 = num / (float)price;
											bool flag12 = num2 > (float)amount;
											if (flag12)
											{
												num2 = (float)amount;
											}
											int num3 = MBRandom.RoundRandomized(num2);
											bool flag13 = num3 > amount;
											if (flag13)
											{
												num3 = amount;
											}
											itemRoster.AddToCounts(equipmentElement, -num3);
											categoryDemand[itemCategory] = num - num2 * (float)price;
											town.ChangeGold(num3 * price);
											bool flag14 = !saleLog.ContainsKey(itemCategory);
											if (flag14)
											{
												saleLog[itemCategory] = 0;
											}
											ItemCategory key = itemCategory;
											saleLog[key] += num3;
										}
									}
								}
							}
						}
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0008D7B0 File Offset: 0x0008B9B0
		private static float CalculateBudget(Town town, float demand, ItemCategory category)
		{
			return demand * MathF.Pow(town.GetItemCategoryPriceIndex(category), 0.3f);
		}
	}
}
