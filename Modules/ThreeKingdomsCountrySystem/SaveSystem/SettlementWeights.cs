using System;
using System.Collections.Generic;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.SaveSystem
{
	// Token: 0x02000089 RID: 137
	public class SettlementWeights
	{
		// Token: 0x04000153 RID: 339
		[SaveableField(1)]
		public Dictionary<string, float> Weights = new Dictionary<string, float>();
	}
}
