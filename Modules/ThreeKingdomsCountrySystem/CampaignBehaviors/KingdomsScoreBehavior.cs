using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.SaveSystem;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CampaignBehaviors
{
	// Token: 0x02000094 RID: 148
	public class KingdomsScoreBehavior : CampaignBehaviorBase
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00037AA4 File Offset: 0x00035CA4
		public Dictionary<string, SettlementWeights> KingdomCity
		{
			get
			{
				bool flag = this._kingdomCity == null;
				Dictionary<string, SettlementWeights> result;
				if (flag)
				{
					result = new Dictionary<string, SettlementWeights>();
				}
				else
				{
					Dictionary<string, SettlementWeights> dictionary = new Dictionary<string, SettlementWeights>();
					foreach (KeyValuePair<string, SettlementWeights> keyValuePair in this._kingdomCity)
					{
						SettlementWeights value = new SettlementWeights
						{
							Weights = new Dictionary<string, float>(keyValuePair.Value.Weights)
						};
						dictionary.Add(keyValuePair.Key, value);
					}
					result = dictionary;
				}
				return result;
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00037B44 File Offset: 0x00035D44
		private void InitKingdomCityWeights(bool resetIfExists = true)
		{
			try
			{
				bool flag = resetIfExists || this._kingdomCity == null;
				if (flag)
				{
					this._kingdomCity = new Dictionary<string, SettlementWeights>();
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Debug("已清空原有王国-城镇权重配置，开始初始化默认配置");
					}
				}
				else
				{
					bool flag2 = this._kingdomCity.Count > 0;
					if (flag2)
					{
						ILogger instance2 = TKLog.Instance;
						if (instance2 != null)
						{
							instance2.Debug("已有权重配置，跳过初始化（如需重置请传resetIfExists=true）");
						}
						return;
					}
				}
				this.AddKingdomWeights("liubei", new Dictionary<string, float>
				{
					{
						"city_yongliang_beidi_fuping",
						2f
					},
					{
						"city_yongliang_zhangye_lude",
						2f
					},
					{
						"city_yongliang_wuwei_guzang",
						1.5f
					},
					{
						"town_yongliang_longxi_didao",
						1.3f
					},
					{
						"town_yongliang_anding_linjing",
						1.2f
					},
					{
						"town_yongliang_tianshui_longxian",
						1.15f
					}
				});
				this.AddKingdomWeights("caocao", new Dictionary<string, float>
				{
					{
						"pass_henanyin_hulaoguan",
						1.5f
					},
					{
						"town_yongliang_longxi_didao",
						1.3f
					},
					{
						"city_yongliang_zhangye_lude",
						1.15f
					},
					{
						"city_yongliang_wuwei_guzang",
						1.1f
					},
					{
						"city_yongliang_tianshui_jixian",
						1.05f
					},
					{
						"city_yongliang_jincheng_yunwu",
						1.06f
					},
					{
						"city_yongliang_beidi_fuping",
						1.07f
					},
					{
						"town_yongliang_anding_linjing",
						1.08f
					},
					{
						"town_yongliang_tianshui_longxian",
						1.1f
					}
				});
				this.ValidateConfig();
				int count = this._kingdomCity.Count;
				int num = this._kingdomCity.Sum((KeyValuePair<string, SettlementWeights> k) => k.Value.Weights.Count);
				ILogger instance3 = TKLog.Instance;
				if (instance3 != null)
				{
					instance3.Debug(string.Format("王国-城镇权重配置初始化完成 | 已加载王国数：{0} | 已加载城镇数：{1}", count, num));
				}
			}
			catch (Exception ex)
			{
				ILogger instance4 = TKLog.Instance;
				if (instance4 != null)
				{
					instance4.Error("初始化王国-城镇权重配置失败：" + ex.Message + "\n" + ex.StackTrace);
				}
				this._kingdomCity = new Dictionary<string, SettlementWeights>();
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00037DA0 File Offset: 0x00035FA0
		private void AddKingdomWeights(string kingdomStringId, Dictionary<string, float> settlementWeights)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId);
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("添加王国权重失败：王国StringId为空");
				}
			}
			else
			{
				bool flag2 = settlementWeights == null || settlementWeights.Count == 0;
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug("添加王国权重失败：" + kingdomStringId + " 无有效城镇权重配置");
					}
				}
				else
				{
					bool flag3 = this._kingdomCity.ContainsKey(kingdomStringId);
					if (flag3)
					{
						ILogger instance3 = TKLog.Instance;
						if (instance3 != null)
						{
							instance3.Debug("王国" + kingdomStringId + "已存在配置，跳过添加（如需覆盖请先调用RemoveKingdomAllScores）");
						}
					}
					else
					{
						SettlementWeights value = new SettlementWeights
						{
							Weights = new Dictionary<string, float>(settlementWeights)
						};
						this._kingdomCity.Add(kingdomStringId, value);
						ILogger instance4 = TKLog.Instance;
						if (instance4 != null)
						{
							instance4.Debug(string.Format("已添加王国配置 | 王国：{0} | 城镇数：{1}", kingdomStringId, settlementWeights.Count));
						}
					}
				}
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00037E88 File Offset: 0x00036088
		public void InitKingdomCityWeightsFromConfig(string configPath)
		{
			try
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("从配置文件加载权重配置：" + configPath);
				}
			}
			catch (Exception ex)
			{
				ILogger instance2 = TKLog.Instance;
				if (instance2 != null)
				{
					instance2.Error("从配置文件加载权重配置失败：" + ex.Message + "\n" + ex.StackTrace);
				}
				this.InitKingdomCityWeights(true);
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00037F00 File Offset: 0x00036100
		public bool AddOrUpdateCityScore(string kingdomStringId, string settlementStringId, float score)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || string.IsNullOrWhiteSpace(settlementStringId);
			bool result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("新增/修改失败：王国或城镇StringId为空");
				}
				result = false;
			}
			else
			{
				bool flag2 = score < 0f;
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug(string.Concat(new string[]
						{
							"新增/修改失败：[",
							kingdomStringId,
							"-",
							settlementStringId,
							"] 分数不能为负数"
						}));
					}
					result = false;
				}
				else
				{
					bool flag3 = !this._kingdomCity.ContainsKey(kingdomStringId);
					if (flag3)
					{
						this._kingdomCity[kingdomStringId] = new SettlementWeights();
						ILogger instance3 = TKLog.Instance;
						if (instance3 != null)
						{
							instance3.Debug("为王国[" + kingdomStringId + "]创建新的SettlementWeights实例");
						}
					}
					float num = this._kingdomCity[kingdomStringId].Weights.ContainsKey(settlementStringId) ? this._kingdomCity[kingdomStringId].Weights[settlementStringId] : 0f;
					this._kingdomCity[kingdomStringId].Weights[settlementStringId] = score;
					ILogger instance4 = TKLog.Instance;
					if (instance4 != null)
					{
						instance4.Debug(string.Format("[{0}-{1}] 分数{2}成功 | 旧值：{3} | 新值：{4}", new object[]
						{
							kingdomStringId,
							settlementStringId,
							(num == 0f) ? "新增" : "修改",
							num,
							score
						}));
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00038084 File Offset: 0x00036284
		public bool RemoveCityScore(string kingdomStringId, string settlementStringId)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || string.IsNullOrWhiteSpace(settlementStringId);
			bool result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("删除失败：王国或城镇StringId为空");
				}
				result = false;
			}
			else
			{
				bool flag2 = !this._kingdomCity.ContainsKey(kingdomStringId);
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug("删除失败：王国[" + kingdomStringId + "]不存在");
					}
					result = false;
				}
				else
				{
					bool flag3 = this._kingdomCity[kingdomStringId].Weights.Remove(settlementStringId);
					if (flag3)
					{
						ILogger instance3 = TKLog.Instance;
						if (instance3 != null)
						{
							instance3.Debug(string.Concat(new string[]
							{
								"[",
								kingdomStringId,
								"-",
								settlementStringId,
								"] 分数删除成功"
							}));
						}
						bool flag4 = this._kingdomCity[kingdomStringId].Weights.Count == 0;
						if (flag4)
						{
							this._kingdomCity.Remove(kingdomStringId);
							ILogger instance4 = TKLog.Instance;
							if (instance4 != null)
							{
								instance4.Debug("王国[" + kingdomStringId + "]无剩余城镇数据，已移除");
							}
						}
						result = true;
					}
					else
					{
						ILogger instance5 = TKLog.Instance;
						if (instance5 != null)
						{
							instance5.Debug(string.Concat(new string[]
							{
								"删除失败：[",
								kingdomStringId,
								"-",
								settlementStringId,
								"] 分数记录不存在"
							}));
						}
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000381F4 File Offset: 0x000363F4
		public float GetCityScore(string kingdomStringId, string settlementStringId, float defaultValue = 0f)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || string.IsNullOrWhiteSpace(settlementStringId);
			float result;
			if (flag)
			{
				result = defaultValue;
			}
			else
			{
				SettlementWeights settlementWeights;
				float num;
				result = ((this._kingdomCity.TryGetValue(kingdomStringId, out settlementWeights) && settlementWeights.Weights.TryGetValue(settlementStringId, out num)) ? num : defaultValue);
			}
			return result;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00038244 File Offset: 0x00036444
		public bool IsCityScoreExists(string kingdomStringId, string settlementStringId)
		{
			return !string.IsNullOrWhiteSpace(kingdomStringId) && !string.IsNullOrWhiteSpace(settlementStringId) && this._kingdomCity.ContainsKey(kingdomStringId) && this._kingdomCity[kingdomStringId].Weights.ContainsKey(settlementStringId);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00038290 File Offset: 0x00036490
		public int BatchAddOrUpdateCityScores(string kingdomStringId, Dictionary<string, float> settlementScores)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || settlementScores == null || settlementScores.Count == 0;
			int result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("批量操作失败：王国StringId为空或待操作数据为空");
				}
				result = 0;
			}
			else
			{
				int num = 0;
				foreach (KeyValuePair<string, float> keyValuePair in settlementScores)
				{
					bool flag2 = this.AddOrUpdateCityScore(kingdomStringId, keyValuePair.Key, keyValuePair.Value);
					if (flag2)
					{
						num++;
					}
				}
				ILogger instance2 = TKLog.Instance;
				if (instance2 != null)
				{
					instance2.Debug(string.Format("[{0}] 批量操作完成 | 总数量：{1} | 成功：{2}", kingdomStringId, settlementScores.Count, num));
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0003836C File Offset: 0x0003656C
		public int BatchRemoveCityScores(string kingdomStringId, List<string> settlementStringIds)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || settlementStringIds == null || settlementStringIds.Count == 0;
			int result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("批量删除失败：王国StringId为空或待删除列表为空");
				}
				result = 0;
			}
			else
			{
				int num = 0;
				foreach (string settlementStringId in settlementStringIds)
				{
					bool flag2 = this.RemoveCityScore(kingdomStringId, settlementStringId);
					if (flag2)
					{
						num++;
					}
				}
				ILogger instance2 = TKLog.Instance;
				if (instance2 != null)
				{
					instance2.Debug(string.Format("[{0}] 批量删除完成 | 总数量：{1} | 成功：{2}", kingdomStringId, settlementStringIds.Count, num));
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00038438 File Offset: 0x00036638
		public bool RemoveKingdomAllScores(string kingdomStringId)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId);
			bool result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("删除王国失败：王国StringId为空");
				}
				result = false;
			}
			else
			{
				bool flag2 = this._kingdomCity.Remove(kingdomStringId);
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Debug("王国[" + kingdomStringId + "]所有分数已删除");
					}
					result = true;
				}
				else
				{
					ILogger instance3 = TKLog.Instance;
					if (instance3 != null)
					{
						instance3.Debug("删除失败：王国[" + kingdomStringId + "]不存在");
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x000384C8 File Offset: 0x000366C8
		public Dictionary<string, float> GetAllCityScoresForKingdom(string kingdomStringId)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || !this._kingdomCity.ContainsKey(kingdomStringId);
			Dictionary<string, float> result;
			if (flag)
			{
				result = new Dictionary<string, float>();
			}
			else
			{
				result = (from kvp in this._kingdomCity[kingdomStringId].Weights
				orderby kvp.Value descending
				select kvp).ToDictionary((KeyValuePair<string, float> kvp) => kvp.Key, (KeyValuePair<string, float> kvp) => kvp.Value);
			}
			return result;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00038578 File Offset: 0x00036778
		public float GetKingdomTotalScore(string kingdomStringId)
		{
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || !this._kingdomCity.ContainsKey(kingdomStringId);
			float result;
			if (flag)
			{
				result = 0f;
			}
			else
			{
				result = this._kingdomCity[kingdomStringId].Weights.Values.Sum();
			}
			return result;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000385CC File Offset: 0x000367CC
		public bool AddOrUpdateCityScore(Kingdom kingdom, Settlement settlement, float score)
		{
			bool flag = kingdom == null || settlement == null;
			bool result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("新增/修改失败：王国或城镇对象为空");
				}
				result = false;
			}
			else
			{
				result = this.AddOrUpdateCityScore(kingdom.StringId, settlement.StringId, score);
			}
			return result;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0003861C File Offset: 0x0003681C
		public bool RemoveCityScore(Kingdom kingdom, Settlement settlement)
		{
			bool flag = kingdom == null || settlement == null;
			bool result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("删除失败：王国或城镇对象为空");
				}
				result = false;
			}
			else
			{
				result = this.RemoveCityScore(kingdom.StringId, settlement.StringId);
			}
			return result;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0003866C File Offset: 0x0003686C
		public float GetCityScore(Kingdom kingdom, Settlement settlement, float defaultValue = 0f)
		{
			bool flag = kingdom == null || settlement == null;
			float result;
			if (flag)
			{
				result = defaultValue;
			}
			else
			{
				result = this.GetCityScore(kingdom.StringId, settlement.StringId, defaultValue);
			}
			return result;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000386A4 File Offset: 0x000368A4
		public Dictionary<Settlement, float> ConvertToObjectDictionary(string kingdomStringId)
		{
			Dictionary<Settlement, float> dictionary = new Dictionary<Settlement, float>();
			bool flag = string.IsNullOrWhiteSpace(kingdomStringId) || !this._kingdomCity.ContainsKey(kingdomStringId);
			Dictionary<Settlement, float> result;
			if (flag)
			{
				result = dictionary;
			}
			else
			{
				foreach (KeyValuePair<string, float> keyValuePair in this._kingdomCity[kingdomStringId].Weights)
				{
					Settlement settlement = Settlement.Find(keyValuePair.Key);
					bool flag2 = settlement != null;
					if (flag2)
					{
						dictionary[settlement] = keyValuePair.Value;
					}
					else
					{
						ILogger instance = TKLog.Instance;
						if (instance != null)
						{
							instance.Debug("转换失败：城镇StringId[" + keyValuePair.Key + "]未找到对应对象");
						}
					}
				}
				result = dictionary;
			}
			return result;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00038788 File Offset: 0x00036988
		public void ClearAllScores()
		{
			int count = this._kingdomCity.Count;
			int num = this._kingdomCity.Sum((KeyValuePair<string, SettlementWeights> k) => k.Value.Weights.Count);
			this._kingdomCity.Clear();
			ILogger instance = TKLog.Instance;
			if (instance != null)
			{
				instance.Debug(string.Format("所有分数配置已清空 | 移除王国数：{0} | 移除城镇数：{1}", count, num));
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00038800 File Offset: 0x00036A00
		public List<string> GetAllKingdomStringIds()
		{
			return this._kingdomCity.Keys.ToList<string>();
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00038824 File Offset: 0x00036A24
		public void ValidateConfig()
		{
			foreach (KeyValuePair<string, SettlementWeights> keyValuePair in this._kingdomCity)
			{
				string kingdomId = keyValuePair.Key;
				Kingdom kingdom = Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == kingdomId);
				bool flag = kingdom == null;
				if (flag)
				{
					ILogger instance = TKLog.Instance;
					if (instance != null)
					{
						instance.Debug("配置验证警告：王国StringId[" + kingdomId + "]无对应对象");
					}
				}
				else
				{
					foreach (string text in keyValuePair.Value.Weights.Keys)
					{
						bool flag2 = Settlement.Find(text) == null;
						if (flag2)
						{
							ILogger instance2 = TKLog.Instance;
							if (instance2 != null)
							{
								instance2.Debug(string.Concat(new string[]
								{
									"配置验证警告：[",
									kingdomId,
									"] - 城镇StringId[",
									text,
									"]无对应对象"
								}));
							}
						}
					}
				}
			}
			ILogger instance3 = TKLog.Instance;
			if (instance3 != null)
			{
				instance3.Debug("配置验证完成");
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000389AC File Offset: 0x00036BAC
		public override void SyncData(IDataStore dataStore)
		{
			try
			{
				dataStore.SyncData<Dictionary<string, SettlementWeights>>("_kingdomCity", ref this._kingdomCity);
			}
			catch (Exception ex)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Error("存档同步失败：" + ex.Message + "\n" + ex.StackTrace);
				}
				this._kingdomCity = new Dictionary<string, SettlementWeights>();
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00038A1C File Offset: 0x00036C1C
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00038A4F File Offset: 0x00036C4F
		private void OnGameLoaded(CampaignGameStarter obj)
		{
			this.InitKingdomCityWeights(true);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00038A5A File Offset: 0x00036C5A
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			this.InitKingdomCityWeights(true);
		}

		// Token: 0x04000180 RID: 384
		[SaveableField(1)]
		private Dictionary<string, SettlementWeights> _kingdomCity = new Dictionary<string, SettlementWeights>();
	}
}
