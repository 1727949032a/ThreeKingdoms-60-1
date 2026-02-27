using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using MCM.Abstractions.Base.PerSave;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.Config;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors
{
	// Token: 0x020001E4 RID: 484
	public class LordRecruitmentBehavior : CampaignBehaviorBase
	{
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x0008DE30 File Offset: 0x0008C030
		public IReadOnlyDictionary<string, List<string>> HeroSpecialSolider
		{
			get
			{
				bool flag = !this._isHeroSpecialSoliderInitialized;
				if (flag)
				{
					this.InitHeroSpecialSolider(false);
				}
				return new ReadOnlyDictionary<string, List<string>>(this._heroSpecialSolider);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0008DE64 File Offset: 0x0008C064
		public IReadOnlyDictionary<string, List<string>> LeaderAllowedCultures
		{
			get
			{
				return new ReadOnlyDictionary<string, List<string>>(this._leaderAllowedCultures);
			}
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0008DE74 File Offset: 0x0008C074
		private bool InitHeroSpecialSolider(bool forceReInit = false)
		{
			bool flag = !forceReInit && this._isHeroSpecialSoliderInitialized;
			bool result;
			if (flag)
			{
				TKLog.Instance.Debug("[英雄特殊兵种] 字典已完成初始化，跳过重复初始化");
				result = true;
			}
			else
			{
				try
				{
					if (forceReInit)
					{
						this._heroSpecialSolider.Clear();
						TKLog.Instance.Debug("[英雄特殊兵种] 执行强制重新初始化，已清空原有字典数据");
					}
					Dictionary<string, List<CharacterObject>> dictionary = new Dictionary<string, List<CharacterObject>>
					{
						{
							"sg_spc_special_npc_shie",
							SoliderConstants.LordSpecialSoliderShiE
						},
						{
							"sg_spc_special_npc_caiwenji",
							SoliderConstants.LordSpecialSoliderCaiWenJi
						},
						{
							"lord_gongsunzan",
							SoliderConstants.LordSpecialSoliderGongSunZan
						},
						{
							"lord_lvbu",
							SoliderConstants.LordSpecialSoliderLvBu
						},
						{
							"lord_gaoshun",
							SoliderConstants.LordSpecialSoliderGaoShun
						},
						{
							"lord_machao",
							SoliderConstants.LordSpecialSoliderMaChao
						},
						{
							"lord_chendao",
							SoliderConstants.LordSpecialSoliderChenDao
						},
						{
							"lord_juyi",
							SoliderConstants.LordSpecialSoliderJuYi
						},
						{
							"lord_zhanghe",
							SoliderConstants.LordSpecialSoliderZhangHe
						},
						{
							"lord_ganning",
							SoliderConstants.LordSpecialSoliderGanNing
						},
						{
							"lord_caocao",
							SoliderConstants.LordSpecialSoliderCaoCao
						},
						{
							"lord_liubei",
							SoliderConstants.LordSpecialSoliderLiuBei
						},
						{
							"lord_guanyu",
							SoliderConstants.LordSpecialSoliderGuanYu
						},
						{
							"lord_liuxie",
							SoliderConstants.LordSpecialSoliderLiuXie
						},
						{
							"lord_liuchong",
							SoliderConstants.LordSpecialSoliderLiuChong
						}
					};
					foreach (KeyValuePair<string, List<CharacterObject>> keyValuePair in dictionary)
					{
						bool flag2 = string.IsNullOrEmpty(keyValuePair.Key);
						if (flag2)
						{
							TKLog.Instance.Warning("[英雄特殊兵种] 初始化跳过：英雄ID为空");
						}
						else
						{
							bool flag3 = keyValuePair.Value == null || keyValuePair.Value.Count == 0;
							if (flag3)
							{
								TKLog.Instance.Warning("[英雄特殊兵种] 初始化跳过：" + keyValuePair.Key + " 的兵种列表为空");
							}
							else
							{
								List<string> list = (from s in keyValuePair.Value
								where s != null
								select s.StringId).ToList<string>();
								bool flag4 = list.Count == 0;
								if (flag4)
								{
									TKLog.Instance.Warning("[英雄特殊兵种] 初始化跳过：" + keyValuePair.Key + " 的兵种列表无有效兵种");
								}
								else
								{
									this._heroSpecialSolider[keyValuePair.Key] = list;
								}
							}
						}
					}
					this._isHeroSpecialSoliderInitialized = true;
					TKLog.Instance.Information(string.Format("[英雄特殊兵种] 字典初始化完成，共加载 {0} 个英雄的特殊兵种配置", this._heroSpecialSolider.Count));
					result = true;
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("[英雄特殊兵种] 字典初始化失败：" + ex.Message + "\n" + ex.StackTrace);
					if (this._heroSpecialSolider == null)
					{
						this._heroSpecialSolider = new Dictionary<string, List<string>>();
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0008E1C0 File Offset: 0x0008C3C0
		public bool InitLeaderAllowedCultures(bool forceReInit = false)
		{
			bool flag = !forceReInit && this._isLeaderAllowedCulturesInitialized;
			bool result;
			if (flag)
			{
				TKLog.Instance.Debug("[领袖文化配置] 字典已完成初始化，跳过重复初始化");
				result = true;
			}
			else
			{
				try
				{
					if (forceReInit)
					{
						this._leaderAllowedCultures.Clear();
						TKLog.Instance.Debug("[领袖文化配置] 执行强制重新初始化，已清空原有字典数据");
					}
					Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>
					{
						{
							"lord_liubei",
							new List<string>
							{
								"xuzhou"
							}
						},
						{
							"lord_guanyu",
							new List<string>
							{
								"xuzhou"
							}
						},
						{
							"lord_zhangfei",
							new List<string>
							{
								"xuzhou"
							}
						},
						{
							"lord_lijue",
							new List<string>
							{
								"yongliang"
							}
						},
						{
							"lord_guosi",
							new List<string>
							{
								"yongliang"
							}
						},
						{
							"lord_fanchou",
							new List<string>
							{
								"yongliang"
							}
						},
						{
							"lord_jiaxu",
							new List<string>
							{
								"yongliang"
							}
						},
						{
							"lord_zhangyan",
							new List<string>
							{
								"huangjin_bandits"
							}
						},
						{
							"lord_yudu",
							new List<string>
							{
								"huangjin_bandits"
							}
						},
						{
							"lord_bairao",
							new List<string>
							{
								"huangjin_bandits"
							}
						},
						{
							"lord_yangfeng",
							new List<string>
							{
								"huangjin_bandits"
							}
						},
						{
							"lord_liyue",
							new List<string>
							{
								"huangjin_bandits"
							}
						},
						{
							"lord_xuhuang",
							new List<string>
							{
								"huangjin_bandits"
							}
						},
						{
							"lord_caocao",
							new List<string>
							{
								"yanzhou"
							}
						},
						{
							"lord_gongsunzan",
							new List<string>
							{
								"youzhou"
							}
						},
						{
							"lord_lvbu",
							new List<string>
							{
								"bingzhou"
							}
						},
						{
							"lord_gaoshun",
							new List<string>
							{
								"bingzhou"
							}
						},
						{
							"lord_machao",
							new List<string>
							{
								"yongliang"
							}
						},
						{
							"lord_chendao",
							new List<string>
							{
								"xuzhou"
							}
						},
						{
							"lord_juyi",
							new List<string>
							{
								"jizhou"
							}
						},
						{
							"lord_zhanghe",
							new List<string>
							{
								"jizhou"
							}
						},
						{
							"lord_ganning",
							new List<string>
							{
								"jingzhou"
							}
						},
						{
							"sg_spc_special_npc_shie",
							new List<string>
							{
								"sili"
							}
						},
						{
							"sg_spc_special_npc_caiwenji",
							new List<string>
							{
								"yangzhou"
							}
						}
					};
					foreach (KeyValuePair<string, List<string>> keyValuePair in dictionary)
					{
						bool flag2 = string.IsNullOrEmpty(keyValuePair.Key);
						if (flag2)
						{
							TKLog.Instance.Warning("[领袖文化配置] 初始化跳过：英雄ID为空");
						}
						else
						{
							bool flag3 = keyValuePair.Value == null || keyValuePair.Value.Count == 0;
							if (flag3)
							{
								TKLog.Instance.Warning("[领袖文化配置] 初始化跳过：" + keyValuePair.Key + " 的文化列表为空");
							}
							else
							{
								List<string> list = (from c in keyValuePair.Value
								where !string.IsNullOrWhiteSpace(c)
								select c).ToList<string>();
								bool flag4 = list.Count == 0;
								if (flag4)
								{
									TKLog.Instance.Warning("[领袖文化配置] 初始化跳过：" + keyValuePair.Key + " 的文化列表无有效文化ID");
								}
								else
								{
									this._leaderAllowedCultures[keyValuePair.Key] = list;
								}
							}
						}
					}
					this._isLeaderAllowedCulturesInitialized = true;
					TKLog.Instance.Information(string.Format("[领袖文化配置] 字典初始化完成，共加载 {0} 个领袖的文化配置", this._leaderAllowedCultures.Count));
					result = true;
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error("[领袖文化配置] 字典初始化失败：" + ex.Message + "\n" + ex.StackTrace);
					if (this._leaderAllowedCultures == null)
					{
						this._leaderAllowedCultures = new Dictionary<string, List<string>>();
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0008E6A0 File Offset: 0x0008C8A0
		public List<string> GetHeroSpecialSoliders(string heroId)
		{
			bool flag = string.IsNullOrEmpty(heroId);
			List<string> result;
			if (flag)
			{
				TKLog.Instance.Warning("[英雄特殊兵种] 获取失败：英雄ID不能为空");
				result = new List<string>();
			}
			else
			{
				bool flag2 = !this._isHeroSpecialSoliderInitialized;
				if (flag2)
				{
					this.InitHeroSpecialSolider(false);
				}
				List<string> list;
				bool flag3 = this._heroSpecialSolider.TryGetValue(heroId, out list);
				if (flag3)
				{
					List<string> list2;
					if (list == null)
					{
						list2 = null;
					}
					else
					{
						list2 = (from s in list
						where s != null
						select s).ToList<string>();
					}
					result = (list2 ?? new List<string>());
				}
				else
				{
					TKLog.Instance.Debug("[英雄特殊兵种] " + heroId + " 无特殊兵种配置");
					result = new List<string>();
				}
			}
			return result;
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0008E760 File Offset: 0x0008C960
		public List<CharacterObject> GetHeroSpecialSoliderObjects(string heroId)
		{
			List<string> heroSpecialSoliders = this.GetHeroSpecialSoliders(heroId);
			bool flag = heroSpecialSoliders.Count > 0;
			if (flag)
			{
				TKLog.Instance.Debug(string.Format("[英雄特殊兵种转换] {0} 有兵种ID列表，{1}", heroId, heroSpecialSoliders));
			}
			List<CharacterObject> list = new List<CharacterObject>();
			bool flag2 = heroSpecialSoliders.Count == 0;
			List<CharacterObject> result;
			if (flag2)
			{
				TKLog.Instance.Debug("[英雄特殊兵种转换] " + heroId + " 无兵种ID列表，返回空对象列表");
				result = list;
			}
			else
			{
				foreach (string text in heroSpecialSoliders)
				{
					try
					{
						bool flag3 = string.IsNullOrEmpty(text);
						if (flag3)
						{
							TKLog.Instance.Warning("[英雄特殊兵种转换] " + heroId + " 存在空的兵种ID，已跳过");
						}
						else
						{
							CharacterObject characterObject = CharacterObject.Find(text);
							bool flag4 = characterObject != null;
							if (flag4)
							{
								list.Add(characterObject);
								TKLog.Instance.Debug(string.Concat(new string[]
								{
									"[英雄特殊兵种转换] ",
									heroId,
									" - 成功转换兵种ID ",
									text,
									" 为对象"
								}));
							}
							else
							{
								TKLog.Instance.Warning("[英雄特殊兵种转换] " + heroId + " - 未找到对应兵种：" + text);
							}
						}
					}
					catch (Exception ex)
					{
						TKLog.Instance.Error(string.Concat(new string[]
						{
							"[英雄特殊兵种转换] ",
							heroId,
							" - 转换兵种ID ",
							text,
							" 时出错：",
							ex.Message,
							"\n",
							ex.StackTrace
						}));
					}
				}
				TKLog.Instance.Debug(string.Format("[英雄特殊兵种转换] {0} 共转换出 {1} 个有效兵种对象（原始ID数量：{2}）", heroId, list.Count, heroSpecialSoliders.Count));
				result = list;
			}
			return result;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0008E974 File Offset: 0x0008CB74
		public IReadOnlyDictionary<string, List<string>> GetAllHeroSpecialSoliders()
		{
			bool flag = !this._isHeroSpecialSoliderInitialized;
			if (flag)
			{
				this.InitHeroSpecialSolider(false);
			}
			return new ReadOnlyDictionary<string, List<string>>(this._heroSpecialSolider);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0008E9A8 File Offset: 0x0008CBA8
		public bool HasHeroSpecialSoliders(string heroId)
		{
			bool flag = string.IsNullOrEmpty(heroId) || !this._isHeroSpecialSoliderInitialized;
			return !flag && (this._heroSpecialSolider.ContainsKey(heroId) && this._heroSpecialSolider[heroId] != null) && this._heroSpecialSolider[heroId].Count > 0;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0008EA0C File Offset: 0x0008CC0C
		public List<string> GetAllHeroIdsWithSpecialSoliders()
		{
			bool flag = !this._isHeroSpecialSoliderInitialized;
			if (flag)
			{
				this.InitHeroSpecialSolider(false);
			}
			return this._heroSpecialSolider.Keys.ToList<string>();
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0008EA48 File Offset: 0x0008CC48
		public bool AddHeroSpecialSolider(string heroId, string singleSoldier, bool allowDuplicate = false)
		{
			bool flag = !this._isHeroSpecialSoliderInitialized;
			if (flag)
			{
				this.InitHeroSpecialSolider(false);
			}
			bool flag2 = string.IsNullOrEmpty(heroId);
			if (flag2)
			{
				TKLog.Instance.Error("[英雄特殊兵种] 添加单个兵种失败：英雄ID不能为空");
				throw new ArgumentNullException("heroId", "英雄ID不能为空");
			}
			bool flag3 = singleSoldier == null;
			if (flag3)
			{
				TKLog.Instance.Error("[英雄特殊兵种] 添加单个兵种失败：" + heroId + " 的兵种对象不能为空");
				throw new ArgumentNullException("singleSoldier", "兵种对象不能为空");
			}
			bool result;
			try
			{
				bool flag4 = this._heroSpecialSolider.ContainsKey(heroId);
				if (flag4)
				{
					List<string> list = this._heroSpecialSolider[heroId];
					bool flag5 = !allowDuplicate && list.Contains(singleSoldier);
					if (flag5)
					{
						TKLog.Instance.Debug(string.Concat(new string[]
						{
							"[英雄特殊兵种] ",
							heroId,
							" 已存在兵种 ",
							singleSoldier,
							"，跳过重复添加"
						}));
						return true;
					}
					list.Add(singleSoldier);
					TKLog.Instance.Debug(string.Format("[英雄特殊兵种] 已为 {0} 追加单个兵种：{1}（当前总数：{2}）", heroId, singleSoldier, list.Count));
				}
				else
				{
					List<string> value = new List<string>
					{
						singleSoldier
					};
					this._heroSpecialSolider.Add(heroId, value);
					TKLog.Instance.Debug("[英雄特殊兵种] 为 " + heroId + " 新建兵种列表，添加首个兵种：" + singleSoldier);
				}
				result = true;
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Concat(new string[]
				{
					"[英雄特殊兵种] 为 ",
					heroId,
					" 添加单个兵种 ",
					singleSoldier,
					" 时异常：",
					ex.Message,
					"\n",
					ex.StackTrace
				}));
				result = false;
			}
			return result;
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0008EC20 File Offset: 0x0008CE20
		public bool AddHeroSpecialSolider(string heroId, List<string> specialSoldiers, bool overwriteIfExists = true)
		{
			bool flag = !this._isHeroSpecialSoliderInitialized;
			if (flag)
			{
				this.InitHeroSpecialSolider(false);
			}
			bool flag2 = string.IsNullOrEmpty(heroId);
			if (flag2)
			{
				TKLog.Instance.Error("[英雄特殊兵种] 添加失败：英雄ID不能为空");
				throw new ArgumentNullException("heroId", "英雄ID不能为空");
			}
			bool flag3 = specialSoldiers == null || specialSoldiers.Count == 0;
			if (flag3)
			{
				TKLog.Instance.Error("[英雄特殊兵种] 添加失败：" + heroId + " 的兵种列表不能为空且必须包含至少一个兵种");
				throw new ArgumentNullException("specialSoldiers", "兵种列表不能为空且必须包含至少一个兵种");
			}
			bool result;
			try
			{
				List<string> list = (from s in specialSoldiers
				where s != null
				select s).ToList<string>();
				bool flag4 = list.Count == 0;
				if (flag4)
				{
					TKLog.Instance.Warning("[英雄特殊兵种] 添加失败：" + heroId + " 的兵种列表中无有效兵种");
					result = false;
				}
				else
				{
					bool flag5 = this._heroSpecialSolider.ContainsKey(heroId);
					if (flag5)
					{
						if (overwriteIfExists)
						{
							this._heroSpecialSolider[heroId] = list;
							TKLog.Instance.Debug(string.Format("[英雄特殊兵种] 已覆盖 {0} 的特殊兵种配置（共{1}个兵种）", heroId, list.Count));
							return true;
						}
						TKLog.Instance.Error("[英雄特殊兵种] 添加失败：" + heroId + " 已存在特殊兵种配置，如需覆盖请设置overwriteIfExists=true");
					}
					this._heroSpecialSolider.Add(heroId, list);
					TKLog.Instance.Debug(string.Format("[英雄特殊兵种] 成功添加 {0} 的特殊兵种配置（共{1}个兵种）", heroId, list.Count));
					result = true;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Concat(new string[]
				{
					"[英雄特殊兵种] 添加 ",
					heroId,
					" 时发生异常：",
					ex.Message,
					"\n",
					ex.StackTrace
				}));
				result = false;
			}
			return result;
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0008EE20 File Offset: 0x0008D020
		public bool RemoveHeroSpecialSolider(string heroId, CharacterObject soldierToRemove, bool removeAllOccurrences = true, bool silentFail = false)
		{
			bool flag = !this._isHeroSpecialSoliderInitialized;
			if (flag)
			{
				this.InitHeroSpecialSolider(false);
			}
			bool flag2 = string.IsNullOrEmpty(heroId);
			bool result;
			if (flag2)
			{
				bool flag3 = !silentFail;
				if (flag3)
				{
					TKLog.Instance.Error("[英雄特殊兵种] 移除单个兵种失败：英雄ID不能为空");
				}
				result = false;
			}
			else
			{
				bool flag4 = soldierToRemove == null;
				if (flag4)
				{
					bool flag5 = !silentFail;
					if (flag5)
					{
						TKLog.Instance.Error("[英雄特殊兵种] 移除单个兵种失败：" + heroId + " 的目标兵种对象不能为空");
					}
					result = false;
				}
				else
				{
					try
					{
						bool flag6 = !this._heroSpecialSolider.ContainsKey(heroId);
						if (flag6)
						{
							bool flag7 = !silentFail;
							if (flag7)
							{
								TKLog.Instance.Warning("[英雄特殊兵种] 移除单个兵种失败：" + heroId + " 无特殊兵种配置");
							}
							result = false;
						}
						else
						{
							List<string> list = this._heroSpecialSolider[heroId];
							bool flag8 = list == null || list.Count == 0;
							if (flag8)
							{
								bool flag9 = !silentFail;
								if (flag9)
								{
									TKLog.Instance.Warning("[英雄特殊兵种] 移除单个兵种失败：" + heroId + " 的兵种列表为空");
								}
								this._heroSpecialSolider.Remove(heroId);
								result = false;
							}
							else
							{
								int num = 0;
								if (removeAllOccurrences)
								{
									num = list.RemoveAll((string s) => s != null && s == soldierToRemove.StringId);
								}
								else
								{
									string text = list.FirstOrDefault((string s) => s != null && s == soldierToRemove.StringId);
									bool flag10 = text != null;
									if (flag10)
									{
										list.Remove(text);
										num = 1;
									}
								}
								bool flag11 = list.Count == 0;
								if (flag11)
								{
									this._heroSpecialSolider.Remove(heroId);
									bool flag12 = !silentFail;
									if (flag12)
									{
										TKLog.Instance.Debug("[英雄特殊兵种] " + heroId + " 的所有兵种已被移除，清理该英雄的配置项");
									}
								}
								bool flag13 = num > 0;
								if (flag13)
								{
									TKLog.Instance.Debug(string.Format("[英雄特殊兵种] 成功从 {0} 的兵种列表中移除 {1} 个 {2} 兵种", heroId, num, soldierToRemove.Name));
									result = true;
								}
								else
								{
									bool flag14 = !silentFail;
									if (flag14)
									{
										TKLog.Instance.Warning(string.Format("[英雄特殊兵种] 移除单个兵种失败：{0} 的兵种列表中未找到 {1}", heroId, soldierToRemove.Name));
									}
									result = false;
								}
							}
						}
					}
					catch (Exception ex)
					{
						bool flag15 = !silentFail;
						if (flag15)
						{
							ILogger instance = TKLog.Instance;
							string format = "[英雄特殊兵种] 从 {0} 移除单个兵种 {1} 时异常：{2}\n{3}";
							object[] array = new object[4];
							array[0] = heroId;
							int num2 = 1;
							CharacterObject soldierToRemove2 = soldierToRemove;
							array[num2] = ((soldierToRemove2 != null) ? soldierToRemove2.Name : null);
							array[2] = ex.Message;
							array[3] = ex.StackTrace;
							instance.Error(string.Format(format, array));
						}
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0008F0F0 File Offset: 0x0008D2F0
		public void AddAllowedCulturesForLeader(string leaderStringId, List<string> cultureStringIds)
		{
			bool flag = cultureStringIds == null || !cultureStringIds.Any<string>();
			if (flag)
			{
				TKLog.Instance.Error("批量添加领袖允许文化失败：文化列表为空");
			}
			else
			{
				foreach (string cultureStringId in cultureStringIds)
				{
					this.AddAllowedCultureForLeader(leaderStringId, cultureStringId);
				}
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0008F16C File Offset: 0x0008D36C
		public bool AddAllowedCultureForLeader(string leaderStringId, string cultureStringId)
		{
			bool flag = string.IsNullOrEmpty(leaderStringId) || string.IsNullOrEmpty(cultureStringId);
			bool result;
			if (flag)
			{
				TKLog.Instance.Error("添加领袖允许文化失败：领袖ID/文化ID不能为空");
				result = false;
			}
			else
			{
				bool flag2 = this._leaderAllowedCultures.ContainsKey(leaderStringId);
				if (flag2)
				{
					bool flag3 = !this._leaderAllowedCultures[leaderStringId].Contains(cultureStringId, StringComparer.OrdinalIgnoreCase);
					if (flag3)
					{
						this._leaderAllowedCultures[leaderStringId].Add(cultureStringId);
						TKLog.Instance.Debug(string.Concat(new string[]
						{
							"成功为领袖",
							leaderStringId,
							"添加允许文化：",
							cultureStringId,
							"，当前允许文化：",
							string.Join(",", this.LeaderAllowedCultures[leaderStringId])
						}));
						result = true;
					}
					else
					{
						TKLog.Instance.Warning(string.Concat(new string[]
						{
							"领袖",
							leaderStringId,
							"已包含允许文化：",
							cultureStringId,
							"，无需重复添加"
						}));
						result = true;
					}
				}
				else
				{
					this._leaderAllowedCultures.Add(leaderStringId, new List<string>
					{
						cultureStringId
					});
					TKLog.Instance.Debug("领袖" + leaderStringId + "不存在，已新建并添加允许文化：" + cultureStringId);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0008F2B8 File Offset: 0x0008D4B8
		public bool RemoveAllowedCultureForLeader(string leaderStringId, string cultureStringId)
		{
			bool flag = string.IsNullOrEmpty(leaderStringId) || string.IsNullOrEmpty(cultureStringId);
			bool result;
			if (flag)
			{
				TKLog.Instance.Error("移除领袖允许文化失败：领袖ID/文化ID不能为空");
				result = false;
			}
			else
			{
				bool flag2 = this._leaderAllowedCultures.ContainsKey(leaderStringId);
				if (flag2)
				{
					bool flag3 = this._leaderAllowedCultures[leaderStringId].Remove(cultureStringId);
					if (flag3)
					{
						TKLog.Instance.Debug("成功为领袖" + leaderStringId + "移除允许文化：" + cultureStringId);
						bool flag4 = this._leaderAllowedCultures[leaderStringId].Count == 0;
						if (flag4)
						{
							this._leaderAllowedCultures.Remove(leaderStringId);
							TKLog.Instance.Debug("领袖" + leaderStringId + "的允许文化列表为空，已从字典中移除");
						}
						result = true;
					}
					else
					{
						TKLog.Instance.Warning(string.Concat(new string[]
						{
							"领袖",
							leaderStringId,
							"未包含允许文化：",
							cultureStringId,
							"，移除失败"
						}));
						result = false;
					}
				}
				else
				{
					TKLog.Instance.Warning("领袖" + leaderStringId + "不存在，移除文化失败");
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0008F3DC File Offset: 0x0008D5DC
		public void ClearAllowedCulturesForLeader(string leaderStringId)
		{
			bool flag = this._leaderAllowedCultures.Remove(leaderStringId);
			if (flag)
			{
				TKLog.Instance.Debug("成功清空领袖" + leaderStringId + "的所有允许文化，并从字典中移除");
			}
			else
			{
				TKLog.Instance.Warning("领袖" + leaderStringId + "不存在，清空失败");
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0008F438 File Offset: 0x0008D638
		public List<string> GetAllowedCulturesForLeader(string leaderStringId)
		{
			bool flag = string.IsNullOrEmpty(leaderStringId);
			List<string> result;
			if (flag)
			{
				TKLog.Instance.Error("查询领袖允许文化失败：领袖ID不能为空");
				result = new List<string>();
			}
			else
			{
				List<string> collection;
				bool flag2 = this._leaderAllowedCultures.TryGetValue(leaderStringId, out collection);
				if (flag2)
				{
					List<string> list = new List<string>(collection);
					TKLog.Instance.Debug("成功查询领袖" + leaderStringId + "的允许文化列表：" + ((list.Count > 0) ? string.Join(",", list) : "无"));
					result = list;
				}
				else
				{
					TKLog.Instance.Warning("领袖" + leaderStringId + "不存在，返回空文化列表");
					result = new List<string>();
				}
			}
			return result;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0008F4E8 File Offset: 0x0008D6E8
		public static CharacterObject GetTroopById(string troopId)
		{
			bool flag = string.IsNullOrEmpty(troopId);
			CharacterObject result;
			if (flag)
			{
				TKLog.Instance.Warning("[兵种查找] 兵种ID为空，返回默认新兵");
				result = CharacterObject.Find("empire_recruit");
			}
			else
			{
				CharacterObject characterObject = CharacterObject.Find(troopId);
				bool flag2 = characterObject == null;
				if (flag2)
				{
					TKLog.Instance.Warning("[兵种查找] 未找到ID为 " + troopId + " 的兵种，返回默认新兵");
					result = CharacterObject.Find("empire_recruit");
				}
				else
				{
					TKLog.Instance.Debug(string.Format("[兵种查找] 成功找到兵种：{0}（ID：{1}）", characterObject.Name, troopId));
					result = characterObject;
				}
			}
			return result;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0008F578 File Offset: 0x0008D778
		public List<CharacterObject> GetTroopsByIds(List<string> troopIds, bool ignoreNullId = true)
		{
			bool flag = troopIds == null || !troopIds.Any<string>();
			List<CharacterObject> result;
			if (flag)
			{
				TKLog.Instance.Warning("[批量兵种查找] 兵种ID列表为空，返回空列表");
				result = new List<CharacterObject>();
			}
			else
			{
				TKLog.Instance.Debug(string.Format("[批量兵种查找] 开始处理 {0} 个兵种ID", troopIds.Count));
				List<CharacterObject> list = new List<CharacterObject>();
				foreach (string text in troopIds)
				{
					try
					{
						bool flag2 = ignoreNullId && string.IsNullOrEmpty(text);
						if (flag2)
						{
							TKLog.Instance.Debug("[批量兵种查找] 检测到空ID，已忽略（ignoreNullId=true）");
						}
						else
						{
							CharacterObject troopById = LordRecruitmentBehavior.GetTroopById(text);
							list.Add(troopById);
						}
					}
					catch (Exception ex)
					{
						TKLog.Instance.Error(string.Concat(new string[]
						{
							"[批量兵种查找] 处理ID ",
							text,
							" 时异常：",
							ex.Message,
							"\n",
							ex.StackTrace
						}));
						list.Add(CharacterObject.Find("empire_recruit"));
					}
				}
				int num = list.Count((CharacterObject t) => t != null && t.StringId != "empire_recruit");
				int num2 = list.Count((CharacterObject t) => ((t != null) ? t.StringId : null) == "empire_recruit");
				TKLog.Instance.Information(string.Format("[批量兵种查找] 处理完成：成功找到 {0} 个，默认填充 {1} 个，总计 {2} 个", num, num2, list.Count));
				result = list;
			}
			return result;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0008F748 File Offset: 0x0008D948
		public List<CharacterObject> GetUniqueTroopsByIds(List<string> troopIds)
		{
			List<CharacterObject> troopsByIds = this.GetTroopsByIds(troopIds, true);
			List<CharacterObject> list = (from t in troopsByIds
			group t by t.StringId into g
			select g.First<CharacterObject>()).ToList<CharacterObject>();
			TKLog.Instance.Debug(string.Format("[批量兵种查找] 去重后：{0} → {1} 个兵种", troopsByIds.Count, list.Count));
			return list;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x0008F7E0 File Offset: 0x0008D9E0
		public List<CharacterObject> GetTroopsByLordId(string lordStringId)
		{
			List<CharacterObject> result;
			try
			{
				List<string> allowedCulturesForLeader = this.GetAllowedCulturesForLeader(lordStringId);
				bool flag = allowedCulturesForLeader.Count == 0;
				if (flag)
				{
					TKLog.Instance.Debug("[领主兵种工具] 领主" + lordStringId + "无对应文化，返回空兵种列表");
					result = new List<CharacterObject>();
				}
				else
				{
					bool flag2 = allowedCulturesForLeader.Count == 0;
					if (flag2)
					{
						TKLog.Instance.Warning("[领主兵种工具] 文化" + string.Join(",", allowedCulturesForLeader) + "无对应兵种ID");
						result = new List<CharacterObject>();
					}
					else
					{
						List<CharacterObject> list = new List<CharacterObject>();
						foreach (string text in allowedCulturesForLeader)
						{
							bool flag3 = string.IsNullOrEmpty(text);
							if (!flag3)
							{
								CharacterObject characterObject = CharacterObject.Find(text);
								bool flag4 = characterObject != null;
								if (flag4)
								{
									list.Add(characterObject);
								}
								else
								{
									TKLog.Instance.Warning("[领主兵种工具] 无法找到兵种ID为" + text + "的CharacterObject");
								}
							}
						}
						TKLog.Instance.Debug(string.Format("[领主兵种工具] 领主{0}对应的兵种数量：{1}", lordStringId, list.Count));
						result = list;
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[领主兵种工具] 获取领主兵种列表异常：" + ex.Message + "\n" + ex.StackTrace);
				result = new List<CharacterObject>();
			}
			return result;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0008F97C File Offset: 0x0008DB7C
		public static List<CharacterObject> GetTroopsByCultureIds(List<string> cultureIds)
		{
			List<CharacterObject> result;
			try
			{
				bool flag = cultureIds == null || cultureIds.Count == 0;
				if (flag)
				{
					TKLog.Instance.Warning("[领主兵种工具] 文化StringId列表为空，返回空兵种列表");
					result = new List<CharacterObject>();
				}
				else
				{
					List<CharacterObject> list = new List<CharacterObject>();
					foreach (string text in cultureIds)
					{
						bool flag2 = string.IsNullOrEmpty(text);
						if (!flag2)
						{
							CharacterObject characterObject = CharacterObject.Find(text);
							bool flag3 = characterObject != null;
							if (flag3)
							{
								list.Add(characterObject);
							}
							else
							{
								TKLog.Instance.Warning("[领主兵种工具] 无法找到兵种ID为" + text + "的CharacterObject");
							}
						}
					}
					TKLog.Instance.Debug(string.Format("[领主兵种工具] 文化{0}对应的兵种数量：{1}", string.Join(",", cultureIds), list.Count));
					result = list;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("[领主兵种工具] 通过文化获取兵种异常：" + ex.Message + "\n" + ex.StackTrace);
				result = new List<CharacterObject>();
			}
			return result;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0008FABC File Offset: 0x0008DCBC
		private void LordRecruitment1SpecialTroop(Hero hero, HeroTrainStrategyManager.TrainingStrategy strategyRecord)
		{
			HeroTrainStrategyManager.HeroStrategy(hero, strategyRecord);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0008FAC8 File Offset: 0x0008DCC8
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.OnHourlyTick));
			CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnHeroKilled));
			CampaignEvents.CollectLootsEvent.AddNonSerializedListener(this, new Action<MapEvent, PartyBase, Dictionary<PartyBase, ItemRoster>, ItemRoster, MBList<TroopRosterElement>, float>(this.CollectLoots));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.OnWeeklyTick));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.OnDailyTickSettlement));
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChangedEvent));
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0008FBAE File Offset: 0x0008DDAE
		private void OnGameLoaded(CampaignGameStarter obj)
		{
			this.InitHeroSpecialSolider(false);
			this.InitLeaderAllowedCultures(false);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0008FBC1 File Offset: 0x0008DDC1
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			this.InitHeroSpecialSolider(false);
			this.InitLeaderAllowedCultures(false);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x0008FBD4 File Offset: 0x0008DDD4
		private void OnSettlementOwnerChangedEvent(Settlement settlement, bool arg2, Hero hero1, Hero hero2, Hero hero3, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			try
			{
				bool flag = settlement == null;
				if (flag)
				{
					this.RemoveYouYunWuWanZaHuQiElite();
				}
				else
				{
					bool flag2 = !LordRecruitmentBehavior.RequiredSettlementIds.Contains(settlement.StringId);
					if (!flag2)
					{
						Clan ownerClan = settlement.OwnerClan;
						Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
						bool flag3 = kingdom == null || !(kingdom.StringId == "caocao");
						if (flag3)
						{
							this.RemoveYouYunWuWanZaHuQiElite();
						}
						else
						{
							bool flag4 = this.CheckIfCaoCaoOwnsAllRequiredSettlements();
							bool flag5 = flag4;
							if (flag5)
							{
								this.AddYouYunWuWanZaHuQiElite(kingdom);
							}
							else
							{
								this.RemoveYouYunWuWanZaHuQiElite();
							}
						}
					}
				}
			}
			catch (Exception arg3)
			{
				TKLog.Instance.Debug(string.Format("LordRecruitment1Behavior|OnSettlementOwnerChangedEvent has err: {0}", arg3));
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0008FCA4 File Offset: 0x0008DEA4
		private bool CheckIfCaoCaoOwnsAllRequiredSettlements()
		{
			foreach (string text in LordRecruitmentBehavior.RequiredSettlementIds)
			{
				Settlement settlement = Settlement.Find(text);
				bool flag = settlement == null;
				if (flag)
				{
					TKLog.Instance.Debug("[曹操解锁兵种] 未找到城池: " + text);
					return false;
				}
				Clan ownerClan = settlement.OwnerClan;
				Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
				bool flag2 = kingdom == null || !(kingdom.StringId == "caocao");
				if (flag2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0008FD60 File Offset: 0x0008DF60
		private void AddYouYunWuWanZaHuQiElite(Kingdom settlementKingdom)
		{
			CharacterObject characterObject = CharacterObject.Find("youyunwuwanzahuqi_elite");
			bool flag = characterObject == null;
			if (flag)
			{
				TKLog.Instance.Debug("[曹操解锁兵种] 未找到特殊兵种: youyunwuwanzahuqi_elite");
			}
			else
			{
				this.AddAllowedCultureForLeader("lord_caocao", "youzhou");
				this.AddHeroSpecialSolider("lord_caocao", characterObject.StringId, false);
				Hero leader = settlementKingdom.Leader;
				bool flag2 = Campaign.Current.CampaignBehaviorManager.GetBehavior<OfficialPositionCoreBehavior>().TryPromoteHeroMilitaryPosition(leader, ref this._isPromote);
				bool flag3 = flag2;
				if (flag3)
				{
					this._isPromote = true;
				}
				TKLog.Instance.Debug("[曹操解锁兵种] 成功解锁幽丸杂胡骑精英");
			}
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0008FDFC File Offset: 0x0008DFFC
		private void RemoveYouYunWuWanZaHuQiElite()
		{
			CharacterObject characterObject = CharacterObject.Find("youyunwuwanzahuqi_elite");
			bool flag = characterObject == null;
			if (!flag)
			{
				this.RemoveAllowedCultureForLeader("lord_caocao", "youzhou");
				this.RemoveHeroSpecialSolider("lord_caocao", characterObject, true, false);
				TKLog.Instance.Debug("[曹操解锁兵种] 移除幽丸杂胡骑精英");
			}
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0008FE50 File Offset: 0x0008E050
		private void OnDailyTickSettlement(Settlement settlement)
		{
			try
			{
				bool flag = settlement == null;
				if (flag)
				{
					TKLog.Instance.Debug("定居点为空，跳过每日编练");
				}
				else
				{
					this.CleanupSettlementTargetItems(settlement);
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Debug(string.Format("定居点{0}编练异常：{1}", (settlement != null) ? settlement.Name : null, ex.Message));
			}
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0008FEC4 File Offset: 0x0008E0C4
		private void CleanupSettlementTargetItems(Settlement settlement)
		{
			bool flag = !settlement.IsTown || settlement.Party.MapEvent != null || settlement.Party.SiegeEvent != null;
			if (!flag)
			{
				ItemRoster itemRoster = settlement.ItemRoster;
				bool flag2 = itemRoster == null || itemRoster.Count == 0;
				if (!flag2)
				{
					for (int i = itemRoster.Count - 1; i >= 0; i--)
					{
						ItemRosterElement elementCopyAtIndex = itemRoster.GetElementCopyAtIndex(i);
						ItemObject item = elementCopyAtIndex.EquipmentElement.Item;
						bool flag3 = item == null;
						if (!flag3)
						{
							bool flag4 = this.IsTargetCleanupItem(item);
							if (flag4)
							{
								int amount = elementCopyAtIndex.Amount;
								itemRoster.AddToCounts(elementCopyAtIndex.EquipmentElement, -amount);
								TKLog.Instance.Debug(string.Format("{0} 清理物品：{1} × {2}", settlement.Name, item.Name, amount));
							}
						}
					}
				}
			}
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0008FFC4 File Offset: 0x0008E1C4
		private bool IsTargetCleanupItem(ItemObject item)
		{
			foreach (string text in SoliderConstants.SoliderListItemCategory)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(text);
				bool flag = @object != null && @object == item;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0009003C File Offset: 0x0008E23C
		private void ProcessAllSettlementResources()
		{
			foreach (Settlement settlement in Settlement.All)
			{
				bool flag = !this.IsSettlementValidForProcessing(settlement);
				if (!flag)
				{
					bool isTown = settlement.IsTown;
					if (isTown)
					{
						this.ProcessTownResourceProduction(settlement);
					}
					else
					{
						bool isCastle = settlement.IsCastle;
						if (isCastle)
						{
							this.ProcessCastleResourceProduction(settlement);
						}
					}
					bool flag2 = settlement.OwnerClan != Clan.PlayerClan;
					if (flag2)
					{
						this.ProcessAiResourceSelling(settlement);
					}
				}
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000900EC File Offset: 0x0008E2EC
		private bool IsSettlementValidForProcessing(Settlement settlement)
		{
			bool flag = settlement == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				PartyBase party = settlement.Party;
				bool flag2;
				if (((party != null) ? party.MapEvent : null) == null)
				{
					PartyBase party2 = settlement.Party;
					flag2 = (((party2 != null) ? party2.SiegeEvent : null) != null);
				}
				else
				{
					flag2 = true;
				}
				bool flag3 = flag2;
				result = (!flag3 && settlement.OwnerClan != null);
			}
			return result;
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00090148 File Offset: 0x0008E348
		private void ProcessTownResourceProduction(Settlement settlement)
		{
			Town town = settlement.Town;
			float prosperity = (town != null) ? town.Prosperity : 0f;
			Dictionary<int, int> productionCounts = this.CalculateBaseResourceProduction(prosperity, LordRecruitmentBehavior.TownProsperityBonus);
			this.AddSmithyWorkshopBonus(settlement, productionCounts);
			this.DistributeResourcesToSettlement(settlement, productionCounts, LordRecruitmentBehavior.TownAiResourceMax);
			bool flag = settlement.OwnerClan == Clan.PlayerClan;
			if (flag)
			{
				this.ShowPlayerNotification(settlement.Name.ToString());
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000901B8 File Offset: 0x0008E3B8
		private void ProcessCastleResourceProduction(Settlement settlement)
		{
			Town town = settlement.Town;
			float prosperity = (town != null) ? town.Prosperity : 0f;
			Dictionary<int, int> productionCounts = this.CalculateBaseResourceProduction(prosperity, LordRecruitmentBehavior.CastleProsperityBonus);
			this.DistributeResourcesToSettlement(settlement, productionCounts, LordRecruitmentBehavior.CastleAiResourceMax);
			bool flag = settlement.OwnerClan == Clan.PlayerClan;
			if (flag)
			{
				this.ShowPlayerNotification(settlement.Name.ToString());
			}
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00090220 File Offset: 0x0008E420
		private Dictionary<int, int> CalculateBaseResourceProduction(float prosperity, Dictionary<float, int> prosperityBonusConfig)
		{
			Dictionary<int, int> result;
			try
			{
				bool flag = LordRecruitmentBehavior.BaseResourceProduction == null || LordRecruitmentBehavior.BaseResourceProduction.Count == 0;
				if (flag)
				{
					TKLog.Instance.Debug("基础资源产量配置（BaseResourceProduction）为空，返回默认产量");
					result = new Dictionary<int, int>();
				}
				else
				{
					bool flag2 = prosperityBonusConfig == null || prosperityBonusConfig.Count == 0;
					if (flag2)
					{
						result = new Dictionary<int, int>(LordRecruitmentBehavior.BaseResourceProduction);
					}
					else
					{
						Dictionary<int, int> dictionary = new Dictionary<int, int>(LordRecruitmentBehavior.BaseResourceProduction);
						int num = 0;
						foreach (KeyValuePair<float, int> keyValuePair in prosperityBonusConfig)
						{
							bool flag3 = prosperity < keyValuePair.Key;
							if (flag3)
							{
								num = keyValuePair.Value;
								break;
							}
						}
						bool flag4 = num > 0;
						if (flag4)
						{
							List<int> list = dictionary.Keys.ToList<int>();
							foreach (int num2 in list)
							{
								int num3;
								bool flag5 = LordRecruitmentBehavior.BaseResourceProduction.TryGetValue(num2, out num3);
								if (flag5)
								{
									Dictionary<int, int> dictionary2 = dictionary;
									int key = num2;
									dictionary2[key] += num3 * num;
								}
								else
								{
									TKLog.Instance.Debug(string.Format("基础产量配置中无等级{0}的产量数据，跳过加成", num2));
								}
							}
						}
						result = dictionary;
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("计算基础资源产量异常（繁荣度：{0}）：{1}\n{2}", prosperity, ex.Message, ex.StackTrace));
				result = ((LordRecruitmentBehavior.BaseResourceProduction != null) ? new Dictionary<int, int>(LordRecruitmentBehavior.BaseResourceProduction) : new Dictionary<int, int>());
			}
			return result;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00090420 File Offset: 0x0008E620
		private void AddSmithyWorkshopBonus(Settlement settlement, Dictionary<int, int> productionCounts)
		{
			try
			{
				Town town = settlement.Town;
				bool flag = ((town != null) ? town.Workshops : null) == null;
				if (!flag)
				{
					int num = settlement.Town.Workshops.Count(delegate(Workshop w)
					{
						WorkshopType workshopType = w.WorkshopType;
						return workshopType != null && workshopType.StringId == "smithy";
					});
					bool flag2 = num > 0;
					if (flag2)
					{
						foreach (int num2 in productionCounts.Keys.ToList<int>())
						{
							int key = num2;
							productionCounts[key] += LordRecruitmentBehavior.BaseResourceProduction[num2] * num;
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("添加铁匠铺加成异常（定居点：{0}）：{1}\n{2}", (settlement != null) ? settlement.Name : null, ex.Message, ex.StackTrace));
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00090540 File Offset: 0x0008E740
		private void DistributeResourcesToSettlement(Settlement settlement, Dictionary<int, int> productionCounts, Dictionary<int, int> aiMaxConfig)
		{
			bool flag = settlement.Stash == null;
			if (!flag)
			{
				foreach (KeyValuePair<int, int> keyValuePair in productionCounts)
				{
					bool flag2 = keyValuePair.Value <= 0;
					if (!flag2)
					{
						ItemObject resourceItemByLevel = this.GetResourceItemByLevel(keyValuePair.Key);
						bool flag3 = resourceItemByLevel == null;
						if (!flag3)
						{
							int num = keyValuePair.Value;
							int val;
							bool flag4 = settlement.OwnerClan != Clan.PlayerClan && aiMaxConfig.TryGetValue(keyValuePair.Key, out val);
							if (flag4)
							{
								num = Math.Min(keyValuePair.Value, val);
							}
							bool flag5 = num > 0;
							if (flag5)
							{
								settlement.Stash.AddToCounts(resourceItemByLevel, num);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00090630 File Offset: 0x0008E830
		private ItemObject GetResourceItemByLevel(int level)
		{
			if (!true)
			{
			}
			string text;
			switch (level)
			{
			case 3:
				text = "soldier_level_3";
				break;
			case 4:
				text = "soldier_level_4";
				break;
			case 5:
				text = "soldier_level_5";
				break;
			case 6:
				text = "soldier_level_6";
				break;
			case 7:
				text = "soldier_level_7";
				break;
			default:
				text = "soldier_level_3";
				break;
			}
			if (!true)
			{
			}
			string text2 = text;
			return string.IsNullOrEmpty(text2) ? null : MBObjectManager.Instance.GetObject<ItemObject>(text2);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x000906B0 File Offset: 0x0008E8B0
		private void ShowPlayerNotification(string settlementName)
		{
			InformationManager.DisplayMessage(new InformationMessage(string.Format("{0},为你生产了一些特殊资源，已被放置到你的储藏处！", settlementName), Colors.Green));
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000906D0 File Offset: 0x0008E8D0
		private void ProcessAiResourceSelling(Settlement settlement)
		{
			bool flag;
			if (settlement.Stash != null)
			{
				Clan ownerClan = settlement.OwnerClan;
				flag = (((ownerClan != null) ? ownerClan.Leader : null) == null);
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			if (!flag2)
			{
				int gold = settlement.OwnerClan.Leader.Gold;
				float num = this.CalculateAiSellRatio(gold);
				bool flag3 = num <= 0f;
				if (!flag3)
				{
					Dictionary<int, int> settlementResourceCounts = this.GetSettlementResourceCounts(settlement);
					int num2 = 0;
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					foreach (KeyValuePair<int, int> keyValuePair in settlementResourceCounts)
					{
						float num3;
						bool flag4 = keyValuePair.Value <= 0 || !LordRecruitmentBehavior.ResourceUnitPrice.TryGetValue(keyValuePair.Key, out num3);
						if (!flag4)
						{
							int num4 = Math.Max(1, (int)Math.Floor((double)((float)keyValuePair.Value * num)));
							num4 = Math.Min(num4, keyValuePair.Value);
							bool flag5 = num4 <= 0;
							if (!flag5)
							{
								num2 += (int)((float)num4 * num3);
								dictionary[keyValuePair.Key] = num4;
							}
						}
					}
					bool flag6 = num2 > 0 && dictionary.Count > 0;
					if (flag6)
					{
						this.ExecuteAiResourceSale(settlement, dictionary, num2);
					}
				}
			}
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00090834 File Offset: 0x0008EA34
		private float CalculateAiSellRatio(int clanGold)
		{
			foreach (KeyValuePair<int, float> keyValuePair in LordRecruitmentBehavior.GoldToSellRatio)
			{
				bool flag = clanGold < keyValuePair.Key;
				if (flag)
				{
					return keyValuePair.Value;
				}
			}
			return LordRecruitmentBehavior.GoldToSellRatio[int.MaxValue];
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000908B0 File Offset: 0x0008EAB0
		private Dictionary<int, int> GetSettlementResourceCounts(Settlement settlement)
		{
			Dictionary<int, int> result;
			try
			{
				bool flag = ((settlement != null) ? settlement.Stash : null) == null;
				if (flag)
				{
					result = new Dictionary<int, int>
					{
						{
							3,
							0
						},
						{
							4,
							0
						},
						{
							5,
							0
						},
						{
							6,
							0
						},
						{
							7,
							0
						}
					};
				}
				else
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>
					{
						{
							3,
							0
						},
						{
							4,
							0
						},
						{
							5,
							0
						},
						{
							6,
							0
						},
						{
							7,
							0
						}
					};
					List<int> list = new List<int>
					{
						3,
						4,
						5,
						6,
						7
					};
					foreach (int num in list)
					{
						ItemObject resourceItemByLevel = this.GetResourceItemByLevel(num);
						bool flag2 = resourceItemByLevel != null;
						if (flag2)
						{
							dictionary[num] = settlement.Stash.GetItemNumber(resourceItemByLevel);
						}
						else
						{
							TKLog.Instance.Debug(string.Format("等级{0}未找到对应的资源物品", num));
						}
					}
					result = dictionary;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(string.Format("获取定居点资源数量异常（定居点：{0}）：{1}\n{2}", (settlement != null) ? settlement.Name : null, ex.Message, ex.StackTrace));
				result = new Dictionary<int, int>
				{
					{
						3,
						0
					},
					{
						4,
						0
					},
					{
						5,
						0
					},
					{
						6,
						0
					},
					{
						7,
						0
					}
				};
			}
			return result;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00090A8C File Offset: 0x0008EC8C
		private void ExecuteAiResourceSale(Settlement settlement, Dictionary<int, int> sellCounts, int totalGold)
		{
			foreach (KeyValuePair<int, int> keyValuePair in sellCounts)
			{
				ItemObject resourceItemByLevel = this.GetResourceItemByLevel(keyValuePair.Key);
				bool flag = resourceItemByLevel != null && keyValuePair.Value > 0;
				if (flag)
				{
					settlement.Stash.AddToCounts(resourceItemByLevel, -keyValuePair.Value);
				}
			}
			bool flag2;
			if (totalGold > 0)
			{
				Clan ownerClan = settlement.OwnerClan;
				flag2 = (((ownerClan != null) ? ownerClan.Leader : null) != null);
			}
			else
			{
				flag2 = false;
			}
			bool flag3 = flag2;
			if (flag3)
			{
				settlement.OwnerClan.Leader.Gold += totalGold;
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00090B50 File Offset: 0x0008ED50
		private void OnWeeklyTick()
		{
			this.ProcessAllSettlementResources();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00090B5C File Offset: 0x0008ED5C
		private void CollectLoots(MapEvent mapEvent, PartyBase winnerParty, Dictionary<PartyBase, ItemRoster> lootedItems, ItemRoster lootedItemsForParty, ICollection<TroopRosterElement> shareFromCasualties, float lootAmount)
		{
			bool flag = lootedItemsForParty == null || shareFromCasualties == null || shareFromCasualties.Count == 0;
			if (!flag)
			{
				foreach (TroopRosterElement troopRosterElement in shareFromCasualties)
				{
					CharacterObject character = troopRosterElement.Character;
					bool flag2 = character == null || !character.IsSoldier;
					if (!flag2)
					{
						int soldierLevel = this.GetSoldierLevel(troopRosterElement.Character);
						ValueTuple<int, string> valueTuple;
						bool flag3 = !LordRecruitmentBehavior.SoldierLevelLootConfig.TryGetValue(soldierLevel, out valueTuple);
						if (!flag3)
						{
							bool flag4 = this.IsLootDropSuccess(valueTuple.Item1);
							if (flag4)
							{
								this.AddLootItemToRoster(lootedItemsForParty, valueTuple.Item2);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00090C30 File Offset: 0x0008EE30
		private bool IsLootDropSuccess(int dropChancePercent)
		{
			bool flag = dropChancePercent <= 0;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = dropChancePercent >= 100;
				result = (flag2 || MBRandom.RandomInt(0, 99) <= dropChancePercent);
			}
			return result;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00090C70 File Offset: 0x0008EE70
		private void AddLootItemToRoster(ItemRoster lootRoster, string lootItemId)
		{
			bool flag = string.IsNullOrEmpty(lootItemId) || lootRoster == null;
			if (!flag)
			{
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(lootItemId);
				bool flag2 = @object == null;
				if (flag2)
				{
					TKLog.Instance.Debug("[战利品收集] 未找到战利品ID: " + lootItemId);
				}
				else
				{
					lootRoster.AddToCounts(@object, 1);
				}
			}
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00090CCC File Offset: 0x0008EECC
		private int GetSoldierLevel(CharacterObject character)
		{
			return character.Tier;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00090CE8 File Offset: 0x0008EEE8
		private static string GetLootItemIdBasedOnLevel(int tier)
		{
			if (!true)
			{
			}
			string result;
			switch (tier)
			{
			case 1:
				result = "soldier_level_3";
				break;
			case 2:
				result = "soldier_level_4";
				break;
			case 3:
				result = "soldier_level_5";
				break;
			case 4:
				result = "soldier_level_6";
				break;
			case 5:
				result = "soldier_level_7";
				break;
			default:
				result = "soldier_level_3";
				break;
			}
			if (!true)
			{
			}
			return result;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00090D51 File Offset: 0x0008EF51
		private void OnHourlyTick()
		{
			this._lastzhengzhaoshibinghourly++;
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00090D62 File Offset: 0x0008EF62
		private void OnHeroKilled(Hero hero1, Hero hero2, KillCharacterAction.KillCharacterActionDetail detail, bool arg4)
		{
			this.UpdateTrainingStrategy(hero1);
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00090D70 File Offset: 0x0008EF70
		private void UpdateTrainingStrategy(Hero lord)
		{
			bool flag = lord == null || lord.IsDead;
			if (flag)
			{
				bool flag2 = lord != null && LordRecruitmentBehavior.StrategyRecords.ContainsKey(lord);
				if (flag2)
				{
					LordRecruitmentBehavior.StrategyRecords.Remove(lord);
				}
				bool flag3 = lord != null && this.ActionLastPerHero.ContainsKey(lord);
				if (flag3)
				{
					this.ActionLastPerHero.Remove(lord);
				}
			}
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00090DD8 File Offset: 0x0008EFD8
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenuOption("town", "town_doweifu_option", "都尉府", delegate(MenuCallbackArgs args)
			{
				bool flag = Hero.MainHero.Clan.Kingdom != null && Hero.MainHero.CurrentSettlement != null && Hero.MainHero.CurrentSettlement.OwnerClan.MapFaction == Hero.MainHero.Clan.MapFaction;
				bool result;
				if (flag)
				{
					args.optionLeaveType = 37;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}, delegate(MenuCallbackArgs _)
			{
				GameMenu.SwitchToMenu("town_doweifu_menu");
			}, false, -1, false, null);
			starter.AddGameMenu("town_doweifu_menu", "你来到了都尉府，", delegate(MenuCallbackArgs args)
			{
				args.MenuContext.SetBackgroundMeshName("empire_keep");
			}, 3, 0, null);
			starter.AddGameMenuOption("town_doweifu_menu", "doweifu_lingqubudui_option", "征募士兵", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 36;
				args.Tooltip = new TextObject("每过一段时间，你可以在本势力的地盘上征募士兵！", null);
				bool flag = PerSaveSettings<LordRecruitmentMCMUISettings>.Instance != null;
				if (flag)
				{
					bool flag2 = this._lastzhengzhaoshibinghourly < PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.Player_lastzhengzhaoshibinghourly;
					if (flag2)
					{
						args.IsEnabled = false;
						args.Tooltip = new TextObject("你的军队不久前才进行了扩军，请先缓一缓吧！、\r\n离上一次征召士兵时间：" + this._lastzhengzhaoshibinghourly.ToString() + "小时", null);
					}
				}
				TKCampaign tkcampaign = TKCampaign.Current;
				HeroOfficialPosition heroOfficialPosition;
				if (tkcampaign == null)
				{
					heroOfficialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero) : null);
				}
				HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
				OfficialPosition officialPosition = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
				bool flag3 = officialPosition != null && officialPosition.Level < 3U;
				if (flag3)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("你的军中官职不够！", null);
				}
				bool flag4 = officialPosition != null && officialPosition.Level == 3U && heroOfficialPosition2.Merit < 99;
				if (flag4)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("你的武勋不够！(你至少需要100点武勋)", null);
				}
				else
				{
					bool flag5 = officialPosition != null && officialPosition.Level == 4U && heroOfficialPosition2.Merit < 199;
					if (flag5)
					{
						args.IsEnabled = false;
						args.Tooltip = new TextObject("你的武勋不够！(你至少需要200点武勋)", null);
					}
					else
					{
						bool flag6 = officialPosition != null && officialPosition.Level == 5U && heroOfficialPosition2.Merit < 499;
						if (flag6)
						{
							args.IsEnabled = false;
							args.Tooltip = new TextObject("你的武勋不够！(你至少需要500点武勋)", null);
						}
						else
						{
							bool flag7 = officialPosition != null && officialPosition.Level == 6U && heroOfficialPosition2.Merit < 999;
							if (flag7)
							{
								args.IsEnabled = false;
								args.Tooltip = new TextObject("你的武勋不够！(你至少需要1000点武勋)", null);
							}
							else
							{
								bool flag8 = officialPosition != null && officialPosition.Level >= 7U && heroOfficialPosition2.Merit < 2499;
								if (flag8)
								{
									args.IsEnabled = false;
									args.Tooltip = new TextObject("你的武勋不够！(你至少需要2500点武勋)", null);
								}
							}
						}
					}
				}
				return true;
			}, delegate(MenuCallbackArgs _)
			{
				this._lastzhengzhaoshibinghourly = 0;
				CharacterObject factionBasicTroop = GameSoldierUtil.GetFactionBasicTroop(MobileParty.MainParty.Owner.Clan.Kingdom);
				TKCampaign tkcampaign = TKCampaign.Current;
				HeroOfficialPosition heroOfficialPosition;
				if (tkcampaign == null)
				{
					heroOfficialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero) : null);
				}
				HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
				OfficialPosition officialPosition = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
				string str = "当地的都尉府根据你的当前军中官职:";
				TextObject textObject = (officialPosition != null) ? officialPosition.Name : null;
				string text = str + ((textObject != null) ? textObject.ToString() : null) + "\n\r调拨了一批士兵补充进你的队伍！";
				bool flag = officialPosition != null && officialPosition.Level == 3U && heroOfficialPosition2.Merit > 99;
				if (flag)
				{
					int num = 0;
					for (;;)
					{
						long num2 = (long)num;
						uint? num3 = (officialPosition != null) ? new uint?(officialPosition.Level - 3U) : null;
						long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
						if (!(num2 < num4.GetValueOrDefault() & num4 != null))
						{
							break;
						}
						int num5 = MBRandom.RandomInt(PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_min, PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_max);
						List<CharacterObject> list = CharacterHelper.GetTroopTree(factionBasicTroop, -1f, float.MaxValue).ToList<CharacterObject>();
						list = (from c in list
						where c.Tier >= 2 && c.Tier < 4
						select c).ToList<CharacterObject>();
						CharacterObject characterObject = list[MBRandom.RandomInt(0, list.Count)];
						MobileParty.MainParty.AddElementToMemberRoster(characterObject, num5, false);
						num++;
					}
					heroOfficialPosition2.ApplyMeritChange(-100);
				}
				else
				{
					bool flag2 = officialPosition != null && officialPosition.Level == 4U && heroOfficialPosition2.Merit > 199;
					if (flag2)
					{
						int num6 = 0;
						for (;;)
						{
							long num7 = (long)num6;
							uint? num3 = (officialPosition != null) ? new uint?(officialPosition.Level - 3U) : null;
							long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
							if (!(num7 < num4.GetValueOrDefault() & num4 != null))
							{
								break;
							}
							int num5 = MBRandom.RandomInt(PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_min, PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_max);
							List<CharacterObject> list2 = CharacterHelper.GetTroopTree(factionBasicTroop, -1f, float.MaxValue).ToList<CharacterObject>();
							list2 = (from c in list2
							where c.Tier >= 2 && c.Tier < 5
							select c).ToList<CharacterObject>();
							CharacterObject characterObject2 = list2[MBRandom.RandomInt(0, list2.Count)];
							MobileParty.MainParty.AddElementToMemberRoster(characterObject2, num5, false);
							num6++;
						}
						heroOfficialPosition2.ApplyMeritChange(-200);
					}
					else
					{
						bool flag3 = officialPosition != null && officialPosition.Level == 5U && heroOfficialPosition2.Merit > 499;
						if (flag3)
						{
							int num8 = 0;
							for (;;)
							{
								long num9 = (long)num8;
								uint? num3 = (officialPosition != null) ? new uint?(officialPosition.Level - 3U) : null;
								long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
								if (!(num9 < num4.GetValueOrDefault() & num4 != null))
								{
									break;
								}
								int num5 = MBRandom.RandomInt(PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_min, PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_max);
								List<CharacterObject> list3 = CharacterHelper.GetTroopTree(factionBasicTroop, -1f, float.MaxValue).ToList<CharacterObject>();
								list3 = (from c in list3
								where c.Tier >= 2 && c.Tier < 6
								select c).ToList<CharacterObject>();
								CharacterObject characterObject3 = list3[MBRandom.RandomInt(0, list3.Count)];
								MobileParty.MainParty.AddElementToMemberRoster(characterObject3, num5, false);
								num8++;
							}
							heroOfficialPosition2.ApplyMeritChange(-500);
						}
						else
						{
							bool flag4 = officialPosition != null && officialPosition.Level == 6U && heroOfficialPosition2.Merit > 999;
							if (flag4)
							{
								int num10 = 0;
								for (;;)
								{
									long num11 = (long)num10;
									uint? num3 = (officialPosition != null) ? new uint?(officialPosition.Level - 3U) : null;
									long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
									if (!(num11 < num4.GetValueOrDefault() & num4 != null))
									{
										break;
									}
									int num5 = MBRandom.RandomInt(PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_min, PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_max);
									List<CharacterObject> list4 = CharacterHelper.GetTroopTree(factionBasicTroop, -1f, float.MaxValue).ToList<CharacterObject>();
									list4 = (from c in list4
									where c.Tier >= 2 && c.Tier < 6
									select c).ToList<CharacterObject>();
									CharacterObject characterObject4 = list4[MBRandom.RandomInt(0, list4.Count)];
									MobileParty.MainParty.AddElementToMemberRoster(characterObject4, num5, false);
									num10++;
								}
								heroOfficialPosition2.ApplyMeritChange(-1000);
							}
							else
							{
								bool flag5 = officialPosition != null && officialPosition.Level >= 7U && heroOfficialPosition2.Merit > 2499;
								if (flag5)
								{
									int num12 = 0;
									for (;;)
									{
										long num13 = (long)num12;
										uint? num3 = (officialPosition != null) ? new uint?(officialPosition.Level - 3U) : null;
										long? num4 = (num3 != null) ? new long?((long)((ulong)num3.GetValueOrDefault())) : null;
										if (!(num13 < num4.GetValueOrDefault() & num4 != null))
										{
											break;
										}
										int num5 = MBRandom.RandomInt(PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_min, PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.zhengmushibing_max);
										List<CharacterObject> list5 = CharacterHelper.GetTroopTree(factionBasicTroop, -1f, float.MaxValue).ToList<CharacterObject>();
										list5 = (from c in list5
										where c.Tier >= 2 && c.Tier < 8
										select c).ToList<CharacterObject>();
										CharacterObject characterObject5 = list5[MBRandom.RandomInt(0, list5.Count)];
										MobileParty.MainParty.AddElementToMemberRoster(characterObject5, num5, false);
										num12++;
									}
									heroOfficialPosition2.ApplyMeritChange(-2500);
									string str2 = "根据你的军中官职:";
									TextObject name = officialPosition.Name;
									text = str2 + ((name != null) ? name.ToString() : null) + "\n\r你在当地征募了一批士兵！";
								}
							}
						}
					}
				}
				InformationManager.DisplayMessage(new InformationMessage(text, Colors.Green));
				GameMenu.ExitToLast();
			}, false, -1, false, null);
			starter.AddGameMenuOption("town_doweifu_menu", "doweifu_dazaojunxie_option", "打造军械", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 36;
				args.Tooltip = new TextObject("在本地打造军械，以用来升级你的军队！", null);
				TKCampaign tkcampaign = TKCampaign.Current;
				HeroOfficialPosition heroOfficialPosition;
				if (tkcampaign == null)
				{
					heroOfficialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero) : null);
				}
				HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
				OfficialPosition officialPosition = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
				bool flag = officialPosition != null && officialPosition.Level < 5U;
				if (flag)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("你的军中官职不够！", null);
				}
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				List<InquiryElement> list = new List<InquiryElement>();
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot2");
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot3");
				ItemObject object3 = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot4");
				ItemObject object4 = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot5");
				ItemObject object5 = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot6");
				ItemObject object6 = MBObjectManager.Instance.GetObject<ItemObject>("hardwood");
				TextObject textObject = new TextObject("", null);
				foreach (string text in SoliderConstants.SoliderListItemCategory)
				{
					ItemObject object7 = MBObjectManager.Instance.GetObject<ItemObject>(text);
					string stringId = object7.StringId;
					string a = stringId;
					if (!(a == "soldier_level_3"))
					{
						if (!(a == "soldier_level_4"))
						{
							if (!(a == "soldier_level_5"))
							{
								if (!(a == "soldier_level_6"))
								{
									if (a == "soldier_level_7")
									{
										string[] array = new string[6];
										array[0] = "打造一件";
										int num = 1;
										TextObject name = object7.Name;
										array[num] = ((name != null) ? name.ToString() : null);
										array[2] = "\r\n\r\n需要:1个单位的";
										int num2 = 3;
										TextObject name2 = object5.Name;
										array[num2] = ((name2 != null) ? name2.ToString() : null);
										array[4] = "5个单位的";
										int num3 = 5;
										TextObject name3 = object6.Name;
										array[num3] = ((name3 != null) ? name3.ToString() : null);
										textObject = new TextObject(string.Concat(array), null);
									}
								}
								else
								{
									string[] array2 = new string[6];
									array2[0] = "打造一件";
									int num4 = 1;
									TextObject name4 = object7.Name;
									array2[num4] = ((name4 != null) ? name4.ToString() : null);
									array2[2] = "\r\n\r\n需要:1个单位的";
									int num5 = 3;
									TextObject name5 = object4.Name;
									array2[num5] = ((name5 != null) ? name5.ToString() : null);
									array2[4] = "4个单位的";
									int num6 = 5;
									TextObject name6 = object6.Name;
									array2[num6] = ((name6 != null) ? name6.ToString() : null);
									textObject = new TextObject(string.Concat(array2), null);
								}
							}
							else
							{
								string[] array3 = new string[6];
								array3[0] = "打造一件";
								int num7 = 1;
								TextObject name7 = object7.Name;
								array3[num7] = ((name7 != null) ? name7.ToString() : null);
								array3[2] = "\r\n\r\n需要:1个单位的";
								int num8 = 3;
								TextObject name8 = object3.Name;
								array3[num8] = ((name8 != null) ? name8.ToString() : null);
								array3[4] = "3个单位的";
								int num9 = 5;
								TextObject name9 = object6.Name;
								array3[num9] = ((name9 != null) ? name9.ToString() : null);
								textObject = new TextObject(string.Concat(array3), null);
							}
						}
						else
						{
							string[] array4 = new string[6];
							array4[0] = "打造一件";
							int num10 = 1;
							TextObject name10 = object7.Name;
							array4[num10] = ((name10 != null) ? name10.ToString() : null);
							array4[2] = "\r\n\r\n需要:1个单位的";
							int num11 = 3;
							TextObject name11 = object2.Name;
							array4[num11] = ((name11 != null) ? name11.ToString() : null);
							array4[4] = "2个单位的";
							int num12 = 5;
							TextObject name12 = object6.Name;
							array4[num12] = ((name12 != null) ? name12.ToString() : null);
							textObject = new TextObject(string.Concat(array4), null);
						}
					}
					else
					{
						string[] array5 = new string[6];
						array5[0] = "打造一件";
						int num13 = 1;
						TextObject name13 = object7.Name;
						array5[num13] = ((name13 != null) ? name13.ToString() : null);
						array5[2] = "\r\n\r\n需要:1个单位的";
						int num14 = 3;
						TextObject name14 = @object.Name;
						array5[num14] = ((name14 != null) ? name14.ToString() : null);
						array5[4] = "1个单位的";
						int num15 = 5;
						TextObject name15 = object6.Name;
						array5[num15] = ((name15 != null) ? name15.ToString() : null);
						textObject = new TextObject(string.Concat(array5), null);
					}
					list.Add(new InquiryElement(object7, object7.Name.ToString(), new ImageIdentifier(object7, ""), true, textObject.ToString()));
				}
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择要打造的军械", "请指定你要打造的军械", list, true, 1, 1, "确定", "取消", delegate(List<InquiryElement> selectedItem)
				{
					bool flag = false;
					bool flag2 = selectedItem.Count > 0;
					if (flag2)
					{
						ItemObject itemObjectJunXie = (ItemObject)selectedItem[0].Identifier;
						LordRecruitmentBehavior._itemObjectJunXie = itemObjectJunXie;
						flag = true;
					}
					else
					{
						GameMenu.SwitchToMenu("town_doweifu_menu");
					}
					int cailiao_has_1 = 0;
					bool flag3 = flag;
					if (flag3)
					{
						ItemObject jingtie = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot2");
						ItemObject tieding = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot3");
						ItemObject bailiangang = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot4");
						ItemObject liangang = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot5");
						ItemObject jingliangang = MBObjectManager.Instance.GetObject<ItemObject>("ironIngot6");
						ItemObject yingmu = MBObjectManager.Instance.GetObject<ItemObject>("hardwood");
						int cailiaoNeed1 = 0;
						int cailiaoNeed2 = 0;
						int cailiaoHas2 = 0;
						int num16 = 0;
						string stringId2 = LordRecruitmentBehavior._itemObjectJunXie.StringId;
						string a2 = stringId2;
						if (!(a2 == "soldier_level_3"))
						{
							if (!(a2 == "soldier_level_4"))
							{
								if (!(a2 == "soldier_level_5"))
								{
									if (!(a2 == "soldier_level_6"))
									{
										if (a2 == "soldier_level_7")
										{
											cailiao_has_1 = MobileParty.MainParty.ItemRoster.GetItemNumber(jingliangang);
											cailiaoHas2 = MobileParty.MainParty.ItemRoster.GetItemNumber(yingmu);
											num16 = Math.Min(cailiao_has_1, cailiaoHas2 / 5);
										}
									}
									else
									{
										cailiao_has_1 = MobileParty.MainParty.ItemRoster.GetItemNumber(liangang);
										cailiaoHas2 = MobileParty.MainParty.ItemRoster.GetItemNumber(yingmu);
										num16 = Math.Min(cailiao_has_1, cailiaoHas2 / 4);
									}
								}
								else
								{
									cailiao_has_1 = MobileParty.MainParty.ItemRoster.GetItemNumber(bailiangang);
									cailiaoHas2 = MobileParty.MainParty.ItemRoster.GetItemNumber(yingmu);
									num16 = Math.Min(cailiao_has_1, cailiaoHas2 / 3);
								}
							}
							else
							{
								cailiao_has_1 = MobileParty.MainParty.ItemRoster.GetItemNumber(tieding);
								cailiaoHas2 = MobileParty.MainParty.ItemRoster.GetItemNumber(yingmu);
								num16 = Math.Min(cailiao_has_1, cailiaoHas2 / 2);
							}
						}
						else
						{
							cailiao_has_1 = MobileParty.MainParty.ItemRoster.GetItemNumber(jingtie);
							cailiaoHas2 = MobileParty.MainParty.ItemRoster.GetItemNumber(yingmu);
							num16 = Math.Min(cailiao_has_1, cailiaoHas2);
						}
						string text2 = "军械打造";
						string str = "根据你的实际物资，你最多可以打造：";
						string str2 = num16.ToString();
						string str3 = "件";
						TextObject name16 = LordRecruitmentBehavior._itemObjectJunXie.Name;
						InformationManager.ShowTextInquiry(new TextInquiryData(text2, str + str2 + str3 + ((name16 != null) ? name16.ToString() : null), true, true, "确定", "取消", delegate(string inputCommand)
						{
							int makeCount;
							bool flag4 = int.TryParse(inputCommand, out makeCount);
							if (flag4)
							{
								LordRecruitmentBehavior._makeCount = makeCount;
								string stringId3 = LordRecruitmentBehavior._itemObjectJunXie.StringId;
								string a3 = stringId3;
								if (!(a3 == "soldier_level_3"))
								{
									if (!(a3 == "soldier_level_4"))
									{
										if (!(a3 == "soldier_level_5"))
										{
											if (!(a3 == "soldier_level_6"))
											{
												if (a3 == "soldier_level_7")
												{
													cailiaoNeed1 = LordRecruitmentBehavior._makeCount;
													cailiaoNeed2 = 5 * LordRecruitmentBehavior._makeCount;
												}
											}
											else
											{
												cailiaoNeed1 = LordRecruitmentBehavior._makeCount;
												cailiaoNeed2 = 4 * LordRecruitmentBehavior._makeCount;
											}
										}
										else
										{
											cailiaoNeed1 = LordRecruitmentBehavior._makeCount;
											cailiaoNeed2 = 3 * LordRecruitmentBehavior._makeCount;
										}
									}
									else
									{
										cailiaoNeed1 = LordRecruitmentBehavior._makeCount;
										cailiaoNeed2 = 2 * LordRecruitmentBehavior._makeCount;
									}
								}
								else
								{
									cailiaoNeed1 = LordRecruitmentBehavior._makeCount;
									cailiaoNeed2 = LordRecruitmentBehavior._makeCount;
								}
								bool flag5 = cailiao_has_1 >= cailiaoNeed1 && cailiaoHas2 >= cailiaoNeed2;
								if (flag5)
								{
									this.actionStart_03 = CampaignTime.Now;
									InformationManager.DisplayMessage(new InformationMessage("开始打造军械，请等待！", Colors.Green));
									GameMenu.SwitchToMenu("doweifu_menu_player_LordRecruitment3");
									string stringId4 = LordRecruitmentBehavior._itemObjectJunXie.StringId;
									string a4 = stringId4;
									if (!(a4 == "soldier_level_3"))
									{
										if (!(a4 == "soldier_level_4"))
										{
											if (!(a4 == "soldier_level_5"))
											{
												if (!(a4 == "soldier_level_6"))
												{
													if (a4 == "soldier_level_7")
													{
														MobileParty.MainParty.ItemRoster.AddToCounts(jingliangang, -cailiaoNeed1);
														MobileParty.MainParty.ItemRoster.AddToCounts(yingmu, -cailiaoNeed2);
													}
												}
												else
												{
													MobileParty.MainParty.ItemRoster.AddToCounts(liangang, -cailiaoNeed1);
													MobileParty.MainParty.ItemRoster.AddToCounts(yingmu, -cailiaoNeed2);
												}
											}
											else
											{
												MobileParty.MainParty.ItemRoster.AddToCounts(bailiangang, -cailiaoNeed1);
												MobileParty.MainParty.ItemRoster.AddToCounts(yingmu, -cailiaoNeed2);
											}
										}
										else
										{
											MobileParty.MainParty.ItemRoster.AddToCounts(tieding, -cailiaoNeed1);
											MobileParty.MainParty.ItemRoster.AddToCounts(yingmu, -cailiaoNeed2);
										}
									}
									else
									{
										MobileParty.MainParty.ItemRoster.AddToCounts(jingtie, -cailiaoNeed1);
										MobileParty.MainParty.ItemRoster.AddToCounts(yingmu, -cailiaoNeed2);
									}
								}
								else
								{
									GameMenu.SwitchToMenu("town_doweifu_menu");
									InformationManager.DisplayMessage(new InformationMessage("你的材料不足，或者输入的数字不正确。"));
								}
							}
							else
							{
								GameMenu.SwitchToMenu("town_doweifu_menu");
								InformationManager.DisplayMessage(new InformationMessage("请输入正确的数字。"));
							}
						}, null, false, null, "", "请输入数字，输入其他字符无效"), true, false);
					}
				}, null, "", false), true, false);
			}, false, -1, false, null);
			starter.AddGameMenuOption("town_doweifu_menu", "doweifu_dazaojunxie_option", "编练士卒", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 36;
				args.Tooltip = new TextObject("通过你借鉴其他军队训练的方法，将你的汉正卒训练成更强的基础士兵！", null);
				TKCampaign tkcampaign = TKCampaign.Current;
				HeroOfficialPosition heroOfficialPosition;
				if (tkcampaign == null)
				{
					heroOfficialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero) : null);
				}
				HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
				OfficialPosition officialPosition = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
				bool flag = officialPosition != null && officialPosition.Level < 5U;
				if (flag)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("你的军中官职不够！", null);
				}
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				int troopCount = MobileParty.MainParty.MemberRoster.GetTroopCount(CharacterObject.Find("sili_sol_2001"));
				int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(MBObjectManager.Instance.GetObject<ItemObject>("soldier_level_3"));
				int max = Math.Min(troopCount, itemNumber);
				LordRecruitmentBehavior._maxCount = 0;
				InformationManager.ShowTextInquiry(new TextInquiryData("编练士卒", "根据你的三阶升级套件，你最多让：" + max.ToString() + "个士卒进行编练", true, true, "确定", "取消", delegate(string inputCommand)
				{
					int num;
					bool flag = int.TryParse(inputCommand, out num);
					if (flag)
					{
						bool flag2 = num <= max;
						if (flag2)
						{
							this.actionStart_04 = CampaignTime.Now;
							InformationManager.DisplayMessage(new InformationMessage("开始编练中，请等待！", Colors.Green));
							GameMenu.SwitchToMenu("doweifu_menu_player_LordRecruitment1");
							LordRecruitmentBehavior._maxCount = num;
						}
						else
						{
							GameMenu.SwitchToMenu("town_doweifu_menu");
							InformationManager.DisplayMessage(new InformationMessage("请输入正确的数字。"));
						}
					}
					else
					{
						GameMenu.SwitchToMenu("town_doweifu_menu");
						InformationManager.DisplayMessage(new InformationMessage("请输入正确的数字。"));
					}
				}, null, false, null, "", "请输入数字，输入其他字符无效"), true, false);
			}, false, -1, false, null);
			starter.AddGameMenuOption("town_doweifu_menu", "doweifu_bianlianjichushibing_option", "演练士兵", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 36;
				args.Tooltip = new TextObject("选择将领对你的士兵进行训练，以获得经验！", null);
				TKCampaign tkcampaign = TKCampaign.Current;
				HeroOfficialPosition heroOfficialPosition;
				if (tkcampaign == null)
				{
					heroOfficialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero) : null);
				}
				HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
				OfficialPosition officialPosition = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
				bool flag = officialPosition != null && officialPosition.Level < 9U;
				if (flag)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("你的军中官职不够！", null);
				}
				return true;
			}, delegate(MenuCallbackArgs _)
			{
				LordRecruitmentBehavior._heroBianLianLeader = Hero.MainHero;
				List<InquiryElement> list = new List<InquiryElement>();
				for (int i = 0; i < MobileParty.MainParty.MemberRoster.Count; i++)
				{
					CharacterObject characterAtIndex = Hero.MainHero.PartyBelongedTo.MemberRoster.GetCharacterAtIndex(i);
					bool isHero = characterAtIndex.IsHero;
					if (isHero)
					{
						int heroTroopLevelUp = LordRecruitmentBehavior.GetHeroTroopLevelUp(characterAtIndex.HeroObject);
						TKCampaign tkcampaign = TKCampaign.Current;
						HeroOfficialPosition heroOfficialPosition;
						if (tkcampaign == null)
						{
							heroOfficialPosition = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
							heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(characterAtIndex.HeroObject) : null);
						}
						HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
						string text = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP().Name.ToString() : null;
						string[] array = new string[7];
						array[0] = "选择【";
						array[1] = text;
						array[2] = "】";
						int num = 3;
						TextObject name = characterAtIndex.HeroObject.Name;
						array[num] = ((name != null) ? name.ToString() : null);
						array[4] = "对士兵进行训练，你的军队可能获得：";
						array[5] = heroTroopLevelUp.ToString();
						array[6] = "点分享经验!";
						string text2 = string.Concat(array);
						list.Add(new InquiryElement(characterAtIndex, characterAtIndex.Name.ToString(), new ImageIdentifier(CharacterCode.CreateFrom(characterAtIndex)), true, text2));
					}
				}
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("选择编练将军", "", list, true, 1, 1, "确定", null, delegate(List<InquiryElement> selectedItem)
				{
					bool flag = selectedItem.Count > 0;
					if (flag)
					{
						CharacterObject characterObject = (CharacterObject)selectedItem[0].Identifier;
						LordRecruitmentBehavior._heroBianLianLeader = characterObject.HeroObject;
						GameMenu.SwitchToMenu("doweifu_menu_player_LordRecruitment2");
						this.actionStart_02 = CampaignTime.Now;
					}
					else
					{
						GameMenu.SwitchToMenu("town_doweifu_menu");
					}
				}, null, "", false), true, false);
			}, false, -1, false, null);
			starter.AddGameMenuOption("town_doweifu_menu", "doweifu_menu_leave_option", "离开都尉府", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				return true;
			}, delegate(MenuCallbackArgs _)
			{
				GameMenu.ExitToLast();
			}, false, -1, false, null);
			starter.AddWaitGameMenu("doweifu_menu_player_LordRecruitment1", "你的军队正在当地军营进行编练{ARMY_BEHAVIOR}", null, (MenuCallbackArgs <p0>) => true, delegate(MenuCallbackArgs <p0>)
			{
				try
				{
					CharacterObject characterObject = CharacterObject.Find("sili_sol_2001");
					int index = MBRandom.RandomInt(GameSoldierUtil.SoldierIds.Count);
					string text = GameSoldierUtil.SoldierIds[index];
					CharacterObject characterObject2 = CharacterObject.Find(text);
					MobileParty.MainParty.MemberRoster.AddToCounts(characterObject, -LordRecruitmentBehavior._maxCount, false, 0, 0, true, -1);
					MobileParty.MainParty.MemberRoster.AddToCounts(characterObject2, LordRecruitmentBehavior._maxCount, false, 0, 0, true, -1);
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("soldier_level_3");
					MobileParty.MainParty.ItemRoster.AddToCounts(@object, -LordRecruitmentBehavior._maxCount);
					string[] array = new string[5];
					array[0] = "编练完成！(消耗了";
					array[1] = LordRecruitmentBehavior._maxCount.ToString();
					array[2] = "个";
					int num = 3;
					TextObject name = @object.Name;
					array[num] = ((name != null) ? name.ToString() : null);
					array[4] = ")";
					InformationManager.DisplayMessage(new InformationMessage(string.Concat(array), Colors.Green));
				}
				catch
				{
					InformationManager.DisplayMessage(new InformationMessage("编练失败，请重新编练！", Colors.Red));
				}
				GameMenu.SwitchToMenu("town_doweifu_menu");
			}, delegate(MenuCallbackArgs args, CampaignTime _)
			{
				bool flag = PerSaveSettings<LordRecruitmentMCMUISettings>.Instance != null;
				if (flag)
				{
					float player_waitTime_change_ = PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.Player_waitTime_change_1;
					args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(this.actionStart_04.ElapsedHoursUntilNow / player_waitTime_change_);
				}
			}, 2, 0, 0f, 0, null);
			starter.AddWaitGameMenu("doweifu_menu_player_LordRecruitment2", "你的军队正在当地军营进行高级训练{ARMY_BEHAVIOR}", null, (MenuCallbackArgs <p0>) => true, delegate(MenuCallbackArgs <p0>)
			{
				int heroTroopLevelUp = LordRecruitmentBehavior.GetHeroTroopLevelUp(LordRecruitmentBehavior._heroBianLianLeader);
				HeroTrainStrategyManager.TrainingStrategy strategy = this.EnsureStrategyRecord(Hero.MainHero).Strategy;
				this.LordRecruitment1SpecialTroop(LordRecruitmentBehavior._heroBianLianLeader, strategy);
				MobilePartyHelper.PartyAddSharedXp(LordRecruitmentBehavior._heroBianLianLeader.PartyBelongedTo, (float)heroTroopLevelUp);
				TKCampaign tkcampaign = TKCampaign.Current;
				HeroOfficialPosition heroOfficialPosition;
				if (tkcampaign == null)
				{
					heroOfficialPosition = null;
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
					heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(LordRecruitmentBehavior._heroBianLianLeader) : null);
				}
				HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
				bool flag = ((heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null) != null;
				if (flag)
				{
					string text = heroOfficialPosition2.GetHeroMilitaryOP().Name.ToString();
					string[] array = new string[7];
					array[0] = "训练完成，经过【";
					array[1] = text;
					array[2] = "】";
					int num = 3;
					TextObject name = LordRecruitmentBehavior._heroBianLianLeader.Name;
					array[num] = ((name != null) ? name.ToString() : null);
					array[4] = "的训练，你的部队获得了";
					array[5] = heroTroopLevelUp.ToString();
					array[6] = "的经验";
					InformationManager.DisplayMessage(new InformationMessage(string.Concat(array), Colors.Green));
					int tierOfBuilding = BuildingHelper.GetTierOfBuilding(DefaultBuildingTypes.SettlementGarrisonBarracks, LordRecruitmentBehavior._heroBianLianLeader.CurrentSettlement.Town);
					int tierOfBuilding2 = BuildingHelper.GetTierOfBuilding(DefaultBuildingTypes.SettlementTrainingFields, LordRecruitmentBehavior._heroBianLianLeader.CurrentSettlement.Town);
					float num2 = 0f;
					switch (tierOfBuilding)
					{
					case 1:
						num2 += 50f;
						break;
					case 2:
						num2 += 100f;
						break;
					case 3:
						num2 += 150f;
						break;
					default:
						num2 += 25f;
						break;
					}
					switch (tierOfBuilding2)
					{
					case 1:
						num2 += 100f;
						break;
					case 2:
						num2 += 200f;
						break;
					case 3:
						num2 += 300f;
						break;
					default:
						num2 += 50f;
						break;
					}
					int focus = LordRecruitmentBehavior._heroBianLianLeader.HeroDeveloper.GetFocus(DefaultSkills.Tactics);
					int attributeValue = LordRecruitmentBehavior._heroBianLianLeader.GetAttributeValue(DefaultCharacterAttributes.Cunning);
					int level = LordRecruitmentBehavior._heroBianLianLeader.Level;
					num2 *= 1f + (float)focus * 0.1f + (float)attributeValue * 0.1f;
					int num3 = level;
					int num4 = num3;
					if (num4 < 20)
					{
						if (num4 >= 10)
						{
							num2 *= 5f;
						}
						else
						{
							num2 *= 10f;
						}
					}
					else if (num4 >= 30)
					{
						num2 *= 0.5f;
					}
					else
					{
						num2 *= 2f;
					}
					float num5 = 0f;
					switch (tierOfBuilding)
					{
					case 1:
						num5 += 50f;
						break;
					case 2:
						num5 += 100f;
						break;
					case 3:
						num5 += 150f;
						break;
					default:
						num5 += 25f;
						break;
					}
					switch (tierOfBuilding2)
					{
					case 1:
						num5 += 100f;
						break;
					case 2:
						num5 += 200f;
						break;
					case 3:
						num5 += 300f;
						break;
					default:
						num5 += 50f;
						break;
					}
					int focus2 = LordRecruitmentBehavior._heroBianLianLeader.HeroDeveloper.GetFocus(DefaultSkills.Tactics);
					int attributeValue2 = LordRecruitmentBehavior._heroBianLianLeader.GetAttributeValue(DefaultCharacterAttributes.Cunning);
					int level2 = LordRecruitmentBehavior._heroBianLianLeader.Level;
					num5 *= 1f + (float)focus2 * 0.1f + (float)attributeValue2 * 0.1f;
					int num6 = level2;
					int num7 = num6;
					if (num7 < 20)
					{
						if (num7 >= 10)
						{
							num5 *= 5f;
						}
						else
						{
							num5 *= 10f;
						}
					}
					else if (num7 >= 30)
					{
						num5 *= 0.5f;
					}
					else
					{
						num5 *= 2f;
					}
					float num8 = 0f;
					switch (tierOfBuilding)
					{
					case 1:
						num8 += 50f;
						break;
					case 2:
						num8 += 100f;
						break;
					case 3:
						num8 += 150f;
						break;
					default:
						num8 += 25f;
						break;
					}
					switch (tierOfBuilding2)
					{
					case 1:
						num8 += 100f;
						break;
					case 2:
						num8 += 200f;
						break;
					case 3:
						num8 += 300f;
						break;
					default:
						num8 += 50f;
						break;
					}
					int focus3 = LordRecruitmentBehavior._heroBianLianLeader.HeroDeveloper.GetFocus(DefaultSkills.Tactics);
					int attributeValue3 = LordRecruitmentBehavior._heroBianLianLeader.GetAttributeValue(DefaultCharacterAttributes.Cunning);
					int level3 = LordRecruitmentBehavior._heroBianLianLeader.Level;
					num8 *= 1f + (float)focus3 * 0.1f + (float)attributeValue3 * 0.1f;
					int num9 = level3;
					int num10 = num9;
					if (num10 < 20)
					{
						if (num10 >= 10)
						{
							num8 *= 5f;
						}
						else
						{
							num8 *= 10f;
						}
					}
					else if (num10 >= 30)
					{
						num8 *= 0.5f;
					}
					else
					{
						num8 *= 2f;
					}
					int num11 = MBRandom.RandomInt(0, 99);
					bool flag2 = num11 < 30;
					if (flag2)
					{
						LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num2);
						LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num5);
						LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num8);
					}
					else
					{
						bool flag3 = num11 < 50;
						if (flag3)
						{
							int num12 = MBRandom.RandomInt(0, 3);
							bool flag4 = num12 == 0;
							if (flag4)
							{
								LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num2);
								LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num5);
							}
							else
							{
								bool flag5 = num12 == 1;
								if (flag5)
								{
									LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num2);
									LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num8);
								}
								else
								{
									bool flag6 = num12 == 2;
									if (flag6)
									{
										LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num5);
										LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num8);
									}
								}
							}
						}
						else
						{
							int num13 = MBRandom.RandomInt(0, 3);
							bool flag7 = num13 == 0;
							if (flag7)
							{
								LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num2);
							}
							else
							{
								bool flag8 = num13 == 1;
								if (flag8)
								{
									LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num5);
								}
								else
								{
									bool flag9 = num13 == 2;
									if (flag9)
									{
										LordRecruitmentBehavior._heroBianLianLeader.AddSkillXp(DefaultSkills.Tactics, num8);
									}
								}
							}
						}
					}
				}
				else
				{
					string text = LordRecruitmentBehavior._heroBianLianLeader.Name.ToString();
					InformationManager.DisplayMessage(new InformationMessage(string.Concat(new string[]
					{
						"训练完成，经过",
						text,
						"的训练，你的部队获得了",
						heroTroopLevelUp.ToString(),
						"的经验"
					}), Colors.Green));
				}
				GameMenu.SwitchToMenu("town_doweifu_menu");
			}, delegate(MenuCallbackArgs args, CampaignTime dt)
			{
				bool flag = PerSaveSettings<LordRecruitmentMCMUISettings>.Instance != null;
				if (flag)
				{
					float player_waitTime_change_ = PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.Player_waitTime_change_2;
					args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(this.actionStart_02.ElapsedHoursUntilNow / player_waitTime_change_);
				}
			}, 2, 0, 0f, 0, null);
			starter.AddWaitGameMenu("doweifu_menu_player_LordRecruitment3", "当地的都尉府正在替你打造所需军械", null, (MenuCallbackArgs <p0>) => true, delegate(MenuCallbackArgs <p0>)
			{
				string str = "当地的郡国府为你打造了";
				string str2 = LordRecruitmentBehavior._makeCount.ToString();
				string str3 = "件";
				TextObject name = LordRecruitmentBehavior._itemObjectJunXie.Name;
				InformationManager.DisplayMessage(new InformationMessage(str + str2 + str3 + ((name != null) ? name.ToString() : null), Colors.Green));
				MobileParty.MainParty.ItemRoster.AddToCounts(LordRecruitmentBehavior._itemObjectJunXie, LordRecruitmentBehavior._makeCount);
				GameMenu.SwitchToMenu("town_doweifu_menu");
			}, delegate(MenuCallbackArgs args, CampaignTime _)
			{
				bool flag = PerSaveSettings<LordRecruitmentMCMUISettings>.Instance != null;
				if (flag)
				{
					float player_waitTime_change_ = PerSaveSettings<LordRecruitmentMCMUISettings>.Instance.Player_waitTime_change_3;
					args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(this.actionStart_03.ElapsedHoursUntilNow / player_waitTime_change_);
				}
			}, 2, 0, 0f, 0, null);
			starter.AddGameMenuOption("doweifu_menu_player_LordRecruitment1", "junying_menu_player_LordRecruitment1_leave1", "中断编练", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				args.Tooltip = new TextObject("中断或者被迫中断编练将会导致你丢失编练进度，是否确定？", null);
				return true;
			}, delegate(MenuCallbackArgs <p0>)
			{
				GameMenu.SwitchToMenu("town_doweifu_menu");
			}, true, -1, false, null);
			starter.AddGameMenuOption("doweifu_menu_player_LordRecruitment2", "junying_menu_player_LordRecruitment1_leave2", "中断编练", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				args.Tooltip = new TextObject("中断或者被迫中断编练将会导致你丢失编练进度，是否确定？", null);
				return true;
			}, delegate(MenuCallbackArgs <p0>)
			{
				GameMenu.SwitchToMenu("town_doweifu_menu");
			}, true, -1, false, null);
			starter.AddGameMenuOption("doweifu_menu_player_LordRecruitment3", "junying_menu_player_LordRecruitment1_leave3", "停止打造军械", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = 16;
				args.Tooltip = new TextObject("中断或者被迫中断打造军械将会导致你丢失打造进度及其材料，是否确定？", null);
				return true;
			}, delegate(MenuCallbackArgs <p0>)
			{
				GameMenu.SwitchToMenu("town_doweifu_menu");
			}, true, -1, false, null);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x000911F0 File Offset: 0x0008F3F0
		public static int GetHeroTroopLevelUp(Hero hero)
		{
			int num = hero.GetSkillValue(DefaultSkills.Tactics);
			int skillValue = hero.GetSkillValue(DefaultSkills.Leadership);
			int skillValue2 = hero.GetSkillValue(DefaultSkills.Steward);
			int level = hero.Level;
			int num2 = 0;
			foreach (CharacterAttribute characterAttribute in Attributes.All)
			{
				bool flag = characterAttribute.StringId == "intelligence";
				if (flag)
				{
					num2 = hero.GetAttributeValue(characterAttribute);
				}
			}
			bool flag2 = num == 0;
			if (flag2)
			{
				num = 1;
			}
			bool flag3 = skillValue == 0;
			if (flag3)
			{
				num = 1;
			}
			bool flag4 = skillValue2 == 0;
			if (flag4)
			{
				num = 1;
			}
			float num3 = (float)((double)((num + skillValue + skillValue2) * level) * (1.0 + (double)num2 * 0.1));
			num3 *= MBRandom.RandomFloatRanged(0.5f, 1.5f);
			return (int)num3;
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00091300 File Offset: 0x0008F500
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.InitHeroSpecialSolider(false);
			this.InitLeaderAllowedCultures(false);
			this.AddGameMenus(starter);
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x0009131C File Offset: 0x0008F51C
		private LordRecruitmentBehavior.StrategyRecord EnsureStrategyRecord(Hero lord)
		{
			LordRecruitmentBehavior.StrategyRecord strategyRecord;
			bool flag = !LordRecruitmentBehavior.StrategyRecords.TryGetValue(lord, out strategyRecord);
			if (flag)
			{
				strategyRecord = new LordRecruitmentBehavior.StrategyRecord
				{
					Strategy = TrainingStrategySystem.DetermineTrainingStrategy(lord),
					LastUpdateTime = CampaignTime.Now,
					LastExecutionTime = CampaignTime.Zero
				};
				LordRecruitmentBehavior.StrategyRecords[lord] = strategyRecord;
			}
			return strategyRecord;
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00091384 File Offset: 0x0008F584
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<int>("_lastzhengzhaoshibinghourly", ref this._lastzhengzhaoshibinghourly);
			dataStore.SyncData<CampaignTime>("_actionStart_01", ref this._actionStart01);
			dataStore.SyncData<CampaignTime>("_actionStart_02", ref this.actionStart_02);
			dataStore.SyncData<CampaignTime>("_actionStart_03", ref this.actionStart_03);
			dataStore.SyncData<CampaignTime>("_actionStart_04", ref this.actionStart_04);
			dataStore.SyncData<Dictionary<string, List<string>>>("_heroSpecialSolider", ref this._heroSpecialSolider);
			dataStore.SyncData<Dictionary<string, List<string>>>("_leaderAllowedCultures", ref this._leaderAllowedCultures);
			dataStore.SyncData<int>("_maxCount", ref LordRecruitmentBehavior._maxCount);
			dataStore.SyncData<bool>("_isPromote", ref this._isPromote);
			dataStore.SyncData<Hero>("_heroBianLianLeader", ref LordRecruitmentBehavior._heroBianLianLeader);
		}

		// Token: 0x04000718 RID: 1816
		private static Hero _heroBianLianLeader;

		// Token: 0x04000719 RID: 1817
		private static ItemObject _itemObjectJunXie;

		// Token: 0x0400071A RID: 1818
		private static int _makeCount;

		// Token: 0x0400071B RID: 1819
		private static int _maxCount;

		// Token: 0x0400071C RID: 1820
		private static readonly Dictionary<Hero, LordRecruitmentBehavior.StrategyRecord> StrategyRecords = new Dictionary<Hero, LordRecruitmentBehavior.StrategyRecord>();

		// Token: 0x0400071D RID: 1821
		[SaveableField(1)]
		private Dictionary<string, List<string>> _heroSpecialSolider = new Dictionary<string, List<string>>();

		// Token: 0x0400071E RID: 1822
		[SaveableField(2)]
		private Dictionary<string, List<string>> _leaderAllowedCultures = new Dictionary<string, List<string>>();

		// Token: 0x0400071F RID: 1823
		private bool _isHeroSpecialSoliderInitialized;

		// Token: 0x04000720 RID: 1824
		private bool _isLeaderAllowedCulturesInitialized;

		// Token: 0x04000721 RID: 1825
		private static readonly List<string> RequiredSettlementIds = new List<string>
		{
			"city_youzhou_daijun_daixian"
		};

		// Token: 0x04000722 RID: 1826
		private static readonly Dictionary<int, int> BaseResourceProduction = new Dictionary<int, int>
		{
			{
				3,
				5
			},
			{
				4,
				4
			},
			{
				5,
				3
			},
			{
				6,
				2
			},
			{
				7,
				1
			}
		};

		// Token: 0x04000723 RID: 1827
		private static readonly Dictionary<float, int> TownProsperityBonus = new Dictionary<float, int>
		{
			{
				4000f,
				0
			},
			{
				8000f,
				1
			},
			{
				10000f,
				1
			},
			{
				float.MaxValue,
				1
			}
		};

		// Token: 0x04000724 RID: 1828
		private static readonly Dictionary<float, int> CastleProsperityBonus = new Dictionary<float, int>
		{
			{
				2000f,
				0
			},
			{
				4000f,
				1
			},
			{
				6000f,
				1
			},
			{
				float.MaxValue,
				1
			}
		};

		// Token: 0x04000725 RID: 1829
		private const int SmithyWorkshopBonusMultiplier = 1;

		// Token: 0x04000726 RID: 1830
		private static readonly Dictionary<int, int> TownAiResourceMax = new Dictionary<int, int>
		{
			{
				3,
				200
			},
			{
				4,
				150
			},
			{
				5,
				120
			},
			{
				6,
				70
			},
			{
				7,
				50
			}
		};

		// Token: 0x04000727 RID: 1831
		private static readonly Dictionary<int, int> CastleAiResourceMax = new Dictionary<int, int>
		{
			{
				3,
				300
			},
			{
				4,
				200
			},
			{
				5,
				120
			},
			{
				6,
				70
			},
			{
				7,
				50
			}
		};

		// Token: 0x04000728 RID: 1832
		private static readonly Dictionary<int, float> GoldToSellRatio = new Dictionary<int, float>
		{
			{
				2500,
				0.8f
			},
			{
				5000,
				0.6f
			},
			{
				10000,
				0.4f
			},
			{
				20000,
				0.2f
			},
			{
				int.MaxValue,
				0.1f
			}
		};

		// Token: 0x04000729 RID: 1833
		private static readonly Dictionary<int, float> ResourceUnitPrice = new Dictionary<int, float>
		{
			{
				3,
				50f
			},
			{
				4,
				100f
			},
			{
				5,
				200f
			},
			{
				6,
				350f
			},
			{
				7,
				500f
			}
		};

		// Token: 0x0400072A RID: 1834
		private const string PlayerResourceNotification = "{0},为你生产了一些特殊资源，已被放置到你的储藏处！";

		// Token: 0x0400072B RID: 1835
		private const string SmithyWorkshopId = "smithy";

		// Token: 0x0400072C RID: 1836
		[TupleElementNames(new string[]
		{
			"DropChancePercent",
			"LootItemId"
		})]
		private static readonly Dictionary<int, ValueTuple<int, string>> SoldierLevelLootConfig = new Dictionary<int, ValueTuple<int, string>>
		{
			{
				3,
				new ValueTuple<int, string>(7, LordRecruitmentBehavior.GetLootItemIdBasedOnLevel(3))
			},
			{
				4,
				new ValueTuple<int, string>(5, LordRecruitmentBehavior.GetLootItemIdBasedOnLevel(4))
			},
			{
				5,
				new ValueTuple<int, string>(4, LordRecruitmentBehavior.GetLootItemIdBasedOnLevel(5))
			},
			{
				6,
				new ValueTuple<int, string>(2, LordRecruitmentBehavior.GetLootItemIdBasedOnLevel(6))
			},
			{
				7,
				new ValueTuple<int, string>(1, LordRecruitmentBehavior.GetLootItemIdBasedOnLevel(7))
			}
		};

		// Token: 0x0400072D RID: 1837
		private const int RandomMinValue = 0;

		// Token: 0x0400072E RID: 1838
		private const int RandomMaxValue = 99;

		// Token: 0x0400072F RID: 1839
		private Dictionary<Hero, CampaignTime> ActionLastPerHero = new Dictionary<Hero, CampaignTime>();

		// Token: 0x04000730 RID: 1840
		private CampaignTime _actionStart01;

		// Token: 0x04000731 RID: 1841
		private CampaignTime actionStart_02;

		// Token: 0x04000732 RID: 1842
		private CampaignTime actionStart_03;

		// Token: 0x04000733 RID: 1843
		private CampaignTime actionStart_04;

		// Token: 0x04000734 RID: 1844
		private int _lastzhengzhaoshibinghourly;

		// Token: 0x04000735 RID: 1845
		private bool _isPromote;

		// Token: 0x02000381 RID: 897
		private struct StrategyRecord
		{
			// Token: 0x1700040D RID: 1037
			// (get) Token: 0x06001917 RID: 6423 RVA: 0x000CF3F6 File Offset: 0x000CD5F6
			// (set) Token: 0x06001918 RID: 6424 RVA: 0x000CF3FE File Offset: 0x000CD5FE
			public HeroTrainStrategyManager.TrainingStrategy Strategy { readonly get; set; }

			// Token: 0x1700040E RID: 1038
			// (get) Token: 0x06001919 RID: 6425 RVA: 0x000CF407 File Offset: 0x000CD607
			// (set) Token: 0x0600191A RID: 6426 RVA: 0x000CF40F File Offset: 0x000CD60F
			public CampaignTime LastUpdateTime { readonly get; set; }

			// Token: 0x1700040F RID: 1039
			// (get) Token: 0x0600191B RID: 6427 RVA: 0x000CF418 File Offset: 0x000CD618
			// (set) Token: 0x0600191C RID: 6428 RVA: 0x000CF420 File Offset: 0x000CD620
			public CampaignTime LastExecutionTime { readonly get; set; }
		}
	}
}
