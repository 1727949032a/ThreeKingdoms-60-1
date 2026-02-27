using System;
using SandBox.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.GameModels
{
	// Token: 0x0200010C RID: 268
	[Obsolete("Replaced by YiGu.ThreeKingdoms.Modules.TKModels.TKAgentApplyDamageModel")]
	public class ExtendSandboxAgentApplyDamageModel : SandboxAgentApplyDamageModel
	{
		// Token: 0x0600063F RID: 1599 RVA: 0x0004BDD4 File Offset: 0x00049FD4
		public override bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsage)
		{
			EquipmentIndex wieldedItemIndex = attackerAgent.GetWieldedItemIndex(1);
			bool flag = wieldedItemIndex == -1;
			if (flag)
			{
				wieldedItemIndex = attackerAgent.GetWieldedItemIndex(0);
			}
			bool flag2 = wieldedItemIndex != -1 && attackerAgent.Equipment[wieldedItemIndex].CurrentUsageItem.IsPolearm;
			if (flag2)
			{
				bool flag3 = !defendItem.IsShield;
				if (flag3)
				{
					totalAttackEnergy = 60f;
				}
			}
			return base.DecideCrushedThrough(attackerAgent, defenderAgent, totalAttackEnergy, attackDirection, strikeType, defendItem, isPassiveUsage);
		}
	}
}
