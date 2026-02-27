using System;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.CultureFeats
{
	// Token: 0x0200024F RID: 591
	[HarmonyPatch]
	public static class CultureFeatsPatch
	{
		// Token: 0x06001316 RID: 4886 RVA: 0x000B5898 File Offset: 0x000B3A98
		[HarmonyPostfix]
		[HarmonyPatch(typeof(KingdomElection), "GetRelationChangeWithSponsor")]
		private static void PostfixGetRelationChangeWithSponsor(Hero opposerOrSupporter, Supporter.SupportWeights supportWeight, bool isOpposingSides, ref int __result)
		{
			try
			{
				CultureFeatsPatch.Logger.Debug("PostfixGetRelationChangeWithSponsor");
				bool flag = isOpposingSides && opposerOrSupporter.Culture.HasFeat(YiguCulturalFeats.YangzhouDecisionPenaltyFeat);
				if (flag)
				{
					__result += (int)((float)__result * YiguCulturalFeats.YangzhouDecisionPenaltyFeat.EffectBonus);
				}
				else
				{
					bool flag2 = isOpposingSides && opposerOrSupporter.Culture.HasFeat(YiguCulturalFeats.YuzhouDecisionPenaltyFeat);
					if (flag2)
					{
						__result += (int)((float)__result * YiguCulturalFeats.YuzhouDecisionPenaltyFeat.EffectBonus);
					}
				}
			}
			catch (Exception ex)
			{
				CultureFeatsPatch.Logger.Error(ex, ex.Message);
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000B5940 File Offset: 0x000B3B40
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Mission), "GetAttackCollisionResults")]
		private static bool PrefixGetAttackCollisionResults(Agent attackerAgent, Agent victimAgent, GameEntity hitObject, float momentumRemaining, in MissionWeapon attackerWeapon, bool crushedThrough, bool cancelDamage, bool crushedThroughWithoutAgentCollision, ref AttackCollisionData attackCollisionData, out WeaponComponentData shieldOnBack, out CombatLogData combatLog, CombatLogData __result)
		{
			AttackInformation attackInformation = new AttackInformation(attackerAgent, victimAgent, hitObject, ref attackCollisionData, ref attackerWeapon);
			shieldOnBack = attackInformation.ShieldOnBack;
			int num;
			MissionCombatMechanicsHelper.GetAttackCollisionResults(ref attackInformation, crushedThrough, momentumRemaining, ref attackerWeapon, cancelDamage, ref attackCollisionData, ref combatLog, ref num);
			float num2 = (float)attackCollisionData.InflictedDamage;
			bool flag = num2 > 0f;
			if (flag)
			{
				float num3 = MissionGameModels.Current.AgentApplyDamageModel.CalculateDamage(ref attackInformation, ref attackCollisionData, ref attackerWeapon, num2);
				bool flag2;
				if (victimAgent != null && victimAgent.Formation != null && (victimAgent.Formation.ArrangementOrder == ArrangementOrder.ArrangementOrderShieldWall || victimAgent.Formation.ArrangementOrder == ArrangementOrder.ArrangementOrderLoose))
				{
					CultureObject cultureObject = victimAgent.Character.Culture as CultureObject;
					flag2 = (cultureObject != null && cultureObject.HasFeat(YiguCulturalFeats.JizhouShieldWallDamageFeat));
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					num3 += num3 * YiguCulturalFeats.JizhouShieldWallDamageFeat.EffectBonus;
				}
				combatLog.ModifiedDamage = MathF.Round(num3 - num2);
				attackCollisionData.InflictedDamage = MathF.Round(num3);
			}
			else
			{
				combatLog.ModifiedDamage = 0;
				attackCollisionData.InflictedDamage = 0;
			}
			bool flag4 = !attackCollisionData.IsFallDamage && attackInformation.IsFriendlyFire;
			if (flag4)
			{
				bool flag5 = !attackInformation.IsAttackerAIControlled && GameNetwork.IsSessionActive;
				if (flag5)
				{
					int num4 = attackCollisionData.IsMissile ? MultiplayerOptionsExtensions.GetIntValue(23, 1) : MultiplayerOptionsExtensions.GetIntValue(21, 1);
					attackCollisionData.SelfInflictedDamage = MathF.Round((float)attackCollisionData.InflictedDamage * ((float)num4 * 0.01f));
					int num5 = attackCollisionData.IsMissile ? MultiplayerOptionsExtensions.GetIntValue(24, 1) : MultiplayerOptionsExtensions.GetIntValue(22, 1);
					attackCollisionData.InflictedDamage = MathF.Round((float)attackCollisionData.InflictedDamage * ((float)num5 * 0.01f));
					combatLog.InflictedDamage = attackCollisionData.InflictedDamage;
				}
				combatLog.IsFriendlyFire = true;
			}
			AttackCollisionData attackCollisionData2 = attackCollisionData;
			bool flag6;
			if (attackCollisionData2.AttackBlockedWithShield && attackCollisionData2.InflictedDamage > 0)
			{
				MissionWeapon victimShield = attackInformation.VictimShield;
				short hitPoints = victimShield.HitPoints;
				flag6 = ((int)hitPoints <= attackCollisionData.InflictedDamage);
			}
			else
			{
				flag6 = false;
			}
			bool flag7 = flag6;
			if (flag7)
			{
				attackCollisionData.IsShieldBroken = true;
			}
			bool flag8 = !crushedThroughWithoutAgentCollision;
			if (flag8)
			{
				combatLog.BodyPartHit = attackCollisionData.VictimHitBodyPart;
				combatLog.IsVictimEntity = (hitObject != null);
			}
			return false;
		}

		// Token: 0x040008B7 RID: 2231
		internal static readonly ILogger Logger = TKLog.GetLogger("文化特性");
	}
}
