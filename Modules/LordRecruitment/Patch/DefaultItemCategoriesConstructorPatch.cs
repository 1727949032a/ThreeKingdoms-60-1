using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001E0 RID: 480
	[HarmonyPatch(typeof(DefaultItemCategories), 3)]
	public static class DefaultItemCategoriesConstructorPatch
	{
		// Token: 0x06000F14 RID: 3860 RVA: 0x0008D7E0 File Offset: 0x0008B9E0
		[HarmonyPostfix]
		public static void Postfix(DefaultItemCategories __instance)
		{
			FieldInfo field = typeof(DefaultItemCategories).GetField("_itemCategorySheep", BindingFlags.Instance | BindingFlags.NonPublic);
			ItemCategory itemCategory = (ItemCategory)field.GetValue(__instance);
			ItemCategory itemCategory2 = new ItemCategory();
			ItemCategory itemCategory3 = new ItemCategory();
			ItemCategory itemCategory4 = new ItemCategory();
			ItemCategory itemCategory5 = new ItemCategory();
			ItemCategory itemCategory6 = new ItemCategory();
			itemCategory2.InitializeObject(false, 0, 0, 0, null, 0f, false, true);
			itemCategory3.InitializeObject(false, 0, 0, 0, null, 0f, false, true);
			itemCategory4.InitializeObject(false, 0, 0, 0, null, 0f, false, true);
			itemCategory5.InitializeObject(false, 0, 0, 0, null, 0f, false, true);
			itemCategory6.InitializeObject(false, 0, 0, 0, null, 0f, false, true);
			DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_3 = itemCategory2;
			DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_4 = itemCategory3;
			DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_5 = itemCategory4;
			DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_6 = itemCategory5;
			DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_7 = itemCategory6;
			ItemCategory itemCategory7 = Game.Current.ObjectManager.RegisterPresumedObject<ItemCategory>(new ItemCategory("soldier_level_3"));
			itemCategory7 = DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_3;
			ItemCategory itemCategory8 = Game.Current.ObjectManager.RegisterPresumedObject<ItemCategory>(new ItemCategory("soldier_level_4"));
			itemCategory8 = DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_4;
			ItemCategory itemCategory9 = Game.Current.ObjectManager.RegisterPresumedObject<ItemCategory>(new ItemCategory("soldier_level_5"));
			itemCategory9 = DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_5;
			ItemCategory itemCategory10 = Game.Current.ObjectManager.RegisterPresumedObject<ItemCategory>(new ItemCategory("soldier_level_6"));
			itemCategory10 = DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_6;
			ItemCategory itemCategory11 = Game.Current.ObjectManager.RegisterPresumedObject<ItemCategory>(new ItemCategory("soldier_level_7"));
			itemCategory11 = DefaultItemCategoriesConstructorPatch._itemCategorySolider_level_7;
		}

		// Token: 0x04000709 RID: 1801
		private static ItemCategory _itemCategorySolider_level_3;

		// Token: 0x0400070A RID: 1802
		private static ItemCategory _itemCategorySolider_level_4;

		// Token: 0x0400070B RID: 1803
		private static ItemCategory _itemCategorySolider_level_5;

		// Token: 0x0400070C RID: 1804
		private static ItemCategory _itemCategorySolider_level_6;

		// Token: 0x0400070D RID: 1805
		private static ItemCategory _itemCategorySolider_level_7;
	}
}
