using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.KingdomHeroAndClanSystem.CampaignBehaviors
{
	// Token: 0x020001E8 RID: 488
	public class KingdomHeroAndClanSystemBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000F7F RID: 3967 RVA: 0x000933D7 File Offset: 0x000915D7
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x000933DC File Offset: 0x000915DC
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyTick));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00093432 File Offset: 0x00091632
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddDialogs(starter);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00093440 File Offset: 0x00091640
		private void AddDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("companion_kingdom_rejoin_otherclan", "hero_main_options", "companion_rejoin", "现在我要调配你进入其他家族！", () => CharacterObject.OneToOneConversationCharacter.HeroObject.Clan == Clan.PlayerClan && CharacterObject.OneToOneConversationCharacter.HeroObject.Spouse != Hero.MainHero && Hero.MainHero.IsKingdomLeader, delegate()
			{
				List<InquiryElement> list = new List<InquiryElement>();
				MBReadOnlyList<Clan> clans = Hero.MainHero.Clan.Kingdom.Clans;
				foreach (Clan clan in clans)
				{
					bool flag = clan == Clan.PlayerClan;
					if (!flag)
					{
						TextObject textObject = new TextObject("Ready to be selected!", null);
						bool flag2 = true;
						float num = 0f;
						bool flag3 = clan != Clan.PlayerClan && clan != null && clan.Leader != null;
						if (flag3)
						{
							num = clan.Leader.GetRelationWithPlayer();
						}
						textObject = new TextObject("你与该派系目前的关系为：" + num.ToString(), null);
						list.Add(new InquiryElement(clan, clan.Name.ToString(), new ImageIdentifier(clan.Banner), flag2, textObject.ToString()));
					}
				}
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("将要调往的家族", "", list, true, 1, 1, "确定", "取消", delegate(List<InquiryElement> selectedItem)
				{
					bool flag4 = selectedItem.Count > 0;
					if (flag4)
					{
						Clan clan2 = (Clan)selectedItem[0].Identifier;
						Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
						RemoveCompanionAction.ApplyByFire(Hero.MainHero.Clan, oneToOneConversationHero);
						bool flag5 = oneToOneConversationHero.PartyBelongedTo == MobileParty.MainParty;
						if (flag5)
						{
							MobileParty.MainParty.MemberRoster.AddToCounts(oneToOneConversationHero.CharacterObject, -1, false, 0, 0, true, -1);
						}
						bool flag6 = oneToOneConversationHero.PartyBelongedTo == null;
						if (!flag6)
						{
							oneToOneConversationHero.PartyBelongedTo.ActualClan = clan2;
							oneToOneConversationHero.PartyBelongedTo.Party.SetVisualAsDirty();
						}
						oneToOneConversationHero.Clan = clan2;
						bool flag7 = clan2.Kingdom == Hero.MainHero.Clan.Kingdom;
						if (flag7)
						{
							TextObject name = oneToOneConversationHero.Name;
							string str = (name != null) ? name.ToString() : null;
							string str2 = "成功被调到";
							TextObject name2 = clan2.Name;
							InformationManager.DisplayMessage(new InformationMessage(str + str2 + ((name2 != null) ? name2.ToString() : null) + "任职！"));
						}
						ChangeRelationAction.ApplyEmissaryRelation(clan2.Leader, Hero.MainHero, 20, true);
						oneToOneConversationHero.ChangeHeroGold(-50000);
						ChangeClanInfluenceAction.Apply(clan2, -500f);
						TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -1000, true);
					}
				}, null, "", false), false, false);
			}, 100, delegate(out TextObject explanation)
			{
				Hero mainHero = Hero.MainHero;
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag = mainHero.Gold > 50000 && mainHero.Clan.Influence > 500f && heroActiveOfficialPosition.Merit >= 1000;
				bool result;
				if (flag)
				{
					explanation = new TextObject("你现在可以增强你势力里面的其他派系！", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("你暂时没有足够的钱或势力来增强其他派系！(50000金币，500影响，1000战功)", null);
					result = false;
				}
				return result;
			}, null);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x000934CC File Offset: 0x000916CC
		private void WeeklyTick()
		{
			foreach (Clan clan in Clan.All)
			{
				bool flag = clan.Kingdom != null && !clan.Leader.IsKingdomLeader && clan != Clan.PlayerClan;
				if (flag)
				{
					bool flag2 = clan.Leader.Gold > 20000 && clan.Settlements != null && clan.Heroes.Count < clan.CompanionLimit && clan.Influence > 200f;
					if (flag2)
					{
						int traitLevel = clan.Leader.GetTraitLevel(new TraitObject("Calculating"));
						Random random = new Random();
						int num = random.Next(1, 101);
						num += traitLevel;
						bool flag3 = num > 85;
						if (flag3)
						{
							this.Recruitment(clan);
						}
					}
				}
			}
			foreach (Kingdom kingdom in Kingdom.All)
			{
				bool flag4 = kingdom != null && kingdom.Leader != null && kingdom.Leader != Hero.MainHero;
				if (flag4)
				{
					bool flag5 = this.AiCanCreatClan(kingdom);
					MBReadOnlyList<Settlement> settlements = kingdom.Leader.Clan.Settlements;
					bool flag6 = flag5;
					if (flag6)
					{
						this.CreateNewClan(kingdom, settlements);
					}
					Clan clan2 = kingdom.Leader.Clan;
					bool flag7 = clan2 != Clan.PlayerClan && clan2.Leader.Gold > 10000 && clan2.Heroes.Count < clan2.CompanionLimit && clan2.Influence > 500f;
					if (flag7)
					{
						int traitLevel2 = clan2.Leader.GetTraitLevel(new TraitObject("Calculating"));
						Random random2 = new Random();
						int num2 = random2.Next(1, 101);
						num2 += traitLevel2;
						bool flag8 = clan2.Leader.StringId == "lord_caocao" || clan2.Leader.StringId == "lord_liubei" || clan2.Leader.StringId == "lord_sunce";
						if (flag8)
						{
							num2 += 20;
						}
						bool flag9 = num2 > 80;
						if (flag9)
						{
							this.Recruitment(clan2);
						}
					}
				}
			}
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00093790 File Offset: 0x00091990
		private bool AiCanCreatClan(Kingdom kingdom)
		{
			MBReadOnlyList<Clan> clans = kingdom.Clans;
			int num = 0;
			int num2 = 0;
			Clan clan = kingdom.Leader.Clan;
			foreach (Clan clan2 in clans)
			{
				int num3 = this.Getclanherocount(clan2);
				bool flag = num3 >= 0;
				if (flag)
				{
					num2++;
				}
			}
			bool flag2 = (double)num2 > (double)clans.Count / 2.0;
			bool result;
			if (flag2)
			{
				result = false;
			}
			else
			{
				foreach (Settlement settlement in clan.Kingdom.Settlements)
				{
					bool flag3 = settlement.IsTown || settlement.IsCastle;
					if (flag3)
					{
						num++;
					}
				}
				bool flag4 = num < 4;
				if (flag4)
				{
					result = false;
				}
				else
				{
					bool flag5 = clan == Clan.PlayerClan || (clan.Leader.Gold < 100000 && clan.Influence < 500f);
					result = !flag5;
				}
			}
			return result;
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x000938EC File Offset: 0x00091AEC
		private void OnDailyTick()
		{
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x000938F0 File Offset: 0x00091AF0
		private void Allocatetalents(Clan clan)
		{
			List<Clan> list = new List<Clan>();
			foreach (Clan clan2 in clan.Kingdom.Clans)
			{
				bool flag = clan2 == clan || clan2 == Clan.PlayerClan;
				if (!flag)
				{
					list.Add(clan2);
				}
			}
			List<Clan> list2 = (from clan1 in list
			orderby clan1.Leader.GetRelation(clan.Leader) descending
			select clan1).ToList<Clan>();
			List<Hero> list3 = new List<Hero>();
			foreach (Hero hero in clan.Heroes)
			{
				bool flag2 = hero.IsWanderer || (hero.IsLord && !hero.IsClanLeader && !hero.IsChild && !hero.IsPartyLeader && !hero.IsPrisoner && !hero.IsClanLeader && hero.Spouse != hero.Clan.Leader && hero.Age > 20f);
				if (flag2)
				{
					list3.Add(hero);
				}
			}
			bool flag3 = list3.Count > 0;
			if (flag3)
			{
				foreach (Clan clan3 in list2)
				{
					bool flag4 = this.Getclanherocount(clan3) == 0;
					if (flag4)
					{
						break;
					}
					bool flag5 = list3.Count > 0;
					if (!flag5)
					{
						break;
					}
					Hero hero2 = list3[0];
					list3.Remove(hero2);
					hero2.Clan = clan3;
					bool flag6 = hero2.GetRelation(clan3.Leader) > 20;
					if (flag6)
					{
						ChangeRelationAction.ApplyRelationChangeBetweenHeroes(clan3.Leader, clan.Leader, 20, true);
					}
					else
					{
						bool flag7 = hero2.GetRelation(clan3.Leader) < 0;
						if (flag7)
						{
							ChangeRelationAction.ApplyRelationChangeBetweenHeroes(clan3.Leader, clan.Leader, -10, true);
						}
						else
						{
							ChangeRelationAction.ApplyRelationChangeBetweenHeroes(clan3.Leader, clan.Leader, 10, true);
						}
					}
					bool flag8 = clan.Kingdom == Clan.PlayerClan.Kingdom;
					if (flag8)
					{
						InformationManager.DisplayMessage(new InformationMessage(hero2.Name.ToString() + "被调到" + clan3.Name.ToString()));
					}
				}
			}
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00093C08 File Offset: 0x00091E08
		private int Getclanherocount(Clan clan1)
		{
			int commanderLimit = clan1.CommanderLimit;
			int num = 0;
			foreach (Settlement settlement in clan1.Settlements)
			{
				bool flag = settlement.IsCastle || settlement.IsTown;
				if (flag)
				{
					num++;
				}
			}
			return commanderLimit + num - clan1.Heroes.Count;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00093C9C File Offset: 0x00091E9C
		private void Recruitment(Clan clan)
		{
			bool isKingdomLeader = clan.Leader.IsKingdomLeader;
			if (isKingdomLeader)
			{
				foreach (Settlement settlement in clan.Kingdom.Settlements)
				{
					foreach (Hero hero in Hero.AllAliveHeroes)
					{
						bool flag = hero.CurrentSettlement == settlement && hero.IsWanderer && hero.Clan == null;
						if (flag)
						{
							bool flag2 = clan.Leader.Gold > 50000 && clan.Heroes.Count < clan.CompanionLimit;
							if (flag2)
							{
								TextObject name = clan.Kingdom.Name;
								string str = (name != null) ? name.ToString() : null;
								string str2 = "征辟";
								TextObject name2 = hero.Name;
								string text = str + str2 + ((name2 != null) ? name2.ToString() : null) + "加入朝堂!";
								bool flag3 = clan.Kingdom == Hero.MainHero.Clan.Kingdom;
								if (flag3)
								{
									InformationManager.DisplayMessage(new InformationMessage(text, Colors.Green));
								}
								this.Setequip(hero);
								hero.CompanionOf = clan;
								clan.Leader.ChangeHeroGold(-10000);
								clan.Influence -= 100f;
								bool flag4 = clan.Influence < 0f;
								if (flag4)
								{
									clan.Influence = 0f;
								}
							}
							bool flag5 = clan.Heroes.Count > clan.CompanionLimit;
							if (flag5)
							{
								break;
							}
						}
					}
				}
			}
			bool flag6 = !clan.Leader.IsKingdomLeader && clan.Kingdom != null;
			if (flag6)
			{
				foreach (Settlement settlement2 in clan.Settlements)
				{
					foreach (Hero hero2 in Hero.AllAliveHeroes)
					{
						bool flag7 = hero2.CurrentSettlement == settlement2 && hero2.IsWanderer && hero2.Clan == null;
						if (flag7)
						{
							bool flag8 = clan.Leader.Gold > 10000 && clan.Heroes.Count < clan.CompanionLimit && clan.Influence > 100f;
							if (flag8)
							{
								hero2.CompanionOf = clan;
								string[] array = new string[6];
								int num = 0;
								TextObject name3 = hero2.Name;
								array[num] = ((name3 != null) ? name3.ToString() : null);
								array[1] = "接受了";
								int num2 = 2;
								TextObject name4 = clan.Leader.Name;
								array[num2] = ((name4 != null) ? name4.ToString() : null);
								array[3] = "的邀请。\r\n加入了";
								int num3 = 4;
								TextObject name5 = clan.Name;
								array[num3] = ((name5 != null) ? name5.ToString() : null);
								array[5] = "！";
								string text2 = string.Concat(array);
								bool flag9 = clan.Kingdom == Hero.MainHero.Clan.Kingdom;
								if (flag9)
								{
									InformationManager.DisplayMessage(new InformationMessage(text2, Colors.Green));
								}
								this.Setequip(hero2);
								MBEquipmentRoster randomElementInefficiently = Extensions.GetRandomElementInefficiently<MBEquipmentRoster>(Campaign.Current.Models.EquipmentSelectionModel.GetEquipmentRostersForDeliveredOffspring(hero2));
								bool flag10 = randomElementInefficiently != null;
								if (flag10)
								{
									Equipment randomElementInefficiently2 = Extensions.GetRandomElementInefficiently<Equipment>(MBEquipmentRosterExtensions.GetCivilianEquipments(randomElementInefficiently));
									EquipmentHelper.AssignHeroEquipmentFromEquipment(hero2, randomElementInefficiently2);
									Equipment equipment = new Equipment(false);
									equipment.FillFrom(randomElementInefficiently2, false);
									EquipmentHelper.AssignHeroEquipmentFromEquipment(hero2, equipment);
								}
								clan.Leader.ChangeHeroGold(-3000);
								clan.Influence -= 50f;
								bool flag11 = clan.Influence < 0f;
								if (flag11)
								{
									clan.Influence = 0f;
								}
							}
							bool flag12 = clan.Heroes.Count > clan.CompanionLimit;
							if (flag12)
							{
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00094148 File Offset: 0x00092348
		private void Setequip(Hero hero)
		{
			ItemRosterElement itemRosterElement = default(ItemRosterElement);
			ItemObject itemObject = new ItemObject();
			List<ItemObject> list = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s7002_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s7003_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c05_s7001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c05_s7002_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8002_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c06_s5001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c06_s6001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c04_s7001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c04_s7002_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c03_s7001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c08_s7001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c08_s7002_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c07_s7001_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c10_s6002_head"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c10_s6005_head")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(5, itemRosterElement.EquipmentElement);
			List<ItemObject> list2 = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s016_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s019_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c05_s7001_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c03_s7001_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c08_s7002_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c08_s7001_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c07_s6002_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c10_s6002_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c10_s6005_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s7001_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c06_s6001_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c06_s6002_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c04_s6001_shoulder"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s7002_shoulder")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list2), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(9, itemRosterElement.EquipmentElement);
			List<ItemObject> list3 = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8001_body"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8002_body"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c04_s7002_body"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c04_s7001_body"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c08_s7001_body"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c08_s7002_body")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list3), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(6, itemRosterElement.EquipmentElement);
			List<ItemObject> list4 = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s7001_arm"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s7002_arm"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c06_s7001_arm"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8002_arm"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8001_arm"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c04_s7001_arm")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list4), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(8, itemRosterElement.EquipmentElement);
			List<ItemObject> list5 = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s6002_leg"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s7001_leg"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c01_s7002_leg"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8001_leg"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c02_s8002_leg"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c08_s7001_leg"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c10_s5002_leg"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_ar_c10_s5006_leg")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list5), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(7, itemRosterElement.EquipmentElement);
			List<ItemObject> list6 = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("noble_horse_battania"),
				MBObjectManager.Instance.GetObject<ItemObject>("noble_horse_khamseen"),
				MBObjectManager.Instance.GetObject<ItemObject>("noble_horse"),
				MBObjectManager.Instance.GetObject<ItemObject>("storm_charger")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list6), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(10, itemRosterElement.EquipmentElement);
			List<ItemObject> list7 = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("sg_hh_c01_001_b"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_hh_c05_001_c"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_hh_c02_001_t3"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_hh_c08_001_t3"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_hh_c07_001_t2")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list7), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(11, itemRosterElement.EquipmentElement);
			List<ItemObject> list8 = new List<ItemObject>
			{
				MBObjectManager.Instance.GetObject<ItemObject>("sg_t4_ht_axe2_001"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_t4_ht_axe2_003"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_t4_ht_axe2_004"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_t4_ht_sword_002"),
				MBObjectManager.Instance.GetObject<ItemObject>("sg_t4_ht_sword_001")
			};
			itemRosterElement..ctor(Extensions.GetRandomElementInefficiently<ItemObject>(list8), 1, null);
			hero.BattleEquipment.AddEquipmentToSlotWithoutAgent(0, itemRosterElement.EquipmentElement);
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("sg_npc_wuguan_head");
			ItemRosterElement itemRosterElement2;
			itemRosterElement2..ctor(@object, 1, null);
			hero.CivilianEquipment.AddEquipmentToSlotWithoutAgent(5, itemRosterElement2.EquipmentElement);
			ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("sg_npc_wuguan_body");
			ItemRosterElement itemRosterElement3;
			itemRosterElement3..ctor(object2, 1, null);
			hero.CivilianEquipment.AddEquipmentToSlotWithoutAgent(5, itemRosterElement3.EquipmentElement);
			ItemObject object3 = MBObjectManager.Instance.GetObject<ItemObject>("sg_npc_wuguan_leg");
			ItemRosterElement itemRosterElement4;
			itemRosterElement4..ctor(object3, 1, null);
			hero.CivilianEquipment.AddEquipmentToSlotWithoutAgent(5, itemRosterElement4.EquipmentElement);
			hero.CivilianEquipment.GetEquipmentFromSlot(9).Clear();
			hero.CivilianEquipment.GetEquipmentFromSlot(8).Clear();
			hero.CivilianEquipment.GetEquipmentFromSlot(0).Clear();
			hero.CivilianEquipment.GetEquipmentFromSlot(1).Clear();
			hero.CivilianEquipment.GetEquipmentFromSlot(2).Clear();
			hero.CivilianEquipment.GetEquipmentFromSlot(3).Clear();
			ItemObject object4 = MBObjectManager.Instance.GetObject<ItemObject>("lz_hj_chushi_2");
			ItemRosterElement itemRosterElement5;
			itemRosterElement5..ctor(object4, 1, null);
			hero.CivilianEquipment.AddEquipmentToSlotWithoutAgent(0, itemRosterElement5.EquipmentElement);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00094980 File Offset: 0x00092B80
		private void CreateNewClan(Kingdom kingdom, MBReadOnlyList<Settlement> settlement1)
		{
			List<Hero> preselectionList = this.GetPreselectionList(kingdom);
			Settlement settlement2 = null;
			Hero hero = null;
			foreach (Settlement settlement3 in settlement1)
			{
				bool isCastle = settlement3.IsCastle;
				if (isCastle)
				{
					settlement2 = settlement3;
					break;
				}
			}
			bool flag = settlement2 == null;
			if (flag)
			{
				foreach (Settlement settlement4 in settlement1)
				{
					bool isTown = settlement4.IsTown;
					if (isTown)
					{
						settlement2 = settlement4;
					}
				}
			}
			bool flag2 = settlement2 == null;
			if (!flag2)
			{
				bool flag3 = preselectionList.Count == 0;
				if (!flag3)
				{
					for (int i = 0; i < preselectionList.Count; i++)
					{
						Hero hero2 = preselectionList[i];
						bool flag4 = !hero2.IsClanLeader && !hero2.IsKingdomLeader && hero2.IsAlive && hero2.IsLord && !hero2.IsPrisoner && !hero2.IsPartyLeader && hero2.Spouse != hero2.Clan.Leader;
						if (flag4)
						{
							hero = hero2;
							break;
						}
						bool flag5 = i == 3;
						if (flag5)
						{
							break;
						}
						bool flag6 = preselectionList.Count < 3 && i == preselectionList.Count;
						if (flag6)
						{
							break;
						}
					}
					bool flag7 = hero == null;
					if (!flag7)
					{
						TextObject name = hero.Name;
						TextObject textObject = new TextObject(((name != null) ? name.ToString() : null) + "派系", null);
						bool flag8 = !hero.IsClanLeader && !hero.IsKingdomLeader && hero.IsAlive && hero.IsLord && !hero.IsPrisoner && !hero.IsPartyLeader;
						if (flag8)
						{
							bool flag9 = hero == null || settlement2 == null || textObject == null;
							if (!flag9)
							{
								bool flag10 = settlement2.OwnerClan != kingdom.Leader.Clan;
								if (!flag10)
								{
									int heroClanIconId = KingdomHeroAndClanSystemBehavior.GetHeroClanIconId(hero);
									Clan clan = Clan.CreateCompanionToLordClan(hero, settlement2, textObject, heroClanIconId);
									clan.AddRenown(200f, true);
									hero.Clan = clan;
									clan.Kingdom = kingdom;
									clan.UpdateBannerColor(clan.Kingdom.Color, clan.Kingdom.Color2);
									ChangeOwnerOfSettlementAction.ApplyByDefault(hero, settlement2);
									ChangeRelationAction.ApplyRelationChangeBetweenHeroes(hero, hero.Clan.Kingdom.Leader, 50, true);
									string kingdomLeaderText = this.GetKingdomLeaderText(clan, hero, settlement2);
									bool flag11 = clan.Kingdom == Hero.MainHero.Clan.Kingdom;
									if (flag11)
									{
										InformationManager.DisplayMessage(new InformationMessage(kingdomLeaderText, Colors.Green));
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00094C84 File Offset: 0x00092E84
		public static int GetHeroClanIconId(Hero heroleader)
		{
			int result = 1807;
			bool flag = heroleader != null && !string.IsNullOrEmpty(heroleader.Name.ToString());
			if (flag)
			{
				string text = heroleader.ToString();
				bool flag2 = text.Length <= 4;
				if (flag2)
				{
					char c = text[0];
					char c2 = c;
					char c3 = c2;
					if (c3 <= '池')
					{
						if (c3 <= '容')
						{
							if (c3 <= '包')
							{
								if (c3 <= '俟')
								{
									if (c3 <= '交')
									{
										if (c3 <= '乌')
										{
											if (c3 <= '东')
											{
												if (c3 == '丁')
												{
													return 3977;
												}
												if (c3 == '万')
												{
													return 3962;
												}
												if (c3 == '东')
												{
													return 4160;
												}
											}
											else
											{
												if (c3 == '严')
												{
													return 3827;
												}
												if (c3 == '丰')
												{
													return 4192;
												}
												if (c3 == '乌')
												{
													return 4021;
												}
											}
										}
										else if (c3 <= '乜')
										{
											if (c3 == '乐')
											{
												return 3881;
											}
											if (c3 == '乔')
											{
												return 4082;
											}
											if (c3 == '乜')
											{
												return 4188;
											}
										}
										else if (c3 <= '于')
										{
											if (c3 == '习')
											{
												return 4132;
											}
											if (c3 == '于')
											{
												return 3882;
											}
										}
										else
										{
											switch (c3)
											{
											case '云':
												return 3841;
											case '互':
											case '亓':
												break;
											case '五':
												return 4293;
											case '井':
												return 4017;
											default:
												if (c3 == '交')
												{
													return 4317;
												}
												break;
											}
										}
									}
									else if (c3 <= '伊')
									{
										if (c3 <= '仰')
										{
											if (c3 == '仇')
											{
												return 4042;
											}
											if (c3 == '从')
											{
												return 4071;
											}
											if (c3 == '仰')
											{
												return 4036;
											}
										}
										else
										{
											if (c3 == '仲')
											{
												return 4038;
											}
											if (c3 == '任')
											{
												return 3858;
											}
											if (c3 == '伊')
											{
												return 4039;
											}
										}
									}
									else if (c3 <= '何')
									{
										if (c3 == '伍')
										{
											return 3889;
										}
										if (c3 == '伏')
										{
											return 3914;
										}
										if (c3 == '何')
										{
											return 3821;
										}
									}
									else if (c3 <= '侯')
									{
										if (c3 == '余')
										{
											return 3890;
										}
										if (c3 == '侯')
										{
											return 4030;
										}
									}
									else
									{
										if (c3 == '俞')
										{
											return 3857;
										}
										if (c3 == '俟')
										{
											return 4227;
										}
									}
								}
								else if (c3 <= '冉')
								{
									if (c3 <= '兖')
									{
										if (c3 <= '储')
										{
											if (c3 == '倪')
											{
												return 3871;
											}
											if (c3 == '傅')
											{
												return 3884;
											}
											if (c3 == '储')
											{
												return 4011;
											}
										}
										else
										{
											if (c3 == '元')
											{
												return 3891;
											}
											if (c3 == '充')
											{
												return 4124;
											}
											if (c3 == '兖')
											{
												return 4316;
											}
										}
									}
									else if (c3 <= '关')
									{
										if (c3 == '党')
										{
											return 4091;
										}
										if (c3 == '全')
										{
											return 4033;
										}
										if (c3 == '关')
										{
											return 4194;
										}
									}
									else if (c3 <= '养')
									{
										if (c3 == '典')
										{
											return 4290;
										}
										if (c3 == '养')
										{
											return 4189;
										}
									}
									else
									{
										if (c3 == '冀')
										{
											return 4116;
										}
										if (c3 == '冉')
										{
											return 4101;
										}
									}
								}
								else if (c3 <= '凤')
								{
									if (c3 <= '冷')
									{
										if (c3 == '农')
										{
											return 4120;
										}
										if (c3 == '冯')
										{
											return 3809;
										}
										if (c3 == '冷')
										{
											return 4177;
										}
									}
									else
									{
										if (c3 == '凉')
										{
											return 4313;
										}
										if (c3 == '凌')
										{
											return 3959;
										}
										if (c3 == '凤')
										{
											return 3854;
										}
									}
								}
								else if (c3 <= '利')
								{
									if (c3 == '刁')
									{
										return 3948;
									}
									if (c3 == '刘')
									{
										return 1802;
									}
									if (c3 == '利')
									{
										return 4164;
									}
								}
								else if (c3 <= '劳')
								{
									if (c3 == '别')
									{
										return 4126;
									}
									if (c3 == '劳')
									{
										return 4095;
									}
								}
								else
								{
									if (c3 == '勾')
									{
										return 4174;
									}
									if (c3 == '包')
									{
										return 3985;
									}
								}
							}
							else if (c3 <= '唐')
							{
								if (c3 <= '双')
								{
									if (c3 <= '卞')
									{
										if (c3 <= '卓')
										{
											if (c3 == '匡')
											{
												return 4153;
											}
											if (c3 == '华')
											{
												return 3828;
											}
											if (c3 == '卓')
											{
												return 4077;
											}
										}
										else
										{
											if (c3 == '单')
											{
												return 3982;
											}
											if (c3 == '卜')
											{
												return 3892;
											}
											if (c3 == '卞')
											{
												return 3886;
											}
										}
									}
									else if (c3 <= '印')
									{
										if (c3 == '卢')
										{
											return 3967;
										}
										if (c3 == '卫')
										{
											return 3812;
										}
										if (c3 == '印')
										{
											return 4065;
										}
									}
									else if (c3 <= '厉')
									{
										if (c3 == '危')
										{
											return 3940;
										}
										if (c3 == '厉')
										{
											return 4047;
										}
									}
									else
									{
										if (c3 == '厍')
										{
											return 4171;
										}
										if (c3 == '双')
										{
											return 4088;
										}
									}
								}
								else if (c3 <= '后')
								{
									if (c3 <= '叶')
									{
										if (c3 == '古')
										{
											return 4138;
										}
										if (c3 == '史')
										{
											return 3863;
										}
										if (c3 == '叶')
										{
											return 4057;
										}
									}
									else
									{
										if (c3 == '司')
										{
											return 4059;
										}
										if (c3 == '吉')
										{
											return 3990;
										}
										if (c3 == '后')
										{
											return 4198;
										}
									}
								}
								else if (c3 <= '吴')
								{
									if (c3 == '向')
									{
										return 4137;
									}
									if (c3 == '吕')
									{
										return 3822;
									}
									if (c3 == '吴')
									{
										return 3806;
									}
								}
								else if (c3 <= '和')
								{
									if (c3 == '周')
									{
										return 3805;
									}
									if (c3 == '和')
									{
										return 3897;
									}
								}
								else
								{
									if (c3 == '咸')
									{
										return 4074;
									}
									if (c3 == '唐')
									{
										return 3864;
									}
								}
							}
							else if (c3 <= '孟')
							{
								if (c3 <= '奚')
								{
									if (c3 <= '国')
									{
										if (c3 == '商')
										{
											return 4294;
										}
										if (c3 == '喻')
										{
											return 3836;
										}
										if (c3 == '国')
										{
											return 4154;
										}
									}
									else
									{
										if (c3 == '堵')
										{
											return 4100;
										}
										if (c3 == '夔')
										{
											return 4167;
										}
										if (c3 == '奚')
										{
											return 3845;
										}
									}
								}
								else if (c3 <= '姬')
								{
									if (c3 == '姚')
									{
										return 3901;
									}
									if (c3 == '姜')
									{
										return 3832;
									}
									if (c3 == '姬')
									{
										return 4097;
									}
								}
								else if (c3 <= '孔')
								{
									if (c3 == '娄')
									{
										return 3939;
									}
									if (c3 == '孔')
									{
										return 3825;
									}
								}
								else
								{
									if (c3 == '孙')
									{
										return 1804;
									}
									if (c3 == '孟')
									{
										return 3894;
									}
								}
							}
							else if (c3 <= '宗')
							{
								if (c3 <= '安')
								{
									if (c3 == '季')
									{
										return 3934;
									}
									if (c3 == '宁')
									{
										return 4041;
									}
									if (c3 == '安')
									{
										return 3879;
									}
								}
								else
								{
									if (c3 == '宋')
									{
										return 3918;
									}
									if (c3 == '宓')
									{
										return 4031;
									}
									if (c3 == '宗')
									{
										return 3976;
									}
								}
							}
							else if (c3 <= '宦')
							{
								if (c3 == '审')
								{
									return 4286;
								}
								if (c3 == '宣')
								{
									return 3978;
								}
								if (c3 == '宦')
								{
									return 4133;
								}
							}
							else if (c3 <= '宰')
							{
								if (c3 == '宫')
								{
									return 4040;
								}
								if (c3 == '宰')
								{
									return 4102;
								}
							}
							else
							{
								if (c3 == '家')
								{
									return 4007;
								}
								if (c3 == '容')
								{
									return 4136;
								}
							}
						}
						else if (c3 <= '扶')
						{
							if (c3 <= '广')
							{
								if (c3 <= '岑')
								{
									if (c3 <= '尚')
									{
										if (c3 <= '富')
										{
											if (c3 == '宿')
											{
												return 4066;
											}
											if (c3 == '寇')
											{
												return 4156;
											}
											if (c3 == '富')
											{
												return 4019;
											}
										}
										else
										{
											if (c3 == '寿')
											{
												return 4111;
											}
											if (c3 == '封')
											{
												return 4008;
											}
											if (c3 == '尚')
											{
												return 4119;
											}
										}
									}
									else if (c3 <= '居')
									{
										if (c3 == '尤')
										{
											return 3819;
										}
										if (c3 == '尹')
										{
											return 3900;
										}
										if (c3 == '居')
										{
											return 4146;
										}
									}
									else if (c3 <= '屠')
									{
										if (c3 == '屈')
										{
											return 3924;
										}
										if (c3 == '屠')
										{
											return 4079;
										}
									}
									else
									{
										if (c3 == '山')
										{
											return 4027;
										}
										if (c3 == '岑')
										{
											return 3867;
										}
									}
								}
								else if (c3 <= '巫')
								{
									if (c3 <= '巢')
									{
										if (c3 == '崔')
										{
											return 3989;
										}
										if (c3 == '嵇')
										{
											return 3994;
										}
										if (c3 == '巢')
										{
											return 4193;
										}
									}
									else
									{
										if (c3 == '左')
										{
											return 3987;
										}
										if (c3 == '巩')
										{
											return 4170;
										}
										if (c3 == '巫')
										{
											return 4020;
										}
									}
								}
								else if (c3 <= '席')
								{
									if (c3 == '巴')
									{
										return 4023;
									}
									if (c3 == '师')
									{
										return 4169;
									}
									if (c3 == '席')
									{
										return 3933;
									}
								}
								else if (c3 <= '幸')
								{
									if (c3 == '常')
									{
										return 3880;
									}
									switch (c3)
									{
									case '干':
										return 3973;
									case '平':
										return 3895;
									case '并':
										return 4315;
									case '幸':
										return 4058;
									}
								}
								else
								{
									if (c3 == '幽')
									{
										return 4314;
									}
									if (c3 == '广')
									{
										return 4157;
									}
								}
							}
							else if (c3 <= '徐')
							{
								if (c3 <= '廉')
								{
									if (c3 <= '庞')
									{
										if (c3 == '庄')
										{
											return 4127;
										}
										if (c3 == '应')
										{
											return 3975;
										}
										if (c3 == '庞')
										{
											return 3920;
										}
									}
									else
									{
										if (c3 == '康')
										{
											return 3888;
										}
										if (c3 == '庾')
										{
											return 4143;
										}
										if (c3 == '廉')
										{
											return 3866;
										}
									}
								}
								else if (c3 <= '弘')
								{
									if (c3 == '廖')
									{
										return 4142;
									}
									if (c3 == '弓')
									{
										return 4024;
									}
									if (c3 == '弘')
									{
										return 4152;
									}
								}
								else if (c3 <= '强')
								{
									if (c3 == '张')
									{
										return 3824;
									}
									if (c3 == '强')
									{
										return 3936;
									}
								}
								else
								{
									if (c3 == '彭')
									{
										return 3847;
									}
									if (c3 == '徐')
									{
										return 3950;
									}
								}
							}
							else if (c3 <= '戎')
							{
								if (c3 <= '慎')
								{
									if (c3 == '怀')
									{
										return 4068;
									}
									if (c3 == '惠')
									{
										return 4004;
									}
									if (c3 == '慎')
									{
										return 4140;
									}
								}
								else
								{
									if (c3 == '慕')
									{
										return 4129;
									}
									if (c3 == '戈')
									{
										return 4141;
									}
									if (c3 == '戎')
									{
										return 4048;
									}
								}
							}
							else if (c3 <= '戴')
							{
								if (c3 == '成')
								{
									return 3915;
								}
								if (c3 == '戚')
								{
									return 3833;
								}
								if (c3 == '戴')
								{
									return 3916;
								}
							}
							else if (c3 <= '扈')
							{
								if (c3 == '房')
								{
									return 3970;
								}
								if (c3 == '扈')
								{
									return 4114;
								}
							}
							else
							{
								if (c3 == '扬')
								{
									return 4318;
								}
								if (c3 == '扶')
								{
									return 4099;
								}
							}
						}
						else if (c3 <= '杭')
						{
							if (c3 <= '晏')
							{
								if (c3 <= '时')
								{
									if (c3 <= '文')
									{
										if (c3 == '支')
										{
											return 3963;
										}
										if (c3 == '敖')
										{
											return 4175;
										}
										if (c3 == '文')
										{
											return 4155;
										}
									}
									else
									{
										if (c3 == '新')
										{
											return 4295;
										}
										switch (c3)
										{
										case '方':
											return 3856;
										case '斺':
										case '斻':
											break;
										case '於':
											return 4003;
										case '施':
											return 3823;
										default:
											if (c3 == '时')
											{
												return 3883;
											}
											break;
										}
									}
								}
								else if (c3 <= '易')
								{
									if (c3 == '昌')
									{
										return 3851;
									}
									if (c3 == '明')
									{
										return 3911;
									}
									if (c3 == '易')
									{
										return 4139;
									}
								}
								else if (c3 <= '晁')
								{
									if (c3 == '昝')
									{
										return 3965;
									}
									if (c3 == '晁')
									{
										return 4173;
									}
								}
								else
								{
									if (c3 == '晋')
									{
										return 4296;
									}
									if (c3 == '晏')
									{
										return 4128;
									}
								}
							}
							else if (c3 <= '曾')
							{
								if (c3 <= '暴')
								{
									if (c3 == '景')
									{
										return 4053;
									}
									if (c3 == '暨')
									{
										return 4145;
									}
									if (c3 == '暴')
									{
										return 4044;
									}
								}
								else
								{
									if (c3 == '曲')
									{
										return 4006;
									}
									if (c3 == '曹')
									{
										return 1803;
									}
									if (c3 == '曾')
									{
										return 4185;
									}
								}
							}
							else if (c3 <= '李')
							{
								if (c3 == '朱')
								{
									return 3817;
								}
								if (c3 == '权')
								{
									return 4219;
								}
								if (c3 == '李')
								{
									return 3804;
								}
							}
							else if (c3 <= '束')
							{
								if (c3 == '杜')
								{
									return 3929;
								}
								if (c3 == '束')
								{
									return 4055;
								}
							}
							else
							{
								if (c3 == '杨')
								{
									return 3816;
								}
								if (c3 == '杭')
								{
									return 3983;
								}
							}
						}
						else if (c3 <= '梁')
						{
							if (c3 <= '柳')
							{
								if (c3 <= '柏')
								{
									if (c3 == '松')
									{
										return 4016;
									}
									if (c3 == '林')
									{
										return 3947;
									}
									if (c3 == '柏')
									{
										return 3837;
									}
								}
								else
								{
									if (c3 == '查')
									{
										return 4197;
									}
									if (c3 == '柯')
									{
										return 3964;
									}
									if (c3 == '柳')
									{
										return 3860;
									}
								}
							}
							else if (c3 <= '桂')
							{
								if (c3 == '柴')
								{
									return 4121;
								}
								if (c3 == '栾')
								{
									return 4043;
								}
								if (c3 == '桂')
								{
									return 4108;
								}
							}
							else if (c3 <= '桓')
							{
								if (c3 == '桑')
								{
									return 4107;
								}
								if (c3 == '桓')
								{
									return 4223;
								}
							}
							else
							{
								if (c3 == '桥')
								{
									return 4289;
								}
								if (c3 == '梁')
								{
									return 3928;
								}
							}
						}
						else if (c3 <= '殷')
						{
							if (c3 <= '欧')
							{
								if (c3 == '梅')
								{
									return 3945;
								}
								if (c3 == '樊')
								{
									return 3957;
								}
								if (c3 == '欧')
								{
									return 4161;
								}
							}
							else
							{
								if (c3 == '步')
								{
									return 4148;
								}
								if (c3 == '武')
								{
									return 4050;
								}
								switch (c3)
								{
								case '殳':
									return 4162;
								case '段':
									return 4018;
								case '殷':
									return 3874;
								}
							}
						}
						else if (c3 <= '毛')
						{
							if (c3 == '毋')
							{
								return 4186;
							}
							if (c3 == '毕')
							{
								return 3876;
							}
							if (c3 == '毛')
							{
								return 3906;
							}
						}
						else if (c3 <= '汉')
						{
							if (c3 == '水')
							{
								return 3838;
							}
							if (c3 == '汉')
							{
								return 1807;
							}
						}
						else
						{
							if (c3 == '江')
							{
								return 3941;
							}
							if (c3 == '池')
							{
								return 4081;
							}
						}
					}
					else if (c3 <= '蓬')
					{
						if (c3 <= '窦')
						{
							if (c3 <= '王')
							{
								if (c3 <= '游')
								{
									if (c3 <= '沙')
									{
										if (c3 <= '汲')
										{
											if (c3 == '汤')
											{
												return 3872;
											}
											if (c3 == '汪')
											{
												return 3904;
											}
											if (c3 == '汲')
											{
												return 4013;
											}
										}
										else
										{
											if (c3 == '沃')
											{
												return 4163;
											}
											if (c3 == '沈')
											{
												return 3814;
											}
											if (c3 == '沙')
											{
												return 4187;
											}
										}
									}
									else if (c3 <= '洪')
									{
										if (c3 == '沮')
										{
											return 4409;
										}
										if (c3 == '法')
										{
											return 4288;
										}
										if (c3 == '洪')
										{
											return 3984;
										}
									}
									else if (c3 <= '清')
									{
										if (c3 == '浦')
										{
											return 4118;
										}
										if (c3 == '清')
										{
											return 4300;
										}
									}
									else
									{
										if (c3 == '温')
										{
											return 4125;
										}
										if (c3 == '游')
										{
											return 4217;
										}
									}
								}
								else if (c3 <= '濮')
								{
									if (c3 <= '滕')
									{
										if (c3 == '湛')
										{
											return 3903;
										}
										if (c3 == '滑')
										{
											return 3996;
										}
										if (c3 == '滕')
										{
											return 3873;
										}
									}
									else
									{
										if (c3 == '满')
										{
											return 4151;
										}
										if (c3 == '潘')
										{
											return 3843;
										}
										if (c3 == '濮')
										{
											return 4109;
										}
									}
								}
								else if (c3 <= '燕')
								{
									if (c3 == '焦')
									{
										return 4022;
									}
									if (c3 == '熊')
									{
										return 3921;
									}
									if (c3 == '燕')
									{
										return 4115;
									}
								}
								else if (c3 <= '牧')
								{
									if (c3 == '牛')
									{
										return 4110;
									}
									if (c3 == '牧')
									{
										return 4025;
									}
								}
								else
								{
									if (c3 == '狄')
									{
										return 3908;
									}
									if (c3 == '王')
									{
										return 3808;
									}
								}
							}
							else if (c3 <= '眭')
							{
								if (c3 <= '申')
								{
									if (c3 <= '甄')
									{
										if (c3 == '班')
										{
											return 4035;
										}
										if (c3 == '璩')
										{
											return 4106;
										}
										if (c3 == '甄')
										{
											return 4005;
										}
									}
									else
									{
										if (c3 == '甘')
										{
											return 4045;
										}
										if (c3 == '田')
										{
											return 3956;
										}
										if (c3 == '申')
										{
											return 4098;
										}
									}
								}
								else if (c3 <= '益')
								{
									if (c3 == '白')
									{
										return 4067;
									}
									if (c3 == '皮')
									{
										return 3885;
									}
									if (c3 == '益')
									{
										return 4222;
									}
								}
								else if (c3 <= '盛')
								{
									if (c3 == '盖')
									{
										return 4221;
									}
									if (c3 == '盛')
									{
										return 3946;
									}
								}
								else
								{
									if (c3 == '相')
									{
										return 4196;
									}
									if (c3 == '眭')
									{
										return 4292;
									}
								}
							}
							else if (c3 <= '禄')
							{
								if (c3 <= '祁')
								{
									if (c3 == '瞿')
									{
										return 4122;
									}
									if (c3 == '石')
									{
										return 3988;
									}
									if (c3 == '祁')
									{
										return 3905;
									}
								}
								else
								{
									if (c3 == '祖')
									{
										return 4049;
									}
									if (c3 == '祝')
									{
										return 3926;
									}
									if (c3 == '禄')
									{
										return 4158;
									}
								}
							}
							else if (c3 <= '秦')
							{
								if (c3 == '禹')
								{
									return 3907;
								}
								if (c3 == '秋')
								{
									return 4037;
								}
								if (c3 == '秦')
								{
									return 3818;
								}
							}
							else if (c3 <= '穆')
							{
								if (c3 == '程')
								{
									return 3993;
								}
								if (c3 == '穆')
								{
									return 3898;
								}
							}
							else
							{
								if (c3 == '空')
								{
									return 4184;
								}
								if (c3 == '窦')
								{
									return 3839;
								}
							}
						}
						else if (c3 <= '臧')
						{
							if (c3 <= '终')
							{
								if (c3 <= '管')
								{
									if (c3 <= '竺')
									{
										if (c3 == '章')
										{
											return 3840;
										}
										if (c3 == '童')
										{
											return 3942;
										}
										if (c3 == '竺')
										{
											return 4218;
										}
									}
									else
									{
										if (c3 == '符')
										{
											return 4051;
										}
										if (c3 == '简')
										{
											return 4182;
										}
										if (c3 == '管')
										{
											return 3966;
										}
									}
								}
								else if (c3 <= '糜')
								{
									if (c3 == '籍')
									{
										return 4075;
									}
									if (c3 == '米')
									{
										return 3909;
									}
									if (c3 == '糜')
									{
										return 4015;
									}
								}
								else if (c3 <= '红')
								{
									if (c3 == '索')
									{
										return 4073;
									}
									if (c3 == '红')
									{
										return 4200;
									}
								}
								else
								{
									if (c3 == '纪')
									{
										return 3922;
									}
									if (c3 == '终')
									{
										return 4144;
									}
								}
							}
							else if (c3 <= '翁')
							{
								if (c3 <= '罗')
								{
									if (c3 == '经')
									{
										return 3969;
									}
									if (c3 == '缪')
									{
										return 3972;
									}
									if (c3 == '罗')
									{
										return 3875;
									}
								}
								else
								{
									if (c3 == '羊')
									{
										return 4002;
									}
									if (c3 == '羿')
									{
										return 4010;
									}
									if (c3 == '翁')
									{
										return 4000;
									}
								}
							}
							else if (c3 <= '聂')
							{
								if (c3 == '翟')
								{
									return 4092;
								}
								if (c3 == '耿')
								{
									return 4150;
								}
								if (c3 == '聂')
								{
									return 4172;
								}
							}
							else if (c3 <= '胥')
							{
								if (c3 == '胡')
								{
									return 3958;
								}
								if (c3 == '胥')
								{
									return 4085;
								}
							}
							else
							{
								if (c3 == '能')
								{
									return 4086;
								}
								if (c3 == '臧')
								{
									return 3912;
								}
							}
						}
						else if (c3 <= '荆')
						{
							if (c3 <= '苏')
							{
								if (c3 <= '芮')
								{
									if (c3 == '舒')
									{
										return 3923;
									}
									if (c3 == '艾')
									{
										return 4134;
									}
									if (c3 == '芮')
									{
										return 4009;
									}
								}
								else
								{
									if (c3 == '花')
									{
										return 3855;
									}
									if (c3 == '苍')
									{
										return 4087;
									}
									if (c3 == '苏')
									{
										return 3842;
									}
								}
							}
							else if (c3 <= '范')
							{
								if (c3 == '苗')
								{
									return 3853;
								}
								if (c3 == '苦')
								{
									return 4291;
								}
								if (c3 == '范')
								{
									return 3846;
								}
							}
							else if (c3 <= '茹')
							{
								if (c3 == '茅')
								{
									return 3919;
								}
								if (c3 == '茹')
								{
									return 4131;
								}
							}
							else
							{
								if (c3 == '荀')
								{
									return 4001;
								}
								if (c3 == '荆')
								{
									return 4199;
								}
							}
						}
						else if (c3 <= '董')
						{
							if (c3 <= '莫')
							{
								if (c3 == '荣')
								{
									return 3999;
								}
								if (c3 == '莘')
								{
									return 4090;
								}
								if (c3 == '莫')
								{
									return 3968;
								}
							}
							else
							{
								if (c3 == '萧')
								{
									return 3899;
								}
								if (c3 == '葛')
								{
									return 3844;
								}
								if (c3 == '董')
								{
									return 1801;
								}
							}
						}
						else if (c3 <= '蒯')
						{
							if (c3 == '蒋')
							{
								return 3813;
							}
							if (c3 == '蒙')
							{
								return 4080;
							}
							if (c3 == '蒯')
							{
								return 4195;
							}
						}
						else if (c3 <= '蓝')
						{
							if (c3 == '蒲')
							{
								return 4069;
							}
							if (c3 == '蓝')
							{
								return 3931;
							}
						}
						else
						{
							if (c3 == '蓟')
							{
								return 4063;
							}
							if (c3 == '蓬')
							{
								return 4032;
							}
						}
					}
					else if (c3 <= '郗')
					{
						if (c3 <= '贡')
						{
							if (c3 <= '褚')
							{
								if (c3 <= '虞')
								{
									if (c3 <= '蔺')
									{
										if (c3 == '蔚')
										{
											return 4165;
										}
										if (c3 == '蔡')
										{
											return 3955;
										}
										if (c3 == '蔺')
										{
											return 4078;
										}
									}
									else
									{
										if (c3 == '薄')
										{
											return 4064;
										}
										if (c3 == '薛')
										{
											return 3868;
										}
										if (c3 == '虞')
										{
											return 3961;
										}
									}
								}
								else if (c3 <= '衡')
								{
									if (c3 == '蜀')
									{
										return 4298;
									}
									if (c3 == '融')
									{
										return 4176;
									}
									if (c3 == '衡')
									{
										return 4147;
									}
								}
								else if (c3 <= '裘')
								{
									if (c3 == '袁')
									{
										return 1805;
									}
									if (c3 == '裘')
									{
										return 3971;
									}
								}
								else
								{
									if (c3 == '裴')
									{
										return 3997;
									}
									if (c3 == '褚')
									{
										return 3811;
									}
								}
							}
							else if (c3 <= '谈')
							{
								if (c3 <= '詹')
								{
									if (c3 == '解')
									{
										return 3974;
									}
									if (c3 == '訾')
									{
										return 4178;
									}
									if (c3 == '詹')
									{
										return 4054;
									}
								}
								else
								{
									if (c3 == '计')
									{
										return 3913;
									}
									if (c3 == '许')
									{
										return 3820;
									}
									if (c3 == '谈')
									{
										return 3917;
									}
								}
							}
							else if (c3 <= '谷')
							{
								if (c3 == '谢')
								{
									return 3834;
								}
								if (c3 == '谭')
								{
									return 4093;
								}
								if (c3 == '谷')
								{
									return 4028;
								}
							}
							else if (c3 <= '貂')
							{
								if (c3 == '豫')
								{
									return 4320;
								}
								if (c3 == '貂')
								{
									return 4285;
								}
							}
							else
							{
								if (c3 == '贝')
								{
									return 3910;
								}
								if (c3 == '贡')
								{
									return 4094;
								}
							}
						}
						else if (c3 <= '连')
						{
							if (c3 <= '赵')
							{
								if (c3 <= '贺')
								{
									if (c3 == '贲')
									{
										return 3979;
									}
									if (c3 == '费')
									{
										return 3865;
									}
									if (c3 == '贺')
									{
										return 3870;
									}
								}
								else
								{
									if (c3 == '贾')
									{
										return 3937;
									}
									if (c3 == '赖')
									{
										return 4076;
									}
									if (c3 == '赵')
									{
										return 3801;
									}
								}
							}
							else if (c3 <= '车')
							{
								if (c3 == '越')
								{
									return 4166;
								}
								if (c3 == '路')
								{
									return 3938;
								}
								if (c3 == '车')
								{
									return 4029;
								}
							}
							else if (c3 <= '边')
							{
								if (c3 == '辛')
								{
									return 4179;
								}
								if (c3 == '边')
								{
									return 4113;
								}
							}
							else
							{
								if (c3 == '辽')
								{
									return 4299;
								}
								if (c3 == '连')
								{
									return 4130;
								}
							}
						}
						else if (c3 <= '邢')
						{
							if (c3 <= '逢')
							{
								if (c3 == '逄')
								{
									return 4096;
								}
								if (c3 == '通')
								{
									return 4112;
								}
								if (c3 == '逢')
								{
									return 4287;
								}
							}
							else
							{
								if (c3 == '逯')
								{
									return 4220;
								}
								if (c3 == '邓')
								{
									return 3980;
								}
								if (c3 == '邢')
								{
									return 3995;
								}
							}
						}
						else if (c3 <= '邵')
						{
							if (c3 == '那')
							{
								return 4181;
							}
							if (c3 == '邬')
							{
								return 3878;
							}
							switch (c3)
							{
							case '邰':
								return 4070;
							case '邱':
								return 3951;
							case '邴':
								return 4014;
							case '邵':
								return 3902;
							}
						}
						else if (c3 <= '郁')
						{
							if (c3 == '邹')
							{
								return 3835;
							}
							if (c3 == '郁')
							{
								return 3981;
							}
						}
						else
						{
							switch (c3)
							{
							case '郎':
								return 3848;
							case '郏':
								return 4117;
							case '郐':
								break;
							case '郑':
								return 3807;
							default:
								if (c3 == '郗')
								{
									return 4034;
								}
								break;
							}
						}
					}
					else if (c3 <= '雷')
					{
						if (c3 <= '闻')
						{
							if (c3 <= '都')
							{
								if (c3 <= '郤')
								{
									if (c3 == '郜')
									{
										return 4061;
									}
									if (c3 == '郝')
									{
										return 3877;
									}
									if (c3 == '郤')
									{
										return 4105;
									}
								}
								else
								{
									if (c3 == '郦')
									{
										return 4103;
									}
									if (c3 == '郭')
									{
										return 3944;
									}
									if (c3 == '都')
									{
										return 4149;
									}
								}
							}
							else if (c3 <= '金')
							{
								if (c3 == '鄂')
								{
									return 4072;
								}
								if (c3 == '酆')
								{
									return 3861;
								}
								if (c3 == '金')
								{
									return 3829;
								}
							}
							else if (c3 <= '钱')
							{
								if (c3 == '钟')
								{
									return 3949;
								}
								switch (c3)
								{
								case '钭':
									return 4046;
								case '钮':
									return 3991;
								case '钱':
									return 3802;
								}
							}
							else
							{
								if (c3 == '闵')
								{
									return 3932;
								}
								if (c3 == '闻')
								{
									return 4089;
								}
							}
						}
						else if (c3 <= '陆')
						{
							if (c3 <= '阚')
							{
								if (c3 == '阎')
								{
									return 4123;
								}
								if (c3 == '阙')
								{
									return 4159;
								}
								if (c3 == '阚')
								{
									return 4180;
								}
							}
							else
							{
								if (c3 == '阮')
								{
									return 3930;
								}
								if (c3 == '阴')
								{
									return 4083;
								}
								if (c3 == '陆')
								{
									return 3998;
								}
							}
						}
						else if (c3 <= '隆')
						{
							if (c3 == '陈')
							{
								return 3810;
							}
							if (c3 == '陶')
							{
								return 3831;
							}
							if (c3 == '隆')
							{
								return 4168;
							}
						}
						else if (c3 <= '隗')
						{
							if (c3 == '隋')
							{
								return 4297;
							}
							if (c3 == '隗')
							{
								return 4026;
							}
						}
						else
						{
							if (c3 == '雍')
							{
								return 4104;
							}
							if (c3 == '雷')
							{
								return 3869;
							}
						}
					}
					else if (c3 <= '马')
					{
						if (c3 <= '韩')
						{
							if (c3 <= '靳')
							{
								if (c3 == '霍')
								{
									return 3960;
								}
								if (c3 == '青')
								{
									return 4319;
								}
								if (c3 == '靳')
								{
									return 4012;
								}
							}
							else
							{
								if (c3 == '鞠')
								{
									return 4190;
								}
								if (c3 == '韦')
								{
									return 3850;
								}
								if (c3 == '韩')
								{
									return 3815;
								}
							}
						}
						else if (c3 <= '须')
						{
							if (c3 == '韶')
							{
								return 4060;
							}
							if (c3 == '项')
							{
								return 3925;
							}
							if (c3 == '须')
							{
								return 4191;
							}
						}
						else if (c3 <= '颜')
						{
							if (c3 == '顾')
							{
								return 3893;
							}
							if (c3 == '颜')
							{
								return 3943;
							}
						}
						else
						{
							if (c3 == '饶')
							{
								return 4183;
							}
							if (c3 == '马')
							{
								return 3852;
							}
						}
					}
					else if (c3 <= '鲁')
					{
						if (c3 <= '鬱')
						{
							if (c3 == '骆')
							{
								return 3952;
							}
							if (c3 == '高')
							{
								return 3953;
							}
							if (c3 == '鬱')
							{
								return 4084;
							}
						}
						else
						{
							if (c3 == '魏')
							{
								return 3830;
							}
							if (c3 == '鱼')
							{
								return 4135;
							}
							if (c3 == '鲁')
							{
								return 3849;
							}
						}
					}
					else if (c3 <= '黄')
					{
						if (c3 == '鲍')
						{
							return 3862;
						}
						if (c3 == '麻')
						{
							return 3935;
						}
						if (c3 == '黄')
						{
							return 3896;
						}
					}
					else if (c3 <= '齐')
					{
						if (c3 == '黎')
						{
							return 4062;
						}
						if (c3 == '齐')
						{
							return 3887;
						}
					}
					else
					{
						if (c3 == '龙')
						{
							return 4056;
						}
						if (c3 == '龚')
						{
							return 3992;
						}
					}
				}
				bool flag3 = text.Length >= 3;
				if (flag3)
				{
					string text2 = text.Substring(0, 2);
					string text3 = text2;
					string text4 = text3;
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text4);
					if (num <= 2143940443U)
					{
						if (num <= 1178212791U)
						{
							if (num <= 649458703U)
							{
								if (num <= 366851718U)
								{
									if (num <= 234114602U)
									{
										if (num != 2256271U)
										{
											if (num != 209835707U)
											{
												if (num == 234114602U)
												{
													if (text4 == "微生")
													{
														return 4269;
													}
												}
											}
											else if (text4 == "斥候")
											{
												return 2803;
											}
										}
										else if (text4 == "鲜于")
										{
											return 4238;
										}
									}
									else if (num != 271259271U)
									{
										if (num != 319066432U)
										{
											if (num == 366851718U)
											{
												if (text4 == "东方")
												{
													return 4201;
												}
											}
										}
										else if (text4 == "司寇")
										{
											return 4243;
										}
									}
									else if (text4 == "公冶")
									{
										return 4207;
									}
								}
								else if (num <= 549714310U)
								{
									if (num != 377918064U)
									{
										if (num != 444614496U)
										{
											if (num == 549714310U)
											{
												if (text4 == "段干")
												{
													return 4262;
												}
											}
										}
										else if (text4 == "闻人")
										{
											return 4232;
										}
									}
									else if (text4 == "晋楚")
									{
										return 4258;
									}
								}
								else if (num != 592240680U)
								{
									if (num != 619900559U)
									{
										if (num == 649458703U)
										{
											if (text4 == "钟离")
											{
												return 4234;
											}
										}
									}
									else if (text4 == "步兵")
									{
										return 2810;
									}
								}
								else if (text4 == "粮草")
								{
									return 2802;
								}
							}
							else if (num <= 903362736U)
							{
								if (num <= 739688323U)
								{
									if (num != 704863656U)
									{
										if (num != 729239437U)
										{
											if (num == 739688323U)
											{
												if (text4 == "羊舌")
												{
													return 4268;
												}
											}
										}
										else if (text4 == "墨哈")
										{
											return 4281;
										}
									}
									else if (text4 == "太傅")
									{
										return 2806;
									}
								}
								else if (num != 775114084U)
								{
									if (num != 775617352U)
									{
										if (num == 903362736U)
										{
											if (text4 == "言福")
											{
												return 4302;
											}
										}
									}
									else if (text4 == "况郈")
									{
										return 4272;
									}
								}
								else if (text4 == "淳于")
								{
									return 4210;
								}
							}
							else if (num <= 994871476U)
							{
								if (num != 981882363U)
								{
									if (num != 984983450U)
									{
										if (num == 994871476U)
										{
											if (text4 == "先锋")
											{
												return 2801;
											}
										}
									}
									else if (text4 == "单于")
									{
										return 4211;
									}
								}
								else if (text4 == "闾丘")
								{
									return 4239;
								}
							}
							else if (num != 1091058397U)
							{
								if (num != 1111473299U)
								{
									if (num == 1178212791U)
									{
										if (text4 == "皇甫")
										{
											return 4203;
										}
									}
								}
								else if (text4 == "左丘")
								{
									return 4303;
								}
							}
							else if (text4 == "太史")
							{
								return 4304;
							}
						}
						else if (num <= 1729998038U)
						{
							if (num <= 1440980958U)
							{
								if (num <= 1284803617U)
								{
									if (num != 1221309111U)
									{
										if (num != 1258426012U)
										{
											if (num == 1284803617U)
											{
												if (text4 == "尉迟")
												{
													return 4204;
												}
											}
										}
										else if (text4 == "谯笪")
										{
											return 4282;
										}
									}
									else if (text4 == "呼延")
									{
										return 4266;
									}
								}
								else if (num != 1412714647U)
								{
									if (num != 1412968123U)
									{
										if (num == 1440980958U)
										{
											if (text4 == "汝鄢")
											{
												return 4260;
											}
										}
									}
									else if (text4 == "丞相")
									{
										return 2805;
									}
								}
								else if (text4 == "黄巾")
								{
									return 1813;
								}
							}
							else if (num <= 1529176872U)
							{
								if (num != 1494062650U)
								{
									if (num != 1527276491U)
									{
										if (num == 1529176872U)
										{
											if (text4 == "南蛮")
											{
												return 1809;
											}
										}
									}
									else if (text4 == "太叔")
									{
										return 4212;
									}
								}
								else if (text4 == "缑亢")
								{
									return 4271;
								}
							}
							else if (num != 1571367394U)
							{
								if (num != 1631596442U)
								{
									if (num == 1729998038U)
									{
										if (text4 == "年爱")
										{
											return 4283;
										}
									}
								}
								else if (text4 == "南门")
								{
									return 4265;
								}
							}
							else if (text4 == "山越")
							{
								return 1810;
							}
						}
						else if (num <= 1932503762U)
						{
							if (num <= 1797940162U)
							{
								if (num != 1747297801U)
								{
									if (num != 1788463791U)
									{
										if (num == 1797940162U)
										{
											if (text4 == "东郭")
											{
												return 4264;
											}
										}
									}
									else if (text4 == "欧阳")
									{
										return 4229;
									}
								}
								else if (text4 == "东门")
								{
									return 4275;
								}
							}
							else if (num != 1818741305U)
							{
								if (num != 1835573529U)
								{
									if (num == 1932503762U)
									{
										if (text4 == "西门")
										{
											return 4276;
										}
									}
								}
								else if (text4 == "令狐")
								{
									return 4233;
								}
							}
							else if (text4 == "夹谷")
							{
								return 4255;
							}
						}
						else if (num <= 2064047007U)
						{
							if (num != 1999348363U)
							{
								if (num != 2008401195U)
								{
									if (num == 2064047007U)
									{
										if (text4 == "上官")
										{
											return 4225;
										}
									}
								}
								else if (text4 == "慕容")
								{
									return 4237;
								}
							}
							else if (text4 == "宗政")
							{
								return 4208;
							}
						}
						else if (num != 2133414783U)
						{
							if (num != 2137509043U)
							{
								if (num == 2143940443U)
								{
									if (text4 == "宰父")
									{
										return 4256;
									}
								}
							}
							else if (text4 == "宇文")
							{
								return 4235;
							}
						}
						else if (text4 == "校尉")
						{
							return 2807;
						}
					}
					else if (num <= 3338333123U)
					{
						if (num <= 2769989654U)
						{
							if (num <= 2494471132U)
							{
								if (num <= 2302513325U)
								{
									if (num != 2193518979U)
									{
										if (num != 2284049990U)
										{
											if (num == 2302513325U)
											{
												if (text4 == "闫法")
												{
													return 4259;
												}
											}
										}
										else if (text4 == "将军")
										{
											return 2804;
										}
									}
									else if (text4 == "夏侯")
									{
										return 4230;
									}
								}
								else if (num != 2356846508U)
								{
									if (num != 2425712771U)
									{
										if (num == 2494471132U)
										{
											if (text4 == "赫连")
											{
												return 4202;
											}
										}
									}
									else if (text4 == "轩辕")
									{
										return 4216;
									}
								}
								else if (text4 == "羌族")
								{
									return 1811;
								}
							}
							else if (num <= 2645856908U)
							{
								if (num != 2550292338U)
								{
									if (num != 2553745224U)
									{
										if (num == 2645856908U)
										{
											if (text4 == "澹台")
											{
												return 4206;
											}
										}
									}
									else if (text4 == "射手")
									{
										return 2811;
									}
								}
								else if (text4 == "巫马")
								{
									return 4248;
								}
							}
							else if (num != 2681364679U)
							{
								if (num != 2740519511U)
								{
									if (num == 2769989654U)
									{
										if (text4 == "公孙")
										{
											return 1806;
										}
									}
								}
								else if (text4 == "百里")
								{
									return 4263;
								}
							}
							else if (text4 == "南宫")
							{
								return 4280;
							}
						}
						else if (num <= 3042430789U)
						{
							if (num <= 2948814795U)
							{
								if (num != 2777992038U)
								{
									if (num != 2897848268U)
									{
										if (num == 2948814795U)
										{
											if (text4 == "子车")
											{
												return 4245;
											}
										}
									}
									else if (text4 == "壤驷")
									{
										return 4252;
									}
								}
								else if (text4 == "归海")
								{
									return 4267;
								}
							}
							else if (num != 3006390157U)
							{
								if (num != 3038386302U)
								{
									if (num == 3042430789U)
									{
										if (text4 == "岳帅")
										{
											return 4270;
										}
									}
								}
								else if (text4 == "鲜卑")
								{
									return 1808;
								}
							}
							else if (text4 == "第五")
							{
								return 4301;
							}
						}
						else if (num <= 3092901156U)
						{
							if (num != 3071678601U)
							{
								if (num != 3077661036U)
								{
									if (num == 3092901156U)
									{
										if (text4 == "仲孙")
										{
											return 4215;
										}
									}
								}
								else if (text4 == "公良")
								{
									return 4253;
								}
							}
							else if (text4 == "丌官")
							{
								return 4242;
							}
						}
						else if (num != 3168024689U)
						{
							if (num != 3264772229U)
							{
								if (num == 3338333123U)
								{
									if (text4 == "伯赏")
									{
										return 4279;
									}
								}
							}
							else if (text4 == "仉督")
							{
								return 4244;
							}
						}
						else if (text4 == "司马")
						{
							return 4228;
						}
					}
					else if (num <= 3554823699U)
					{
						if (num <= 3422641988U)
						{
							if (num <= 3345711609U)
							{
								if (num != 3344929461U)
								{
									if (num != 3345587100U)
									{
										if (num == 3345711609U)
										{
											if (text4 == "匈奴")
											{
												return 1812;
											}
										}
									}
									else if (text4 == "公西")
									{
										return 4249;
									}
								}
								else if (text4 == "长孙")
								{
									return 4236;
								}
							}
							else if (num != 3365391577U)
							{
								if (num != 3368431271U)
								{
									if (num == 3422641988U)
									{
										if (text4 == "漆雕")
										{
											return 4250;
										}
									}
								}
								else if (text4 == "阳佟")
								{
									return 4284;
								}
							}
							else if (text4 == "涂钦")
							{
								return 4261;
							}
						}
						else if (num <= 3486528711U)
						{
							if (num != 3433454460U)
							{
								if (num != 3468872523U)
								{
									if (num == 3486528711U)
									{
										if (text4 == "司空")
										{
											return 4241;
										}
									}
								}
								else if (text4 == "拓跋")
								{
									return 4254;
								}
							}
							else if (text4 == "梁丘")
							{
								return 4274;
							}
						}
						else if (num != 3502172329U)
						{
							if (num != 3541870376U)
							{
								if (num == 3554823699U)
								{
									if (text4 == "公羊")
									{
										return 4205;
									}
								}
							}
							else if (text4 == "骑射")
							{
								return 2812;
							}
						}
						else if (text4 == "佘佴")
						{
							return 4278;
						}
					}
					else if (num <= 3860443221U)
					{
						if (num <= 3702217874U)
						{
							if (num != 3564198788U)
							{
								if (num != 3629599142U)
								{
									if (num == 3702217874U)
									{
										if (text4 == "商牟")
										{
											return 4277;
										}
									}
								}
								else if (text4 == "濮阳")
								{
									return 4209;
								}
							}
							else if (text4 == "乐正")
							{
								return 4251;
							}
						}
						else if (num != 3702969602U)
						{
							if (num != 3827399403U)
							{
								if (num == 3860443221U)
								{
									if (text4 == "谷梁")
									{
										return 4257;
									}
								}
							}
							else if (text4 == "骑兵")
							{
								return 2809;
							}
						}
						else if (text4 == "端木")
						{
							return 4247;
						}
					}
					else if (num <= 3985589434U)
					{
						if (num != 3882386132U)
						{
							if (num != 3893008783U)
							{
								if (num == 3985589434U)
								{
									if (text4 == "参军")
									{
										return 2808;
									}
								}
							}
							else if (text4 == "司徒")
							{
								return 4240;
							}
						}
						else if (text4 == "诸葛")
						{
							return 4231;
						}
					}
					else if (num != 3990911536U)
					{
						if (num != 4061256326U)
						{
							if (num == 4132801433U)
							{
								if (text4 == "颛孙")
								{
									return 4246;
								}
							}
						}
						else if (text4 == "申屠")
						{
							return 4213;
						}
					}
					else if (text4 == "有琴")
					{
						return 4273;
					}
				}
			}
			return result;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0009981C File Offset: 0x00097A1C
		private string GetKingdomLeaderText(Clan clan, Hero heroleader, Settlement newsettlement)
		{
			string result = "";
			bool flag = false;
			bool flag2 = clan.Kingdom.Leader.StringId == "lord_liubei";
			if (flag2)
			{
				flag = true;
				string[] array = new string[9];
				array[0] = "为匡扶汉室,统一天下!";
				int num = 1;
				TextObject name = clan.Kingdom.Name;
				array[num] = ((name != null) ? name.ToString() : null);
				array[2] = "的";
				int num2 = 3;
				TextObject name2 = clan.Kingdom.Leader.Name;
				array[num2] = ((name2 != null) ? name2.ToString() : null);
				array[4] = "遣";
				int num3 = 5;
				TextObject name3 = heroleader.Name;
				array[num3] = ((name3 != null) ? name3.ToString() : null);
				array[6] = "镇守";
				int num4 = 7;
				TextObject name4 = newsettlement.Name;
				array[num4] = ((name4 != null) ? name4.ToString() : null);
				array[8] = "，厉兵秣马，等待良机！";
				result = string.Concat(array);
			}
			bool flag3 = !flag;
			if (flag3)
			{
				string[] array2 = new string[9];
				array2[0] = "今天下纷争,";
				int num5 = 1;
				TextObject name5 = clan.Kingdom.Name;
				array2[num5] = ((name5 != null) ? name5.ToString() : null);
				array2[2] = "感孤军难支!";
				int num6 = 3;
				TextObject name6 = clan.Kingdom.Leader.Name;
				array2[num6] = ((name6 != null) ? name6.ToString() : null);
				array2[4] = "遂拜";
				int num7 = 5;
				TextObject name7 = heroleader.Name;
				array2[num7] = ((name7 != null) ? name7.ToString() : null);
				array2[6] = "为";
				int num8 = 7;
				TextObject name8 = newsettlement.Name;
				array2[num8] = ((name8 != null) ? name8.ToString() : null);
				array2[8] = "主将，统兵开疆，誓保一方安宁！";
				result = string.Concat(array2);
			}
			return result;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0009999C File Offset: 0x00097B9C
		private List<Hero> GetPreselectionList(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			List<Hero> result;
			if (flag)
			{
				result = new List<Hero>();
			}
			else
			{
				List<ValueTuple<Hero, float>> list = new List<ValueTuple<Hero, float>>();
				Hero leader = kingdom.Leader;
				foreach (Hero hero in kingdom.Heroes)
				{
					bool flag2 = hero == null;
					if (!flag2)
					{
						bool flag3 = !hero.IsAlive || hero.IsPrisoner;
						if (!flag3)
						{
							bool flag4 = hero.IsClanLeader || hero.IsKingdomLeader || hero.IsPartyLeader;
							if (!flag4)
							{
								bool flag5 = hero.Level <= 25;
								if (!flag5)
								{
									bool flag6 = hero.Age <= 18f;
									if (!flag6)
									{
										Clan clan = hero.Clan;
										bool flag7 = clan == null || clan == Clan.PlayerClan;
										if (!flag7)
										{
											Hero leader2 = clan.Leader;
											Kingdom kingdom2 = clan.Kingdom;
											Hero hero2 = leader;
											bool flag8 = hero.Spouse != null;
											if (flag8)
											{
												bool flag9 = hero.Spouse == leader2;
												if (flag9)
												{
													continue;
												}
												bool flag10 = kingdom2 != null && hero.Spouse == kingdom2.Leader;
												if (flag10)
												{
													continue;
												}
												bool flag11 = hero2 != null && hero.Spouse == hero2;
												if (flag11)
												{
													continue;
												}
											}
											float num = (float)hero.GetSkillValue(DefaultSkills.Leadership) * 0.01f * 0.4f + (float)(hero.GetSkillValue(DefaultSkills.Riding) + hero.GetSkillValue(DefaultSkills.Polearm) + hero.GetSkillValue(DefaultSkills.TwoHanded)) * 0.01f * 0.1f + (float)(hero.GetSkillValue(DefaultSkills.OneHanded) + hero.GetSkillValue(DefaultSkills.Throwing) + hero.GetSkillValue(DefaultSkills.Bow)) * 0.01f * 0.03f + (float)(hero.GetSkillValue(DefaultSkills.Athletics) + hero.GetSkillValue(DefaultSkills.Crafting) + hero.GetSkillValue(DefaultSkills.Engineering) + hero.GetSkillValue(DefaultSkills.Medicine) + hero.GetSkillValue(DefaultSkills.Roguery) + hero.GetSkillValue(DefaultSkills.Scouting) + hero.GetSkillValue(DefaultSkills.Steward) + hero.GetSkillValue(DefaultSkills.Tactics) + hero.GetSkillValue(DefaultSkills.Trade)) * 0.01f * 0.01f + ((hero2 != null) ? ((float)hero.GetRelation(hero2) / 5f * 0.05f) : 0f);
											list.Add(new ValueTuple<Hero, float>(hero, MathF.Round(num, 2)));
										}
									}
								}
							}
						}
					}
				}
				result = (from x in list
				orderby x.Item2 descending
				select x.Item1).ToList<Hero>();
			}
			return result;
		}

		// Token: 0x04000736 RID: 1846
		private const float SkillFactor = 0.01f;
	}
}
