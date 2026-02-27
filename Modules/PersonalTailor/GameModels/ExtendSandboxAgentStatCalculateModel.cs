using System;
using SandBox.GameComponents;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.GameModels
{
	// Token: 0x0200010E RID: 270
	public class ExtendSandboxAgentStatCalculateModel : SandboxAgentStatCalculateModel
	{
		// Token: 0x06000643 RID: 1603 RVA: 0x0004BEE4 File Offset: 0x0004A0E4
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
