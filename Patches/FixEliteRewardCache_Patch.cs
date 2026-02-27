using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000024 RID: 36
	[HarmonyPatch(typeof(FightTournamentGame), "CachePossibleEliteRewardItems")]
	public class FixEliteRewardCache_Patch
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
		static FixEliteRewardCache_Patch()
		{
			bool flag = FixEliteRewardCache_Patch.EliteRewardCacheField == null;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Error("[竞技场奖品缓存] 无法找到 _possibleEliteRewardItemObjectsCache 字段");
				}
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000E930 File Offset: 0x0000CB30
		private static bool Prefix(FightTournamentGame __instance)
		{
			try
			{
				bool flag = FixEliteRewardCache_Patch.EliteRewardCacheField != null;
				if (flag)
				{
					MBList<ItemObject> mblist = FixEliteRewardCache_Patch.EliteRewardCacheField.GetValue(__instance) as MBList<ItemObject>;
					bool flag2 = mblist == null;
					if (flag2)
					{
						mblist = new MBList<ItemObject>();
						FixEliteRewardCache_Patch.EliteRewardCacheField.SetValue(__instance, mblist);
					}
					else
					{
						mblist.Clear();
					}
					HashSet<string> hashSet = new HashSet<string>();
					foreach (KeyValuePair<int, List<string>> keyValuePair in CustomTournamentPrize_Patch.CustomPrizesByLordCount)
					{
						foreach (string item in keyValuePair.Value)
						{
							hashSet.Add(item);
						}
					}
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Debug(string.Format("[竞技场奖品缓存] 开始填充缓存,共 {0} 个物品ID", hashSet.Count));
					}
					int num = 0;
					int num2 = 0;
					using (HashSet<string>.Enumerator enumerator3 = hashSet.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							string prizeId = enumerator3.Current;
							ItemObject itemObject = Items.All.FirstOrDefault((ItemObject i) => i.StringId == prizeId);
							bool flag3 = itemObject != null;
							if (flag3)
							{
								mblist.Add(itemObject);
								num++;
								ILogger instance2 = TKLog.Instance;
								if (instance2 != null)
								{
									instance2.Debug(string.Format("[竞技场奖品缓存] 添加物品: {0} (ID={1}, Value={2})", itemObject.Name, prizeId, itemObject.Value));
								}
							}
							else
							{
								num2++;
								ILogger instance3 = TKLog.Instance;
								if (instance3 != null)
								{
									instance3.Warning("[竞技场奖品缓存] 未找到物品: " + prizeId);
								}
							}
						}
					}
					bool flag4 = mblist.Count > 0;
					if (flag4)
					{
						mblist.Sort((ItemObject x, ItemObject y) => x.Value.CompareTo(y.Value));
						ILogger instance4 = TKLog.Instance;
						if (instance4 != null)
						{
							instance4.Debug("[竞技场奖品缓存] 缓存填充完成 | " + string.Format("成功: {0}, 失败: {1}, ", num, num2) + string.Format("价值范围: {0} - {1}", mblist[0].Value, mblist[mblist.Count - 1].Value));
						}
					}
					else
					{
						ILogger instance5 = TKLog.Instance;
						if (instance5 != null)
						{
							instance5.Warning("[竞技场奖品缓存] 缓存为空,所有物品ID都无效");
						}
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				ILogger instance6 = TKLog.Instance;
				if (instance6 != null)
				{
					instance6.Error("[竞技场奖品缓存] 异常: " + ex.Message + "\n堆栈: " + ex.StackTrace);
				}
				return false;
			}
			return false;
		}

		// Token: 0x04000092 RID: 146
		private static readonly FieldInfo EliteRewardCacheField = typeof(FightTournamentGame).GetField("_possibleEliteRewardItemObjectsCache", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
