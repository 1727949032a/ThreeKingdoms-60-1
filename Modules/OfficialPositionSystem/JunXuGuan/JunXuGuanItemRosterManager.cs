using System;
using System.Collections.Generic;
using System.Linq;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Config;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan
{
	// Token: 0x02000180 RID: 384
	public class JunXuGuanItemRosterManager
	{
		// Token: 0x06000BAD RID: 2989 RVA: 0x0006BC95 File Offset: 0x00069E95
		public JunXuGuanItemRosterManager()
		{
			this.itemRoster = new ItemRoster();
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0006BCAC File Offset: 0x00069EAC
		public void InitializeItemRoster()
		{
			PartyBase playerCurrentEnrolledParty = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			this.itemRoster = JunXuGuanHelper.GetRandomWeaponsArmorsOfForceUpToLevel(playerCurrentEnrolledParty.LeaderHero.Clan.Kingdom, (int)heroActiveMilitaryOP.Level, (int)(heroActiveMilitaryOP.Level + 1U));
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0006BD08 File Offset: 0x00069F08
		public void AddNewItemIntoRoster(ItemRosterElement newItemRosterElement)
		{
			TKLog.Official.Debug(string.Format("新的甲胄裝備進入【軍需官的兌換列表】：{0}，數量={1}", newItemRosterElement.EquipmentElement.GetModifiedItemName(), newItemRosterElement.Amount));
			this.itemRoster.Add(newItemRosterElement);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0006BD54 File Offset: 0x00069F54
		public void UpgradeRandomItem()
		{
			int num = 3;
			Random random = new Random(DateTime.UtcNow.Millisecond);
			ItemRosterElement itemRosterElement = ItemRosterElement.Invalid;
			while (num-- > 0)
			{
				ItemRosterElement elementCopyAtIndex = this.itemRoster.GetElementCopyAtIndex(random.Next(0, this.itemRoster.Count));
				bool flag = itemRosterElement.EquipmentElement.Item == null && elementCopyAtIndex.EquipmentElement.Item != null;
				if (flag)
				{
					itemRosterElement = elementCopyAtIndex;
					TKLog.Official.Debug(string.Format("備選甲胄即將被升級：{0}，甲胄等階={1}", itemRosterElement.EquipmentElement.GetModifiedItemName(), itemRosterElement.EquipmentElement.Item.Tier));
				}
				else
				{
					bool flag2 = elementCopyAtIndex.EquipmentElement.Item != null && itemRosterElement.EquipmentElement.Item.Tier < elementCopyAtIndex.EquipmentElement.Item.Tier;
					if (flag2)
					{
						itemRosterElement = elementCopyAtIndex;
						TKLog.Official.Debug(string.Format("備選甲胄即將被升級：{0}，甲胄等階={1}", itemRosterElement.EquipmentElement.GetModifiedItemName(), itemRosterElement.EquipmentElement.Item.Tier));
					}
				}
			}
			TKLog.Official.Debug(string.Format("最終選擇甲胄進行升級：{0}，甲胄等階={1}", itemRosterElement.EquipmentElement.GetModifiedItemName(), itemRosterElement.EquipmentElement.Item.Tier));
			float num2 = (itemRosterElement.EquipmentElement.ItemModifier == null) ? 1f : itemRosterElement.EquipmentElement.ItemModifier.PriceMultiplier;
			ItemModifierGroup itemModifierGroup = itemRosterElement.EquipmentElement.Item.ItemComponent.ItemModifierGroup;
			bool flag3 = itemModifierGroup != null;
			if (flag3)
			{
				List<ItemModifier> list = new List<ItemModifier>();
				int skillValue = Hero.MainHero.GetSkillValue(DefaultSkills.Crafting);
				bool flag4 = true;
				foreach (ItemModifier itemModifier3 in itemModifierGroup.ItemModifiers)
				{
					TKLog.Official.Debug(string.Format("【甲胄升級】:考慮品級中：{0}", itemModifier3.Name));
					bool flag5 = num2 < itemModifier3.PriceMultiplier;
					if (flag5)
					{
						flag4 = false;
						int num3 = (int)Math.Round((double)(itemModifier3.PriceMultiplier * (float)PerSaveSettings<CongJunXingMCMUISettings>.Instance.RepairWeaponArmor_CraftingLevelRequirement_Difficulty));
						bool flag6 = num3 > skillValue;
						if (flag6)
						{
							TKLog.Official.Debug(string.Format("【甲胄升級】:品級：{0}被跳过。理由：此品级需要锻造等级{1}, 玩家锻造技能等级：{2}", itemModifier3.Name, num3, skillValue));
						}
						else
						{
							list.Add(itemModifier3);
							TKLog.Official.Debug(string.Format("【甲胄升級】:品級可升級：{0}", itemModifier3.Name));
						}
					}
				}
				bool flag7 = list.Count > 0;
				if (flag7)
				{
					ItemModifier itemModifier2 = (from itemModifier in list
					orderby itemModifier.PriceMultiplier
					select itemModifier).First<ItemModifier>();
					TKLog.Official.Debug(string.Format("【甲胄升級】:確認即將升級至品級：{0}", itemModifier2.Name));
					bool flag8 = itemModifier2 != null;
					if (flag8)
					{
						this.itemRoster.AddToCounts(itemRosterElement.EquipmentElement, -1);
						EquipmentElement equipmentElement;
						equipmentElement..ctor(itemRosterElement.EquipmentElement.Item, itemModifier2, null, false);
						this.itemRoster.AddToCounts(equipmentElement, 1);
						TKLog.Official.Debug(string.Format("甲胄升級完成：{0}", equipmentElement.GetModifiedItemName()));
						MBInformationManager.AddQuickInformation(new TextObject(string.Format("協助修理武備完成！營中原本的一件【{0}】被重鑄為【{1}】。", itemRosterElement.EquipmentElement.GetModifiedItemName(), equipmentElement.GetModifiedItemName()), null), 0, null, "");
					}
					else
					{
						TKLog.Official.Debug("【甲胄升級】：找不到更加高階的品級。");
					}
				}
				else
				{
					bool flag9 = flag4;
					if (flag9)
					{
						TKLog.Official.Debug("【甲胄升級】:甲胄品級已經是最高，無法進一步升級。");
					}
					else
					{
						InformationManager.DisplayMessage(new InformationMessage(string.Format("在协助重铸{0}一事中，由于锻造等级不足，因此无法将之重铸为更好品质的武备。", itemRosterElement.EquipmentElement.GetModifiedItemName()), Colors.Yellow));
					}
				}
			}
			else
			{
				TKLog.Official.Debug("【甲胄升級】：No ItemModifierGroup Available.");
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x0006C1DC File Offset: 0x0006A3DC
		public ItemRoster ItemRoster
		{
			get
			{
				return this.itemRoster;
			}
		}

		// Token: 0x04000565 RID: 1381
		[SaveableField(1)]
		private ItemRoster itemRoster;
	}
}
