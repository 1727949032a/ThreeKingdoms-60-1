using System;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.GameModels
{
	// Token: 0x0200010F RID: 271
	public class ExtendCustomBattleAgentStatCalculateModel : CustomBattleAgentStatCalculateModel
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x0004BF18 File Offset: 0x0004A118
		public override float GetKnockBackResistance(Agent agent)
		{
			bool isHuman = agent.IsHuman;
			float result;
			if (isHuman)
			{
				result = 0.01f;
			}
			else
			{
				result = float.MaxValue;
			}
			return result;
		}
	}
}
