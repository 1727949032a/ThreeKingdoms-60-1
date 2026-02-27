using System;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000150 RID: 336
	public interface IMeritTradeStateHandler
	{
		// Token: 0x060008D5 RID: 2261
		void FilterInventoryAtOpening(MeritTradeScreenManager.InventoryCategoryType inventoryCategoryType);

		// Token: 0x060008D6 RID: 2262
		void ExecuteLootingScript();

		// Token: 0x060008D7 RID: 2263
		void ExecuteSellAllLoot();

		// Token: 0x060008D8 RID: 2264
		void ExecuteBuyConsumableItem();
	}
}
