using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x02000008 RID: 8
	public static class GameObjectUtils
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00003638 File Offset: 0x00001838
		public static void FilterCharacterObjects()
		{
			GameObjectUtils.ExecuteFilterProcess<CharacterObject>("兵种", delegate
			{
				MBObjectManager instance = MBObjectManager.Instance;
				return (instance != null) ? instance.GetObjectTypeList<CharacterObject>() : null;
			}, new Func<CharacterObject, bool>(TroopItemBlockUtils.ShouldBlockTroop), delegate(CharacterObject obj)
			{
				MBObjectManager.Instance.UnregisterObject(obj);
			});
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000369C File Offset: 0x0000189C
		public static void FilterItems()
		{
			GameObjectUtils.ExecuteFilterProcess<ItemObject>("装备", delegate
			{
				Game game = Game.Current;
				IEnumerable<ItemObject> result;
				if (game == null)
				{
					result = null;
				}
				else
				{
					MBObjectManager objectManager = game.ObjectManager;
					result = ((objectManager != null) ? objectManager.GetObjectTypeList<ItemObject>() : null);
				}
				return result;
			}, new Func<ItemObject, bool>(TroopItemBlockUtils.ShouldBlockItem), delegate(ItemObject obj)
			{
				MBObjectManager.Instance.UnregisterObject(obj);
			});
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003700 File Offset: 0x00001900
		private static bool IsObjectRegistered<T>(T obj) where T : MBObjectBase
		{
			bool flag = obj == null || string.IsNullOrWhiteSpace(obj.StringId) || MBObjectManager.Instance == null;
			return !flag && MBObjectManager.Instance.ContainsObject<T>(obj.StringId);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003754 File Offset: 0x00001954
		private static void ExecuteFilterProcess<T>(string objectType, Func<IEnumerable<T>> getAllObjectsFunc, Func<T, bool> shouldBlockFunc, Action<T> unregisterObjectFunc) where T : MBObjectBase
		{
			try
			{
				bool flag = MBObjectManager.Instance == null;
				if (flag)
				{
					TKLog.Instance.Debug("[ThreeKingdoms.GameObjectFilter] " + objectType + "过滤：MBObjectManager实例为空，跳过");
				}
				else
				{
					IEnumerable<T> enumerable = getAllObjectsFunc();
					bool flag2 = enumerable == null || !enumerable.Any<T>();
					if (flag2)
					{
						TKLog.Instance.Debug(string.Concat(new string[]
						{
							"[ThreeKingdoms.GameObjectFilter] ",
							objectType,
							"过滤：",
							objectType,
							"列表为空，跳过"
						}));
					}
					else
					{
						List<T> list = (from obj in enumerable
						where obj != null && shouldBlockFunc(obj)
						select obj).ToList<T>();
						bool flag3 = !list.Any<T>();
						if (flag3)
						{
							TKLog.Instance.Debug(string.Concat(new string[]
							{
								"[ThreeKingdoms.GameObjectFilter] ",
								objectType,
								"过滤：无需要屏蔽的",
								objectType,
								"，跳过移除"
							}));
						}
						else
						{
							int num = 0;
							foreach (T t in list)
							{
								try
								{
									bool flag4 = GameObjectUtils.IsObjectRegistered<T>(t);
									if (flag4)
									{
										unregisterObjectFunc(t);
										num++;
									}
								}
								catch (Exception ex)
								{
									ILogger instance = TKLog.Instance;
									string[] array = new string[8];
									array[0] = "[ThreeKingdoms.GameObjectFilter] ";
									array[1] = objectType;
									array[2] = "过滤：移除";
									array[3] = objectType;
									array[4] = " ";
									int num2 = 5;
									T t2 = t;
									array[num2] = (((t2 != null) ? t2.StringId : null) ?? "未知");
									array[6] = " 失败: ";
									array[7] = ex.Message;
									instance.Warning(string.Concat(array));
								}
							}
							TKLog.Instance.Debug(string.Format("{0} {1}过滤完成：计划移除 {2} 个，实际移除 {3} 个被屏蔽的{4}", new object[]
							{
								"[ThreeKingdoms.GameObjectFilter]",
								objectType,
								list.Count,
								num,
								objectType
							}));
						}
					}
				}
			}
			catch (Exception ex2)
			{
				TKLog.Instance.Error(string.Concat(new string[]
				{
					"[ThreeKingdoms.GameObjectFilter] ",
					objectType,
					"过滤执行异常: ",
					ex2.Message,
					"\n",
					ex2.StackTrace
				}));
			}
		}

		// Token: 0x04000013 RID: 19
		public const string TokenItemStringId = "beifangshizulingpai";

		// Token: 0x04000014 RID: 20
		private const string LogPrefix = "[ThreeKingdoms.GameObjectFilter]";

		// Token: 0x04000015 RID: 21
		public static List<string> WangYueBoundList = new List<string>
		{
			"lz_liubei_01",
			"sg_ar_c01_g002_head_civilian",
			"sg_ar_c01_g006_shoulder_lb",
			"sg_ar_c01_g002_body_civilian",
			"sg_ar_c01_g002_leg_civilian",
			"elephent",
			"lz_lvbu_01",
			"lz_guanyu_01",
			"lz_caocao_01",
			"lz_zhaoyun_01",
			"lz_zhangfei_01",
			"sg_ar_c01_g002_head",
			"sg_ar_c01_g015_shoulder",
			"sg_ar_c01_g002_body",
			"sg_ar_c01_g015_arm",
			"sg_ar_c01_g002_leg",
			"lz_bow_jiang",
			"lz_arrow_jiang",
			"lz_lvwen_01",
			"lz_chengpu_01",
			"lz_sunce_01",
			"sg_ar_c05_g004_head",
			"sg_ar_c05_g003_head",
			"sg_ar_c05_g006_head",
			"sg_ar_c01_g005_shoulder",
			"sg_ar_c08_004_shoulder",
			"sg_ar_c05_g002_shoulder",
			"sg_ar_c01_g001_body",
			"sg_ar_c01_g010_body",
			"sg_ar_c05_g002_body",
			"sg_ar_c01_g007_arm",
			"sg_ar_c05_g002_arm",
			"sg_ar_c05_g002_leg",
			"lz_bow_jiang_xw",
			"lz_arrow_jiang_xw",
			"lz_horse_lvbu",
			"lz_horse_dilu",
			"lz_horse_zhaoyun",
			"lz_xuhuang_01",
			"lz_guanyu_01_xw",
			"lz_changji_01",
			"lz_changqiang_01",
			"lz_dadao_01",
			"lz_hanjian_01",
			"lz_huanshoudao_01",
			"lz_horse_jingzhou_01",
			"lz_horse_southwest_01",
			"lz_horse_youzhou",
			"lz_horse_zhongyuan_01",
			"lz_horse_dilu_2_xw",
			"lz_horse_dilu_xw",
			"lz_horse_lvbu_xw",
			"lz_horse_zhaoyun_xw"
		};

		// Token: 0x04000016 RID: 22
		public static List<string> _wangyue_bound_random_list_1 = new List<string>
		{
			"lz_liubei_01"
		};

		// Token: 0x04000017 RID: 23
		public static List<string> _wangyue_bound_random_list_2 = new List<string>
		{
			"sg_ar_c01_g002_head_civilian",
			"sg_ar_c01_g006_shoulder_lb",
			"sg_ar_c01_g002_body_civilian",
			"sg_ar_c01_g002_leg_civilian",
			"elephent"
		};

		// Token: 0x04000018 RID: 24
		public static List<string> _wangyue_bound_random_list_3 = new List<string>
		{
			"lz_lvbu_01",
			"lz_guanyu_01",
			"lz_caocao_01",
			"lz_zhaoyun_01",
			"lz_zhangfei_01",
			"sg_ar_c01_g002_head",
			"sg_ar_c01_g015_shoulder",
			"sg_ar_c01_g002_body",
			"sg_ar_c01_g015_arm",
			"sg_ar_c01_g002_leg",
			"lz_bow_jiang",
			"lz_arrow_jiang"
		};

		// Token: 0x04000019 RID: 25
		public static List<string> _wangyue_bound_random_list_4 = new List<string>
		{
			"lz_lvwen_01",
			"lz_chengpu_01",
			"lz_sunce_01",
			"sg_ar_c05_g004_head",
			"sg_ar_c05_g003_head",
			"sg_ar_c05_g006_head",
			"sg_ar_c01_g005_shoulder",
			"sg_ar_c08_004_shoulder",
			"sg_ar_c05_g002_shoulder",
			"sg_ar_c01_g001_body",
			"sg_ar_c01_g010_body",
			"sg_ar_c05_g002_body",
			"sg_ar_c01_g007_arm",
			"sg_ar_c05_g002_arm",
			"sg_ar_c05_g002_leg",
			"lz_bow_jiang_xw",
			"lz_arrow_jiang_xw",
			"lz_horse_lvbu",
			"lz_horse_dilu",
			"lz_horse_zhaoyun"
		};

		// Token: 0x0400001A RID: 26
		public static List<string> _wangyue_bound_random_list_5 = new List<string>
		{
			"lz_xuhuang_01",
			"lz_guanyu_01_xw",
			"lz_changji_01",
			"lz_changqiang_01",
			"lz_dadao_01",
			"lz_hanjian_01",
			"lz_huanshoudao_01",
			"lz_horse_jingzhou_01",
			"lz_horse_southwest_01",
			"lz_horse_youzhou",
			"lz_horse_zhongyuan_01",
			"lz_horse_dilu_2_xw",
			"lz_horse_dilu_xw",
			"lz_horse_lvbu_xw",
			"lz_horse_zhaoyun_xw"
		};

		// Token: 0x0400001B RID: 27
		public static List<string> _wangyue_bound_random_list_6 = new List<string>
		{
			"lz_bow_youzhou_04",
			"lz_bow_youzhou_05",
			"lz_bow_yanzhou_05",
			"lz_bow_han_05",
			"lz_bow_han_03",
			"lz_longbow_han_01",
			"lz_arrow_jiaozhou_02"
		};

		// Token: 0x0400001C RID: 28
		public static List<string> _wangyue_bound_random_list_7 = new List<string>
		{
			"sg_hh_c01_001_b",
			"sg_hh_c08_001_t2",
			"sg_hh_c05_001_c",
			"sg_hh_c02_001_t3",
			"sg_cl_com_head_0007"
		};

		// Token: 0x0400001D RID: 29
		public static List<string> _wangyue_bound_random_list_8 = new List<string>
		{
			"lz_xbow_yizhou_05",
			"lz_xbow_jizhou_04",
			"lz_xbow_han_04",
			"lz_xbow_yizhou_04",
			"lz_bolt_yizhou_02",
			"lz_bolt_jingzhou_03",
			"sg_throwing_knife_whole_002",
			"lz_bow_qingzhou_01"
		};

		// Token: 0x0400001E RID: 30
		public static List<string> _wangyue_bound_random_list_9 = new List<string>
		{
			"lz_fu_yongliang_01",
			"lz_spear_yongliang_04",
			"lz_spear_yuzhou_04",
			"lz_shuo_jiaozhou_02",
			"lz_ge_qingzhou_02",
			"lz_ge_yizhou_02",
			"lz_ge_jizhou_02",
			"lz_ge_yanzhou_03",
			"lz_ge_yangzhou_02",
			"lz_ge_jingzhou_02",
			"lz_ge_xuzhou_02",
			"lz_ge_youzhou_02",
			"lz_ge_bingzhou_02",
			"lz_sha_yongliang_01",
			"lz_ji_jizhou_03",
			"lz_bow_qingzhou_01",
			"lz_longbow_yangzhou_06",
			"lz_longbow_yangzhou_03",
			"lz_longbow_yangzhou_05",
			"lz_arrow_youzhou_02",
			"lz_arrow_yanzhou_02",
			"lz_arrow_xuzhou_02",
			"lz_arrow_qingzhou_01",
			"lz_xbow_han_02",
			"lz_xbow_yongliang_01",
			"lz_bolt_jizhou_02",
			"lz_shield_yangzhou_08",
			"sg_shield_009",
			"lz_shield_yangzhou_07"
		};

		// Token: 0x0400001F RID: 31
		public static List<string> _wangyue_bound_random_list_10 = new List<string>
		{
			"lz_shuangshou_bingzhou_01",
			"lz_shuangshou_bingzhou_02",
			"lz_shuangshou_bingzhou_04",
			"lz_hsd_yizhou_09",
			"lz_hsd_yizhou_10",
			"lz_danshou_yongliang_01",
			"lz_danshou_yongliang_02",
			"lz_danshou_yuzhou_01",
			"lz_hsd_han_08",
			"lz_hsd_yizhou_08",
			"lz_hj_yangzhou_07",
			"lz_hsd_jizhou_07",
			"lz_hj_jingzhou_02",
			"lz_hj_yangzhou_02",
			"lz_hj_yangzhou_01"
		};

		// Token: 0x04000020 RID: 32
		public static readonly string[] CustomWeaponItems = new string[]
		{
			"lz_xbow_yizhou_05",
			"lz_xbow_jizhou_04",
			"lz_xbow_han_04",
			"lz_xbow_yizhou_04",
			"lz_bolt_yizhou_02",
			"lz_bolt_jingzhou_03",
			"sg_throwing_knife_whole_002",
			"lz_bow_qingzhou_01"
		};

		// Token: 0x04000021 RID: 33
		public static readonly string[] CustomArmorItems = new string[]
		{
			"sg_hh_c01_001_b",
			"sg_hh_c08_001_t2",
			"sg_hh_c05_001_c",
			"sg_hh_c02_001_t3",
			"sg_ar_c05_g003_head",
			"sg_ar_c05_g006_head",
			"sg_ar_c08_004_shoulder",
			"sg_ar_c05_g002_shoulder",
			"sg_ar_c01_g001_body",
			"sg_ar_c05_g002_body",
			"sg_ar_c01_g007_arm",
			"sg_ar_c05_g002_arm"
		};

		// Token: 0x04000022 RID: 34
		public static readonly string[] CustomHorseItems = new string[]
		{
			"lz_horse_youzhou",
			"lz_horse_zhongyuan_01",
			"lz_horse_dilu_2_xw",
			"lz_horse_dilu_xw",
			"t2_empire_horse",
			"lz_horse_youmu_05",
			"t3_sturgia_horsee_chushi"
		};

		// Token: 0x04000023 RID: 35
		public static readonly string[] FallbackItems = new string[]
		{
			"sg_sword_1h_014",
			"sg_sword_1h_013",
			"sg_sword_001_a_1h",
			"sg_sword_001_b_1h",
			"noble_camel",
			"sg_hh_c02_001_t1_a",
			"sg_hh_c08_001_t1_a",
			"sg_hh_c07_001_t1",
			"lz_hh_youmu_01"
		};
	}
}
