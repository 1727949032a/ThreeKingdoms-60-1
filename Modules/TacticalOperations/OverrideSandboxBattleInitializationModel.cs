using System;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x0200009C RID: 156
	public class OverrideSandboxBattleInitializationModel : SandboxBattleInitializationModel
	{
		// Token: 0x0600037A RID: 890 RVA: 0x00039ED8 File Offset: 0x000380D8
		protected override bool CanPlayerSideDeployWithOrderOfBattleAux()
		{
			Hero owner = PlayerEncounter.Battle.AttackerSide.LeaderParty.Owner;
			bool flag = owner != null;
			if (flag)
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(owner, out tacticalContext);
				bool isAmbushing = tacticalContext.IsAmbushing;
				if (isAmbushing)
				{
					return false;
				}
			}
			return base.CanPlayerSideDeployWithOrderOfBattleAux();
		}
	}
}
