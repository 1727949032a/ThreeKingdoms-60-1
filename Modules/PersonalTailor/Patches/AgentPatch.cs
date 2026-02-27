using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x020000FA RID: 250
	internal class AgentPatch
	{
		// Token: 0x06000623 RID: 1571 RVA: 0x0004AF98 File Offset: 0x00049198
		public static void Init()
		{
			Type typeFromHandle = typeof(Agent);
			AgentPatch.GetDefendCollisionResultsMethod = typeFromHandle.GetField("_checkIfTargetFrameIsChanged", AccessTools.all);
			AgentPatch.WalkSpeedCached = typeFromHandle.GetProperty("WalkSpeedCached", AccessTools.all);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0004AFDB File Offset: 0x000491DB
		public static void Postfix(ref Agent __instance, float dt)
		{
			AgentPatch.CavalryPolearmWeaponMelee(ref __instance);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0004AFE8 File Offset: 0x000491E8
		public static void CavalryPolearmWeaponMelee(ref Agent __instance)
		{
			bool flag = __instance.IsActive() && __instance.MountAgent != null && __instance.Mission.IsFieldBattle;
			if (flag)
			{
				bool flag2 = __instance.WieldedWeapon.CurrentUsageItem != null && (__instance.WieldedWeapon.CurrentUsageItem.IsConsumable || __instance.WieldedWeapon.CurrentUsageItem.IsPolearm || __instance.WieldedWeapon.CurrentUsageItem.IsRangedWeapon);
				if (!flag2)
				{
					bool flag3 = false;
					EquipmentIndex equipmentIndex;
					for (equipmentIndex = 0; equipmentIndex < 5; equipmentIndex++)
					{
						MissionWeapon missionWeapon = __instance.Equipment[equipmentIndex];
						bool flag4 = !missionWeapon.IsEmpty;
						if (flag4)
						{
							bool isPolearm = missionWeapon.CurrentUsageItem.IsPolearm;
							if (isPolearm)
							{
								flag3 = true;
								break;
							}
						}
					}
					bool flag5 = flag3 && !__instance.WieldedWeapon.IsEmpty;
					if (flag5)
					{
						__instance.TryToWieldWeaponInSlot(equipmentIndex, 1, false);
					}
				}
			}
			else
			{
				bool flag6 = __instance.IsActive() && __instance.MountAgent == null && __instance.IsHuman;
				if (flag6)
				{
					bool isFieldBattle = __instance.Mission.IsFieldBattle;
					if (isFieldBattle)
					{
						bool flag7 = __instance.WieldedWeapon.CurrentUsageItem == null || __instance.WieldedWeapon.CurrentUsageItem == null;
						if (!flag7)
						{
							bool flag8 = __instance.WieldedOffhandWeapon.CurrentUsageItem != null && __instance.WieldedOffhandWeapon.CurrentUsageItem.IsShield;
							bool flag9 = __instance.WieldedWeapon.CurrentUsageItem.IsConsumable || (__instance.WieldedWeapon.CurrentUsageItem.IsPolearm && !flag8) || __instance.WieldedWeapon.CurrentUsageItem.IsRangedWeapon;
							if (!flag9)
							{
								bool flag10 = __instance.WieldedWeapon.CurrentUsageItem.IsPolearm && flag8;
								if (!flag10)
								{
									bool flag11 = false;
									EquipmentIndex equipmentIndex2;
									for (equipmentIndex2 = 0; equipmentIndex2 < 5; equipmentIndex2++)
									{
										MissionWeapon missionWeapon2 = __instance.Equipment[equipmentIndex2];
										bool flag12 = !missionWeapon2.IsEmpty;
										if (flag12)
										{
											bool isPolearm2 = missionWeapon2.CurrentUsageItem.IsPolearm;
											if (isPolearm2)
											{
												flag11 = true;
												break;
											}
										}
									}
									bool flag13 = flag11 && !__instance.WieldedWeapon.IsEmpty;
									if (flag13)
									{
										__instance.TryToWieldWeaponInSlot(equipmentIndex2, 1, false);
									}
								}
								bool flag14 = __instance.WieldedOffhandWeapon.CurrentUsageItem != null && __instance.WieldedOffhandWeapon.CurrentUsageItem.IsShield;
								if (flag14)
								{
									bool flag15 = __instance.Formation != null;
									if (flag15)
									{
										bool flag16 = __instance.Formation.FiringOrder.OrderType == 32;
										if (flag16)
										{
											__instance.SetAgentFlags(__instance.GetAgentFlags() ^ (__instance.GetAgentFlags() & 8));
										}
										else
										{
											bool flag17 = __instance.Formation.FiringOrder.OrderType == 33;
											if (flag17)
											{
												__instance.SetAgentFlags(__instance.GetAgentFlags() | 8);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0004B358 File Offset: 0x00049558
		public static void InfantryKeepDistanceMelee(ref Agent agent, float dt, bool CheckIfTargetFrameIsChanged)
		{
			bool flag = agent == null;
			if (!flag)
			{
				bool flag2 = !agent.Mission.IsFieldBattle;
				if (!flag2)
				{
					Agent targetAgent = agent.GetTargetAgent();
					Vec2 targetPosition = agent.GetTargetPosition();
					bool flag3 = targetAgent != null && agent.IsHuman && targetAgent.IsHuman && agent.IsActive() && targetAgent.IsActive() && agent.IsAIControlled && targetAgent.Team != agent.Team && !agent.HasMount && agent.WieldedWeapon.CurrentUsageItem != null && agent.WieldedWeapon.CurrentUsageItem.IsPolearm && !agent.IsRetreating() && !agent.IsCheering && agent.WieldedWeapon.CurrentUsageItem.SwingDamageType == -1;
					if (flag3)
					{
						float num = 1f;
						float realWeaponLength = agent.WieldedWeapon.CurrentUsageItem.GetRealWeaponLength();
						float num2 = realWeaponLength;
						bool flag4 = num < num2 && realWeaponLength >= num2;
						if (flag4)
						{
							Vec3 position = agent.Position;
							Vec3 position2 = targetAgent.Position;
							Vec3 vec = (position - position2) * (2f * dt) / num + position;
							agent.TeleportToPosition(vec);
						}
					}
				}
			}
		}

		// Token: 0x040002F2 RID: 754
		public static FieldInfo GetDefendCollisionResultsMethod;

		// Token: 0x040002F3 RID: 755
		public static PropertyInfo WalkSpeedCached;
	}
}
