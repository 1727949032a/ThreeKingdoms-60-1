using System;
using System.Collections.Generic;
using Helpers;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000CC RID: 204
	public class SpecialityEffectBehavior : CampaignBehaviorBase
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x00043A74 File Offset: 0x00041C74
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.HeroPrisonerReleased.AddNonSerializedListener(this, new Action<Hero, PartyBase, IFaction, EndCaptivityDetail>(this.OnHeroPrisonerReleased));
			CampaignEvents.OnPartyJoinedArmyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyJoinedArmy));
			CampaignEvents.PartyRemovedFromArmyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyRemovedFromArmy));
			CampaignEvents.ArmyDispersed.AddNonSerializedListener(this, new Action<Army, Army.ArmyDispersionReason, bool>(this.OnArmyDispersed));
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00043AFC File Offset: 0x00041CFC
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			try
			{
				bool flag = mobileParty == MobileParty.MainParty && settlement.IsTown;
				if (flag)
				{
					HeroSpeciality subCommanderSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetSubCommanderSpecialityReadOnly(MobileParty.MainParty, SpecialityCollection.Assistant);
					bool flag2 = subCommanderSpecialityReadOnly != null;
					if (flag2)
					{
						int gold = Hero.MainHero.Gold;
						int num = gold / 10;
						ItemRoster itemRoster = settlement.Town.Owner.ItemRoster;
						InventoryLogic inventoryLogic = new InventoryLogic(settlement.SettlementComponent.Owner);
						inventoryLogic.Initialize(itemRoster, PartyBase.MainParty.ItemRoster, PartyBase.MainParty.MemberRoster, true, true, CharacterObject.PlayerCharacter, -1, this.GetCurrentMarketData(), false, null, null, null);
						List<Tuple<ItemObject, int, int>> list = new List<Tuple<ItemObject, int, int>>();
						foreach (ItemRosterElement itemRosterElement in itemRoster)
						{
							bool flag3 = itemRosterElement.EquipmentElement.Item != null && itemRosterElement.EquipmentElement.Item.IsFood;
							if (flag3)
							{
								int itemPrice = inventoryLogic.GetItemPrice(itemRosterElement.EquipmentElement, true);
								list.Add(new Tuple<ItemObject, int, int>(itemRosterElement.EquipmentElement.Item, itemRosterElement.Amount, itemPrice));
							}
						}
						bool flag4 = list.Count == 0;
						if (!flag4)
						{
							list.Sort((Tuple<ItemObject, int, int> x, Tuple<ItemObject, int, int> y) => x.Item3.CompareTo(y.Item3));
							int count = list.Count;
							int num2 = num / count;
							int num3 = 0;
							int num4 = 0;
							HashSet<ItemObject> purchasedItems = new HashSet<ItemObject>();
							foreach (Tuple<ItemObject, int, int> value in list)
							{
								ItemObject itemObject;
								int num5;
								int num6;
								value.Deconstruct(out itemObject, out num5, out num6);
								ItemObject itemObject2 = itemObject;
								int val = num5;
								int num7 = num6;
								bool flag5 = mobileParty.GetNumDaysForFoodToLast() > 10;
								if (flag5)
								{
									break;
								}
								bool flag6 = num2 >= num7;
								if (flag6)
								{
									int val2 = num2 / num7;
									int num8 = Math.Min(val, val2);
									bool flag7 = num8 > 0;
									if (flag7)
									{
										mobileParty.ItemRoster.AddToCounts(itemObject2, num8);
										itemRoster.AddToCounts(itemObject2, -num8);
										int num9 = num8 * num7;
										num3 += num9;
										num4 += num2 - num9;
										purchasedItems.Add(itemObject2);
									}
								}
								else
								{
									num4 += num2;
								}
							}
							list.RemoveAll((Tuple<ItemObject, int, int> item) => purchasedItems.Contains(item.Item1));
							bool flag8 = true;
							while (flag8 && num4 > 0)
							{
								flag8 = false;
								foreach (Tuple<ItemObject, int, int> value2 in list)
								{
									ItemObject itemObject;
									int num5;
									int num6;
									value2.Deconstruct(out itemObject, out num6, out num5);
									ItemObject itemObject3 = itemObject;
									int num10 = num5;
									bool flag9 = mobileParty.GetNumDaysForFoodToLast() > 10;
									if (flag9)
									{
										break;
									}
									bool flag10 = num4 >= num10;
									if (flag10)
									{
										int num11 = 1;
										mobileParty.ItemRoster.AddToCounts(itemObject3, num11);
										itemRoster.AddToCounts(itemObject3, -num11);
										int num12 = num11 * num10;
										num3 += num12;
										num4 -= num12;
										flag8 = true;
										bool flag11 = num4 <= 0;
										if (flag11)
										{
											break;
										}
									}
								}
							}
							bool flag12 = num3 > 0;
							if (flag12)
							{
								GiveGoldAction.ApplyForCharacterToParty(Hero.MainHero, settlement.Town.Owner, num3, false);
							}
							InformationManager.DisplayMessage(new InformationMessage(string.Format("副将{0}，为您的部队购买了足够的补给。", subCommanderSpecialityReadOnly.OwnerHero.Name), Colors.Green));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ILogger instance = TKLog.Instance;
				string str = "SpecialityEffectBehavior OnSettlementEntered had err:";
				Exception ex2 = ex;
				instance.Debug(str + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00043F64 File Offset: 0x00042164
		private IMarketData GetCurrentMarketData()
		{
			IMarketData marketData = null;
			bool flag = Campaign.Current.GameMode == 1;
			if (flag)
			{
				Settlement settlement = MobileParty.MainParty.CurrentSettlement;
				bool flag2 = settlement == null;
				if (flag2)
				{
					settlement = SettlementHelper.FindNearestTown(null, null);
				}
				bool flag3 = settlement != null;
				if (flag3)
				{
					bool isVillage = settlement.IsVillage;
					if (isVillage)
					{
						marketData = settlement.Village.MarketData;
					}
					else
					{
						bool isTown = settlement.IsTown;
						if (isTown)
						{
							marketData = settlement.Town.MarketData;
						}
					}
				}
			}
			bool flag4 = marketData == null;
			if (flag4)
			{
				marketData = null;
			}
			return marketData;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00043FFC File Offset: 0x000421FC
		private void OnHeroPrisonerReleased(Hero prisoner, PartyBase party, IFaction capturerFaction, EndCaptivityDetail detail)
		{
			bool flag = prisoner != null && prisoner.BattleEquipment.IsValid && party != null && party == PartyBase.MainParty;
			if (flag)
			{
				HeroSpeciality subCommanderSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetSubCommanderSpecialityReadOnly(MobileParty.MainParty, SpecialityCollection.Brigands);
				bool flag2 = subCommanderSpecialityReadOnly != null;
				if (flag2)
				{
					EquipmentElement equipmentElement = EquipmentElement.Invalid;
					int num = 3;
					for (int i = 0; i < num; i++)
					{
						int num2 = 12;
						int num3 = MBRandom.RandomInt(num2);
						equipmentElement = prisoner.BattleEquipment[num3];
						bool flag3 = !equipmentElement.IsEmpty;
						if (flag3)
						{
							prisoner.BattleEquipment[num3] = EquipmentElement.Invalid;
							party.ItemRoster.AddToCounts(equipmentElement, 1);
							string text = prisoner.IsFemale ? "她" : "他";
							InformationManager.DisplayMessage(new InformationMessage(string.Format("副将{0}，在您释放俘虏{1}前，强夺了{2}的{3}。", new object[]
							{
								subCommanderSpecialityReadOnly.OwnerHero.Name,
								prisoner.Name,
								text,
								equipmentElement.Item.Name
							}), Colors.Green));
							break;
						}
					}
				}
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00044134 File Offset: 0x00042334
		private void OnPartyJoinedArmy(MobileParty mobileParty)
		{
			bool flag = mobileParty.LeaderHero == null || mobileParty.Army == null;
			if (!flag)
			{
				int heroSpecialityLevel = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityLevel(mobileParty.LeaderHero, SpecialityCollection.FriendshipWithMAN);
				bool flag2 = heroSpecialityLevel > 0;
				if (flag2)
				{
					this._army2ToughMarchLevelDict[mobileParty.Army] = heroSpecialityLevel;
				}
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00044194 File Offset: 0x00042394
		private void OnPartyRemovedFromArmy(MobileParty mobileParty)
		{
			bool flag = mobileParty.LeaderHero == null || mobileParty.Army == null;
			if (!flag)
			{
				int armySpecialityLevel = TKCampaign.Current.SpecialitySystem.GetArmySpecialityLevel(mobileParty, SpecialityCollection.FriendshipWithMAN);
				bool flag2 = armySpecialityLevel > 0;
				if (flag2)
				{
					this._army2ToughMarchLevelDict[mobileParty.Army] = armySpecialityLevel;
				}
				else
				{
					this._army2ToughMarchLevelDict.Remove(mobileParty.Army);
				}
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00044208 File Offset: 0x00042408
		public void OnArmyDispersed(Army army, Army.ArmyDispersionReason reason, bool isPlayersArmy)
		{
			bool flag = army != null;
			if (flag)
			{
				this._army2ToughMarchLevelDict.Remove(army);
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00044230 File Offset: 0x00042430
		public int Get_FriendshipWithMAN_Level(Army army)
		{
			bool flag = this._army2ToughMarchLevelDict.ContainsKey(army);
			int result;
			if (flag)
			{
				result = this._army2ToughMarchLevelDict[army];
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00044263 File Offset: 0x00042463
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Army, int>>(base.GetType().Name + "_army2QinManLevelDict", ref this._army2ToughMarchLevelDict);
		}

		// Token: 0x04000233 RID: 563
		private Dictionary<Army, int> _army2ToughMarchLevelDict = new Dictionary<Army, int>();
	}
}
