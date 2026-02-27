using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000A0 RID: 160
	public class PatchDefaultCombatSimulationModel
	{
		// Token: 0x06000383 RID: 899 RVA: 0x0003A0BC File Offset: 0x000382BC
		[HarmonyPostfix]
		[HarmonyPatch("GetBattleAdvantage")]
		public static void GetBattleAdvantagePostfix(ref ValueTuple<float, float> __result, PartyBase defenderParty, PartyBase attackerParty, MapEvent.BattleTypes mapEventType, Settlement settlement)
		{
			bool flag = mapEventType == 1 && attackerParty.LeaderHero != null;
			if (flag)
			{
				bool isAmbushing = GeneralExtensions.GetValueSafe<Hero, TacticalContext>(TacticalBehavior.AllTacticalContext, attackerParty.LeaderHero).IsAmbushing;
				if (isAmbushing)
				{
					__result = new ValueTuple<float, float>
					{
						Item1 = __result.Item1,
						Item2 = __result.Item2 * TacticalOperationsConfig.AdvantageProportion
					};
				}
			}
		}
	}
}
