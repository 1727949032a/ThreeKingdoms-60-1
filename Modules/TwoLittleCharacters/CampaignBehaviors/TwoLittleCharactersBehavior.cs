using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Modules.TwoLittleCharacters.CampaignBehaviors
{
	// Token: 0x02000048 RID: 72
	public class TwoLittleCharactersBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00011EC9 File Offset: 0x000100C9
		public override void RegisterEvents()
		{
			CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, new Action<Dictionary<string, int>>(this.LocationCharactersAreReadyToSpawn));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00011EFC File Offset: 0x000100FC
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("npcHalaosi_GiveWeapon", ref this.npcHalaosi_GiveWeapon);
			dataStore.SyncData<bool>("npcChuyan_GiveMoney", ref this.npcChuyan_GiveMoney);
			dataStore.SyncData<bool>("npcChuyan_GiveWeapon", ref this.npcChuyan_GiveWeapon);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00011F35 File Offset: 0x00010135
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			TwoLittleCharactersBehavior._item = MBObjectManager.Instance.GetObject<ItemObject>("darksteel");
			this.AddDialogs(starter);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00011F54 File Offset: 0x00010154
		private void AddDialogs(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("Npc_halaosi_start", "start", "Npc_halaosi_intro_00", "请问，先生是谁？", delegate()
			{
				bool flag = this.npcHalaosi_GiveWeapon;
				return !flag && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>("Npc_halaosi");
			}, null, 100, null, null);
			starter.AddDialogLine("Npc_halaosi_intro_00", "Npc_halaosi_intro_00", "Npc_halaosi_player_greeting", "我乃哈老四，隐居山林多年的名医兼剑客。常游走于江湖，只为济世救人。", null, null, 100, null);
			starter.AddPlayerLine("Npc_halaosi_player_greeting", "Npc_halaosi_player_greeting", "Npc_halaosi_talk_00", "原来是哈老四前辈，失敬失敬。", null, null, 100, null, null);
			starter.AddDialogLine("Npc_halaosi_talk_00", "Npc_halaosi_talk_00", "Npc_halaosi_player_talk_00", "目下正值乱世，吾观少侠乃是终结乱世之关键人物！只是还缺一神兵利器傍身，老夫这刚好又以绝世宝物，特此献予少侠，以期大事！", null, null, 100, null);
			starter.AddPlayerLine("Npc_halaosi_player_talk_00", "Npc_halaosi_player_talk_00", "Npc_halaosi_talk_02", "感激不尽！", null, delegate()
			{
				bool flag = !this.npcHalaosi_GiveWeapon;
				if (flag)
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("sg_special_wuqi_01");
					MobileParty.MainParty.ItemRoster.AddToCounts(@object, 1);
					InformationManager.DisplayMessage(new InformationMessage("获得一个宝物"));
					this.npcHalaosi_GiveWeapon = true;
				}
			}, 100, null, null);
			starter.AddDialogLine("Npc_halaosi_04", "Npc_halaosi_talk_02", "end", "祝阁下早日终结乱世。", null, null, 100, null);
			starter.AddPlayerLine("Npc_halaosi_checkup_start", "start", "Npc_halaosi_checkup", "哈老四前辈，有礼了！", () => this.npcHalaosi_GiveWeapon && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>("Npc_halaosi"), null, 100, null, null);
			starter.AddDialogLine("Npc_halaosi_checkup", "Npc_halaosi_checkup", "Npc_halaosi_checkup_player_response", "少侠，持此神兵逐鹿乱世，务必牢记正义之道，不负老夫期望。", null, null, 100, null);
			starter.AddPlayerLine("Npc_halaosi_checkup_player_response", "Npc_halaosi_checkup_player_response", "Npc_halaosi_checkup_goodbye", "前辈不必担心，我一定不会辜负您的期望。", null, null, 100, null, null);
			starter.AddDialogLine("Npc_halaosi_checkup_goodbye", "Npc_halaosi_checkup_goodbye", "end", "好，好！", null, null, 100, null);
			starter.AddPlayerLine("Npc_chuyan_01", "start", "Npc_chuyan_intro_00", "姑娘何许人也？", delegate()
			{
				bool flag = this.npcChuyan_GiveMoney;
				return !flag && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>("Npc_chuyan");
			}, null, 100, null, null);
			starter.AddDialogLine("Npc_chuyan_intro_00", "Npc_chuyan_intro_00", "Npc_chuyan_player_greeting", "民女褚岩，本是汉室宗亲，为躲避董卓之祸，隐居于此。今日见面阁下，似有奇异之感，也许您将是终结乱世之人...", null, null, 100, null);
			starter.AddPlayerLine("Npc_chuyan_player_greeting", "Npc_chuyan_player_greeting", "Npc_chuyan_talk_00", "见过褚姑娘。", null, null, 100, null, null);
			starter.AddDialogLine("Npc_chuyan_02", "Npc_chuyan_talk_00", "Npc_chuyan_talk_01", "足下欲图大事，妾身可以倾嚢相助。只望以匡扶天下为己任，拯救百姓于水火！", null, null, 100, null);
			starter.AddPlayerLine("Npc_chuyan_03", "Npc_chuyan_talk_01", "Npc_chuyan_talk_02", "多谢褚姑娘，定不负所托！", null, delegate()
			{
				bool flag = !this.npcChuyan_GiveMoney;
				if (flag)
				{
					Hero.MainHero.ChangeHeroGold(10000);
					InformationManager.DisplayMessage(new InformationMessage("获得一万钱"));
					this.npcChuyan_GiveMoney = true;
				}
			}, 100, null, null);
			starter.AddDialogLine("Npc_chuyan_04", "Npc_chuyan_talk_02", "end", "不必多礼，好生使用这笔财物吧。", null, null, 100, null);
			starter.AddPlayerLine("Npc_chuyan_checkup_start", "start", "Npc_chuyan_checkup", "褚姑娘，有礼了！", () => this.npcChuyan_GiveMoney && CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>("Npc_chuyan"), null, 100, null, null);
			starter.AddDialogLine("Npc_chuyan_checkup", "Npc_chuyan_checkup", "Npc_chuyan_checkup_player_response", "阁下可以此为基础，广募兵马，早日终结乱世，不负我之所托。", null, null, 100, null);
			starter.AddPlayerLine("Npc_chuyan_checkup_player_response", "Npc_chuyan_checkup_player_response", "Npc_chuyan_talk_02", "不必担心，我一定不会辜负您的期望。", null, null, 100, null, null);
			starter.AddDialogLine("Npc_chuyan_checkup_goodbye", "Npc_chuyan_checkup_goodbye", "end", "甚好。", null, null, 100, null);
			starter.AddPlayerLine("Npc_chuyan_checkup_player_specialweapon", "Npc_chuyan_checkup_player_response", "Npc_chuyan_talk_03", "不知姑娘，可成听闻有一神兵？", delegate()
			{
				bool flag = this.npcChuyan_GiveWeapon;
				return !flag;
			}, delegate()
			{
				string correctCommand = "以杀止杀";
				InformationManager.ShowTextInquiry(new TextInquiryData("大佬指令", "请输入指令", true, true, "输入", "取消", delegate(string inputCommand)
				{
					bool flag = inputCommand == correctCommand;
					if (flag)
					{
						ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("sg_special_wuqi_02");
						ItemModifier itemModifier = new ItemModifier();
						ItemModifierGroup itemModifierGroup = @object.ItemComponent.ItemModifierGroup;
						itemModifier = itemModifierGroup.ItemModifiers[0];
						EquipmentElement equipmentElement;
						equipmentElement..ctor(@object, itemModifier, null, false);
						MobileParty.MainParty.ItemRoster.AddToCounts(equipmentElement, 1);
						InformationManager.DisplayMessage(new InformationMessage("回答正确，恭喜你。获得神秘武器一柄！", Colors.Green));
						this.npcChuyan_GiveWeapon = true;
					}
					else
					{
						InformationManager.DisplayMessage(new InformationMessage("指令错误，请重试。"));
					}
				}, null, false, null, "", ""), false, false);
			}, 100, null, null);
			starter.AddDialogLine("Npc_chuyan_talk_03", "Npc_chuyan_talk_03", "end", "再见，望你能平定天下！", null, null, 100, null);
			starter.AddPlayerLine("Npc_zhouruiche_start", "start", "Npc_zhouruiche_00_out", "听闻高人有锻造工艺在身？", () => CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>("Npc_zhouruiche"), null, 100, null, null);
			starter.AddDialogLine("Npc_zhouruiche_01", "Npc_zhouruiche_00_out", "Npc_zhouruiche_01_out", "哈哈，我乃异世之人，可助你一臂之力！", null, null, 100, null);
			starter.AddPlayerLine("Npc_zhouruiche_02", "Npc_zhouruiche_01_out", "Npc_zhouruiche_02_out", "重铸武备", () => CharacterObject.OneToOneConversationCharacter == MBObjectManager.Instance.GetObject<CharacterObject>("Npc_zhouruiche"), delegate()
			{
				List<InquiryElement> list = new List<InquiryElement>();
				ItemModifier itemModifier;
				foreach (ItemRosterElement itemRosterElement in MobileParty.MainParty.ItemRoster)
				{
					bool flag = false;
					float num = (itemRosterElement.EquipmentElement.ItemModifier == null) ? 1f : itemRosterElement.EquipmentElement.ItemModifier.PriceMultiplier;
					bool flag2 = (itemRosterElement.EquipmentElement.Item.Type == 13 || itemRosterElement.EquipmentElement.Item.Type == 22 || itemRosterElement.EquipmentElement.Item.Type == 15 || itemRosterElement.EquipmentElement.Item.Type == 12 || itemRosterElement.EquipmentElement.Item.Type == 14 || itemRosterElement.EquipmentElement.Item.Type == 2 || itemRosterElement.EquipmentElement.Item.Type == 3 || itemRosterElement.EquipmentElement.Item.Type == 4 || itemRosterElement.EquipmentElement.Item.Type == 5 || itemRosterElement.EquipmentElement.Item.Type == 6 || itemRosterElement.EquipmentElement.Item.Type == 7 || itemRosterElement.EquipmentElement.Item.Type == 8 || itemRosterElement.EquipmentElement.Item.Type == 9 || itemRosterElement.EquipmentElement.Item.Type == 10) && itemRosterElement.EquipmentElement.Item.ItemComponent.ItemModifierGroup != null;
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
						MobileParty.MainParty.ItemRoster.AddToCounts(TwoLittleCharactersBehavior._item, -1);
						bool flag9 = num3 < 35;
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
				int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(TwoLittleCharactersBehavior._item);
				bool flag = itemNumber >= 1;
				bool result;
				if (flag)
				{
					explanation = new TextObject("可以进行重铸！", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("至少需要1个" + TwoLittleCharactersBehavior._item.Name.ToString() + "才能打造！", null);
					result = false;
				}
				return result;
			}, null);
			starter.AddPlayerLine("Npc_zhouruiche_03", "Npc_zhouruiche_01_out", "Npc_zhouruiche_03_out", "下次再来！", null, null, 100, null, null);
			starter.AddDialogLine("Npc_zhouruiche_04", "Npc_zhouruiche_02_out", "end", "我的手艺，你放心！", null, null, 100, null);
			starter.AddDialogLine("Npc_zhouruiche_04", "Npc_zhouruiche_03_out", "end", "再见！", null, null, 100, null);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000123C0 File Offset: 0x000105C0
		private void LocationCharactersAreReadyToSpawn(Dictionary<string, int> unusedUsablePointCount)
		{
			Settlement settlement = Settlement.Find("village_yongliang_tianshui_chengji");
			bool flag = settlement == null;
			if (!flag)
			{
				bool flag2 = MBObjectManager.Instance.GetObject<CharacterObject>("Npc_halaosi") == null;
				if (!flag2)
				{
					bool flag3 = MBObjectManager.Instance.GetObject<CharacterObject>("Npc_chuyan") == null;
					if (!flag3)
					{
						bool flag4 = settlement.IsVillage && CampaignMission.Current != null;
						bool flag5 = flag4;
						if (flag5)
						{
							Location location = CampaignMission.Current.Location;
							bool flag6 = Hero.MainHero.CurrentSettlement == settlement && CampaignMission.Current != null;
							bool flag7 = flag6;
							if (flag7)
							{
								InformationManager.DisplayMessage(new InformationMessage("听闻此地有高人居住。", Colors.Green));
								location.AddLocationCharacters(new CreateLocationCharacterDelegate(TwoLittleCharactersBehavior.CreateNpchalaosi), settlement.Culture, 1, 1);
								location.AddLocationCharacters(new CreateLocationCharacterDelegate(TwoLittleCharactersBehavior.CreateNpcchuyan), settlement.Culture, 1, 1);
							}
						}
						Settlement settlement2 = Settlement.Find("city_yongliang_wuwei_guzang");
						bool flag8 = settlement2 == null;
						if (!flag8)
						{
							bool flag9 = settlement2.IsTown && CampaignMission.Current != null;
							bool flag10 = flag9;
							if (flag10)
							{
								Location location2 = CampaignMission.Current.Location;
								bool flag11 = Hero.MainHero.CurrentSettlement == settlement2 && CampaignMission.Current != null;
								bool flag12 = flag11 && location2.StringId == "tavern";
								if (flag12)
								{
									location2.AddLocationCharacters(new CreateLocationCharacterDelegate(TwoLittleCharactersBehavior.CreateNpczhouruiche), settlement.Culture, 1, 1);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00012554 File Offset: 0x00010754
		private static LocationCharacter CreateNpchalaosi(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("Npc_halaosi");
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(@object.Race, "_settlement");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(25, 35)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common", true, relation, null, true, false, null, false, false, true);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000125DC File Offset: 0x000107DC
		private static LocationCharacter CreateNpcchuyan(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("Npc_chuyan");
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(@object.Race, "_settlement");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(25, 35)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common", true, relation, null, true, false, null, false, false, true);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00012664 File Offset: 0x00010864
		private static LocationCharacter CreateNpczhouruiche(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("Npc_zhouruiche");
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(@object.Race, "_settlement");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(25, 35)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common", true, relation, null, true, false, null, false, false, true);
		}

		// Token: 0x040000AC RID: 172
		private static ItemObject _item;

		// Token: 0x040000AD RID: 173
		private bool npcHalaosi_GiveWeapon = false;

		// Token: 0x040000AE RID: 174
		private bool npcChuyan_GiveMoney = false;

		// Token: 0x040000AF RID: 175
		private bool npcChuyan_GiveWeapon = false;
	}
}
