using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.BaigongForgingRecordSystem
{
	// Token: 0x0200028F RID: 655
	internal class BaigongForgingRecordBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001510 RID: 5392 RVA: 0x000C41F4 File Offset: 0x000C23F4
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.Onnewgamecreated));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.OnWeeklyTick));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x000C4262 File Offset: 0x000C2462
		private void Onnewgamecreated(CampaignGameStarter starter)
		{
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000C4268 File Offset: 0x000C2468
		private void OnPlayerBattleEnd(MapEvent @event)
		{
			BattleSideEnum oppositeSide = Extensions.GetOppositeSide(@event.PlayerSide);
			BattleSideEnum playerSide = @event.PlayerSide;
			int casualties = @event.GetMapEventSide(oppositeSide).Casualties;
			int casualties2 = @event.GetMapEventSide(playerSide).Casualties;
			float num = (float)casualties2 / (float)casualties;
			int numberOfInvolvedMen = @event.GetNumberOfInvolvedMen();
			Random random = new Random();
			int num2 = random.Next(0, 100);
			bool flag = numberOfInvolvedMen > 1500 && num2 > 30 && num > 0.1f;
			if (flag)
			{
				int num3 = random.Next(1, 4);
				MobileParty.MainParty.ItemRoster.AddToCounts(BaigongForgingRecordBehavior._item, num3);
				InformationManager.DisplayMessage(new InformationMessage("恭喜你，获得大胜！", Colors.Green));
				InformationManager.DisplayMessage(new InformationMessage("在打扫战场的时候，获得" + num3.ToString() + "个天外玄铁", Colors.Green));
			}
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000C4348 File Offset: 0x000C2548
		private void OnWeeklyTick()
		{
			Settlement settlement = Settlement.Find("town_yuzhou_liangguo_dangshan");
			Random random = new Random();
			int num = random.Next(1, 5);
			bool flag = settlement != null && settlement.Owner == Hero.MainHero;
			if (flag)
			{
				MobileParty.MainParty.ItemRoster.AddToCounts(BaigongForgingRecordBehavior._item, num);
				string str = "因为你占领了";
				TextObject name = settlement.GetName();
				InformationManager.DisplayMessage(new InformationMessage(str + ((name != null) ? name.ToString() : null) + ",它为你提供了一些天外玄铁", Colors.Green));
			}
			try
			{
				List<ItemObject> list = new List<ItemObject>();
				foreach (CharacterObject characterObject in CharacterObject.All)
				{
					bool flag2 = characterObject != null && !characterObject.IsTemplate;
					if (flag2)
					{
						bool flag3 = characterObject.Culture != null;
						if (flag3)
						{
							string stringId = characterObject.Culture.StringId;
							string text = stringId;
							uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
							if (num2 <= 2145570414U)
							{
								if (num2 <= 528816700U)
								{
									if (num2 <= 385966589U)
									{
										if (num2 != 326240313U)
										{
											if (num2 != 332259274U)
											{
												if (num2 == 385966589U)
												{
													if (text == "heximazei")
													{
														goto IL_489;
													}
												}
											}
											else if (text == "sili")
											{
												goto IL_489;
											}
										}
										else if (text == "yizhou")
										{
											goto IL_489;
										}
									}
									else if (num2 != 423887525U)
									{
										if (num2 != 496452124U)
										{
											if (num2 == 528816700U)
											{
												if (text == "beifangshizu_bandits")
												{
													goto IL_489;
												}
											}
										}
										else if (text == "qiangzu_bandits")
										{
											goto IL_489;
										}
									}
									else if (text == "jingzhou")
									{
										goto IL_489;
									}
								}
								else if (num2 <= 1706523026U)
								{
									if (num2 != 746837137U)
									{
										if (num2 != 898629650U)
										{
											if (num2 == 1706523026U)
											{
												if (text == "jizhou")
												{
													goto IL_489;
												}
											}
										}
										else if (text == "haikou_bandits")
										{
											goto IL_489;
										}
									}
									else if (text == "neutral_culture")
									{
										goto IL_489;
									}
								}
								else if (num2 != 1909886802U)
								{
									if (num2 != 2081817742U)
									{
										if (num2 == 2145570414U)
										{
											if (text == "xingtu_bandits")
											{
												goto IL_489;
											}
										}
									}
									else if (text == "shanyue_bandits")
									{
										goto IL_489;
									}
								}
								else if (text == "yangzhou")
								{
									goto IL_489;
								}
							}
							else if (num2 <= 3253358208U)
							{
								if (num2 <= 2430685694U)
								{
									if (num2 != 2215609517U)
									{
										if (num2 != 2278573150U)
										{
											if (num2 == 2430685694U)
											{
												if (text == "manzu_bandits")
												{
													goto IL_489;
												}
											}
										}
										else if (text == "jiaozhou")
										{
											goto IL_489;
										}
									}
									else if (text == "xiongnu_bandits")
									{
										goto IL_489;
									}
								}
								else if (num2 != 2461867442U)
								{
									if (num2 != 2515189099U)
									{
										if (num2 == 3253358208U)
										{
											if (text == "shuizei_bandits")
											{
												goto IL_489;
											}
										}
									}
									else if (text == "yongliang")
									{
										goto IL_489;
									}
								}
								else if (text == "youzhou")
								{
									goto IL_489;
								}
							}
							else if (num2 <= 3643544269U)
							{
								if (num2 != 3255051797U)
								{
									if (num2 != 3325307701U)
									{
										if (num2 == 3643544269U)
										{
											if (text == "bingzhou")
											{
												goto IL_489;
											}
										}
									}
									else if (text == "yanzhou")
									{
										goto IL_489;
									}
								}
								else if (text == "yuzhou")
								{
									goto IL_489;
								}
							}
							else if (num2 != 3895163186U)
							{
								if (num2 != 4013306412U)
								{
									if (num2 == 4169926139U)
									{
										if (text == "huangjin_bandits")
										{
											goto IL_489;
										}
									}
								}
								else if (text == "xuzhou")
								{
									goto IL_489;
								}
							}
							else if (text == "qingzhou")
							{
								goto IL_489;
							}
							goto IL_6B5;
							IL_489:
							Equipment equipment = characterObject.Equipment;
							bool flag4 = equipment != null;
							if (flag4)
							{
								for (int i = 0; i < 12; i++)
								{
									EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(i);
									ItemObject item = equipmentFromSlot.Item;
									bool flag5 = item == null || item.Culture == null;
									if (!flag5)
									{
										string stringId2 = item.Culture.StringId;
										string a = stringId2;
										if (a == "empire" || a == "aserai" || a == "sturgia" || a == "vlandia" || a == "battania" || a == "khuzait")
										{
											bool flag6 = equipmentFromSlot.Item != null && !list.Contains(equipmentFromSlot.Item);
											if (flag6)
											{
												list.Add(equipmentFromSlot.Item);
												TKLog.Instance.Debug(string.Format("{0}装备的：{1}是原版文化，需要处理：{2}", characterObject.Name, item.Name, item.StringId));
											}
										}
										string stringId3 = item.Culture.StringId;
										string a2 = stringId3;
										if (a2 == "neutral_culture")
										{
											bool flag7 = equipmentFromSlot.Item != null && !list.Contains(equipmentFromSlot.Item);
											if (flag7)
											{
												list.Add(equipmentFromSlot.Item);
												TKLog.Instance.Debug(string.Format("{0}装备的：{1}是中立文化，需要考虑处理：{2}", characterObject.Name, item.Name, item.StringId));
											}
										}
										bool flag8 = item.Culture == null;
										if (flag8)
										{
											bool flag9 = equipmentFromSlot.Item != null && !list.Contains(equipmentFromSlot.Item);
											if (flag9)
											{
												list.Add(equipmentFromSlot.Item);
												TKLog.Instance.Debug(string.Format("{0}装备的：{1}没有文化，需要考虑处理：{2}", characterObject.Name, item.Name, item.StringId));
											}
										}
									}
								}
							}
						}
						IL_6B5:
						bool flag10 = characterObject.Culture == null;
						if (flag10)
						{
							Equipment equipment2 = characterObject.Equipment;
							bool flag11 = equipment2 != null;
							if (flag11)
							{
								for (int j = 0; j < 12; j++)
								{
									EquipmentElement equipmentFromSlot2 = equipment2.GetEquipmentFromSlot(j);
									ItemObject item2 = equipmentFromSlot2.Item;
									bool flag12 = item2 == null || item2.Culture == null;
									if (!flag12)
									{
										string stringId4 = item2.Culture.StringId;
										string a3 = stringId4;
										if (a3 == "empire" || a3 == "aserai" || a3 == "sturgia" || a3 == "vlandia" || a3 == "battania" || a3 == "khuzait")
										{
											bool flag13 = equipmentFromSlot2.Item != null && !list.Contains(equipmentFromSlot2.Item);
											if (flag13)
											{
												list.Add(equipmentFromSlot2.Item);
												TKLog.Instance.Debug(string.Format("{0}装备的：{1}是原版文化，需要处理：{2}", characterObject.Name, item2.Name, item2.StringId));
											}
										}
										string stringId5 = item2.Culture.StringId;
										string a4 = stringId5;
										if (a4 == "neutral_culture")
										{
											bool flag14 = equipmentFromSlot2.Item != null && !list.Contains(equipmentFromSlot2.Item);
											if (flag14)
											{
												list.Add(equipmentFromSlot2.Item);
												TKLog.Instance.Debug(string.Format("{0}装备的：{1}是中立文化，需要考虑处理：{2}", characterObject.Name, item2.Name, item2.StringId));
											}
										}
										bool flag15 = item2.Culture == null;
										if (flag15)
										{
											bool flag16 = equipmentFromSlot2.Item != null && !list.Contains(equipmentFromSlot2.Item);
											if (flag16)
											{
												list.Add(equipmentFromSlot2.Item);
												TKLog.Instance.Debug(string.Format("{0}装备的：{1}没有文化，需要考虑处理：{2}", characterObject.Name, item2.Name, item2.StringId));
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000C4CA0 File Offset: 0x000C2EA0
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			BaigongForgingRecordBehavior._item = MBObjectManager.Instance.GetObject<ItemObject>("darksteel");
			this.AddDialogs(starter);
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000C4CC0 File Offset: 0x000C2EC0
		private void AddDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("Blacksmith_start", "weaponsmith_talk_player", "Blacksmith_talk_00", "大师，你好！", () => CharacterObject.OneToOneConversationCharacter.Occupation == 28, null, 100, null, null);
			starter.AddDialogLine("Blacksmith_talk_00", "Blacksmith_talk_00", "Blacksmith_talk_01", "这位壮士，你好！一看你就需要一把称手的武器，如果你有我需要的特殊材料，我可以帮你把武器进行重铸!但是，最后的成败，与我无关哦！", null, null, 100, null);
			starter.AddPlayerLine("Blacksmith_talk_01", "Blacksmith_talk_01", "Blacksmith_talk_02", "那就劳烦大师了，我这有一些特殊的锻造材料，还望您助我一薄之力！", null, delegate()
			{
				List<InquiryElement> list = new List<InquiryElement>();
				ItemModifier itemModifier;
				foreach (ItemRosterElement itemRosterElement in MobileParty.MainParty.ItemRoster)
				{
					bool flag = false;
					float num = (itemRosterElement.EquipmentElement.ItemModifier == null) ? 1f : itemRosterElement.EquipmentElement.ItemModifier.PriceMultiplier;
					bool flag2 = itemRosterElement.EquipmentElement.Item.Type == 2 || itemRosterElement.EquipmentElement.Item.Type == 3 || itemRosterElement.EquipmentElement.Item.Type == 4 || itemRosterElement.EquipmentElement.Item.Type == 5 || itemRosterElement.EquipmentElement.Item.Type == 6 || itemRosterElement.EquipmentElement.Item.Type == 7 || itemRosterElement.EquipmentElement.Item.Type == 8 || itemRosterElement.EquipmentElement.Item.Type == 9 || (itemRosterElement.EquipmentElement.Item.Type == 10 && itemRosterElement.EquipmentElement.Item.ItemComponent.ItemModifierGroup != null);
					if (flag2)
					{
						bool flag3 = itemRosterElement.EquipmentElement.Item.ItemComponent.ItemModifierGroup != null;
						if (flag3)
						{
							using (List<ItemModifier>.Enumerator enumerator2 = itemRosterElement.EquipmentElement.Item.ItemComponent.ItemModifierGroup.ItemModifiers.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									itemModifier = enumerator2.Current;
									bool flag4 = num < itemModifier.PriceMultiplier;
									if (flag4)
									{
										flag = true;
									}
								}
							}
						}
					}
					bool flag5 = flag;
					if (flag5)
					{
						list.Add(new InquiryElement(itemRosterElement, itemRosterElement.EquipmentElement.GetModifiedItemName().ToString(), new ImageIdentifier(itemRosterElement.EquipmentElement.Item, "")));
					}
				}
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择要锻造的武器", "", list, true, 1, 1, "确定", "取消", delegate(List<InquiryElement> selectedItem)
				{
					bool flag6 = selectedItem.Count > 0;
					if (flag6)
					{
						ItemRosterElement itemRosterElement2 = (ItemRosterElement)selectedItem[0].Identifier;
						bool flag7 = false;
						List<ItemModifier> list2 = new List<ItemModifier>();
						ItemModifierGroup itemModifierGroup = itemRosterElement2.EquipmentElement.Item.ItemComponent.ItemModifierGroup;
						float num2 = (itemRosterElement2.EquipmentElement.ItemModifier == null) ? 1f : itemRosterElement2.EquipmentElement.ItemModifier.PriceMultiplier;
						foreach (ItemModifier itemModifier2 in itemModifierGroup.ItemModifiers)
						{
							bool flag8 = num2 < itemModifier2.PriceMultiplier;
							if (flag8)
							{
								list2.Add(itemModifier2);
								flag7 = true;
							}
						}
						ItemModifier itemModifier3 = new ItemModifier();
						bool flag9 = list2.Count > 0 && flag7;
						if (flag9)
						{
							itemModifier3 = (from itemModifier in list2
							orderby itemModifier.PriceMultiplier
							select itemModifier).First<ItemModifier>();
						}
						Random random = new Random();
						int num3 = random.Next(0, 100);
						MobileParty.MainParty.ItemRoster.AddToCounts(BaigongForgingRecordBehavior._item, -1);
						bool flag10 = num3 < 20;
						if (flag10)
						{
							EquipmentElement equipmentElement;
							equipmentElement..ctor(itemRosterElement2.EquipmentElement.Item, itemModifier3, null, false);
							MobileParty.MainParty.ItemRoster.AddToCounts(itemRosterElement2.EquipmentElement, -1);
							MobileParty.MainParty.ItemRoster.AddToCounts(equipmentElement, 1);
							InformationManager.DisplayMessage(new InformationMessage("恭喜你，装备重铸为：" + equipmentElement.GetModifiedItemName().ToString(), Colors.Green));
						}
						else
						{
							InformationManager.DisplayMessage(new InformationMessage("很遗憾，装备重铸失败。", Colors.Red));
						}
					}
				}, null, "", false), false, false);
			}, 100, delegate(out TextObject explanation)
			{
				int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(BaigongForgingRecordBehavior._item);
				bool flag = itemNumber >= 1;
				bool result;
				if (flag)
				{
					explanation = new TextObject("可以进行重铸！", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要1个" + BaigongForgingRecordBehavior._item.Name.ToString() + "才能打造！", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("Blacksmith_talk_02", "Blacksmith_talk_02", "Blacksmith_talk_end", "多谢大师！", null, null, 100, null, null);
			starter.AddPlayerLine("Blacksmith_talk_01", "Blacksmith_talk_01", "Blacksmith_talk_end", "望您见谅，容我多积攒一些材料。", null, null, 100, null, null);
			starter.AddDialogLine("Blacksmith_talk_end", "Blacksmith_talk_end", "end", "再见！", null, null, 100, null);
			starter.AddPlayerLine("Armorer_start", "weaponsmith_talk_player", "Armorer_talk_00", "大师，你好！", () => CharacterObject.OneToOneConversationCharacter.Occupation == 11, null, 100, null, null);
			starter.AddDialogLine("Armorer_talk_00", "Armorer_talk_00", "Armorer_talk_01", "这位壮士，你好！看你仪表堂堂，贵气逼人，如果你有我需要的特殊材料，我可以重铸你的铠甲!但是，成败与否，与我无关哦！", null, null, 100, null);
			starter.AddPlayerLine("Armorer_talk_01", "Armorer_talk_01", "Armorer_talk_02", "那就麻烦大师了，我这有一些特殊的锻造材料。", null, delegate()
			{
				List<InquiryElement> list = new List<InquiryElement>();
				ItemModifier itemModifier;
				foreach (ItemRosterElement itemRosterElement in MobileParty.MainParty.ItemRoster)
				{
					bool flag = false;
					float num = (itemRosterElement.EquipmentElement.ItemModifier == null) ? 1f : itemRosterElement.EquipmentElement.ItemModifier.PriceMultiplier;
					bool flag2 = itemRosterElement.EquipmentElement.Item.Type == 13 || itemRosterElement.EquipmentElement.Item.Type == 22 || itemRosterElement.EquipmentElement.Item.Type == 15 || itemRosterElement.EquipmentElement.Item.Type == 12 || itemRosterElement.EquipmentElement.Item.Type == 14;
					if (flag2)
					{
						using (List<ItemModifier>.Enumerator enumerator2 = itemRosterElement.EquipmentElement.Item.ItemComponent.ItemModifierGroup.ItemModifiers.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								itemModifier = enumerator2.Current;
								bool flag3 = num < itemModifier.PriceMultiplier;
								if (flag3)
								{
									flag = true;
								}
							}
						}
					}
					bool flag4 = flag;
					if (flag4)
					{
						list.Add(new InquiryElement(itemRosterElement, itemRosterElement.EquipmentElement.GetModifiedItemName().ToString(), new ImageIdentifier(itemRosterElement.EquipmentElement.Item, "")));
					}
				}
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择要锻造的武器", "", list, true, 1, 1, "确定", "取消", delegate(List<InquiryElement> selectedItem)
				{
					bool flag5 = selectedItem.Count > 0;
					if (flag5)
					{
						ItemRosterElement itemRosterElement2 = (ItemRosterElement)selectedItem[0].Identifier;
						bool flag6 = false;
						List<ItemModifier> list2 = new List<ItemModifier>();
						ItemModifierGroup itemModifierGroup = itemRosterElement2.EquipmentElement.Item.ItemComponent.ItemModifierGroup;
						float num2 = (itemRosterElement2.EquipmentElement.ItemModifier == null) ? 1f : itemRosterElement2.EquipmentElement.ItemModifier.PriceMultiplier;
						foreach (ItemModifier itemModifier2 in itemModifierGroup.ItemModifiers)
						{
							bool flag7 = num2 < itemModifier2.PriceMultiplier;
							if (flag7)
							{
								list2.Add(itemModifier2);
								flag6 = true;
							}
						}
						ItemModifier itemModifier3 = new ItemModifier();
						bool flag8 = list2.Count > 0 && flag6;
						if (flag8)
						{
							itemModifier3 = (from itemModifier in list2
							orderby itemModifier.PriceMultiplier
							select itemModifier).First<ItemModifier>();
						}
						Random random = new Random();
						int num3 = random.Next(0, 100);
						MobileParty.MainParty.ItemRoster.AddToCounts(BaigongForgingRecordBehavior._item, -1);
						bool flag9 = num3 < 20;
						if (flag9)
						{
							EquipmentElement equipmentElement;
							equipmentElement..ctor(itemRosterElement2.EquipmentElement.Item, itemModifier3, null, false);
							MobileParty.MainParty.ItemRoster.AddToCounts(itemRosterElement2.EquipmentElement, -1);
							MobileParty.MainParty.ItemRoster.AddToCounts(equipmentElement, 1);
							InformationManager.DisplayMessage(new InformationMessage("恭喜你，装备重铸为：" + equipmentElement.GetModifiedItemName().ToString(), Colors.Green));
						}
						else
						{
							InformationManager.DisplayMessage(new InformationMessage("很遗憾，装备重铸失败。", Colors.Red));
						}
					}
				}, null, "", false), false, false);
			}, 100, delegate(out TextObject explanation)
			{
				int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(BaigongForgingRecordBehavior._item);
				bool flag = itemNumber >= 1;
				bool result;
				if (flag)
				{
					explanation = new TextObject("可以进行重铸！", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要1个" + BaigongForgingRecordBehavior._item.Name.ToString() + "才能打造！", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("Armorer_talk_02", "Armorer_talk_02", "Armorer_talk_end", "多谢大师！。", null, null, 100, null, null);
			starter.AddPlayerLine("Armorer_talk_01", "Armorer_talk_01", "Armorer_talk_end", "望您见谅，容我多积攒一些材料。", null, null, 100, null, null);
			starter.AddDialogLine("Armorer_talk_end", "Armorer_talk_end", "end", "再见！", null, null, 100, null);
			starter.AddPlayerLine("Darksteel_talk_00", "hero_main_options", "Darksteel_talk_01", "请求特殊物品", () => CharacterObject.OneToOneConversationCharacter.HeroObject.IsKingdomLeader && CharacterObject.OneToOneConversationCharacter.HeroObject.MapFaction.Leader.Clan.Kingdom == Hero.MainHero.Clan.Kingdom, null, 100, delegate(out TextObject explanation)
			{
				explanation = new TextObject("可以获得一些特殊物品", null);
				return true;
			}, null);
			starter.AddDialogLine("Darksteel_talk_01", "Darksteel_talk_01", "Darksteel_talk_02", Hero.MainHero.ToString() + ",你功勋卓著，战斗十分勇猛，确实有这个资格获得特殊物品，你想要什么？", null, null, 100, null);
			starter.AddPlayerLine("Darksteel_talk_duihuanxuantie_01", "Darksteel_talk_02", "Darksteel_talk_03", "请主公，赐予我一个天外玄铁。", null, delegate()
			{
				MobileParty.MainParty.ItemRoster.AddToCounts(BaigongForgingRecordBehavior._item, 1);
				TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -500, true);
				Hero.MainHero.Clan.Kingdom.Leader.ChangeHeroGold(10000);
				InformationManager.DisplayMessage(new InformationMessage(Hero.MainHero.Clan.Kingdom.Leader.Name.ToString() + "赏赐了你一个天外玄铁", Colors.Red));
			}, 100, delegate(out TextObject explanation)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag = heroActiveOfficialPosition.Merit >= 500;
				bool result;
				if (flag)
				{
					explanation = new TextObject("花费500功勋换取天外玄铁", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要500功勋", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("Darksteel_talk_duihuanxuantie_02", "Darksteel_talk_02", "Darksteel_talk_03", "请主公，赐予我五个天外玄铁。", null, delegate()
			{
				MobileParty.MainParty.ItemRoster.AddToCounts(BaigongForgingRecordBehavior._item, 5);
				TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -2500, true);
				Hero.MainHero.Clan.Kingdom.Leader.ChangeHeroGold(50000);
				InformationManager.DisplayMessage(new InformationMessage(Hero.MainHero.Clan.Kingdom.Leader.Name.ToString() + "赏赐了你五个天外玄铁", Colors.Red));
			}, 100, delegate(out TextObject explanation)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag = heroActiveOfficialPosition.Merit >= 2500;
				bool result;
				if (flag)
				{
					explanation = new TextObject("花费2500功勋换取天外玄铁", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要2500功勋", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("Darksteel_talk_duihuanxuantie_03", "Darksteel_talk_02", "Darksteel_talk_03", "请主公，赐予我十个个天外玄铁。", null, delegate()
			{
				MobileParty.MainParty.ItemRoster.AddToCounts(BaigongForgingRecordBehavior._item, 10);
				TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -5000, true);
				Hero.MainHero.Clan.Kingdom.Leader.ChangeHeroGold(100000);
				InformationManager.DisplayMessage(new InformationMessage(Hero.MainHero.Clan.Kingdom.Leader.Name.ToString() + "赏赐了你十个天外玄铁", Colors.Red));
			}, 100, delegate(out TextObject explanation)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag = heroActiveOfficialPosition.Merit >= 5000;
				bool result;
				if (flag)
				{
					explanation = new TextObject("花费5000功勋换取天外玄铁", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要5000功勋", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddDialogLine("Darksteel_talk_end", "Darksteel_talk_03", "hero_leave", Hero.MainHero.ToString() + "，你的功绩足以获得它。现在，特赏赐于你天外玄铁！", null, null, 100, null);
			starter.AddPlayerLine("Darksteel_talk_02_end", "Darksteel_talk_02", "Darksteel_talk_02_end_01", "请容我，再想一想", null, null, 100, null, null);
			starter.AddDialogLine("Darksteel_talk_02_end_01", "Darksteel_talk_02_end_01", "hero_leave", "那你再认真思考一下吧！", null, null, 100, null);
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x000C511D File Offset: 0x000C331D
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x040009C5 RID: 2501
		private static ItemObject _item;
	}
}
