using System;
using System.Linq;
using JetBrains.Annotations;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.CultureFeats
{
	// Token: 0x0200024E RID: 590
	public static class CharacterObjectExtensions
	{
		// Token: 0x06001312 RID: 4882 RVA: 0x000B5818 File Offset: 0x000B3A18
		public static bool IsCrossbowman(this CharacterObject characterObject)
		{
			return characterObject.HasItemTypeInWeapon(9);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x000B5834 File Offset: 0x000B3A34
		public static bool IsArcher(this CharacterObject characterObject)
		{
			return characterObject.HasItemTypeInWeapon(8);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x000B5850 File Offset: 0x000B3A50
		private static bool HasItemTypeInWeapon([NotNull] this CharacterObject characterObject, ItemObject.ItemTypeEnum itemType)
		{
			return characterObject.BattleEquipments.Any(delegate(Equipment eq)
			{
				for (EquipmentIndex equipmentIndex = 0; equipmentIndex < 4; equipmentIndex++)
				{
					EquipmentElement equipmentFromSlot = eq.GetEquipmentFromSlot(equipmentIndex);
					bool flag = !equipmentFromSlot.IsEmpty && equipmentFromSlot.Item != null && equipmentFromSlot.Item.ItemType == itemType;
					if (flag)
					{
						return true;
					}
				}
				return false;
			});
		}
	}
}
