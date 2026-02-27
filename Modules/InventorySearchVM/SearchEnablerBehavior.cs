using System;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.InventorySearchVM
{
	// Token: 0x02000205 RID: 517
	internal class SearchEnablerBehavior : CampaignBehaviorBase
	{
		// Token: 0x060010FE RID: 4350 RVA: 0x000A33ED File Offset: 0x000A15ED
		public override void RegisterEvents()
		{
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x000A33F0 File Offset: 0x000A15F0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("IsSearchAvailable", ref this.IsSearchAvailable);
		}

		// Token: 0x04000794 RID: 1940
		internal bool IsSearchAvailable = true;
	}
}
