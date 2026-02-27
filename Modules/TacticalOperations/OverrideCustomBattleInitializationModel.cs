using System;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x0200009A RID: 154
	public class OverrideCustomBattleInitializationModel : CustomBattleInitializationModel
	{
		// Token: 0x06000376 RID: 886 RVA: 0x00039DC4 File Offset: 0x00037FC4
		protected override bool CanPlayerSideDeployWithOrderOfBattleAux()
		{
			return false;
		}
	}
}
