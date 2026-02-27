using System;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.TournamentGames;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200003C RID: 60
	[HarmonyPatch(typeof(FightTournamentGame), "OpenMission")]
	public class TournamentOpenMission_SafetyPatch
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00010698 File Offset: 0x0000E898
		private static bool Prefix(Settlement settlement, bool isPlayerParticipating)
		{
			bool result;
			try
			{
				bool flag = settlement == null;
				if (flag)
				{
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Error("[比武大会] Settlement 为 null,无法打开比武任务");
					}
					result = false;
				}
				else
				{
					bool flag2 = LocationComplex.Current == null;
					if (flag2)
					{
						ILogger instance2 = TKLog.Instance;
						if (instance2 != null)
						{
							instance2.Error("[比武大会] LocationComplex.Current 为 null | " + string.Format("定居点: {0} | ", settlement.Name) + string.Format("玩家参与: {0}", isPlayerParticipating));
						}
						bool flag3 = Settlement.CurrentSettlement != settlement;
						if (flag3)
						{
							ILogger instance3 = TKLog.Instance;
							if (instance3 != null)
							{
								instance3.Warning(string.Format("[比武大会] 玩家不在目标定居点内,尝试进入定居点: {0}", settlement.Name));
							}
							result = false;
						}
						else
						{
							result = false;
						}
					}
					else
					{
						int num = settlement.IsTown ? settlement.Town.GetWallLevel() : 1;
						string text = "arena";
						try
						{
							string scene = LocationComplex.Current.GetScene(text, num);
							bool flag4 = string.IsNullOrEmpty(scene);
							if (flag4)
							{
								ILogger instance4 = TKLog.Instance;
								if (instance4 != null)
								{
									instance4.Error(string.Concat(new string[]
									{
										"[比武大会] 无法获取竞技场场景 | ",
										string.Format("定居点: {0} | ", settlement.Name),
										"场景名: ",
										text,
										" | ",
										string.Format("升级等级: {0}", num)
									}));
								}
								return false;
							}
						}
						catch (Exception ex)
						{
							ILogger instance5 = TKLog.Instance;
							if (instance5 != null)
							{
								instance5.Error("[比武大会] 获取竞技场场景时异常 | " + string.Format("定居点: {0} | ", settlement.Name) + "异常: " + ex.Message);
							}
							return false;
						}
						bool flag5 = settlement.Culture == null;
						if (flag5)
						{
							ILogger instance6 = TKLog.Instance;
							if (instance6 != null)
							{
								instance6.Error("[比武大会] Settlement.Culture 为 null | " + string.Format("定居点: {0}", settlement.Name));
							}
							result = false;
						}
						else
						{
							ILogger instance7 = TKLog.Instance;
							if (instance7 != null)
							{
								instance7.Debug("[比武大会] 安全检查通过,打开比武任务 | " + string.Format("定居点: {0} | ", settlement.Name) + string.Format("玩家参与: {0}", isPlayerParticipating));
							}
							result = true;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ILogger instance8 = TKLog.Instance;
				if (instance8 != null)
				{
					instance8.Error(string.Concat(new string[]
					{
						"[比武大会] 安全检查异常 | ",
						string.Format("定居点: {0} | ", (settlement != null) ? settlement.Name : null),
						"异常: ",
						ex2.Message,
						"\n堆栈: ",
						ex2.StackTrace
					}));
				}
				result = false;
			}
			return result;
		}
	}
}
