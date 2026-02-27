using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.HistoryKingdoms
{
	// Token: 0x02000218 RID: 536
	public static class ThreeKingdomsKingdomHistoryManager
	{
		// Token: 0x060011AF RID: 4527 RVA: 0x000A9E18 File Offset: 0x000A8018
		public static void ExecuteKingdomHistorySystem(Settlement settlement = null, Hero hero2 = null)
		{
			ThreeKingdomsKingdomHistoryManager.CheckHistoryCountries();
			ThreeKingdomsKingdomHistoryManager.ShowInfoHistoryKingdomAction();
			bool flag = settlement != null;
			if (flag)
			{
				ThreeKingdomsKingdomHistoryManager.HistoryKingdoms(settlement, hero2);
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x000A9E44 File Offset: 0x000A8044
		public static void CheckHistoryCountries()
		{
			try
			{
				List<Kingdom> list = (from k in Kingdom.All
				where k != null && !k.IsEliminated && k.Leader != Hero.MainHero
				select k).ToList<Kingdom>();
				bool flag = !list.Any<Kingdom>();
				if (flag)
				{
					TKLog.Instance.Debug("[三国王国系统] 无有效王国，跳过关系检查");
				}
				else
				{
					foreach (Kingdom kingdom in list)
					{
						ThreeKingdomsKingdomHistoryManager.ProcessKingdomHistoryCountries(kingdom);
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[三国王国系统] 关系检查异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x000A9F24 File Offset: 0x000A8124
		public static void ShowInfoHistoryKingdomAction()
		{
			try
			{
				List<Kingdom> list = (from k in Kingdom.All
				where k != null && !k.IsEliminated
				select k).ToList<Kingdom>();
				bool flag = !list.Any<Kingdom>();
				if (flag)
				{
					TKLog.Instance.Debug("[三国王国系统] 无有效王国，跳过历史提示");
				}
				else
				{
					using (List<Kingdom>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Kingdom kingdom = enumerator.Current;
							ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig kingdomHistoryCoreConfig = ThreeKingdomsKingdomHistoryManager.KingdomCoreConfigs.FirstOrDefault((ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig c) => c.KingdomStringId == kingdom.StringId);
							bool flag2 = kingdomHistoryCoreConfig == null || string.IsNullOrEmpty(kingdomHistoryCoreConfig.HistoryTipMessage);
							if (!flag2)
							{
								bool flag3 = ThreeKingdomsKingdomHistoryManager.ShowKingdomHistoryTip(kingdom, kingdomHistoryCoreConfig);
								bool flag4 = flag3;
								if (flag4)
								{
									TKLog.Instance.Debug(string.Format("[三国王国系统] 显示提示：{0} - {1}", kingdom.Name, kingdomHistoryCoreConfig.HistoryTipMessage));
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[三国王国系统] 提示显示异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
			}
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x000AA09C File Offset: 0x000A829C
		public static void HistoryKingdoms(Settlement settlement, Hero hero2)
		{
			try
			{
				bool flag = settlement == null;
				if (flag)
				{
					TKLog.Instance.Warning("[三国王国系统] 宣战逻辑：目标城池为空，跳过");
				}
				else
				{
					List<Kingdom> list = (from k in Kingdom.All
					where k != null && !k.IsEliminated
					select k).ToList<Kingdom>();
					bool flag2 = !list.Any<Kingdom>();
					if (flag2)
					{
						TKLog.Instance.Debug("[三国王国系统] 宣战逻辑：无有效王国，跳过");
					}
					else
					{
						foreach (Kingdom kingdom in list)
						{
							ThreeKingdomsKingdomHistoryManager.ProcessKingdomDeclareWar(kingdom, settlement);
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[三国王国系统] 宣战逻辑异常：" + ex.Message + "\n堆栈：" + ex.StackTrace);
			}
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x000AA1A0 File Offset: 0x000A83A0
		private static void ProcessKingdomHistoryCountries(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			if (!flag)
			{
				ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig config = ThreeKingdomsKingdomHistoryManager.KingdomCoreConfigs.FirstOrDefault((ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig c) => c.KingdomStringId == kingdom.StringId && c.CoreSettlementIds != null && c.CoreSettlementIds.Count > 0);
				bool flag2 = config == null;
				if (!flag2)
				{
					List<Settlement> list = (from s in Settlement.All
					where s != null && config.CoreSettlementIds.Contains(s.StringId)
					select s).ToList<Settlement>();
					bool flag3 = !list.Any<Settlement>();
					if (!flag3)
					{
						foreach (Settlement settlement in list)
						{
							try
							{
								ThreeKingdomsKingdomHistoryManager.ChangeKingdomRelations(kingdom, settlement);
								TKLog.Instance.Debug(string.Format("[三国王国系统] 调整{0}与{1}的关系", kingdom.Name, settlement.Name));
							}
							catch (Exception ex)
							{
								TKLog.Instance.Error(string.Format("[三国王国系统] 关系调整失败：{0}-{1}，异常：{2}", kingdom.Name, settlement.Name, ex.Message));
							}
						}
					}
				}
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x000AA2E8 File Offset: 0x000A84E8
		private static bool ShowKingdomHistoryTip(Kingdom kingdom, ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig config)
		{
			bool flag = kingdom == null || config == null || config.CoreSettlementIds.Count == 0;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				List<Clan> list = (from c in Clan.All
				where c != null && c.IsRebelClan && kingdom.IsAtWarWith(c)
				select c).ToList<Clan>();
				bool flag2 = !list.Any<Clan>();
				if (flag2)
				{
					result = false;
				}
				else
				{
					foreach (Clan clan in list)
					{
						foreach (Settlement settlement in clan.Settlements)
						{
							bool flag3 = settlement != null && config.CoreSettlementIds.Contains(settlement.StringId);
							if (flag3)
							{
								InformationManager.DisplayMessage(new InformationMessage(config.HistoryTipMessage, Colors.Green));
								return true;
							}
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x000AA420 File Offset: 0x000A8620
		private static void ProcessKingdomDeclareWar(Kingdom kingdom, Settlement settlement)
		{
			ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig kingdomHistoryCoreConfig = ThreeKingdomsKingdomHistoryManager.KingdomCoreConfigs.FirstOrDefault((ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig c) => c.KingdomStringId == kingdom.StringId && c.CoreSettlementIds != null);
			bool flag = kingdomHistoryCoreConfig == null;
			if (!flag)
			{
				bool flag2 = !kingdomHistoryCoreConfig.CoreSettlementIds.Contains(settlement.StringId) || settlement.OwnerClan == null;
				if (!flag2)
				{
					bool flag3 = kingdom.IsAtWarWith(settlement.OwnerClan);
					if (flag3)
					{
						TKLog.Instance.Debug(string.Format("[三国王国系统] {0}已与{1}处于战争状态，无需重复宣战", kingdom.Name, settlement.OwnerClan.Name));
					}
					else
					{
						try
						{
							FactionManager.DeclareWar(kingdom, settlement.OwnerClan, false);
							TKLog.Instance.Debug(string.Format("[三国王国系统] {0}对{1}宣战（核心地盘：{2}）", kingdom.Name, settlement.OwnerClan.Name, settlement.Name));
						}
						catch (Exception ex)
						{
							TKLog.Instance.Error(string.Format("[三国王国系统] {0}宣战失败：{1}\n堆栈：{2}", kingdom.Name, ex.Message, ex.StackTrace));
						}
					}
				}
			}
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x000AA55C File Offset: 0x000A875C
		public static void UpdateKingdomCoreConfig(string kingdomStringId, HashSet<string> coreSettlementIds, string tipMessage = null)
		{
			bool flag = string.IsNullOrEmpty(kingdomStringId) || coreSettlementIds == null || coreSettlementIds.Count == 0;
			if (flag)
			{
				TKLog.Instance.Warning("[三国王国系统] 配置更新参数无效，跳过");
			}
			else
			{
				ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig kingdomHistoryCoreConfig = ThreeKingdomsKingdomHistoryManager.KingdomCoreConfigs.FirstOrDefault((ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig c) => c.KingdomStringId == kingdomStringId);
				bool flag2 = kingdomHistoryCoreConfig != null;
				if (flag2)
				{
					kingdomHistoryCoreConfig.CoreSettlementIds = coreSettlementIds;
					bool flag3 = !string.IsNullOrEmpty(tipMessage);
					if (flag3)
					{
						kingdomHistoryCoreConfig.HistoryTipMessage = tipMessage;
					}
				}
				else
				{
					ThreeKingdomsKingdomHistoryManager.KingdomCoreConfigs.Add(new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
					{
						KingdomStringId = kingdomStringId,
						CoreSettlementIds = coreSettlementIds,
						HistoryTipMessage = (tipMessage ?? "默认历史事件提示")
					});
				}
				TKLog.Instance.Debug(string.Concat(new string[]
				{
					"[三国王国系统] 已",
					(kingdomHistoryCoreConfig != null) ? "更新" : "添加",
					"王国",
					kingdomStringId,
					"的核心配置"
				}));
			}
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x000AA670 File Offset: 0x000A8870
		private static void ChangeKingdomRelations(Kingdom kingdom, Settlement settlement)
		{
			Clan ownerClan = settlement.OwnerClan;
			Kingdom kingdom2 = (ownerClan != null) ? ownerClan.Kingdom : null;
			Clan playerClan = Clan.PlayerClan;
			Kingdom kingdom3 = (playerClan != null) ? playerClan.Kingdom : null;
			Hero hero = (kingdom != null) ? kingdom.Leader : null;
			Hero hero2 = (kingdom2 != null) ? kingdom2.Leader : null;
			bool flag = ownerClan == null || kingdom2 == null || kingdom3 == null || hero == null || hero2 == null || kingdom.IsEliminated;
			if (!flag)
			{
				bool flag2 = kingdom2 != kingdom;
				if (flag2)
				{
					bool flag3 = hero.GetRelation(hero2) < -60;
					if (flag3)
					{
						ChangeRelationAction.ApplyRelationChangeBetweenHeroes(hero2, hero, -1, true);
					}
					bool flag4 = kingdom2 == kingdom3;
					if (flag4)
					{
						string[] array = new string[7];
						array[0] = "由于";
						int num = 1;
						TextObject name = settlement.OwnerClan.Kingdom.Name;
						array[num] = ((name != null) ? name.ToString() : null);
						array[2] = "占领了战略要地：";
						int num2 = 3;
						TextObject name2 = settlement.Name;
						array[num2] = ((name2 != null) ? name2.ToString() : null);
						array[4] = "\r\n";
						int num3 = 5;
						string text;
						if (hero == null)
						{
							text = null;
						}
						else
						{
							TextObject name3 = hero.Name;
							text = ((name3 != null) ? name3.ToString() : null);
						}
						array[num3] = text;
						array[6] = "感到了威胁！";
						string text2 = string.Concat(array);
						MBInformationManager.AddQuickInformation(new TextObject(text2, null), 1000, (hero != null) ? hero.CharacterObject : null, null);
					}
				}
				else
				{
					Hero leader = ownerClan.Leader;
					bool flag5 = ownerClan == Clan.PlayerClan;
					if (flag5)
					{
						string[] array2 = new string[7];
						array2[0] = "由于";
						int num4 = 1;
						TextObject name4 = settlement.OwnerClan.Kingdom.Name;
						array2[num4] = ((name4 != null) ? name4.ToString() : null);
						array2[2] = "占领了战略要地：";
						int num5 = 3;
						TextObject name5 = settlement.Name;
						array2[num5] = ((name5 != null) ? name5.ToString() : null);
						array2[4] = "\r\n";
						int num6 = 5;
						string text3;
						if (hero == null)
						{
							text3 = null;
						}
						else
						{
							TextObject name6 = hero.Name;
							text3 = ((name6 != null) ? name6.ToString() : null);
						}
						array2[num6] = text3;
						array2[6] = "感到了威胁！";
						string text4 = string.Concat(array2);
						MBInformationManager.AddQuickInformation(new TextObject(text4, null), 1000, (hero != null) ? hero.CharacterObject : null, null);
					}
					bool flag6 = leader != null && hero.GetRelation(leader) < -60;
					if (flag6)
					{
						ChangeRelationAction.ApplyRelationChangeBetweenHeroes(leader, hero, -1, true);
					}
				}
			}
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x000AA8A4 File Offset: 0x000A8AA4
		private static void TriggerSettlementAttack(Kingdom kingdom, Settlement settlement)
		{
		}

		// Token: 0x040007DF RID: 2015
		public static readonly HashSet<string> SunCeHistoryCountry = new HashSet<string>
		{
			"city_yangzhou_jiujiang_shouchun",
			"city_yangzhou_lujiang_shuxian",
			"city_yangzhou_danyang_jianye",
			"city_yangzhou_wujun_wuxian",
			"city_yangzhou_kuaiji_shanyin",
			"city_yangzhou_yuzhang_luling",
			"city_yangzhou_yuzhang_chaisang",
			"city_yangzhou_jianan_jianan",
			"town_yangzhou_jiujiang_fuling",
			"town_yangzhou_jiujiang_yinling",
			"town_yangzhou_jiujiang_hefei",
			"town_yangzhou_lujiang_yunlou",
			"town_yangzhou_danyang_wanling",
			"town_yangzhou_danyang_shexian",
			"town_yangzhou_wujun_piling",
			"town_yangzhou_wujun_qiantang",
			"town_yangzhou_kuaiji_wushang",
			"town_yangzhou_kuaiji_yinxian",
			"town_yangzhou_kuaiji_zhangan",
			"town_yangzhou_yuzhang_ganxian",
			"town_yangzhou_yuzhang_jianchang",
			"town_yangzhou_yuzhang_nanchang",
			"town_yangzhou_yuzhang_nancheng",
			"town_yangzhou_yuzhang_poyang",
			"town_yangzhou_jianan_houguan",
			"town_yangzhou_yizhou_yizhou"
		};

		// Token: 0x040007E0 RID: 2016
		public static readonly HashSet<string> LiuBeiHistoryCountry = new HashSet<string>
		{
			"city_xuzhou_xiapiguo_xiapi",
			"city_xuzhou_guangling_guangling",
			"city_xuzhou_pengchengguo_pengcheng",
			"city_xuzhou_donghai_tanxian",
			"city_xuzhou_langyaguo_kaiyang",
			"town_xuzhou_xiapiguo_huailing",
			"town_xuzhou_xiapiguo_huaiyin",
			"town_xuzhou_pengchengguo_fuyang",
			"town_xuzhou_donghai_changlv",
			"town_xuzhou_langyaguo_dongwan",
			"town_xuzhou_langyaguo_langya",
			"town_xuzhou_guangling_gaoyou",
			"town_xuzhou_guangling_sheyang"
		};

		// Token: 0x040007E1 RID: 2017
		public static readonly HashSet<string> CaoCaoHistoryCountry = new HashSet<string>
		{
			"city_yanzhou_shanyang_changyi",
			"city_yanzhou_chenliu_chenliu",
			"city_yanzhou_dongjun_puyang",
			"city_yanzhou_taishan_fenggao",
			"city_yanzhou_jiyin_dingtao",
			"city_yanzhou_dongpingguo_shouzhang",
			"city_yanzhou_renchengguo_rencheng",
			"city_yanzhou_jibeiguo_luxian",
			"town_yanzhou_chenliu_fengqiu",
			"town_yanzhou_dongjun_liaocheng",
			"town_yanzhou_taishan_nancheng",
			"town_yanzhou_jiyin_zhencheng"
		};

		// Token: 0x040007E2 RID: 2018
		public static readonly HashSet<string> YuanShaoHistoryCountry = new HashSet<string>
		{
			"city_jizhou_weijun_yexian",
			"city_jizhou_bohaiguo_nanpi",
			"city_jizhou_julu_yingtao",
			"city_jizhou_zhongshanguo_lunu",
			"city_jizhou_changshanguo_yuanshi",
			"city_jizhou_anpingguo_xindu",
			"city_jizhou_hejianguo_lecheng",
			"city_jizhou_zhaoguo_handan",
			"city_jizhou_qingheguo_ganling",
			"town_jizhou_weijun_dangyin",
			"town_jizhou_bohaiguo_gaocheng",
			"pass_zhongshanguo_changshanguan",
			"town_jizhou_hejianguo_wenan",
			"city_qingzhou_pingyuan_pingyuan",
			"city_qingzhou_beihaiguo_juxian",
			"city_qingzhou_qiguo_linzi",
			"city_qingzhou_leanguo_linji",
			"city_qingzhou_jinanguo_dongpingling",
			"city_qingzhou_donglai_huangxian",
			"town_qingzhou_beihaiguo_jimo",
			"town_qingzhou_beihaiguo_changan",
			"town_qingzhou_pingyuan_xipingchang",
			"town_qingzhou_jinanguo_dongchaoyang",
			"town_qingzhou_donglai_changyang",
			"city_bingzhou_taiyuan_jinyang",
			"city_bingzhou_shangdang_zhangzi",
			"city_bingzhou_yanmen_yinguan",
			"town_bingzhou_dingxiang_shanwu",
			"town_bingzhou_shangdang_tunliu",
			"town_bingzhou_shangjun_fushi",
			"town_bingzhou_shuofang_linrong",
			"town_bingzhou_xihe_lishi",
			"town_bingzhou_shangjun_dingyang",
			"town_bingzhou_yunzhong_yunzhong",
			"town_bingzhou_wuyuan_jiuyuan",
			"pass_shangdang_hukouguan",
			"pass_yanmen_yanmenguan"
		};

		// Token: 0x040007E3 RID: 2019
		public static readonly HashSet<string> YuanShuHistoryCountry = new HashSet<string>
		{
			"city_yuzhou_chenguo_chenxian",
			"city_yuzhou_runan_pingyu",
			"city_yuzhou_yingchuan_xuxian",
			"city_yuzhou_peiguo_xiangxian",
			"city_yuzhou_liangguo_suiyang",
			"city_yuzhou_luguo_luxian",
			"town_yuzhou_runan_ruyin",
			"town_yuzhou_runan_fubo",
			"town_yuzhou_runan_xiangxian",
			"town_yuzhou_runan_shenyang",
			"town_yuzhou_yingchuan_yangdi",
			"town_yuzhou_chenguo_yangxia",
			"town_yuzhou_chenguo_wuping",
			"town_yuzhou_liangguo_dangshan",
			"town_yuzhou_peiguo_guyang",
			"town_yuzhou_peiguo_qiaoxian",
			"town_yuzhou_peiguo_peixian"
		};

		// Token: 0x040007E4 RID: 2020
		public static readonly HashSet<string> LiuZhangHistoryCountry = new HashSet<string>
		{
			"city_yizhou_bajun_jiangzhou",
			"city_yizhou_shujun_chengdu",
			"city_yizhou_guanghan_zitong",
			"city_yizhou_yongchang_buwei",
			"city_yizhou_hanzhong_nanzheng",
			"city_yizhou_hanzhong_shangyong",
			"city_yizhou_zangke_guqielan",
			"city_yizhou_qianweishuguo_zhuti",
			"city_yizhou_bajun_yufu",
			"city_yizhou_yizhoujun_dianchi",
			"city_yizhou_yuexi_qiongdu",
			"town_yizhou_bajun_langzhong",
			"town_yizhou_bajun_xuanhan",
			"town_yizhou_shujunshuguo_tuxian",
			"town_yizhou_guanghan_guanghan",
			"town_yizhou_guanghan_luoxian",
			"pass_guanghan_baishuiguan",
			"pass_guanghan_jamengguan",
			"pass_guanghan_jianmenguan",
			"pass_guanghan_mianzhuguan",
			"town_yizhou_guanghanshuguo_yinpingdao",
			"town_yizhou_hanzhong_xicheng",
			"pass_hanzhong_yangpingguan",
			"town_yizhou_zangke_bixian",
			"town_yizhou_zangke_wanwen",
			"town_yizhou_zangke_yelang",
			"town_yizhou_qianwei_hanan",
			"town_yizhou_qianwei_jiangyang",
			"town_yizhou_qianwei_wuyang",
			"town_yizhou_yuexi_gufu"
		};

		// Token: 0x040007E5 RID: 2021
		public static readonly HashSet<string> LiuBiaoHistoryCountry = new HashSet<string>
		{
			"city_jingzhou_guiyang_chenxian",
			"city_jingzhou_wuling_linyuan",
			"city_jingzhou_changsha_linxiang",
			"city_jingzhou_lingling_quanling",
			"city_jingzhou_nanjun_jiangling",
			"city_jingzhou_nanjun_xiangyang",
			"city_jingzhou_jiangxia_xiling",
			"city_jingzhou_nanyang_yuanxian",
			"town_jingzhou_guiyang_binxian",
			"town_jingzhou_wuling_chenyang",
			"town_jingzhou_wuling_youyang",
			"town_jingzhou_changsha_chaling",
			"town_jingzhou_lingling_zhengyang",
			"town_jingzhou_nanjun_suixian",
			"town_jingzhou_nanjun_dangyang",
			"town_jingzhou_nanyang_xinye",
			"town_jingzhou_jiangxia_anlu"
		};

		// Token: 0x040007E6 RID: 2022
		public static readonly HashSet<string> MaTengHistoryCountry = new HashSet<string>
		{
			"city_yongliang_zhangye_lude",
			"city_yongliang_wuwei_guzang",
			"city_yongliang_tianshui_jixian",
			"city_yongliang_jincheng_yunwu",
			"city_yongliang_beidi_fuping",
			"town_yongliang_anding_linjing",
			"town_yongliang_tianshui_longxian",
			"town_yongliang_longxi_didao",
			"town_yongliang_wudu_xiabian",
			"city_sili_youfufeng_huaili"
		};

		// Token: 0x040007E7 RID: 2023
		public static readonly HashSet<string> GongSunZanHistoryCountry = new HashSet<string>
		{
			"city_youzhou_lelang_zhaoxian",
			"city_youzhou_liaoxi_yangle",
			"city_youzhou_yuyang_yuyang",
			"city_youzhou_youbeiping_wuyin",
			"city_youzhou_shanggu_juyang",
			"city_youzhou_daijun_daixian",
			"city_youzhou_zhuojun_zhuojun",
			"city_youzhou_guangyang_jixian",
			"city_youzhou_liaodong_xiangping",
			"town_youzhou_xuantu_gaogouli",
			"town_youzhou_liaoxi_linyu",
			"town_youzhou_yuyang_yongnu",
			"pass_shanggu_juyongguan",
			"town_youzhou_daijun_gaoliu",
			"pass_zhuojun_wuruanguan",
			"town_youzhou_liaodong_xianping",
			"town_youzhou_liaodongshuguo_changli"
		};

		// Token: 0x040007E8 RID: 2024
		public static readonly HashSet<string> ShiXieHistoryCountry = new HashSet<string>
		{
			"city_jiaozhou_nanhai_panyu",
			"city_jiaozhou_hepu_hepu",
			"city_jiaozhou_jiaozhi_longbian",
			"city_jiaozhou_yulin_bushan",
			"city_jiaozhou_cangwu_guangxin",
			"town_jiaozhou_nanhai_longchuan",
			"pass_nanhai_kuangpuguan",
			"town_jiaozhou_cangwu_fuchuan",
			"town_jiaozhou_yulin_tanzhong",
			"town_jiaozhou_yulin_zengshi",
			"town_jiaozhou_jiuzhen_xupu",
			"town_jiaozhou_rinan_xijuan",
			"town_jiaozhou_daner_daner",
			"town_jiaozhou_zhuya_shendu"
		};

		// Token: 0x040007E9 RID: 2025
		public static readonly HashSet<string> LvBuHistoryCountry = new HashSet<string>
		{
			"city_yanzhou_shanyang_changyi",
			"city_yanzhou_chenliu_chenliu",
			"city_yanzhou_dongjun_puyang",
			"city_yanzhou_taishan_fenggao",
			"city_yanzhou_jiyin_dingtao",
			"city_yanzhou_dongpingguo_shouzhang",
			"city_yanzhou_renchengguo_rencheng",
			"city_yanzhou_jibeiguo_luxian",
			"town_yanzhou_chenliu_fengqiu",
			"town_yanzhou_dongjun_liaocheng",
			"town_yanzhou_taishan_nancheng",
			"town_yanzhou_jiyin_zhencheng",
			"city_xuzhou_xiapiguo_xiapi",
			"city_xuzhou_guangling_guangling",
			"city_xuzhou_pengchengguo_pengcheng",
			"city_xuzhou_donghai_tanxian",
			"city_xuzhou_langyaguo_kaiyang",
			"town_xuzhou_xiapiguo_huailing",
			"town_xuzhou_xiapiguo_huaiyin",
			"town_xuzhou_pengchengguo_fuyang",
			"town_xuzhou_donghai_changlv",
			"town_xuzhou_langyaguo_dongwan",
			"town_xuzhou_langyaguo_langya",
			"town_xuzhou_guangling_gaoyou",
			"town_xuzhou_guangling_sheyang"
		};

		// Token: 0x040007EA RID: 2026
		private static readonly List<ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig> KingdomCoreConfigs = new List<ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig>
		{
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "sunce",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.SunCeHistoryCountry,
				HistoryTipMessage = "小霸王孙策正在向江东进军！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "liubei",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.LiuBeiHistoryCountry,
				HistoryTipMessage = "刘备正在尝试平定徐州各地！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "caocao",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.CaoCaoHistoryCountry,
				HistoryTipMessage = "曹操正在处理兖州事务！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "gongsunzan",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.GongSunZanHistoryCountry,
				HistoryTipMessage = "公孙瓒正在统一幽州全境！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "liuzhang",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.LiuZhangHistoryCountry,
				HistoryTipMessage = "刘璋正在想办法维持统治！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "liubiao",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.LiuBiaoHistoryCountry,
				HistoryTipMessage = "刘表正在镇压荆州叛军！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "mateng",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.MaTengHistoryCountry,
				HistoryTipMessage = "马腾正在镇压雍凉各地的叛军！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "yuanshao",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.YuanShaoHistoryCountry,
				HistoryTipMessage = "袁绍正在处理内部矛盾！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "yuanshu",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.YuanShuHistoryCountry,
				HistoryTipMessage = "叛军让袁术感到筋疲力尽！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "shixie",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.ShiXieHistoryCountry,
				HistoryTipMessage = "士燮正在铲除交州的敌人！"
			},
			new ThreeKingdomsKingdomHistoryManager.KingdomHistoryCoreConfig
			{
				KingdomStringId = "lvbu",
				CoreSettlementIds = ThreeKingdomsKingdomHistoryManager.LvBuHistoryCountry,
				HistoryTipMessage = "吕布正在重整势力！"
			}
		};

		// Token: 0x020003A2 RID: 930
		private class KingdomHistoryCoreConfig
		{
			// Token: 0x17000410 RID: 1040
			// (get) Token: 0x060019BD RID: 6589 RVA: 0x000D2363 File Offset: 0x000D0563
			// (set) Token: 0x060019BE RID: 6590 RVA: 0x000D236B File Offset: 0x000D056B
			public string KingdomStringId { get; set; }

			// Token: 0x17000411 RID: 1041
			// (get) Token: 0x060019BF RID: 6591 RVA: 0x000D2374 File Offset: 0x000D0574
			// (set) Token: 0x060019C0 RID: 6592 RVA: 0x000D237C File Offset: 0x000D057C
			public HashSet<string> CoreSettlementIds { get; set; }

			// Token: 0x17000412 RID: 1042
			// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000D2385 File Offset: 0x000D0585
			// (set) Token: 0x060019C2 RID: 6594 RVA: 0x000D238D File Offset: 0x000D058D
			public string HistoryTipMessage { get; set; }
		}
	}
}
