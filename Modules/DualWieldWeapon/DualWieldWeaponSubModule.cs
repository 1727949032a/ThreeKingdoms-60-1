using System;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection;
using TaleWorlds.ScreenSystem;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.DualWieldWeapon
{
	// Token: 0x0200024B RID: 587
	public class DualWieldWeaponSubModule : ModuleBase
	{
		// Token: 0x060012F5 RID: 4853 RVA: 0x000B37F5 File Offset: 0x000B19F5
		public override void OnBeforeMissionBehaviorInitialize(Mission mission)
		{
			base.OnBeforeMissionBehaviorInitialize(mission);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x000B3800 File Offset: 0x000B1A00
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
			DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x000B3822 File Offset: 0x000B1A22
		public override void OnGameEnd(Game game)
		{
			base.OnGameEnd(game);
			DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
			DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
			DualWieldWeaponSubModule.updateDualWieldStateUI();
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000B384C File Offset: 0x000B1A4C
		public override void OnApplicationTick(float dt)
		{
			bool flag = Agent.Main != null;
			if (flag)
			{
				try
				{
					bool flag2 = Input.IsKeyPressed(226);
					if (flag2)
					{
						bool flag3 = DualWieldWeaponSubModule.dualWieldData.wieldState == DualWieldWeaponSubModule.DualWieldState.NoDualWield;
						if (flag3)
						{
							return;
						}
						switch (DualWieldWeaponSubModule.dualWieldData.wieldState)
						{
						case DualWieldWeaponSubModule.DualWieldState.UseMainHand:
						{
							DualWieldWeaponSubModule.SetMainItemUsage(DualWieldWeaponSubModule.DualWieldState.UseOffHand);
							ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_switch_alternate_javelin_m");
							Agent.Main.SetActionChannel(0, actionIndexCache, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							goto IL_1C6;
						}
						case DualWieldWeaponSubModule.DualWieldState.UseOffHand:
						{
							bool flag4 = DualWieldWeaponSubModule.dualWieldData.mainWeapon.CurrentUsageItem.WeaponClass == DualWieldWeaponSubModule.dualWieldData.offWeapon.CurrentUsageItem.WeaponClass;
							if (flag4)
							{
								DualWieldWeaponSubModule.SetMainItemUsage(DualWieldWeaponSubModule.DualWieldState.UseAllHand);
								ActionIndexCache actionIndexCache2 = ActionIndexCache.Create("act_switch_alternate_javelin_a");
								Agent.Main.SetActionChannel(0, actionIndexCache2, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							}
							else
							{
								DualWieldWeaponSubModule.SetMainItemUsage(DualWieldWeaponSubModule.DualWieldState.UseMainHand);
								ActionIndexCache actionIndexCache3 = ActionIndexCache.Create("act_switch_alternate_javelin");
								Agent.Main.SetActionChannel(0, actionIndexCache3, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							}
							goto IL_1C6;
						}
						case DualWieldWeaponSubModule.DualWieldState.UseAllHand:
						{
							DualWieldWeaponSubModule.SetMainItemUsage(DualWieldWeaponSubModule.DualWieldState.UseMainHand);
							ActionIndexCache actionIndexCache4 = ActionIndexCache.Create("act_switch_alternate_javelin");
							Agent.Main.SetActionChannel(0, actionIndexCache4, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							goto IL_1C6;
						}
						}
						return;
						IL_1C6:
						DualWieldWeaponSubModule.updateDualWieldStateUI();
					}
					bool isDualWeaponUpdate = DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate;
					if (isDualWeaponUpdate)
					{
						EquipmentIndex wieldedItemIndex = Agent.Main.GetWieldedItemIndex(0);
						bool flag5 = wieldedItemIndex != -1;
						if (flag5)
						{
							bool flag6 = DualWieldWeaponSubModule.IsOneHandWieldWeapon(Agent.Main.Equipment[wieldedItemIndex]);
							bool flag7 = flag6 && wieldedItemIndex != DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex;
							if (flag7)
							{
								DualWieldWeaponSubModule.dualWieldData.mainWeapon = Agent.Main.Equipment[wieldedItemIndex];
								DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate = false;
								DualWieldWeaponSubModule.SetMainItemUsage(DualWieldWeaponSubModule.dualWieldData.wieldState);
							}
							else
							{
								bool flag8 = wieldedItemIndex == DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex;
								if (flag8)
								{
									Agent.Main.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex);
									Agent.Main.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.offWeapon);
									Agent.Main.DeleteAttachedWeapon(DualWieldWeaponSubModule.dualWieldData.offhandWeapenAttachIndex);
									Agent.Main.TryToWieldWeaponInSlot(wieldedItemIndex, 1, false);
								}
								DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
								DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
								DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate = false;
							}
						}
					}
				}
				catch (Exception ex)
				{
					DualWieldWeaponSubModule.DisplayMessage(ex.StackTrace.ToString(), 16711680U);
				}
			}
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000B3B9C File Offset: 0x000B1D9C
		public static void updateDualWieldStateUI()
		{
			bool flag = DualWieldWeaponSubModule.dualWieldData.wieldState == DualWieldWeaponSubModule.DualWieldState.NoDualWield && DualWieldWeaponSubModule._myScreen != null;
			if (flag)
			{
				ScreenManager.RemoveGlobalLayer(DualWieldWeaponSubModule._myScreen);
				DualWieldWeaponSubModule._myScreen = null;
			}
			else
			{
				bool flag2 = DualWieldWeaponSubModule._myScreen != null;
				if (flag2)
				{
					ScreenManager.RemoveGlobalLayer(DualWieldWeaponSubModule._myScreen);
				}
				bool isDualWeaponSameClass = DualWieldWeaponSubModule.dualWieldData.isDualWeaponSameClass;
				if (isDualWeaponSameClass)
				{
					switch (DualWieldWeaponSubModule.dualWieldData.wieldState)
					{
					case DualWieldWeaponSubModule.DualWieldState.UseMainHand:
						DualWieldWeaponSubModule._myScreen = new DualWieldWeaponSubModule.MyScreen("mainhands");
						break;
					case DualWieldWeaponSubModule.DualWieldState.UseOffHand:
						DualWieldWeaponSubModule._myScreen = new DualWieldWeaponSubModule.MyScreen("offhands");
						break;
					case DualWieldWeaponSubModule.DualWieldState.UseAllHand:
						DualWieldWeaponSubModule._myScreen = new DualWieldWeaponSubModule.MyScreen("allhands");
						break;
					default:
						return;
					}
				}
				else
				{
					DualWieldWeaponSubModule.DualWieldState wieldState = DualWieldWeaponSubModule.dualWieldData.wieldState;
					DualWieldWeaponSubModule.DualWieldState dualWieldState = wieldState;
					if (dualWieldState != DualWieldWeaponSubModule.DualWieldState.UseMainHand)
					{
						if (dualWieldState != DualWieldWeaponSubModule.DualWieldState.UseOffHand)
						{
							return;
						}
						DualWieldWeaponSubModule._myScreen = new DualWieldWeaponSubModule.MyScreen("offhandd");
					}
					else
					{
						DualWieldWeaponSubModule._myScreen = new DualWieldWeaponSubModule.MyScreen("mainhandd");
					}
				}
				ScreenManager.AddGlobalLayer(DualWieldWeaponSubModule._myScreen, true);
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000B3CB1 File Offset: 0x000B1EB1
		public static void DisplayMessage(string msg, uint color)
		{
			InformationManager.DisplayMessage(new InformationMessage(msg, Color.FromUint(color)));
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x000B3CC8 File Offset: 0x000B1EC8
		public static bool WieldNextWeapon_Prefix(Agent.HandIndex weaponIndex)
		{
			bool result;
			try
			{
				EquipmentIndex wieldedItemIndex = Agent.Main.GetWieldedItemIndex(1);
				EquipmentIndex wieldedItemIndex2 = Agent.Main.GetWieldedItemIndex(0);
				bool flag = weaponIndex == 0;
				if (flag)
				{
					bool flag2 = DualWieldWeaponSubModule.dualWieldData.wieldState > DualWieldWeaponSubModule.DualWieldState.NoDualWield;
					if (flag2)
					{
						Agent.Main.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex);
						Agent.Main.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.mainWeapon);
						Agent.Main.TryToWieldWeaponInSlot(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, 1, false);
						DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate = true;
					}
					result = true;
				}
				else
				{
					bool flag3 = DualWieldWeaponSubModule.dualWieldData.wieldState > DualWieldWeaponSubModule.DualWieldState.NoDualWield;
					if (flag3)
					{
						Agent.Main.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex);
						Agent.Main.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.offWeapon);
						Agent.Main.DeleteAttachedWeapon(DualWieldWeaponSubModule.dualWieldData.offhandWeapenAttachIndex);
					}
					result = DualWieldWeaponSubModule.offHandSerchWieldWeapon(wieldedItemIndex2, wieldedItemIndex);
				}
			}
			catch (Exception ex)
			{
				DualWieldWeaponSubModule.DisplayMessage(ex.StackTrace.ToString(), 16711680U);
				result = false;
			}
			return result;
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x000B3E04 File Offset: 0x000B2004
		public static void WieldNextWeapon_Postfix()
		{
			try
			{
				bool flag = DualWieldWeaponSubModule.dualWieldData.wieldState > DualWieldWeaponSubModule.DualWieldState.NoDualWield;
				if (flag)
				{
					DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate = true;
				}
			}
			catch (Exception ex)
			{
				DualWieldWeaponSubModule.DisplayMessage(ex.StackTrace.ToString(), 16711680U);
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x000B3E60 File Offset: 0x000B2060
		public static bool offHandSerchWieldWeapon(EquipmentIndex wieldedItemIndex_mainHand, EquipmentIndex wieldedItemIndex_offHand)
		{
			bool flag = false;
			for (int i = 1; i <= 4; i++)
			{
				EquipmentIndex equipmentIndex = (i + DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex) % 4;
				bool flag2 = equipmentIndex == DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex || equipmentIndex == wieldedItemIndex_offHand || equipmentIndex == wieldedItemIndex_mainHand || Agent.Main.Equipment[equipmentIndex].CurrentUsageItem == null;
				if (!flag2)
				{
					WeaponClass weaponClass = Agent.Main.Equipment[equipmentIndex].CurrentUsageItem.WeaponClass;
					bool flag3 = DualWieldWeaponSubModule.IsOneHandWieldWeapon(Agent.Main.Equipment[equipmentIndex]);
					bool flag4 = weaponClass == 25 || weaponClass == 24;
					bool result;
					if (flag4)
					{
						bool flag5 = DualWieldWeaponSubModule.dualWieldData.wieldState > DualWieldWeaponSubModule.DualWieldState.NoDualWield;
						if (flag5)
						{
							DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
							DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
							Agent.Main.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex);
							Agent.Main.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.mainWeapon);
							Agent.Main.TryToWieldWeaponInSlot(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, 1, false);
						}
						result = true;
					}
					else
					{
						bool flag6 = flag3;
						if (!flag6)
						{
							goto IL_348;
						}
						ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>("mainhand_base");
						ItemModifier itemModifier = null;
						IAgentOriginBase origin = Agent.Main.Origin;
						MissionWeapon missionWeapon;
						missionWeapon..ctor(@object, itemModifier, (origin != null) ? origin.Banner : null);
						bool flag7 = DualWieldWeaponSubModule.dualWieldData.wieldState == DualWieldWeaponSubModule.DualWieldState.NoDualWield;
						if (flag7)
						{
							bool flag8 = wieldedItemIndex_offHand != -1;
							if (flag8)
							{
								Agent.Main.TryToSheathWeaponInHand(1, 1);
							}
							DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.UseMainHand;
							MissionWeapon mainWeapon = Agent.Main.Equipment[wieldedItemIndex_mainHand];
							MissionWeapon missionWeapon2 = Agent.Main.Equipment[equipmentIndex];
							DualWieldWeaponSubModule.dualWieldData.mainWeapon = mainWeapon;
							DualWieldWeaponSubModule.dualWieldData.offWeapon = missionWeapon2;
							DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex = wieldedItemIndex_mainHand;
							DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = equipmentIndex;
							DualWieldWeaponSubModule.dualWieldData.offhandWeapenAttachIndex = Agent.Main.GetAttachedWeaponsCount();
							MatrixFrame matrixFrame;
							matrixFrame..ctor(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f);
							Agent.Main.RemoveEquippedWeapon(equipmentIndex);
							Agent.Main.EquipWeaponWithNewEntity(equipmentIndex, ref missionWeapon);
							Agent.Main.AttachWeaponToBone(missionWeapon2, null, 20, ref matrixFrame);
							DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate = true;
						}
						else
						{
							MissionWeapon missionWeapon3 = Agent.Main.Equipment[equipmentIndex];
							DualWieldWeaponSubModule.dualWieldData.offWeapon = missionWeapon3;
							DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = equipmentIndex;
							DualWieldWeaponSubModule.dualWieldData.offhandWeapenAttachIndex = Agent.Main.GetAttachedWeaponsCount();
							MatrixFrame matrixFrame2;
							matrixFrame2..ctor(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f);
							Agent.Main.RemoveEquippedWeapon(equipmentIndex);
							Agent.Main.EquipWeaponWithNewEntity(equipmentIndex, ref missionWeapon);
							Agent.Main.AttachWeaponToBone(missionWeapon3, null, 20, ref matrixFrame2);
							DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate = false;
						}
						result = false;
					}
					return result;
				}
				IL_348:;
			}
			bool flag9 = !flag;
			if (flag9)
			{
				bool flag10 = DualWieldWeaponSubModule.dualWieldData.wieldState == DualWieldWeaponSubModule.DualWieldState.NoDualWield;
				if (flag10)
				{
					return true;
				}
				DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
				Agent.Main.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex);
				Agent.Main.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.mainWeapon);
				Agent.Main.TryToWieldWeaponInSlot(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, 1, false);
				DualWieldWeaponSubModule.dualWieldData.isDualWeaponSameClass = false;
				DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
			}
			return false;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x000B4268 File Offset: 0x000B2468
		public static void SetMainItemUsage(DualWieldWeaponSubModule.DualWieldState dualState)
		{
			MatrixFrame matrixFrame;
			matrixFrame..ctor(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f);
			DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex = Agent.Main.GetWieldedItemIndex(0);
			MissionWeapon missionWeapon = DualWieldWeaponSubModule.CreateDualhandWeaponFromTemplateWeapon(DualWieldWeaponSubModule.dualWieldData.offWeapon, DualWieldWeaponSubModule.dualWieldData.mainWeapon, dualState);
			Agent.Main.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex);
			Agent.Main.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, ref missionWeapon);
			Agent.Main.TryToWieldWeaponInSlot(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, 1, false);
			Agent.Main.AttachWeaponToWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, DualWieldWeaponSubModule.dualWieldData.mainWeapon, null, ref matrixFrame);
			DualWieldWeaponSubModule.dualWieldData.wieldState = dualState;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x000B435C File Offset: 0x000B255C
		public static void SetMainItemUsageNPC(DualWieldWeaponSubModule.DualWieldState dualState, Agent NPC, EquipmentIndex mainIndex, EquipmentIndex offIndex)
		{
			MatrixFrame matrixFrame;
			matrixFrame..ctor(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f);
			MissionWeapon missionWeapon = NPC.Equipment[mainIndex];
			MissionWeapon templateWeapon_offhand = NPC.Equipment[offIndex];
			MissionWeapon missionWeapon2 = DualWieldWeaponSubModule.CreateDualhandWeaponFromTemplateWeaponNPC(templateWeapon_offhand, missionWeapon, dualState, NPC);
			NPC.RemoveEquippedWeapon(mainIndex);
			NPC.EquipWeaponWithNewEntity(mainIndex, ref missionWeapon2);
			NPC.TryToWieldWeaponInSlot(mainIndex, 1, false);
			NPC.AttachWeaponToWeapon(mainIndex, missionWeapon, null, ref matrixFrame);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x000B43FC File Offset: 0x000B25FC
		public static bool IsOneHandWieldWeapon(MissionWeapon weapon)
		{
			for (int i = 0; i < weapon.Item.Weapons.Count; i++)
			{
				bool flag = weapon.Item.Weapons[i].WeaponClass == 4 || weapon.Item.Weapons[i].WeaponClass == 2 || weapon.Item.Weapons[i].WeaponClass == 9 || weapon.Item.Weapons[i].WeaponClass == 1 || weapon.Item.Weapons[i].WeaponClass == 6;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x000B44C8 File Offset: 0x000B26C8
		public static bool ReCoverEquipdWeapon(EquipmentIndex CurItemIndex, Agent cur_agent)
		{
			try
			{
				bool flag = cur_agent == Agent.Main;
				if (flag)
				{
					bool flag2 = cur_agent.Equipment[CurItemIndex].GetAttachedWeaponsCount() > 0;
					if (flag2)
					{
						MissionWeapon attachedWeapon = cur_agent.Equipment[CurItemIndex].GetAttachedWeapon(0);
						bool flag3 = cur_agent.Equipment[CurItemIndex].Item.StringId == "offhand_block_base" || cur_agent.Equipment[CurItemIndex].Item.StringId == "mainhand_base";
						if (flag3)
						{
							cur_agent.RemoveEquippedWeapon(CurItemIndex);
							cur_agent.EquipWeaponWithNewEntity(CurItemIndex, ref attachedWeapon);
						}
					}
				}
			}
			catch (Exception ex)
			{
				DualWieldWeaponSubModule.DisplayMessage(ex.StackTrace.ToString(), 16711680U);
				return false;
			}
			return true;
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x000B45BC File Offset: 0x000B27BC
		public static bool DropOffHandWeapon(EquipmentIndex CurItemIndex, Agent cur_agent)
		{
			try
			{
				bool flag = cur_agent == Agent.Main;
				if (flag)
				{
					bool flag2 = DualWieldWeaponSubModule.dualWieldData.wieldState > DualWieldWeaponSubModule.DualWieldState.NoDualWield;
					if (flag2)
					{
						cur_agent.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.offWeapon);
						cur_agent.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex);
						cur_agent.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.mainWeapon);
						cur_agent.TryToWieldWeaponInSlot(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, 1, false);
						cur_agent.DeleteAttachedWeapon(DualWieldWeaponSubModule.dualWieldData.offhandWeapenAttachIndex);
						DualWieldWeaponSubModule.dualWieldData.isDualWeaponSameClass = false;
						DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
						DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				DualWieldWeaponSubModule.DisplayMessage(ex.StackTrace.ToString(), 16711680U);
				return false;
			}
			return true;
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x000B46B8 File Offset: 0x000B28B8
		public static bool UpdateWeaponStatusesPrefix(MissionAgentStatusVM __instance)
		{
			try
			{
				bool flag = Agent.Main != null;
				if (flag)
				{
					bool flag2 = DualWieldWeaponSubModule.dualWieldData.wieldState > DualWieldWeaponSubModule.DualWieldState.NoDualWield;
					if (flag2)
					{
						__instance.ShowShieldHealthBar = false;
						MissionWeapon mainWeapon = DualWieldWeaponSubModule.dualWieldData.mainWeapon;
						__instance.PrimaryWeapon = new ImageIdentifierVM(mainWeapon.Item, "");
						MissionWeapon offWeapon = DualWieldWeaponSubModule.dualWieldData.offWeapon;
						__instance.OffhandWeapon = new ImageIdentifierVM(offWeapon.Item, "");
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				DualWieldWeaponSubModule.DisplayMessage(ex.StackTrace.ToString(), 16711680U);
				return false;
			}
			return true;
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x000B4774 File Offset: 0x000B2974
		public static void ChangeNPCWieldWeapon(Agent NPC_instance, bool isOffHand)
		{
			try
			{
				bool flag = NPC_instance != Agent.Main && NPC_instance.IsActive() && !isOffHand;
				if (flag)
				{
					EquipmentIndex wieldedItemIndex = NPC_instance.GetWieldedItemIndex(0);
					bool flag2 = wieldedItemIndex == -1;
					if (!flag2)
					{
						bool flag3 = NPC_instance.GetAttachedWeaponsCount() > 0 && wieldedItemIndex != null && wieldedItemIndex == 1;
						if (flag3)
						{
							MissionWeapon attachedWeapon = NPC_instance.GetAttachedWeapon(0);
							NPC_instance.DeleteAttachedWeapon(0);
						}
						bool flag4 = NPC_instance.Equipment[0].CurrentUsageItem == null || NPC_instance.Equipment[1].CurrentUsageItem == null;
						if (!flag4)
						{
							bool flag5 = DualWieldWeaponSubModule.IsOneHandWieldWeapon(NPC_instance.Equipment[0]);
							bool flag6 = DualWieldWeaponSubModule.IsOneHandWieldWeapon(NPC_instance.Equipment[1]);
							bool flag7 = !flag5 || !flag6;
							if (!flag7)
							{
								bool flag8 = wieldedItemIndex == null || wieldedItemIndex == 1;
								if (flag8)
								{
									EquipmentIndex equipmentIndex = 1;
									bool flag9 = wieldedItemIndex == 1;
									if (flag9)
									{
										equipmentIndex = 0;
									}
									DualWieldWeaponSubModule.DisplayMessage("change 2h", 16711680U);
									MatrixFrame matrixFrame;
									matrixFrame..ctor(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f);
									MissionWeapon missionWeapon = NPC_instance.Equipment[equipmentIndex];
									Random random = new Random();
									DualWieldWeaponSubModule.DualWieldState dualState = random.Next() % 3 + DualWieldWeaponSubModule.DualWieldState.UseMainHand;
									DualWieldWeaponSubModule.SetMainItemUsageNPC(dualState, NPC_instance, wieldedItemIndex, equipmentIndex);
									NPC_instance.AttachWeaponToBone(missionWeapon, null, 20, ref matrixFrame);
									NPC_instance.RemoveEquippedWeapon(equipmentIndex);
								}
							}
						}
					}
				}
				else
				{
					bool flag10 = NPC_instance != Agent.Main && !NPC_instance.IsActive();
					if (flag10)
					{
					}
				}
			}
			catch (Exception ex)
			{
				DualWieldWeaponSubModule.DisplayMessage(ex.StackTrace.ToString(), 16711680U);
			}
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x000B4980 File Offset: 0x000B2B80
		public static void ResetDualWieldState()
		{
			DualWieldWeaponSubModule.dualWieldData.isDualWeaponSameClass = false;
			DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
			DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
			DualWieldWeaponSubModule.updateDualWieldStateUI();
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x000B49AC File Offset: 0x000B2BAC
		public static bool SetModelValue(string FieldName, string Value, object obj)
		{
			bool result;
			try
			{
				Type type = obj.GetType();
				object value = Convert.ChangeType(Value, type.GetProperty(FieldName).PropertyType);
				type.GetProperty(FieldName).SetValue(obj, value, null);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x000B4A00 File Offset: 0x000B2C00
		private static MissionWeapon CreateDualhandWeaponFromTemplateWeapon(MissionWeapon templateWeapon_offhand, MissionWeapon templateWeapon_mainhand, DualWieldWeaponSubModule.DualWieldState usehand)
		{
			ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>("mainhand_base");
			ItemModifier itemModifier = null;
			IAgentOriginBase origin = Agent.Main.Origin;
			MissionWeapon result;
			result..ctor(@object, itemModifier, (origin != null) ? origin.Banner : null);
			string physicsMaterial = result.CurrentUsageItem.PhysicsMaterial;
			DamageTypes swingDamageType = result.CurrentUsageItem.SwingDamageType;
			DamageTypes thrustDamageType = result.CurrentUsageItem.ThrustDamageType;
			Vec3 rotationSpeed = result.CurrentUsageItem.RotationSpeed;
			string text = result.CurrentUsageItem.ItemUsage;
			text = DualWieldWeaponSubModule.getWeaponItemUsage(templateWeapon_offhand, templateWeapon_mainhand, usehand);
			float num;
			int num2;
			float num3;
			float num4;
			int num5;
			int num6;
			int num7;
			int num8;
			switch (usehand)
			{
			default:
				num = templateWeapon_mainhand.Item.Weight;
				num2 = templateWeapon_mainhand.CurrentUsageItem.WeaponLength;
				num3 = templateWeapon_mainhand.CurrentUsageItem.SwingDamageFactor;
				num4 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamageFactor;
				num5 = templateWeapon_mainhand.CurrentUsageItem.SwingSpeed;
				num6 = templateWeapon_mainhand.CurrentUsageItem.ThrustSpeed;
				num7 = templateWeapon_mainhand.CurrentUsageItem.SwingDamage;
				num8 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamage;
				break;
			case DualWieldWeaponSubModule.DualWieldState.UseOffHand:
			{
				float num9 = 5f;
				num = templateWeapon_offhand.Item.Weight;
				num2 = templateWeapon_offhand.CurrentUsageItem.WeaponLength;
				num3 = templateWeapon_offhand.CurrentUsageItem.SwingDamageFactor * num9;
				num4 = templateWeapon_offhand.CurrentUsageItem.ThrustDamageFactor * num9;
				num5 = templateWeapon_offhand.CurrentUsageItem.SwingSpeed;
				num6 = templateWeapon_offhand.CurrentUsageItem.ThrustSpeed;
				num7 = templateWeapon_offhand.CurrentUsageItem.SwingDamage * (int)num9;
				num8 = templateWeapon_offhand.CurrentUsageItem.ThrustDamage * (int)num9;
				break;
			}
			case DualWieldWeaponSubModule.DualWieldState.UseAllHand:
				num = (templateWeapon_mainhand.Item.Weight + templateWeapon_offhand.Item.Weight) * 1f;
				num2 = Math.Max(templateWeapon_mainhand.CurrentUsageItem.WeaponLength, templateWeapon_offhand.CurrentUsageItem.WeaponLength);
				num3 = templateWeapon_mainhand.CurrentUsageItem.SwingDamageFactor + templateWeapon_offhand.CurrentUsageItem.SwingDamageFactor;
				num4 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamageFactor + templateWeapon_offhand.CurrentUsageItem.ThrustDamageFactor;
				num5 = (templateWeapon_mainhand.CurrentUsageItem.SwingSpeed + templateWeapon_offhand.CurrentUsageItem.SwingSpeed) / 2;
				num6 = (templateWeapon_mainhand.CurrentUsageItem.ThrustSpeed + templateWeapon_offhand.CurrentUsageItem.ThrustSpeed) / 2;
				num7 = templateWeapon_mainhand.CurrentUsageItem.SwingDamage + templateWeapon_offhand.CurrentUsageItem.SwingDamage;
				num8 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamage + templateWeapon_offhand.CurrentUsageItem.ThrustDamage;
				break;
			}
			DualWieldWeaponSubModule.SetModelValue("Weight", num.ToString(), result.Item);
			DualWieldWeaponSubModule.SetModelValue("WeaponLength", num2.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("PhysicsMaterial", physicsMaterial, result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingDamageType", swingDamageType.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingDamageFactor", num3.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingDamage", num7.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingSpeed", num5.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustDamageType", thrustDamageType.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustDamageFactor", num4.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustDamage", num8.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustSpeed", num6.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("RotationSpeed", rotationSpeed.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ItemUsage", text.ToString(), result.CurrentUsageItem);
			return result;
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x000B4DEC File Offset: 0x000B2FEC
		private static MissionWeapon CreateDualhandWeaponFromTemplateWeaponNPC(MissionWeapon templateWeapon_offhand, MissionWeapon templateWeapon_mainhand, DualWieldWeaponSubModule.DualWieldState usehand, Agent NPC)
		{
			ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>("mainhand_base_NPC");
			ItemModifier itemModifier = null;
			IAgentOriginBase origin = NPC.Origin;
			MissionWeapon result;
			result..ctor(@object, itemModifier, (origin != null) ? origin.Banner : null);
			string physicsMaterial = result.CurrentUsageItem.PhysicsMaterial;
			DamageTypes swingDamageType = result.CurrentUsageItem.SwingDamageType;
			DamageTypes thrustDamageType = result.CurrentUsageItem.ThrustDamageType;
			Vec3 rotationSpeed = result.CurrentUsageItem.RotationSpeed;
			string text = result.CurrentUsageItem.ItemUsage;
			text = DualWieldWeaponSubModule.getWeaponItemUsage(templateWeapon_offhand, templateWeapon_mainhand, usehand);
			float num;
			int num2;
			float num3;
			float num4;
			int num5;
			int num6;
			int num7;
			int num8;
			switch (usehand)
			{
			default:
				num = templateWeapon_mainhand.Item.Weight;
				num2 = templateWeapon_mainhand.CurrentUsageItem.WeaponLength;
				num3 = templateWeapon_mainhand.CurrentUsageItem.SwingDamageFactor;
				num4 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamageFactor;
				num5 = templateWeapon_mainhand.CurrentUsageItem.SwingSpeed;
				num6 = templateWeapon_mainhand.CurrentUsageItem.ThrustSpeed;
				num7 = templateWeapon_mainhand.CurrentUsageItem.SwingDamage;
				num8 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamage;
				break;
			case DualWieldWeaponSubModule.DualWieldState.UseOffHand:
			{
				float num9 = 5f;
				num = templateWeapon_offhand.Item.Weight;
				num2 = templateWeapon_offhand.CurrentUsageItem.WeaponLength;
				num3 = templateWeapon_offhand.CurrentUsageItem.SwingDamageFactor * num9;
				num4 = templateWeapon_offhand.CurrentUsageItem.ThrustDamageFactor * num9;
				num5 = templateWeapon_offhand.CurrentUsageItem.SwingSpeed;
				num6 = templateWeapon_offhand.CurrentUsageItem.ThrustSpeed;
				num7 = templateWeapon_offhand.CurrentUsageItem.SwingDamage * (int)num9;
				num8 = templateWeapon_offhand.CurrentUsageItem.ThrustDamage * (int)num9;
				break;
			}
			case DualWieldWeaponSubModule.DualWieldState.UseAllHand:
				num = (templateWeapon_mainhand.Item.Weight + templateWeapon_offhand.Item.Weight) * 1f;
				num2 = Math.Max(templateWeapon_mainhand.CurrentUsageItem.WeaponLength, templateWeapon_offhand.CurrentUsageItem.WeaponLength);
				num3 = templateWeapon_mainhand.CurrentUsageItem.SwingDamageFactor + templateWeapon_offhand.CurrentUsageItem.SwingDamageFactor;
				num4 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamageFactor + templateWeapon_offhand.CurrentUsageItem.ThrustDamageFactor;
				num5 = (templateWeapon_mainhand.CurrentUsageItem.SwingSpeed + templateWeapon_offhand.CurrentUsageItem.SwingSpeed) / 2;
				num6 = (templateWeapon_mainhand.CurrentUsageItem.ThrustSpeed + templateWeapon_offhand.CurrentUsageItem.ThrustSpeed) / 2;
				num7 = templateWeapon_mainhand.CurrentUsageItem.SwingDamage + templateWeapon_offhand.CurrentUsageItem.SwingDamage;
				num8 = templateWeapon_mainhand.CurrentUsageItem.ThrustDamage + templateWeapon_offhand.CurrentUsageItem.ThrustDamage;
				break;
			}
			DualWieldWeaponSubModule.SetModelValue("Weight", num.ToString(), result.Item);
			DualWieldWeaponSubModule.SetModelValue("WeaponLength", num2.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("PhysicsMaterial", physicsMaterial, result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingDamageType", swingDamageType.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingDamageFactor", num3.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingDamage", num7.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("SwingSpeed", num5.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustDamageType", thrustDamageType.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustDamageFactor", num4.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustDamage", num8.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ThrustSpeed", num6.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("RotationSpeed", rotationSpeed.ToString(), result.CurrentUsageItem);
			DualWieldWeaponSubModule.SetModelValue("ItemUsage", text.ToString(), result.CurrentUsageItem);
			return result;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x000B51D4 File Offset: 0x000B33D4
		public static void PickupWeapon(Agent agnet, SpawnedItemEntity spawnedItemEntity)
		{
			bool flag = DualWieldWeaponSubModule.dualWieldData.wieldState > DualWieldWeaponSubModule.DualWieldState.NoDualWield;
			if (flag)
			{
				EquipmentIndex wieldedItemIndex = agnet.GetWieldedItemIndex(0);
				MissionWeapon weaponCopy = spawnedItemEntity.WeaponCopy;
				bool flag2 = DualWieldWeaponSubModule.IsOneHandWieldWeapon(weaponCopy);
				bool flag3 = flag2;
				if (flag3)
				{
					agnet.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex);
					agnet.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.mainWeapon);
					DualWieldWeaponSubModule.dualWieldData.mainWeapon = weaponCopy;
					DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.UseMainHand;
					DualWieldWeaponSubModule.dualWieldData.IsDualWeaponUpdate = true;
				}
				else
				{
					agnet.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex);
					agnet.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.offWeapon);
					agnet.DeleteAttachedWeapon(DualWieldWeaponSubModule.dualWieldData.offhandWeapenAttachIndex);
					DualWieldWeaponSubModule.dualWieldData.wieldState = DualWieldWeaponSubModule.DualWieldState.NoDualWield;
					DualWieldWeaponSubModule.dualWieldData.offhandWeaponSoltIndex = -1;
					agnet.RemoveEquippedWeapon(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex);
					agnet.EquipWeaponWithNewEntity(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, ref DualWieldWeaponSubModule.dualWieldData.mainWeapon);
					WeaponClass weaponClass = weaponCopy.CurrentUsageItem.WeaponClass;
					bool flag4 = weaponClass == 25 || weaponClass == 24;
					if (flag4)
					{
						agnet.TryToWieldWeaponInSlot(DualWieldWeaponSubModule.dualWieldData.mainhandWeaponSoltIndex, 1, false);
					}
				}
			}
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x000B5324 File Offset: 0x000B3524
		public static string getWeaponItemUsage(MissionWeapon templateWeapon_offhand, MissionWeapon templateWeapon_mainhand, DualWieldWeaponSubModule.DualWieldState usehand)
		{
			WeaponClass weaponClass = 4;
			WeaponClass weaponClass2 = 4;
			for (int i = 0; i < templateWeapon_mainhand.Item.Weapons.Count; i++)
			{
				bool flag = templateWeapon_mainhand.Item.Weapons[i].WeaponClass == 4 || templateWeapon_mainhand.Item.Weapons[i].WeaponClass == 2 || templateWeapon_mainhand.Item.Weapons[i].WeaponClass == 9 || templateWeapon_mainhand.Item.Weapons[i].WeaponClass == 1 || templateWeapon_mainhand.Item.Weapons[i].WeaponClass == 6;
				if (flag)
				{
					weaponClass = templateWeapon_mainhand.Item.Weapons[i].WeaponClass;
					break;
				}
			}
			for (int j = 0; j < templateWeapon_offhand.Item.Weapons.Count; j++)
			{
				bool flag2 = templateWeapon_offhand.Item.Weapons[j].WeaponClass == 4 || templateWeapon_offhand.Item.Weapons[j].WeaponClass == 2 || templateWeapon_offhand.Item.Weapons[j].WeaponClass == 9 || templateWeapon_offhand.Item.Weapons[j].WeaponClass == 1 || templateWeapon_offhand.Item.Weapons[j].WeaponClass == 6;
				if (flag2)
				{
					weaponClass2 = templateWeapon_offhand.Item.Weapons[j].WeaponClass;
					break;
				}
			}
			string result;
			switch (usehand)
			{
			default:
				switch (weaponClass)
				{
				case 1:
				case 2:
				case 6:
					result = "onehanded_shield_swing_thrust_mainhand";
					break;
				default:
					result = "onehanded_shield_swing_mainhand";
					break;
				case 9:
					result = "onehanded_polearm_block_shield_thrust_mainhand";
					break;
				}
				break;
			case DualWieldWeaponSubModule.DualWieldState.UseOffHand:
				switch (weaponClass2)
				{
				case 1:
				case 2:
				case 6:
					result = "onehanded_shield_swing_thrust_offhand";
					break;
				default:
					result = "onehanded_shield_swing_offhand";
					break;
				case 9:
					result = "onehanded_polearm_block_shield_thrust_offhand";
					break;
				}
				break;
			case DualWieldWeaponSubModule.DualWieldState.UseAllHand:
				switch (weaponClass)
				{
				case 1:
				case 2:
				case 6:
					result = "onehanded_shield_swing_thrust_allhand";
					break;
				default:
					result = "onehanded_shield_swing_allhand";
					break;
				case 9:
					result = "onehanded_polearm_block_shield_thrust_allhand";
					break;
				}
				break;
			}
			return result;
		}

		// Token: 0x040008AF RID: 2223
		private static DualWieldWeaponSubModule.MyScreen _myScreen;

		// Token: 0x040008B0 RID: 2224
		public static bool IsInverseKineHand = false;

		// Token: 0x040008B1 RID: 2225
		public static EquipmentIndex pickWeaponSoltIndex = -1;

		// Token: 0x040008B2 RID: 2226
		public static DualWieldWeaponSubModule.DualWieldData dualWieldData;

		// Token: 0x040008B3 RID: 2227
		public static bool IsBusyDeal;

		// Token: 0x040008B4 RID: 2228
		private static Random rand = new Random();

		// Token: 0x020003C3 RID: 963
		public static class ModuleColors
		{
			// Token: 0x04000D9B RID: 3483
			public static readonly uint modMainColor = 14906114U;

			// Token: 0x04000D9C RID: 3484
			public static readonly uint green = 4282569842U;

			// Token: 0x04000D9D RID: 3485
			public static readonly uint red = 12517376U;

			// Token: 0x04000D9E RID: 3486
			public static readonly uint grey = 14606046U;

			// Token: 0x04000D9F RID: 3487
			public static readonly uint yellow = 15120402U;
		}

		// Token: 0x020003C4 RID: 964
		public class MyScreen : GlobalLayer
		{
			// Token: 0x06001A15 RID: 6677 RVA: 0x000D2D64 File Offset: 0x000D0F64
			public MyScreen(string uiName)
			{
				this._gauntletLayer = new GauntletLayer(2, "GauntletLayer", false);
				base.Layer = this._gauntletLayer;
				this._gauntletMovie = this._gauntletLayer.LoadMovie(uiName, null);
			}

			// Token: 0x06001A16 RID: 6678 RVA: 0x000D2DA0 File Offset: 0x000D0FA0
			public void OnFinalize()
			{
				this._gauntletMovie = null;
				this._gauntletLayer = null;
			}

			// Token: 0x04000DA0 RID: 3488
			private GauntletLayer _gauntletLayer;

			// Token: 0x04000DA1 RID: 3489
			private IGauntletMovie _gauntletMovie;
		}

		// Token: 0x020003C5 RID: 965
		public enum DualWieldState
		{
			// Token: 0x04000DA3 RID: 3491
			NoDualWield,
			// Token: 0x04000DA4 RID: 3492
			UseMainHand,
			// Token: 0x04000DA5 RID: 3493
			UseOffHand,
			// Token: 0x04000DA6 RID: 3494
			UseAllHand
		}

		// Token: 0x020003C6 RID: 966
		public struct DualWieldData
		{
			// Token: 0x04000DA7 RID: 3495
			public DualWieldWeaponSubModule.DualWieldState wieldState;

			// Token: 0x04000DA8 RID: 3496
			public EquipmentIndex mainhandWeaponSoltIndex;

			// Token: 0x04000DA9 RID: 3497
			public EquipmentIndex offhandWeaponSoltIndex;

			// Token: 0x04000DAA RID: 3498
			public bool isDualWeaponSameClass;

			// Token: 0x04000DAB RID: 3499
			public bool IsDualWeaponUpdate;

			// Token: 0x04000DAC RID: 3500
			public MissionWeapon mainWeapon;

			// Token: 0x04000DAD RID: 3501
			public MissionWeapon offWeapon;

			// Token: 0x04000DAE RID: 3502
			public int offhandWeapenAttachIndex;
		}
	}
}
