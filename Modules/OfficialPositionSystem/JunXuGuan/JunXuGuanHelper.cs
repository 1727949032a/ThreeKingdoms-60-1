using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan
{
	// Token: 0x0200017F RID: 383
	public class JunXuGuanHelper
	{
		// Token: 0x06000BA9 RID: 2985 RVA: 0x0006AECC File Offset: 0x000690CC
		public static ItemRoster GetRandomWeaponsArmorsOfForceUpToLevel(Kingdom force, int level, int baseNumberOfEquipmentStack)
		{
			List<CharacterObject> list = CharacterHelper.GetTroopTree(GameSoldierUtil.GetFactionBasicTroop(force), 1f, (float)level).ToList<CharacterObject>();
			Random random = new Random(DateTime.Now.Millisecond);
			ItemRoster itemRoster = new ItemRoster();
			foreach (CharacterObject characterObject in list)
			{
				ILogger instance = TKLog.Instance;
				string str = "获得这个兵种的装备：";
				TextObject name = characterObject.Name;
				instance.Debug(str + ((name != null) ? name.ToString() : null));
				Equipment equipment = characterObject.BattleEquipments.First<Equipment>();
				int num = 0;
				for (int i = 0; i < 5; i++)
				{
					EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(num + i);
					bool flag = equipmentFromSlot.Item != null;
					if (flag)
					{
						bool flag2 = equipmentFromSlot.Item.HasWeaponComponent && equipmentFromSlot.Item.WeaponComponent.ItemModifierGroup != null;
						if (flag2)
						{
							equipmentFromSlot..ctor(equipmentFromSlot.Item, equipmentFromSlot.Item.WeaponComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
						}
						itemRoster.Add(new ItemRosterElement(equipmentFromSlot, random.Next(baseNumberOfEquipmentStack - characterObject.Tier)));
						ILogger instance2 = TKLog.Instance;
						string str2 = "武器名：";
						TextObject name2 = equipmentFromSlot.Item.Name;
						instance2.Debug(str2 + ((name2 != null) ? name2.ToString() : null));
					}
				}
				int num2 = 5;
				for (int j = 0; j < 5; j++)
				{
					EquipmentElement equipmentFromSlot2 = equipment.GetEquipmentFromSlot(num2 + j);
					bool flag3 = equipmentFromSlot2.Item != null;
					if (flag3)
					{
						bool flag4 = equipmentFromSlot2.Item.HasArmorComponent && equipmentFromSlot2.Item.ArmorComponent.ItemModifierGroup != null;
						if (flag4)
						{
							equipmentFromSlot2..ctor(equipmentFromSlot2.Item, equipmentFromSlot2.Item.ArmorComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
						}
						itemRoster.Add(new ItemRosterElement(equipmentFromSlot2, random.Next(baseNumberOfEquipmentStack - characterObject.Tier)));
						ILogger instance3 = TKLog.Instance;
						string str3 = "甲胄名：";
						TextObject modifiedItemName = equipmentFromSlot2.GetModifiedItemName();
						instance3.Debug(str3 + ((modifiedItemName != null) ? modifiedItemName.ToString() : null));
					}
				}
			}
			return itemRoster;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0006B154 File Offset: 0x00069354
		public static ItemRoster GetEnrollOrPromoteWeaponsArmorSet()
		{
			OfficialPosition playerMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			List<CharacterObject> source = CharacterHelper.GetTroopTree(GameSoldierUtil.GetFactionBasicTroop(Hero.MainHero.Clan.Kingdom), -1f, float.MaxValue).ToList<CharacterObject>();
			List<CharacterObject> list = (from x in source
			where (long)x.Tier == (long)((ulong)playerMilitaryOP.Level)
			select x).ToList<CharacterObject>();
			bool flag = list != null && list.Count > 0;
			Equipment equipment;
			if (flag)
			{
				Random random = new Random(DateTime.Now.Millisecond);
				equipment = list[random.Next(0, list.Count)].BattleEquipments.First<Equipment>();
			}
			else
			{
				int lowestSoliderTier = source.Min((CharacterObject x) => x.Tier);
				int highestSoliderTier = source.Max((CharacterObject x) => x.Tier);
				bool flag2 = (ulong)playerMilitaryOP.Level < (ulong)((long)lowestSoliderTier);
				if (flag2)
				{
					list = (from x in source
					where x.Tier == lowestSoliderTier
					select x).ToList<CharacterObject>();
				}
				else
				{
					bool flag3 = (ulong)playerMilitaryOP.Level > (ulong)((long)highestSoliderTier);
					if (!flag3)
					{
						TKLog.Instance.Debug(string.Format("【士兵套裝生成】 失敗：並找不到與【官職等階】匹配的士兵等級。【官職等階】={0}，【勢力士兵最低等級=】{1}，【勢力士兵最高等級】={2}，【勢力】={3}", new object[]
						{
							playerMilitaryOP.Level,
							lowestSoliderTier,
							highestSoliderTier,
							Hero.MainHero.Clan.Kingdom.Culture.Name
						}));
						return new ItemRoster();
					}
					list = (from x in source
					where x.Tier == highestSoliderTier
					select x).ToList<CharacterObject>();
				}
				Random random2 = new Random(DateTime.Now.Millisecond);
				equipment = list[random2.Next(0, list.Count)].BattleEquipments.First<Equipment>();
			}
			ItemRoster itemRoster = new ItemRoster();
			int num = 0;
			for (int i = 0; i < 5; i++)
			{
				EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(num + i);
				bool flag4 = equipmentFromSlot.Item != null;
				if (flag4)
				{
					bool flag5 = equipmentFromSlot.Item.HasWeaponComponent && equipmentFromSlot.Item.WeaponComponent.ItemModifierGroup != null;
					if (flag5)
					{
						equipmentFromSlot..ctor(equipmentFromSlot.Item, equipmentFromSlot.Item.WeaponComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
					}
					itemRoster.Add(new ItemRosterElement(equipmentFromSlot, 1));
					ILogger instance = TKLog.Instance;
					string str = "武器名：";
					TextObject name = equipmentFromSlot.Item.Name;
					instance.Debug(str + ((name != null) ? name.ToString() : null));
				}
			}
			int num2 = 5;
			for (int j = 0; j < 5; j++)
			{
				EquipmentElement equipmentFromSlot2 = equipment.GetEquipmentFromSlot(num2 + j);
				bool flag6 = equipmentFromSlot2.Item != null;
				if (flag6)
				{
					bool flag7 = equipmentFromSlot2.Item.HasArmorComponent && equipmentFromSlot2.Item.ArmorComponent.ItemModifierGroup != null;
					if (flag7)
					{
						equipmentFromSlot2..ctor(equipmentFromSlot2.Item, equipmentFromSlot2.Item.ArmorComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
					}
					itemRoster.Add(new ItemRosterElement(equipmentFromSlot2, 1));
					ILogger instance2 = TKLog.Instance;
					string str2 = "甲胄名：";
					TextObject modifiedItemName = equipmentFromSlot2.GetModifiedItemName();
					instance2.Debug(str2 + ((modifiedItemName != null) ? modifiedItemName.ToString() : null));
				}
			}
			return itemRoster;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0006B540 File Offset: 0x00069740
		public static ItemRoster GetEnrollOrPromoteWeaponsArmorSet(int armorSetTier, CultureObject culture, Kingdom kingdom, SkillObject topSkill)
		{
			List<CharacterObject> source = CharacterHelper.GetTroopTree(GameSoldierUtil.GetFactionBasicTroop(kingdom), -1f, float.MaxValue).ToList<CharacterObject>();
			Equipment equipment = null;
			List<CharacterObject> list = (from x in source
			where x.Tier == armorSetTier
			select x).ToList<CharacterObject>();
			bool flag = list == null || list.Count == 0;
			if (flag)
			{
				int lowestSoliderTier = source.Min((CharacterObject x) => x.Tier);
				int highestSoliderTier = source.Max((CharacterObject x) => x.Tier);
				bool flag2 = armorSetTier < lowestSoliderTier;
				if (flag2)
				{
					list = (from x in source
					where x.Tier == lowestSoliderTier
					select x).ToList<CharacterObject>();
				}
				else
				{
					bool flag3 = armorSetTier > highestSoliderTier;
					if (!flag3)
					{
						TKLog.Instance.Debug(string.Format("【士兵套裝生成】 失敗：並找不到对应等阶的士兵。【等階】={0}，【勢力士兵最低等級=】{1}，【勢力士兵最高等級】={2}，【勢力】={3}", new object[]
						{
							armorSetTier,
							lowestSoliderTier,
							highestSoliderTier,
							Hero.MainHero.Clan.Kingdom.Culture.Name
						}));
						return new ItemRoster();
					}
					list = (from x in source
					where x.Tier == highestSoliderTier
					select x).ToList<CharacterObject>();
				}
			}
			Dictionary<FormationClass, List<CharacterObject>> dictionary = new Dictionary<FormationClass, List<CharacterObject>>();
			foreach (CharacterObject characterObject in list)
			{
				bool flag4 = characterObject != null;
				if (flag4)
				{
					List<CharacterObject> list2;
					bool flag5 = !dictionary.TryGetValue(characterObject.DefaultFormationClass, out list2);
					if (flag5)
					{
						list2 = new List<CharacterObject>();
						dictionary[characterObject.DefaultFormationClass] = list2;
					}
					list2.Add(characterObject);
				}
			}
			List<FormationClass> list3 = new List<FormationClass>();
			bool flag6 = topSkill == DefaultSkills.Riding;
			if (flag6)
			{
				list3.Add(6);
				list3.Add(7);
				list3.Add(2);
				list3.Add(3);
				list3.Add(4);
			}
			else
			{
				bool flag7 = topSkill == DefaultSkills.Bow || topSkill == DefaultSkills.Crossbow;
				if (flag7)
				{
					list3.Add(1);
					list3.Add(3);
				}
				else
				{
					bool flag8 = topSkill == DefaultSkills.Polearm;
					if (flag8)
					{
						list3.Add(0);
						list3.Add(5);
						list3.Add(6);
						list3.Add(2);
					}
					else
					{
						bool flag9 = topSkill == DefaultSkills.Engineering || topSkill == DefaultSkills.Medicine;
						if (flag9)
						{
							list3.Add(0);
							list3.Add(4);
							list3.Add(2);
						}
						else
						{
							bool flag10 = topSkill == DefaultSkills.Athletics || topSkill == DefaultSkills.OneHanded || topSkill == DefaultSkills.TwoHanded;
							if (flag10)
							{
								list3.Add(0);
								list3.Add(5);
								list3.Add(9);
							}
						}
					}
				}
			}
			using (List<FormationClass>.Enumerator enumerator2 = list3.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					FormationClass formationClass = enumerator2.Current;
					List<CharacterObject> list4 = (from soldier in list
					where soldier.DefaultFormationClass == formationClass
					select soldier).ToList<CharacterObject>();
					bool flag11 = list4.Count == 0;
					if (!flag11)
					{
						Random random = new Random(DateTime.Now.Millisecond);
						equipment = list4[random.Next(0, list4.Count)].BattleEquipments.First<Equipment>();
						break;
					}
				}
			}
			bool flag12 = equipment == null;
			if (flag12)
			{
				Random random2 = new Random(DateTime.Now.Millisecond);
				equipment = list[random2.Next(0, list.Count)].BattleEquipments.First<Equipment>();
			}
			ItemRoster itemRoster = new ItemRoster();
			int num = 0;
			for (int i = 0; i < 5; i++)
			{
				EquipmentElement equipmentFromSlot = equipment.GetEquipmentFromSlot(num + i);
				bool flag13 = equipmentFromSlot.Item != null;
				if (flag13)
				{
					bool flag14 = equipmentFromSlot.Item.HasWeaponComponent && equipmentFromSlot.Item.WeaponComponent.ItemModifierGroup != null;
					if (flag14)
					{
						equipmentFromSlot..ctor(equipmentFromSlot.Item, equipmentFromSlot.Item.WeaponComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
					}
					itemRoster.Add(new ItemRosterElement(equipmentFromSlot, 1));
					ILogger instance = TKLog.Instance;
					string str = "武器名：";
					TextObject name = equipmentFromSlot.Item.Name;
					instance.Debug(str + ((name != null) ? name.ToString() : null));
				}
			}
			int num2 = 5;
			for (int j = 0; j < 5; j++)
			{
				EquipmentElement equipmentFromSlot2 = equipment.GetEquipmentFromSlot(num2 + j);
				bool flag15 = equipmentFromSlot2.Item != null;
				if (flag15)
				{
					bool flag16 = equipmentFromSlot2.Item.HasArmorComponent && equipmentFromSlot2.Item.ArmorComponent.ItemModifierGroup != null;
					if (flag16)
					{
						equipmentFromSlot2..ctor(equipmentFromSlot2.Item, equipmentFromSlot2.Item.ArmorComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
					}
					itemRoster.Add(new ItemRosterElement(equipmentFromSlot2, 1));
					ILogger instance2 = TKLog.Instance;
					string str2 = "甲胄名：";
					TextObject modifiedItemName = equipmentFromSlot2.GetModifiedItemName();
					instance2.Debug(str2 + ((modifiedItemName != null) ? modifiedItemName.ToString() : null));
				}
			}
			EquipmentElement equipmentFromSlot3 = equipment.GetEquipmentFromSlot(10);
			bool flag17 = equipmentFromSlot3.Item != null;
			if (flag17)
			{
				bool flag18 = equipmentFromSlot3.Item.HasHorseComponent && equipmentFromSlot3.Item.HorseComponent.ItemModifierGroup != null;
				if (flag18)
				{
					equipmentFromSlot3..ctor(equipmentFromSlot3.Item, equipmentFromSlot3.Item.HorseComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
				}
				itemRoster.Add(new ItemRosterElement(equipmentFromSlot3, 1));
				ILogger instance3 = TKLog.Instance;
				string str3 = "马匹：";
				TextObject modifiedItemName2 = equipmentFromSlot3.GetModifiedItemName();
				instance3.Debug(str3 + ((modifiedItemName2 != null) ? modifiedItemName2.ToString() : null));
			}
			EquipmentElement equipmentFromSlot4 = equipment.GetEquipmentFromSlot(11);
			bool flag19 = equipmentFromSlot4.Item != null;
			if (flag19)
			{
				bool flag20 = equipmentFromSlot4.Item.HasArmorComponent && equipmentFromSlot4.Item.ArmorComponent.ItemModifierGroup != null;
				if (flag20)
				{
					equipmentFromSlot4..ctor(equipmentFromSlot4.Item, equipmentFromSlot4.Item.ArmorComponent.ItemModifierGroup.GetRandomItemModifierProductionScoreBased(), null, false);
				}
				itemRoster.Add(new ItemRosterElement(equipmentFromSlot4, 1));
				ILogger instance4 = TKLog.Instance;
				string str4 = "马匹马具名：";
				TextObject modifiedItemName3 = equipmentFromSlot4.GetModifiedItemName();
				instance4.Debug(str4 + ((modifiedItemName3 != null) ? modifiedItemName3.ToString() : null));
			}
			return itemRoster;
		}
	}
}
