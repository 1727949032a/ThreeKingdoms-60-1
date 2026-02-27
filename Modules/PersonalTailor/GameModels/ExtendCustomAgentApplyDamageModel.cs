using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.GameModels
{
	// Token: 0x0200010D RID: 269
	public class ExtendCustomAgentApplyDamageModel : CustomAgentApplyDamageModel
	{
		// Token: 0x06000641 RID: 1601 RVA: 0x0004BE5C File Offset: 0x0004A05C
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
