using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x02000096 RID: 150
	public class DefaultTacticalModel
	{
		// Token: 0x0600036E RID: 878 RVA: 0x00039C30 File Offset: 0x00037E30
		public static float CalculationAmbushRange(int tactics, int leadership)
		{
			return MathF.Clamp((float)tactics / 100f + (float)leadership / 100f, 1f, 4f);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00039C64 File Offset: 0x00037E64
		public static bool CalculationLaunchTacticProbability(float tactic)
		{
			return tactic / 350f > MBRandom.RandomFloat;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00039C84 File Offset: 0x00037E84
		public static bool CalculationAmbusProbability(int atkTactic, int defTactic)
		{
			return (float)atkTactic / (float)defTactic - 0.67f > MBRandom.RandomFloat;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00039CA8 File Offset: 0x00037EA8
		public static Vec2 GetLurePoint(MobileParty lureParty, MobileParty ambushParty)
		{
			TacticalContext tacticalContext;
			TacticalContext.GetTacticalContext(ambushParty.LeaderHero, out tacticalContext);
			Vec2 vec = ambushParty.Position2D - lureParty.Position2D;
			vec.RotateCCW(MBRandom.RandomFloatRanged(-180f, 180f));
			return vec.Normalized() * tacticalContext.AmbushRange * MBRandom.RandomFloatRanged(0f, TacticalOperationsConfig.LureDistanceProportion) + ambushParty.Position2D;
		}
	}
}
