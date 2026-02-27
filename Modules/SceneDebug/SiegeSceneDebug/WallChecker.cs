using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.SceneDebug.SiegeSceneDebug
{
	// Token: 0x020000D3 RID: 211
	public class WallChecker
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x0004535D File Offset: 0x0004355D
		public WallChecker()
		{
			Mission.Current.Scene.GetAllEntitiesWithScriptComponent<WallSegment>(ref this._wallEntities);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00045380 File Offset: 0x00043580
		public string GetWallCheckResult()
		{
			WallCheckerCheckResult checkResult = this.CheckWall(WallCheckerSide.Left);
			WallCheckerCheckResult checkResult2 = this.CheckWall(WallCheckerSide.Middle);
			WallCheckerCheckResult checkResult3 = this.CheckWall(WallCheckerSide.Right);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("========== 城墙检查 ==========");
			stringBuilder.AppendLine("左城墙");
			stringBuilder.AppendLine(this.GetResultString(checkResult));
			bool flag = this.ExistWall(WallCheckerSide.Middle);
			if (flag)
			{
				stringBuilder.AppendLine("中城墙");
				stringBuilder.AppendLine(this.GetResultString(checkResult2));
			}
			stringBuilder.AppendLine("右城墙");
			stringBuilder.AppendLine(this.GetResultString(checkResult3));
			return stringBuilder.ToString();
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00045424 File Offset: 0x00043624
		private string GetResultString(WallCheckerCheckResult checkResult)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = checkResult == WallCheckerCheckResult.Success;
			if (flag)
			{
				stringBuilder.AppendLine("结果：通过");
			}
			else
			{
				stringBuilder.AppendLine("结果：存在错误");
				bool flag2 = checkResult.HasFlag(WallCheckerCheckResult.Error_Wall_Missing);
				if (flag2)
				{
					stringBuilder.AppendLine("！未找到城墙父物体，解决方案：");
					stringBuilder.AppendLine("！- 解决办法");
					stringBuilder.AppendLine("！- 1. 检查城墙是否存在");
					stringBuilder.AppendLine("！- 2. 检查父物体是否拥有 WallSegment 脚本");
					stringBuilder.AppendLine("！- 3. 检查 WallSegment 脚本是否设置 Side，（填写：left 左，middle 中，right 右）");
				}
				bool flag3 = checkResult.HasFlag(WallCheckerCheckResult.Error_ProperGroundOutsideNavmeshID_NotSet);
				if (flag3)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_properGroundOutsideNavmeshID");
				}
				bool flag4 = checkResult.HasFlag(WallCheckerCheckResult.Error_ProperGroundInsideNavmeshID_NotSet);
				if (flag4)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_properGroundInsideNavmeshID");
				}
				bool flag5 = checkResult.HasFlag(WallCheckerCheckResult.Error_UnderDebrisOutsideNavmeshID_NotSet);
				if (flag5)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_underDebrisOutsideNavmeshID");
				}
				bool flag6 = checkResult.HasFlag(WallCheckerCheckResult.Error_UnderDebrisInsideNavmeshID_NotSet);
				if (flag6)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_underDebrisInsideNavmeshID");
				}
				bool flag7 = checkResult.HasFlag(WallCheckerCheckResult.Error_OverDebrisOutsideNavmeshID_NotSet);
				if (flag7)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_overDebrisOutsideNavmeshID");
				}
				bool flag8 = checkResult.HasFlag(WallCheckerCheckResult.Error_OverDebrisInsideNavmeshID_NotSet);
				if (flag8)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_overDebrisInsideNavmeshID");
				}
				bool flag9 = checkResult.HasFlag(WallCheckerCheckResult.Error_UnderDebrisGenericNavmeshID_NotSet);
				if (flag9)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_underDebrisGenericNavmeshID");
				}
				bool flag10 = checkResult.HasFlag(WallCheckerCheckResult.Error_OverDebrisGenericNavmeshID_NotSet);
				if (flag10)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_overDebrisGenericNavmeshID");
				}
				bool flag11 = checkResult.HasFlag(WallCheckerCheckResult.Error_OnSolidWallGenericNavmeshID_NotSet);
				if (flag11)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未设置：_onSolidWallGenericNavmeshID");
				}
				bool flag12 = checkResult.HasFlag(WallCheckerCheckResult.Error_ProperGroundOutsideNavmeshID_Missing);
				if (flag12)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_properGroundOutsideNavmeshID");
				}
				bool flag13 = checkResult.HasFlag(WallCheckerCheckResult.Error_ProperGroundInsideNavmeshID_Missing);
				if (flag13)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_properGroundInsideNavmeshID");
				}
				bool flag14 = checkResult.HasFlag(WallCheckerCheckResult.Error_UnderDebrisOutsideNavmeshID_Missing);
				if (flag14)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_underDebrisOutsideNavmeshID");
				}
				bool flag15 = checkResult.HasFlag(WallCheckerCheckResult.Error_UnderDebrisInsideNavmeshID_Missing);
				if (flag15)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_underDebrisInsideNavmeshID");
				}
				bool flag16 = checkResult.HasFlag(WallCheckerCheckResult.Error_OverDebrisOutsideNavmeshID_Missing);
				if (flag16)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_overDebrisOutsideNavmeshID");
				}
				bool flag17 = checkResult.HasFlag(WallCheckerCheckResult.Error_OverDebrisInsideNavmeshID_Missing);
				if (flag17)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_overDebrisInsideNavmeshID");
				}
				bool flag18 = checkResult.HasFlag(WallCheckerCheckResult.Error_UnderDebrisGenericNavmeshID_Missing);
				if (flag18)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_underDebrisGenericNavmeshID");
				}
				bool flag19 = checkResult.HasFlag(WallCheckerCheckResult.Error_OverDebrisGenericNavmeshID_Missing);
				if (flag19)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_overDebrisGenericNavmeshID");
				}
				bool flag20 = checkResult.HasFlag(WallCheckerCheckResult.Error_OnSolidWallGenericNavmeshID_Missing);
				if (flag20)
				{
					stringBuilder.AppendLine("！坍塌寻路网格未创建：_onSolidWallGenericNavmeshID");
				}
				bool flag21 = checkResult.HasFlag(WallCheckerCheckResult.Error_SolidWall_Missing);
				if (flag21)
				{
					stringBuilder.AppendLine("！城墙子物体中找不到未坍塌城墙");
					stringBuilder.AppendLine("！- 解决办法");
					stringBuilder.AppendLine("！- 1. 检查未坍塌城墙是否存在");
					stringBuilder.AppendLine("！- 2. 检查未坍塌城墙是否拥有 solid_child 标签");
				}
				bool flag22 = checkResult.HasFlag(WallCheckerCheckResult.Error_SolidWall_Script_Missing);
				if (flag22)
				{
					stringBuilder.AppendLine("！未坍塌城墙没有 WallSegment 脚本，请添加对应脚本并且参数保持默认");
				}
				bool flag23 = checkResult.HasFlag(WallCheckerCheckResult.Error_SolidWall_MiddlePos_Missing);
				if (flag23)
				{
					stringBuilder.AppendLine("！未坍塌城墙子物体中找不到拥有 middle_pos 标签的物体");
				}
				bool flag24 = checkResult.HasFlag(WallCheckerCheckResult.Error_SolidWall_MiddlePos_TacticalPosition_Missing);
				if (flag24)
				{
					stringBuilder.AppendLine("！未坍塌城墙拥有 middle_pos 标签的物体未包含 TacticalPosition 脚本");
				}
				bool flag25 = checkResult.HasFlag(WallCheckerCheckResult.Error_SolidWall_WaitPos_Missing);
				if (flag25)
				{
					stringBuilder.AppendLine("！未坍塌城墙子物体中找不到拥有 wait_pos 标签的物体");
				}
				bool flag26 = checkResult.HasFlag(WallCheckerCheckResult.Error_SolidWall_WaitPos_TacticalPosition_Missing);
				if (flag26)
				{
					stringBuilder.AppendLine("！未坍塌城墙拥有 wait_pos 标签的物体未包含 TacticalPosition 脚本");
				}
				bool flag27 = checkResult.HasFlag(WallCheckerCheckResult.Error_BrokenWall_Missing);
				if (flag27)
				{
					stringBuilder.AppendLine("！城墙子物体中找不到已坍塌城墙");
					stringBuilder.AppendLine("！- 解决办法");
					stringBuilder.AppendLine("！- 1. 检查已坍塌城墙是否存在");
					stringBuilder.AppendLine("！- 2. 检查已坍塌城墙是否拥有 broken_child 标签");
				}
				bool flag28 = checkResult.HasFlag(WallCheckerCheckResult.Error_BrokenWall_Script_Missing);
				if (flag28)
				{
					stringBuilder.AppendLine("！已坍塌城墙没有 WallSegment 脚本，请添加对应脚本并且参数保持默认");
				}
				bool flag29 = checkResult.HasFlag(WallCheckerCheckResult.Error_BrokenWall_MiddlePos_Missing);
				if (flag29)
				{
					stringBuilder.AppendLine("！已坍塌城墙子物体中找不到拥有 middle_pos 标签的物体");
				}
				bool flag30 = checkResult.HasFlag(WallCheckerCheckResult.Error_BrokenWall_MiddlePos_TacticalPosition_Missing);
				if (flag30)
				{
					stringBuilder.AppendLine("！已坍塌城墙拥有 middle_pos 标签的物体未包含 TacticalPosition 脚本");
				}
				bool flag31 = checkResult.HasFlag(WallCheckerCheckResult.Error_BrokenWall_WaitPos_Missing);
				if (flag31)
				{
					stringBuilder.AppendLine("！已坍塌城墙子物体中找不到拥有 wait_pos 标签的物体");
				}
				bool flag32 = checkResult.HasFlag(WallCheckerCheckResult.Error_BrokenWall_WaitPos_TacticalPosition_Missing);
				if (flag32)
				{
					stringBuilder.AppendLine("！已坍塌城墙拥有 wait_pos 标签的物体未包含 TacticalPosition 脚本");
				}
				bool flag33 = checkResult.HasFlag(WallCheckerCheckResult.Error_BrokenWall_MiddlePos_AttackerWaitPos_Missing);
				if (flag33)
				{
					stringBuilder.AppendLine("！已坍塌城墙子物体中找不到拥有 attacker_wait_pos 标签的物体");
				}
				bool flag34 = checkResult.HasFlag(WallCheckerCheckResult.Error_Wall_Missing);
				if (flag34)
				{
					stringBuilder.AppendLine("！已坍塌城墙拥有 attacker_wait_pos 标签的物体未包含 TacticalPosition 脚本");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00045A10 File Offset: 0x00043C10
		private GameEntity GetWall(WallCheckerSide side)
		{
			GameEntity result;
			switch (side)
			{
			case WallCheckerSide.Left:
				result = this._wallEntities.FirstOrDefault(delegate(GameEntity x)
				{
					WallSegment firstScriptOfType = x.GetFirstScriptOfType<WallSegment>();
					return ((firstScriptOfType != null) ? firstScriptOfType.SideTag : null) == "left";
				});
				break;
			case WallCheckerSide.Middle:
				result = this._wallEntities.FirstOrDefault(delegate(GameEntity x)
				{
					WallSegment firstScriptOfType = x.GetFirstScriptOfType<WallSegment>();
					return ((firstScriptOfType != null) ? firstScriptOfType.SideTag : null) == "middle";
				});
				break;
			case WallCheckerSide.Right:
				result = this._wallEntities.FirstOrDefault(delegate(GameEntity x)
				{
					WallSegment firstScriptOfType = x.GetFirstScriptOfType<WallSegment>();
					return ((firstScriptOfType != null) ? firstScriptOfType.SideTag : null) == "right";
				});
				break;
			default:
				result = null;
				break;
			}
			return result;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00045AC8 File Offset: 0x00043CC8
		private bool ExistWall(WallCheckerSide side)
		{
			return this.GetWall(side) != null;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00045AE8 File Offset: 0x00043CE8
		private WallCheckerCheckResult CheckWall(WallCheckerSide side)
		{
			GameEntity wall = this.GetWall(side);
			bool flag = wall == null;
			WallCheckerCheckResult result;
			if (flag)
			{
				result = WallCheckerCheckResult.Error_Wall_Missing;
			}
			else
			{
				WallCheckerCheckResult wallCheckerCheckResult = WallCheckerCheckResult.Success;
				WallSegment firstScriptOfType = wall.GetFirstScriptOfType<WallSegment>();
				int value = Traverse.Create(firstScriptOfType).Field("_properGroundOutsideNavmeshID").GetValue<int>();
				int value2 = Traverse.Create(firstScriptOfType).Field("_properGroundInsideNavmeshID").GetValue<int>();
				int value3 = Traverse.Create(firstScriptOfType).Field("_underDebrisOutsideNavmeshID").GetValue<int>();
				int value4 = Traverse.Create(firstScriptOfType).Field("_underDebrisInsideNavmeshID").GetValue<int>();
				int value5 = Traverse.Create(firstScriptOfType).Field("_overDebrisOutsideNavmeshID").GetValue<int>();
				int value6 = Traverse.Create(firstScriptOfType).Field("_overDebrisInsideNavmeshID").GetValue<int>();
				int value7 = Traverse.Create(firstScriptOfType).Field("_underDebrisGenericNavmeshID").GetValue<int>();
				int value8 = Traverse.Create(firstScriptOfType).Field("_overDebrisGenericNavmeshID").GetValue<int>();
				int value9 = Traverse.Create(firstScriptOfType).Field("_onSolidWallGenericNavmeshID").GetValue<int>();
				this.CheckNavmeshId(value, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_ProperGroundOutsideNavmeshID_NotSet, WallCheckerCheckResult.Error_ProperGroundOutsideNavmeshID_Missing);
				this.CheckNavmeshId(value2, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_ProperGroundInsideNavmeshID_NotSet, WallCheckerCheckResult.Error_ProperGroundInsideNavmeshID_Missing);
				this.CheckNavmeshId(value3, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_UnderDebrisOutsideNavmeshID_NotSet, WallCheckerCheckResult.Error_UnderDebrisOutsideNavmeshID_Missing);
				this.CheckNavmeshId(value4, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_UnderDebrisInsideNavmeshID_NotSet, WallCheckerCheckResult.Error_UnderDebrisInsideNavmeshID_Missing);
				this.CheckNavmeshId(value5, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_OverDebrisOutsideNavmeshID_NotSet, WallCheckerCheckResult.Error_OverDebrisOutsideNavmeshID_Missing);
				this.CheckNavmeshId(value6, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_OverDebrisInsideNavmeshID_NotSet, WallCheckerCheckResult.Error_OverDebrisInsideNavmeshID_Missing);
				this.CheckNavmeshId(value7, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_UnderDebrisGenericNavmeshID_NotSet, WallCheckerCheckResult.Error_UnderDebrisGenericNavmeshID_Missing);
				this.CheckNavmeshId(value8, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_OverDebrisGenericNavmeshID_NotSet, WallCheckerCheckResult.Error_OverDebrisGenericNavmeshID_Missing);
				this.CheckNavmeshId(value9, ref wallCheckerCheckResult, WallCheckerCheckResult.Error_OnSolidWallGenericNavmeshID_NotSet, WallCheckerCheckResult.Error_OnSolidWallGenericNavmeshID_Missing);
				GameEntity gameEntity = wall.GetChildren().FirstOrDefault((GameEntity x) => x.HasTag("solid_child"));
				GameEntity gameEntity2 = wall.GetChildren().FirstOrDefault((GameEntity x) => x.HasTag("broken_child"));
				bool flag2 = gameEntity == null;
				if (flag2)
				{
					wallCheckerCheckResult |= WallCheckerCheckResult.Error_SolidWall_Missing;
				}
				else
				{
					bool flag3 = gameEntity.GetScriptComponents<WallSegment>().Count<WallSegment>() == 0;
					if (flag3)
					{
						wallCheckerCheckResult |= WallCheckerCheckResult.Error_SolidWall_Script_Missing;
					}
					this.CheckWallPos(gameEntity, "middle_pos", ref wallCheckerCheckResult, WallCheckerCheckResult.Error_SolidWall_MiddlePos_Missing, WallCheckerCheckResult.Error_SolidWall_MiddlePos_TacticalPosition_Missing);
					this.CheckWallPos(gameEntity, "wait_pos", ref wallCheckerCheckResult, WallCheckerCheckResult.Error_SolidWall_WaitPos_Missing, WallCheckerCheckResult.Error_SolidWall_WaitPos_TacticalPosition_Missing);
				}
				bool flag4 = gameEntity2 == null;
				if (flag4)
				{
					wallCheckerCheckResult |= WallCheckerCheckResult.Error_BrokenWall_Missing;
				}
				else
				{
					bool flag5 = gameEntity.GetScriptComponents<WallSegment>().Count<WallSegment>() == 0;
					if (flag5)
					{
						wallCheckerCheckResult |= WallCheckerCheckResult.Error_BrokenWall_Script_Missing;
					}
					this.CheckWallPos(gameEntity2, "middle_pos", ref wallCheckerCheckResult, WallCheckerCheckResult.Error_BrokenWall_MiddlePos_Missing, WallCheckerCheckResult.Error_BrokenWall_MiddlePos_TacticalPosition_Missing);
					this.CheckWallPos(gameEntity2, "wait_pos", ref wallCheckerCheckResult, WallCheckerCheckResult.Error_BrokenWall_WaitPos_Missing, WallCheckerCheckResult.Error_BrokenWall_WaitPos_TacticalPosition_Missing);
					this.CheckWallPos(gameEntity2, "attacker_wait_pos", ref wallCheckerCheckResult, WallCheckerCheckResult.Error_BrokenWall_MiddlePos_AttackerWaitPos_Missing, WallCheckerCheckResult.Error_Wall_Missing);
				}
				result = WallCheckerCheckResult.Success;
			}
			return result;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00045DE8 File Offset: 0x00043FE8
		private void CheckNavmeshId(int navmeshId, ref WallCheckerCheckResult result, WallCheckerCheckResult NotSetFlag, WallCheckerCheckResult MissingNavmeshFlag)
		{
			bool flag = navmeshId == -1;
			if (flag)
			{
				result |= NotSetFlag;
			}
			else
			{
				bool flag2 = !Mission.Current.Scene.IsAnyFaceWithId(navmeshId);
				if (flag2)
				{
					result |= MissingNavmeshFlag;
				}
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00045E28 File Offset: 0x00044028
		private void CheckWallPos(GameEntity wallEntity, string tag, ref WallCheckerCheckResult result, WallCheckerCheckResult missingWallFlag, WallCheckerCheckResult missingTacticalPositionFlag)
		{
			GameEntity gameEntity = MBExtensions.CollectChildrenEntitiesWithTag(wallEntity, tag).FirstOrDefault<GameEntity>();
			bool flag = gameEntity == null;
			if (flag)
			{
				result |= missingWallFlag;
			}
			else
			{
				bool flag2 = gameEntity.GetFirstScriptOfType<TacticalPosition>() == null;
				if (flag2)
				{
					result |= missingTacticalPositionFlag;
				}
			}
		}

		// Token: 0x0400025D RID: 605
		private List<GameEntity> _wallEntities;
	}
}
