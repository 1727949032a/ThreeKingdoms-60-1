using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000109 RID: 265
	public static class MissionCombatMechanicsHelperPatch
	{
		// Token: 0x06000638 RID: 1592 RVA: 0x0004B78C File Offset: 0x0004998C
		public static void Patch(Harmony harmony)
		{
			Assembly assembly = Assembly.Load("TaleWorlds.MountAndBlade");
			Type type = assembly.GetType("TaleWorlds.MountAndBlade.MissionCombatMechanicsHelper");
			MethodInfo method = type.GetMethod("GetDefendCollisionResults", AccessTools.all);
			MissionCombatMechanicsHelperPatch.ComputeRelativeSpeedDiffOfAgentsMethod = type.GetMethod("ComputeRelativeSpeedDiffOfAgents", AccessTools.all);
			MissionCombatMechanicsHelperPatch.SpeedGraphFunctionMethod = type.GetMethod("SpeedGraphFunction", AccessTools.all);
			MethodInfo method2 = typeof(MissionCombatMechanicsHelperPatch).GetMethod("GetDefendCollisionResultsPrefix");
			harmony.Patch(method, new HarmonyMethod(method2), null, null, null);
			MethodInfo method3 = type.GetMethod("DecideAgentKnockedBackByBlow", AccessTools.all);
			MethodInfo method4 = typeof(MissionCombatMechanicsHelperPatch).GetMethod("DecideAgentKnockedBackByBlowPostfix");
			harmony.Patch(method3, null, new HarmonyMethod(method4), null, null);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0004B850 File Offset: 0x00049A50
		public static bool GetDefendCollisionResultsPrefix(Agent attackerAgent, Agent defenderAgent, CombatCollisionResult collisionResult, int attackerWeaponSlotIndex, bool isAlternativeAttack, StrikeType strikeType, Agent.UsageDirection attackDirection, float collisionDistanceOnWeapon, float attackProgress, bool attackIsParried, bool isPassiveUsageHit, bool isHeavyAttack, ref float defenderStunPeriod, ref float attackerStunPeriod, ref bool crushedThrough, ref bool chamber)
		{
			MissionWeapon missionWeapon = (attackerWeaponSlotIndex >= 0) ? attackerAgent.Equipment[attackerWeaponSlotIndex] : MissionWeapon.Invalid;
			WeaponComponentData weaponComponentData = missionWeapon.IsEmpty ? null : missionWeapon.CurrentUsageItem;
			EquipmentIndex wieldedItemIndex = defenderAgent.GetWieldedItemIndex(1);
			bool flag = wieldedItemIndex == -1;
			if (flag)
			{
				wieldedItemIndex = defenderAgent.GetWieldedItemIndex(0);
			}
			ItemObject itemObject = (wieldedItemIndex != -1) ? defenderAgent.Equipment[wieldedItemIndex].Item : null;
			WeaponComponentData weaponComponentData2 = (wieldedItemIndex != -1) ? defenderAgent.Equipment[wieldedItemIndex].CurrentUsageItem : null;
			float num = 10f;
			attackerStunPeriod = ((strikeType == 1) ? ManagedParameters.Instance.GetManagedParameter(35) : ManagedParameters.Instance.GetManagedParameter(34));
			chamber = false;
			bool flag2 = !missionWeapon.IsEmpty;
			if (flag2)
			{
				float z = attackerAgent.GetCurWeaponOffset().z;
				float realWeaponLength = weaponComponentData.GetRealWeaponLength();
				float num2 = realWeaponLength + z;
				float num3 = MBMath.ClampFloat((0.2f + collisionDistanceOnWeapon) / num2, 0.1f, 0.98f);
				object[] parameters = new object[]
				{
					attackerAgent,
					defenderAgent
				};
				float num4 = (float)MissionCombatMechanicsHelperPatch.ComputeRelativeSpeedDiffOfAgentsMethod.Invoke(null, parameters);
				object[] parameters2 = new object[]
				{
					attackProgress,
					strikeType,
					attackDirection
				};
				bool flag3 = strikeType == 1;
				float num5;
				if (flag3)
				{
					num5 = CombatStatCalculator.CalculateBaseBlowMagnitudeForThrust((float)missionWeapon.GetModifiedThrustSpeedForCurrentUsage() / 11.764706f * (float)MissionCombatMechanicsHelperPatch.SpeedGraphFunctionMethod.Invoke(null, parameters2), missionWeapon.Item.Weight, num4);
				}
				else
				{
					num5 = CombatStatCalculator.CalculateBaseBlowMagnitudeForSwing((float)missionWeapon.GetModifiedSwingSpeedForCurrentUsage() / 4.5454545f * (float)MissionCombatMechanicsHelperPatch.SpeedGraphFunctionMethod.Invoke(null, parameters2), realWeaponLength, missionWeapon.Item.Weight, weaponComponentData.Inertia, weaponComponentData.CenterOfMass, num3, num4);
				}
				bool flag4 = strikeType == 1;
				if (flag4)
				{
					num5 *= 0.8f;
				}
				else
				{
					bool flag5 = attackDirection == 0;
					if (flag5)
					{
						num5 *= 1.25f;
					}
					else if (isHeavyAttack)
					{
						num5 *= ManagedParameters.Instance.GetManagedParameter(66);
					}
				}
				num += num5;
			}
			float num6 = 1f;
			defenderStunPeriod = num * ManagedParameters.Instance.GetManagedParameter(40);
			bool flag6 = MissionGameModels.Current.AgentApplyDamageModel.DecideCrushedThrough(attackerAgent, defenderAgent, num, attackDirection, strikeType, weaponComponentData2, isPassiveUsageHit);
			bool isHuman = attackerAgent.IsHuman;
			if (isHuman)
			{
				flag6 = false;
				bool flag7 = false;
				WeaponComponentData currentUsageItem = attackerAgent.WieldedWeapon.CurrentUsageItem;
				bool flag8 = currentUsageItem != null && currentUsageItem.IsPolearm && (attackerAgent.AttackDirection == 1 || (attackerAgent.AttackDirection == null && attackerAgent.WieldedWeapon.CurrentUsageItem.SwingDamageType == -1));
				if (flag8)
				{
					flag6 = true;
					flag7 = true;
				}
				bool flag9 = weaponComponentData2 != null && weaponComponentData2.IsShield;
				if (flag9)
				{
					flag6 = false;
				}
				bool flag10 = flag7 && flag6;
				if (flag10)
				{
					defenderStunPeriod *= 10f;
				}
			}
			bool flag11 = weaponComponentData2 != null;
			if (flag11)
			{
				bool isShield = weaponComponentData2.IsShield;
				if (isShield)
				{
					float managedParameter = ManagedParameters.Instance.GetManagedParameter(36);
					num6 += managedParameter * itemObject.Weight;
				}
				else
				{
					num6 = 0.9f;
					float managedParameter2 = ManagedParameters.Instance.GetManagedParameter(37);
					num6 += managedParameter2 * itemObject.Weight;
					ItemObject.ItemTypeEnum itemType = itemObject.ItemType;
					bool flag12 = itemType == 3;
					if (flag12)
					{
						managedParameter2 = ManagedParameters.Instance.GetManagedParameter(38);
					}
					else
					{
						bool flag13 = itemType == 4;
						if (flag13)
						{
							num6 += ManagedParameters.Instance.GetManagedParameter(39);
						}
					}
				}
				bool flag14 = collisionResult == 4;
				if (flag14)
				{
					attackerStunPeriod += MathF.Min(0.15f, 0.12f * num6);
					num6 += ManagedParameters.Instance.GetManagedParameter(43);
				}
				else
				{
					bool flag15 = collisionResult == 5;
					if (flag15)
					{
						attackerStunPeriod += MathF.Min(0.25f, 0.25f * num6);
						num6 += ManagedParameters.Instance.GetManagedParameter(44);
						bool flag16 = !flag6;
						if (flag16)
						{
							chamber = true;
						}
					}
				}
			}
			bool flag17 = !defenderAgent.GetIsLeftStance();
			if (flag17)
			{
				num6 += ManagedParameters.Instance.GetManagedParameter(42);
			}
			defenderStunPeriod /= num6;
			float num7;
			float num8;
			MissionGameModels.Current.AgentApplyDamageModel.CalculateDefendedBlowStunMultipliers(attackerAgent, defenderAgent, collisionResult, weaponComponentData, weaponComponentData2, ref num7, ref num8);
			attackerStunPeriod *= num7;
			defenderStunPeriod *= num8;
			float managedParameter3 = ManagedParameters.Instance.GetManagedParameter(46);
			attackerStunPeriod = MathF.Min(attackerStunPeriod, managedParameter3);
			defenderStunPeriod = MathF.Min(defenderStunPeriod, managedParameter3);
			crushedThrough = (!chamber && flag6);
			return false;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0004BD18 File Offset: 0x00049F18
		public static void DecideAgentKnockedBackByBlowPostfix(ref bool __result, Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			bool flag = !attackerAgent.IsHuman;
			if (!flag)
			{
				WeaponComponentData currentUsageItem = attackerAgent.WieldedWeapon.CurrentUsageItem;
				bool flag2 = currentUsageItem != null && currentUsageItem.IsPolearm && !victimAgent.IsMount && !victimAgent.HasMount;
				if (flag2)
				{
					__result = true;
				}
			}
		}

		// Token: 0x040002F6 RID: 758
		public static MethodInfo ComputeRelativeSpeedDiffOfAgentsMethod;

		// Token: 0x040002F7 RID: 759
		public static MethodInfo SpeedGraphFunctionMethod;
	}
}
