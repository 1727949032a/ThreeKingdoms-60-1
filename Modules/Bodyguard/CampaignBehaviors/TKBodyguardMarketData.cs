using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors
{
	// Token: 0x0200026A RID: 618
	internal class TKBodyguardMarketData : IMarketData
	{
		// Token: 0x06001420 RID: 5152 RVA: 0x000BE724 File Offset: 0x000BC924
		public int GetPrice(ItemObject item, MobileParty tradingParty, bool isSelling, PartyBase merchantParty)
		{
			return 100;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x000BE738 File Offset: 0x000BC938
		public int GetPrice(EquipmentElement itemRosterElement, MobileParty tradingParty, bool isSelling, PartyBase merchantParty)
		{
			double num = (double)(this.GetArmorItemValue(itemRosterElement) + this.GetWeaponItemValue(itemRosterElement) + this.GetHorseValue(itemRosterElement));
			int num2 = itemRosterElement.Item.Tier + 1;
			double num3;
			switch (itemRosterElement.Item.ItemType)
			{
			case 1:
				num3 = Math.Pow(1.2, (double)num2);
				goto IL_115;
			case 2:
			case 3:
			case 4:
			case 7:
			case 8:
			case 9:
				num3 = Math.Pow(1.1, (double)num2);
				goto IL_115;
			case 12:
			case 23:
				num3 = Math.Pow(1.1, (double)num2);
				goto IL_115;
			case 14:
			case 15:
				num3 = Math.Pow(1.05, (double)num2);
				goto IL_115;
			case 21:
			case 22:
				num3 = Math.Pow(1.15, (double)num2);
				goto IL_115;
			}
			num3 = 1.0;
			IL_115:
			return (int)(num * num3 * (double)this._equipmentPriceMultiplier);
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x000BE86C File Offset: 0x000BCA6C
		private int GetArmorItemValue(EquipmentElement equipmentElement)
		{
			bool flag = !equipmentElement.Item.HasArmorComponent;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = 5;
				int num2 = equipmentElement.Item.ArmorComponent.HeadArmor + equipmentElement.Item.ArmorComponent.BodyArmor + equipmentElement.Item.ArmorComponent.ArmArmor + equipmentElement.Item.ArmorComponent.LegArmor;
				result = num2 * num;
			}
			return result;
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x000BE8E4 File Offset: 0x000BCAE4
		private int GetWeaponItemValue(EquipmentElement equipmentElement)
		{
			bool flag = !equipmentElement.Item.HasWeaponComponent;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = 0;
				bool flag2 = equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsMeleeWeapon || equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsOneHanded || equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsTwoHanded || equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsPolearm;
				if (flag2)
				{
					num = equipmentElement.Item.WeaponComponent.PrimaryWeapon.SwingDamage + equipmentElement.Item.WeaponComponent.PrimaryWeapon.SwingSpeed + equipmentElement.Item.WeaponComponent.PrimaryWeapon.ThrustDamage + equipmentElement.Item.WeaponComponent.PrimaryWeapon.ThrustSpeed + equipmentElement.Item.WeaponComponent.PrimaryWeapon.Handling;
				}
				else
				{
					bool flag3 = equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsBow || equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsCrossBow || equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsAmmo || equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsConsumable;
					if (flag3)
					{
						num = equipmentElement.Item.WeaponComponent.PrimaryWeapon.ThrustDamage + equipmentElement.Item.WeaponComponent.PrimaryWeapon.ThrustSpeed + equipmentElement.Item.WeaponComponent.PrimaryWeapon.Accuracy + equipmentElement.Item.WeaponComponent.PrimaryWeapon.MissileSpeed;
					}
					else
					{
						bool isShield = equipmentElement.Item.WeaponComponent.PrimaryWeapon.IsShield;
						if (isShield)
						{
							num = (int)equipmentElement.Item.WeaponComponent.PrimaryWeapon.MaxDataValue;
						}
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x000BEAF0 File Offset: 0x000BCCF0
		private int GetHorseValue(EquipmentElement equipmentElement)
		{
			bool flag = !equipmentElement.Item.HasHorseComponent;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = equipmentElement.Item.HorseComponent.Speed + equipmentElement.Item.HorseComponent.ChargeDamage + equipmentElement.Item.HorseComponent.HitPoints + equipmentElement.Item.HorseComponent.Maneuver;
				result = num;
			}
			return result;
		}

		// Token: 0x04000968 RID: 2408
		private readonly float _equipmentPriceMultiplier = 3.5f;
	}
}
