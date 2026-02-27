using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200001C RID: 28
	[HarmonyPatch(typeof(DefaultVillageTypes))]
	[HarmonyPatch("AddProductions", 0)]
	[HarmonyPatch(new Type[]
	{

	})]
	public class CustomVillageProductionPatch
	{
		// Token: 0x0600008F RID: 143 RVA: 0x0000D26C File Offset: 0x0000B46C
		private static bool Prefix(DefaultVillageTypes __instance)
		{
			CustomVillageProductionPatch.<>c__DisplayClass0_0 CS$<>8__locals1;
			CS$<>8__locals1.__instance = __instance;
			CS$<>8__locals1.instanceType = CS$<>8__locals1.__instance.GetType();
			CS$<>8__locals1.addProductionsMethod = AccessTools.Method(typeof(DefaultVillageTypes), "AddProductions", new Type[]
			{
				typeof(VillageType),
				typeof(ValueTuple<string, float>[])
			}, null);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeWheatFarm", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("cow", 0.2f),
				new ValueTuple<string, float>("sheep", 0.4f),
				new ValueTuple<string, float>("hog", 0.8f),
				new ValueTuple<string, float>("grain", 1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeEuropeHorseRanch", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sg_c02_horse_zhongyuanma", 2.5f),
				new ValueTuple<string, float>("sg_c02_horse_zhongyuanqichengma", 1.2f),
				new ValueTuple<string, float>("sg_c02_horse_hantingyuzaoma", 0.75f),
				new ValueTuple<string, float>("sg_c02_horse_hantingjunma", 1.5f),
				new ValueTuple<string, float>("sg_c02_horse_junma", 0.5f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeSheepFarm", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sheep", 8f),
				new ValueTuple<string, float>("wool", 6f),
				new ValueTuple<string, float>("butter", 2f),
				new ValueTuple<string, float>("cheese", 2f),
				new ValueTuple<string, float>("grain", 2f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeCattleRange", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("cow", 5f),
				new ValueTuple<string, float>("grain", 3f),
				new ValueTuple<string, float>("butter", 4f),
				new ValueTuple<string, float>("cheese", 4f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeHogFarm", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("hog", 10f),
				new ValueTuple<string, float>("grain", 2f),
				new ValueTuple<string, float>("butter", 2f),
				new ValueTuple<string, float>("cheese", 2f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeLumberjack", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("hardwood", 30f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeIronMine", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("iron", 20f),
				new ValueTuple<string, float>("grain", 0.1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeSaltMine", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("salt", 25f),
				new ValueTuple<string, float>("grain", 0.3f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeClayMine", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("clay", 15f),
				new ValueTuple<string, float>("grain", 0.1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeFisherman", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("fish", 40f),
				new ValueTuple<string, float>("grain", 1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeVineYard", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("grape", 20f),
				new ValueTuple<string, float>("grain", 1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeFlaxPlant", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("flax", 25f),
				new ValueTuple<string, float>("grain", 0.1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeDateFarm", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("date_fruit", 15f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeOliveTrees", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("olives", 18f),
				new ValueTuple<string, float>("grain", 0.4f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeSilkPlant", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("cotton", 12f),
				new ValueTuple<string, float>("grain", 0.1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeSilverMine", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("silver", 5f),
				new ValueTuple<string, float>("grain", 0.1f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeTrapper", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("fur", 3f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeSteppeHorseRanch", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sg_c05_horse_beijunkuima", 2.5f),
				new ValueTuple<string, float>("sg_c05_horse_beidilvxingma", 1.2f),
				new ValueTuple<string, float>("sg_c05_horse_bingzhouyuanshengma", 0.75f),
				new ValueTuple<string, float>("sg_c05_horse_beidizhanma", 1.5f),
				new ValueTuple<string, float>("sg_c05_horse_hequma", 0.5f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeDesertHorseRanch", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sg_c06_horse_caoyuanma", 2.5f),
				new ValueTuple<string, float>("sg_c06_horse_caoyuanliema", 1.2f),
				new ValueTuple<string, float>("sg_c06_horse_mengguma", 0.75f),
				new ValueTuple<string, float>("sg_c06_horse_youzhoubaiyuma", 1.5f),
				new ValueTuple<string, float>("sg_c05_horse_hequma", 0.5f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeBattanianHorseRanch", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sg_c01_horse_shamoma", 2.5f),
				new ValueTuple<string, float>("sg_c01_horse_xiyukuaima", 1.2f),
				new ValueTuple<string, float>("sg_c01_horse_liangzhouliema", 0.75f),
				new ValueTuple<string, float>("sg_c01_horse_dawanma", 1.5f),
				new ValueTuple<string, float>("sg_c01_horse_liangzhouma", 0.5f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeSturgianHorseRanch", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sg_c05_horse_beijunkuima", 2.5f),
				new ValueTuple<string, float>("sg_c05_horse_beidilvxingma", 1.2f),
				new ValueTuple<string, float>("sg_c05_horse_bingzhouyuanshengma", 0.75f),
				new ValueTuple<string, float>("sg_c05_horse_beidizhanma", 1.5f),
				new ValueTuple<string, float>("sg_c05_horse_hequma", 0.5f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CustomVillageProductionPatch.<Prefix>g__AddProductions|0_1(CustomVillageProductionPatch.<Prefix>g__GetVillageType|0_0("VillageTypeVlandianHorseRanch", ref CS$<>8__locals1), new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sg_c01_horse_hanxuebaoma", 2.5f),
				new ValueTuple<string, float>("sg_c01_horse_xiyushifengma", 1.2f),
				new ValueTuple<string, float>("sg_c01_horse_shuangguizhanzhengtuoluo", 0.75f),
				new ValueTuple<string, float>("sg_c01_horse_liangzhouluotuo", 1.5f),
				new ValueTuple<string, float>("sg_c01_horse_liangzhoujunma", 0.5f),
				new ValueTuple<string, float>("grain", 0.5f)
			}, ref CS$<>8__locals1);
			CS$<>8__locals1.__instance.ConsumableRawItems.Add(Game.Current.ObjectManager.GetObject<ItemObject>("grain"));
			return false;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
		[CompilerGenerated]
		internal static VillageType <Prefix>g__GetVillageType|0_0(string propertyName, ref CustomVillageProductionPatch.<>c__DisplayClass0_0 A_1)
		{
			PropertyInfo property = A_1.instanceType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			return (VillageType)((property != null) ? property.GetValue(A_1.__instance) : null);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000DC18 File Offset: 0x0000BE18
		[CompilerGenerated]
		internal static void <Prefix>g__AddProductions|0_1(VillageType villageType, ValueTuple<string, float>[] productions, ref CustomVillageProductionPatch.<>c__DisplayClass0_0 A_2)
		{
			A_2.addProductionsMethod.Invoke(A_2.__instance, new object[]
			{
				villageType,
				productions
			});
		}
	}
}
