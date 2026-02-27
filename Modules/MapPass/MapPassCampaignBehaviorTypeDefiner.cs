using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.MapPass.Models;

namespace YiGu.ThreeKingdoms.Modules.MapPass
{
	// Token: 0x020001CF RID: 463
	public class MapPassCampaignBehaviorTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000EDD RID: 3805 RVA: 0x0008AB49 File Offset: 0x00088D49
		public MapPassCampaignBehaviorTypeDefiner() : base(12940001)
		{
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0008AB58 File Offset: 0x00088D58
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(MapPassGateType), 1, null);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0008AB6E File Offset: 0x00088D6E
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(Dictionary<MobileParty, MapPassGateType>));
			base.ConstructContainerDefinition(typeof(Dictionary<Settlement, MapPassGateType>));
		}
	}
}
