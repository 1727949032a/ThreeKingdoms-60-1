using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.CSharp.RuntimeBinder;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000C8 RID: 200
	public class SpecialityCoreBehavior : CampaignBehaviorBase
	{
		// Token: 0x060004A1 RID: 1185 RVA: 0x000413BC File Offset: 0x0003F5BC
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreatedPartialFollowUpEnd));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.InitPlayerSpecialitiesByCulture));
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00041412 File Offset: 0x0003F612
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this.Initialize();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0004141C File Offset: 0x0003F61C
		private void OnNewGameCreatedPartialFollowUpEnd(CampaignGameStarter starter)
		{
			this.InitializeSpecialitiesForAllHeroesNewGame();
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00041428 File Offset: 0x0003F628
		public override void SyncData(IDataStore dataStore)
		{
			bool isSaving = dataStore.IsSaving;
			if (isSaving)
			{
				this.SaveHeroToSpecialityDictToList();
			}
			dataStore.SyncData<Dictionary<string, Speciality>>("SpecialitySystem_IDtoSpecialityDict", ref this.idToSpecialityDict);
			TKLog.Speciality.Debug(string.Concat(new string[]
			{
				"[特性系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [特性系統-特性合集] Data synced."
			}));
			dataStore.SyncData<Dictionary<Hero, List<HeroSpeciality>>>("SpecialitySystem_heroToSpecialityDictForSaveLoad", ref this.heroToSpecialityDictForSaveLoad);
			TKLog.Speciality.Debug(string.Concat(new string[]
			{
				"[特性系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [特性系統-NPC特性] Data synced."
			}));
			dataStore.SyncData<Dictionary<int, int>>("SpecialitySystem_LevelToExpDict", ref this.LevelToExpDict);
			TKLog.Speciality.Debug(string.Concat(new string[]
			{
				"[特性系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [特性系統-升级所需经验列表] Data synced."
			}));
			dataStore.SyncData<bool>("SpecialitySystem_hasCompletedHeroInitialSpecialitiesSet", ref this.hasCompletedHeroInitialSpecialitiesSet);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[特性系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [特性系統-NPC特性初始化完成] Data Synced."
			}));
			dataStore.SyncData<bool>(base.GetType().Name + "_donePlayerSpecialitiesInit", ref this._donePlayerSpecialitiesInit);
			bool isLoading = dataStore.IsLoading;
			if (isLoading)
			{
				this.LoadHeroToSpecialityDictFromList();
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000415EC File Offset: 0x0003F7EC
		private void SaveHeroToSpecialityDictToList()
		{
			this.heroToSpecialityDictForSaveLoad = new Dictionary<Hero, List<HeroSpeciality>>();
			foreach (KeyValuePair<Hero, HashSet<HeroSpeciality>> keyValuePair in this.heroToSpecialityDict)
			{
				this.heroToSpecialityDictForSaveLoad[keyValuePair.Key] = keyValuePair.Value.ToList<HeroSpeciality>();
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00041668 File Offset: 0x0003F868
		private void LoadHeroToSpecialityDictFromList()
		{
			this.heroToSpecialityDict = new Dictionary<Hero, HashSet<HeroSpeciality>>();
			foreach (KeyValuePair<Hero, List<HeroSpeciality>> keyValuePair in this.heroToSpecialityDictForSaveLoad)
			{
				this.heroToSpecialityDict[keyValuePair.Key] = new HashSet<HeroSpeciality>(keyValuePair.Value);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x000416E4 File Offset: 0x0003F8E4
		public SpecialityCoreBehavior()
		{
			this.idToSpecialityDict = new Dictionary<string, Speciality>();
			this.heroToSpecialityDict = new Dictionary<Hero, HashSet<HeroSpeciality>>();
			this.LevelToExpDict = new Dictionary<int, int>
			{
				{
					1,
					100
				},
				{
					2,
					200
				},
				{
					3,
					350
				},
				{
					4,
					400
				},
				{
					5,
					600
				},
				{
					6,
					750
				},
				{
					7,
					1000
				},
				{
					8,
					1250
				},
				{
					9,
					2000
				},
				{
					10,
					0
				}
			};
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00041797 File Offset: 0x0003F997
		public void Initialize()
		{
			this.LoadSpecialities();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000417A4 File Offset: 0x0003F9A4
		private void LoadSpecialities()
		{
			string codeDataCsvPath = PathHelper.GetCodeDataCsvPath(SpecialitySubModule.ModuleName, "特性表");
			bool flag = File.Exists(codeDataCsvPath);
			if (flag)
			{
				try
				{
					CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);
					csvConfiguration.AllowComments = true;
					csvConfiguration.Comment = '#';
					csvConfiguration.Encoding = Encoding.UTF8;
					using (StreamReader streamReader = new StreamReader(codeDataCsvPath))
					{
						using (CsvReader csvReader = new CsvReader(streamReader, csvConfiguration, false))
						{
							IEnumerable<SpecialityCSVWrapper> records = csvReader.GetRecords<SpecialityCSVWrapper>();
							foreach (SpecialityCSVWrapper specialityCSVWrapper in records)
							{
								bool flag2 = string.IsNullOrEmpty(specialityCSVWrapper.ID);
								if (!flag2)
								{
									bool flag3 = !this.idToSpecialityDict.ContainsKey(specialityCSVWrapper.ID);
									if (flag3)
									{
										Speciality speciality = SpecialityHelper.ConvertWrapper(specialityCSVWrapper);
										TKLog.Speciality.Debug(string.Concat(new string[]
										{
											"[特性系统初始化 | 加載特性]: New Speciality Loaded: ID=",
											speciality.ID,
											", Name=",
											speciality.Name.ToString(),
											", Description=",
											speciality.Description.ToString()
										}));
										this.idToSpecialityDict[speciality.ID] = speciality;
									}
								}
							}
						}
					}
					TKLog.Speciality.Debug("[特性系统初始化完成]");
				}
				catch (Exception ex)
				{
					TKLog.Speciality.Debug("[特性系统初始化失敗]: System Initialize failed. Reason=" + ex.ToString());
				}
			}
			else
			{
				TKLog.Speciality.Debug("[特性系统初始化失敗]: System Initialize failed. Reason=File_Not_Found. FilePath=" + codeDataCsvPath);
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000419C4 File Offset: 0x0003FBC4
		private Dictionary<string, List<SpecialityCoreBehavior.SpecialityConfig>> LoadHeroPresetSpecialities(string filePath)
		{
			Dictionary<string, List<SpecialityCoreBehavior.SpecialityConfig>> dictionary = new Dictionary<string, List<SpecialityCoreBehavior.SpecialityConfig>>();
			bool flag = File.Exists(filePath);
			if (flag)
			{
				try
				{
					CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);
					csvConfiguration.AllowComments = true;
					csvConfiguration.Comment = '#';
					csvConfiguration.Encoding = Encoding.UTF8;
					using (StreamReader streamReader = new StreamReader(filePath))
					{
						using (CsvReader csvReader = new CsvReader(streamReader, csvConfiguration, false))
						{
							IEnumerable<object> records = csvReader.GetRecords<object>();
							foreach (object arg in records)
							{
								if (SpecialityCoreBehavior.<>o__14.<>p__1 == null)
								{
									SpecialityCoreBehavior.<>o__14.<>p__1 = CallSite<Func<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(SpecialityCoreBehavior)));
								}
								Func<CallSite, object, string> target = SpecialityCoreBehavior.<>o__14.<>p__1.Target;
								CallSite <>p__ = SpecialityCoreBehavior.<>o__14.<>p__1;
								if (SpecialityCoreBehavior.<>o__14.<>p__0 == null)
								{
									SpecialityCoreBehavior.<>o__14.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "HeroID", typeof(SpecialityCoreBehavior), new CSharpArgumentInfo[]
									{
										CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
									}));
								}
								string key = target(<>p__, SpecialityCoreBehavior.<>o__14.<>p__0.Target(SpecialityCoreBehavior.<>o__14.<>p__0, arg));
								if (SpecialityCoreBehavior.<>o__14.<>p__3 == null)
								{
									SpecialityCoreBehavior.<>o__14.<>p__3 = CallSite<Func<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(SpecialityCoreBehavior)));
								}
								Func<CallSite, object, string> target2 = SpecialityCoreBehavior.<>o__14.<>p__3.Target;
								CallSite <>p__2 = SpecialityCoreBehavior.<>o__14.<>p__3;
								if (SpecialityCoreBehavior.<>o__14.<>p__2 == null)
								{
									SpecialityCoreBehavior.<>o__14.<>p__2 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "SpecialityId", typeof(SpecialityCoreBehavior), new CSharpArgumentInfo[]
									{
										CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
									}));
								}
								string text = target2(<>p__2, SpecialityCoreBehavior.<>o__14.<>p__2.Target(SpecialityCoreBehavior.<>o__14.<>p__2, arg));
								string text2 = null;
								try
								{
									if (SpecialityCoreBehavior.<>o__14.<>p__5 == null)
									{
										SpecialityCoreBehavior.<>o__14.<>p__5 = CallSite<Func<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(SpecialityCoreBehavior)));
									}
									Func<CallSite, object, string> target3 = SpecialityCoreBehavior.<>o__14.<>p__5.Target;
									CallSite <>p__3 = SpecialityCoreBehavior.<>o__14.<>p__5;
									if (SpecialityCoreBehavior.<>o__14.<>p__4 == null)
									{
										SpecialityCoreBehavior.<>o__14.<>p__4 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "SpecialityLevel", typeof(SpecialityCoreBehavior), new CSharpArgumentInfo[]
										{
											CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
										}));
									}
									text2 = target3(<>p__3, SpecialityCoreBehavior.<>o__14.<>p__4.Target(SpecialityCoreBehavior.<>o__14.<>p__4, arg));
								}
								catch
								{
									text2 = null;
								}
								bool flag2 = !string.IsNullOrEmpty(text);
								if (flag2)
								{
									List<string> list = text.Split(new char[]
									{
										'|'
									}).ToList<string>();
									List<int?> list2 = new List<int?>();
									bool flag3 = !string.IsNullOrEmpty(text2);
									if (flag3)
									{
										string[] array = text2.Split(new char[]
										{
											'|'
										});
										for (int i = 0; i < list.Count; i++)
										{
											int value;
											bool flag4 = i < array.Length && !string.IsNullOrEmpty(array[i]) && int.TryParse(array[i], out value);
											if (flag4)
											{
												list2.Add(new int?(value));
											}
											else
											{
												list2.Add(null);
											}
										}
									}
									else
									{
										for (int j = 0; j < list.Count; j++)
										{
											list2.Add(null);
										}
									}
									List<SpecialityCoreBehavior.SpecialityConfig> list3 = new List<SpecialityCoreBehavior.SpecialityConfig>();
									for (int k = 0; k < list.Count; k++)
									{
										list3.Add(new SpecialityCoreBehavior.SpecialityConfig
										{
											Id = list[k],
											Level = list2[k]
										});
									}
									dictionary[key] = list3;
								}
							}
						}
					}
				}
				catch (Exception arg2)
				{
					TKLog.Speciality.Debug(string.Format("[特性系统 | 读取外部特性数据失败]: {0}", arg2));
				}
			}
			else
			{
				TKLog.Speciality.Debug("[特性系统 | 外部特性数据文件不存在]: " + filePath);
			}
			return dictionary;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00041E5C File Offset: 0x0004005C
		public void InitializeSpecialitiesForAllHeroesNewGame()
		{
			bool flag = !this.hasCompletedHeroInitialSpecialitiesSet;
			if (flag)
			{
				TKLog.Speciality.Debug("[特性系统 | New Game]: AliveHeroes Count=" + Campaign.Current.AliveHeroes.Count.ToString());
				string codeDataCsvPath = PathHelper.GetCodeDataCsvPath(SpecialitySubModule.ModuleName, "人物预设特性表");
				Dictionary<string, List<SpecialityCoreBehavior.SpecialityConfig>> dictionary = this.LoadHeroPresetSpecialities(codeDataCsvPath);
				using (Dictionary<string, List<SpecialityCoreBehavior.SpecialityConfig>>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, List<SpecialityCoreBehavior.SpecialityConfig>> presetHeroSpecialitiesKvp = enumerator.Current;
						List<SpecialityCoreBehavior.SpecialityConfig> value = presetHeroSpecialitiesKvp.Value;
						Hero hero3 = Hero.AllAliveHeroes.FirstOrDefault((Hero hero) => hero.StringId == presetHeroSpecialitiesKvp.Key);
						bool flag2 = hero3 != null;
						if (flag2)
						{
							foreach (SpecialityCoreBehavior.SpecialityConfig specialityConfig in value)
							{
								bool flag3 = this.idToSpecialityDict.ContainsKey(specialityConfig.Id);
								if (flag3)
								{
									bool flag4 = specialityConfig.Level != null;
									int num;
									int maxLevel;
									if (flag4)
									{
										num = specialityConfig.Level.Value;
										int num2 = num + 3;
										maxLevel = ((num2 >= 10) ? 10 : MBRandom.RandomInt(num2, 11));
									}
									else
									{
										num = MBRandom.RandomInt(1, (hero3.Clan == null) ? 3 : (hero3.Clan.Tier + 1));
										int num3 = num + 3;
										maxLevel = ((num3 >= 10) ? 10 : MBRandom.RandomInt(num3, 11));
									}
									this.AddSpeciality(hero3, specialityConfig.Id, maxLevel, num, 0);
								}
							}
						}
					}
				}
				foreach (Hero hero2 in Campaign.Current.AliveHeroes)
				{
					bool flag5 = hero2 != null && hero2.IsReady && hero2 != Hero.MainHero;
					if (flag5)
					{
						int traitLevel = hero2.GetTraitLevel(DefaultTraits.Commander);
						int traitLevel2 = hero2.GetTraitLevel(DefaultTraits.Politician);
						int traitLevel3 = hero2.GetTraitLevel(DefaultTraits.Manager);
						int traitLevel4 = hero2.GetTraitLevel(DefaultTraits.Trader);
						int traitLevel5 = hero2.GetTraitLevel(DefaultTraits.KnightFightingSkills);
						int traitLevel6 = hero2.GetTraitLevel(DefaultTraits.ArcherFIghtingSkills);
						int traitLevel7 = hero2.GetTraitLevel(DefaultTraits.CavalryFightingSkills);
						int traitLevel8 = hero2.GetTraitLevel(DefaultTraits.HorseArcherFightingSkills);
						int traitLevel9 = hero2.GetTraitLevel(DefaultTraits.HuscarlFightingSkills);
						int traitLevel10 = hero2.GetTraitLevel(DefaultTraits.PeltastFightingSkills);
						int traitLevel11 = hero2.GetTraitLevel(DefaultTraits.HopliteFightingSkills);
						TKLog.Speciality.Debug(string.Format("NPC {0}的能力值：KnightFightingSkills={1}, CavalryFightingSkills={2}", hero2.Name, traitLevel5, traitLevel7));
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.Commander, traitLevel);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.Politician, traitLevel2);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.Manager, traitLevel3);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.Trader, traitLevel4);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.KnightFightingSkills, traitLevel5);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.ArcherFIghtingSkills, traitLevel6);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.CavalryFightingSkills, traitLevel7);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.HorseArcherFightingSkills, traitLevel8);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.HuscarlFightingSkills, traitLevel9);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.PeltastFightingSkills, traitLevel10);
						this.AssignSpecialitiesBasedOnTraitLevel(hero2, DefaultTraits.HopliteFightingSkills, traitLevel11);
					}
				}
				this.hasCompletedHeroInitialSpecialitiesSet = true;
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00042258 File Offset: 0x00040458
		private void InitPlayerSpecialitiesByCulture()
		{
			bool flag = !this._donePlayerSpecialitiesInit;
			if (flag)
			{
				List<SpecialityTemplate> source = new List<SpecialityTemplate>
				{
					new SpecialityTemplate("player_faction", "player_faction", 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 2),
						new SpecialityWeight(SpecialityClass.FootArcher, 2),
						new SpecialityWeight(SpecialityClass.Infantry, 2),
						new SpecialityWeight(SpecialityClass.Archer, 2),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 2),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 1)
					}),
					new SpecialityTemplate("yongliang", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 5),
						new SpecialityWeight(SpecialityClass.FootArcher, 2),
						new SpecialityWeight(SpecialityClass.Infantry, 3),
						new SpecialityWeight(SpecialityClass.Archer, 1),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 5),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 1)
					}),
					new SpecialityTemplate("yuzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 2),
						new SpecialityWeight(SpecialityClass.FootArcher, 4),
						new SpecialityWeight(SpecialityClass.Infantry, 5),
						new SpecialityWeight(SpecialityClass.Archer, 2),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 2),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 1)
					}),
					new SpecialityTemplate("youzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 5),
						new SpecialityWeight(SpecialityClass.FootArcher, 1),
						new SpecialityWeight(SpecialityClass.Infantry, 1),
						new SpecialityWeight(SpecialityClass.Archer, 4),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 5),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 1)
					}),
					new SpecialityTemplate("yizhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 1),
						new SpecialityWeight(SpecialityClass.FootArcher, 5),
						new SpecialityWeight(SpecialityClass.Infantry, 5),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 1),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 2)
					}),
					new SpecialityTemplate("yanzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 3),
						new SpecialityWeight(SpecialityClass.FootArcher, 3),
						new SpecialityWeight(SpecialityClass.Infantry, 5),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 1),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 1)
					}),
					new SpecialityTemplate("jizhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 3),
						new SpecialityWeight(SpecialityClass.FootArcher, 3),
						new SpecialityWeight(SpecialityClass.Infantry, 3),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 5),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 1)
					}),
					new SpecialityTemplate("jingzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 1),
						new SpecialityWeight(SpecialityClass.FootArcher, 5),
						new SpecialityWeight(SpecialityClass.Infantry, 4),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 1),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 2)
					}),
					new SpecialityTemplate("yangzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 1),
						new SpecialityWeight(SpecialityClass.FootArcher, 5),
						new SpecialityWeight(SpecialityClass.Infantry, 3),
						new SpecialityWeight(SpecialityClass.Archer, 5),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 1),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 1)
					}),
					new SpecialityTemplate("jiaozhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 1),
						new SpecialityWeight(SpecialityClass.FootArcher, 5),
						new SpecialityWeight(SpecialityClass.Infantry, 5),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 1),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 2)
					}),
					new SpecialityTemplate("sili", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 4),
						new SpecialityWeight(SpecialityClass.FootArcher, 2),
						new SpecialityWeight(SpecialityClass.Infantry, 4),
						new SpecialityWeight(SpecialityClass.Archer, 4),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 3),
						new SpecialityWeight(SpecialityClass.Skill, 4),
						new SpecialityWeight(SpecialityClass.Governor, 4)
					}),
					new SpecialityTemplate("qingzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 2),
						new SpecialityWeight(SpecialityClass.FootArcher, 5),
						new SpecialityWeight(SpecialityClass.Infantry, 5),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 3),
						new SpecialityWeight(SpecialityClass.Skill, 3),
						new SpecialityWeight(SpecialityClass.Governor, 2)
					}),
					new SpecialityTemplate("xuzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 2),
						new SpecialityWeight(SpecialityClass.FootArcher, 5),
						new SpecialityWeight(SpecialityClass.Infantry, 5),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 1),
						new SpecialityWeight(SpecialityClass.Skill, 4),
						new SpecialityWeight(SpecialityClass.Governor, 3)
					}),
					new SpecialityTemplate("bingzhou", string.Empty, 5, new HashSet<SpecialityWeight>
					{
						new SpecialityWeight(SpecialityClass.Cavalry, 5),
						new SpecialityWeight(SpecialityClass.FootArcher, 3),
						new SpecialityWeight(SpecialityClass.Infantry, 3),
						new SpecialityWeight(SpecialityClass.Archer, 3),
						new SpecialityWeight(SpecialityClass.MeleeCavalry, 2),
						new SpecialityWeight(SpecialityClass.Skill, 2),
						new SpecialityWeight(SpecialityClass.Governor, 2)
					})
				};
				SpecialityTemplate specialityTemplate = (from st in source
				where st.CultureStringId == Clan.PlayerClan.Culture.StringId
				select st).FirstOrDefault<SpecialityTemplate>();
				bool flag2 = !specialityTemplate.IsValid();
				if (flag2)
				{
					TKLog.Speciality.Debug("PlayerClan not initialized with Speciality. No Template found. Culture: " + Clan.PlayerClan.Culture.StringId);
				}
				else
				{
					specialityTemplate.ResetTemplateData(null);
					for (int i = 3; i > 0; i--)
					{
						string text = specialityTemplate.PickUpSpeciality();
						bool flag3 = string.IsNullOrEmpty(text);
						if (flag3)
						{
							break;
						}
						int initLevel = MBRandom.RandomInt(1, Clan.PlayerClan.Tier + 1);
						int maxLevel = 10;
						this.AddSpeciality(Hero.MainHero, text, maxLevel, initLevel, 0);
					}
					this._donePlayerSpecialitiesInit = true;
				}
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00042A30 File Offset: 0x00040C30
		private void AssignSpecialitiesBasedOnTraitLevel(Hero hero, TraitObject trait, int traitLevel)
		{
			bool flag = traitLevel < 10;
			if (!flag)
			{
				int count = 0;
				bool flag2 = traitLevel >= 18;
				if (flag2)
				{
					count = MBRandom.RandomInt(2, 4);
				}
				else
				{
					bool flag3 = traitLevel >= 14;
					if (flag3)
					{
						count = MBRandom.RandomInt(1, 3);
					}
					else
					{
						bool flag4 = traitLevel >= 10;
						if (flag4)
						{
							count = MBRandom.RandomInt(0, 2);
						}
					}
				}
				List<Speciality> list = (from s in this.idToSpecialityDict.Values
				where s.RelatedTraits.Contains(trait)
				select s).ToList<Speciality>();
				Extensions.Shuffle<Speciality>(list);
				foreach (Speciality speciality in list.Take(count))
				{
					int num = 0;
					bool flag5 = traitLevel >= 18;
					if (flag5)
					{
						num = MBRandom.RandomInt(5, 8);
					}
					else
					{
						bool flag6 = traitLevel >= 14;
						if (flag6)
						{
							num = MBRandom.RandomInt(3, 6);
						}
						else
						{
							bool flag7 = traitLevel >= 10;
							if (flag7)
							{
								num = MBRandom.RandomInt(1, 5);
							}
						}
					}
					int maxLevel = 0;
					bool flag8 = traitLevel >= 18;
					if (flag8)
					{
						maxLevel = Math.Max(num, MBRandom.RandomInt(7, 11));
					}
					else
					{
						bool flag9 = traitLevel >= 14;
						if (flag9)
						{
							maxLevel = Math.Max(num, MBRandom.RandomInt(5, 9));
						}
						else
						{
							bool flag10 = traitLevel >= 10;
							if (flag10)
							{
								maxLevel = Math.Max(num, MBRandom.RandomInt(3, 7));
							}
						}
					}
					this.AddSpeciality(hero, speciality.ID, maxLevel, num, 0);
				}
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00042BEC File Offset: 0x00040DEC
		private void ApplyExternalSpecialities(Hero hero, Dictionary<string, List<string>> externalHeroSpecialities)
		{
			List<string> list;
			bool flag = externalHeroSpecialities.TryGetValue(hero.StringId, out list);
			if (flag)
			{
				foreach (string specialityId in list)
				{
					this.AddSpeciality(hero, specialityId, 9, MBRandom.RandomInt(1, 6), 0);
				}
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00042C60 File Offset: 0x00040E60
		private void ApplyRandomSpecialities(Hero hero, int clanTier, SpecialityTemplate specialityTemplate, HashSet<string> heroesShouldBeAssignedWithPersuadeSpeciality, HashSet<string> heroesShouldBeAssignedWithFeiXiongJunSpeciality)
		{
			specialityTemplate.ResetTemplateData(hero);
			for (int i = clanTier; i > 0; i--)
			{
				string text = specialityTemplate.PickUpSpeciality();
				bool flag = string.IsNullOrEmpty(text);
				if (flag)
				{
					break;
				}
				int num = MBRandom.RandomInt(1, clanTier + 1);
				int maxLevel = MBRandom.RandomInt(num, 11);
				this.AddSpeciality(hero, text, maxLevel, num, 0);
			}
			bool flag2 = heroesShouldBeAssignedWithPersuadeSpeciality.Contains(hero.StringId);
			if (flag2)
			{
				this.AddSpeciality(hero, SpecialityCollection.Persuade, 9, MBRandom.RandomInt(3, 6), 0);
			}
			bool flag3 = heroesShouldBeAssignedWithFeiXiongJunSpeciality.Contains(hero.StringId);
			if (flag3)
			{
				this.AddSpeciality(hero, SpecialityCollection.FeiXiongJun, 9, MBRandom.RandomInt(3, 6), 0);
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00042D18 File Offset: 0x00040F18
		public HeroSpeciality AddSpeciality(Hero hero, string specialityId, int maxLevel, int initLevel = 1, int initExp = 0)
		{
			bool flag = !this.idToSpecialityDict.ContainsKey(specialityId);
			HeroSpeciality result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = !this.heroToSpecialityDict.ContainsKey(hero);
				if (flag2)
				{
					this.heroToSpecialityDict[hero] = new HashSet<HeroSpeciality>();
				}
				bool flag3 = this.heroToSpecialityDict[hero].FirstOrDefault((HeroSpeciality heroSP) => heroSP.Speciality.ID == specialityId) != null;
				if (flag3)
				{
					TKLog.Speciality.Debug(string.Format("NPC：{0} 特性添加失败：特性ID不存在={1}", hero.Name, specialityId));
					result = null;
				}
				else
				{
					HeroSpeciality heroSpeciality = new HeroSpeciality(hero, this.idToSpecialityDict[specialityId], maxLevel, initLevel, initExp);
					this.heroToSpecialityDict[hero].Add(heroSpeciality);
					TKLog.Speciality.Debug(string.Format("NPC：{0} 獲得特性：{1}", hero.Name, this.idToSpecialityDict[specialityId].Name));
					result = heroSpeciality;
				}
			}
			return result;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00042E30 File Offset: 0x00041030
		public HashSet<Speciality> GetAllSpecialitiesReadOnly()
		{
			return new HashSet<Speciality>(this.idToSpecialityDict.Values);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00042E54 File Offset: 0x00041054
		public HashSet<HeroSpeciality> GetHeroAllSpecialities(Hero hero)
		{
			bool flag = !this.heroToSpecialityDict.ContainsKey(hero);
			HashSet<HeroSpeciality> result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = this.heroToSpecialityDict[hero];
			}
			return result;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00042E8C File Offset: 0x0004108C
		public HashSet<HeroSpeciality> GetHeroAllSpecialitiesReadOnly(Hero hero)
		{
			bool flag = !this.heroToSpecialityDict.ContainsKey(hero);
			HashSet<HeroSpeciality> result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = new HashSet<HeroSpeciality>(this.heroToSpecialityDict[hero]);
			}
			return result;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00042EC8 File Offset: 0x000410C8
		public HeroSpeciality GetHeroSpeciality(Hero hero, string specialityId)
		{
			bool flag = hero == null;
			HeroSpeciality result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = !this.heroToSpecialityDict.ContainsKey(hero);
				if (flag2)
				{
					result = null;
				}
				else
				{
					result = (from s in this.heroToSpecialityDict[hero]
					where s.Speciality.ID == specialityId
					select s).FirstOrDefault<HeroSpeciality>();
				}
			}
			return result;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00042F2C File Offset: 0x0004112C
		public int GetHeroSpecialityLevel(Hero hero, string specialityId)
		{
			HeroSpeciality heroSpeciality = this.GetHeroSpeciality(hero, specialityId);
			bool flag = heroSpeciality == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = heroSpeciality.Level;
			}
			return result;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00042F5C File Offset: 0x0004115C
		public HeroSpeciality GetHeroSpecialityReadOnly(Hero hero, string specialityId)
		{
			HashSet<HeroSpeciality> hashSet;
			bool flag = hero == null || !this.heroToSpecialityDict.TryGetValue(hero, out hashSet);
			HeroSpeciality result;
			if (flag)
			{
				result = null;
			}
			else
			{
				foreach (HeroSpeciality heroSpeciality in hashSet)
				{
					bool flag2 = heroSpeciality.Speciality.ID == specialityId;
					if (flag2)
					{
						return new HeroSpeciality(heroSpeciality);
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00042FF4 File Offset: 0x000411F4
		public HeroSpeciality GetSubCommanderSpecialityReadOnly(MobileParty mobileParty, string specialityId)
		{
			bool flag = mobileParty == null;
			HeroSpeciality result;
			if (flag)
			{
				result = null;
			}
			else
			{
				HeroSpeciality heroSpeciality = null;
				bool flag2 = mobileParty.EffectiveScout != mobileParty.LeaderHero;
				if (flag2)
				{
					Hero effectiveScout = mobileParty.EffectiveScout;
					bool flag3 = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(effectiveScout) == null;
					if (flag3)
					{
						HeroSpeciality heroSpecialityReadOnly = this.GetHeroSpecialityReadOnly(mobileParty.EffectiveScout, specialityId);
						bool flag4 = heroSpecialityReadOnly != null;
						if (flag4)
						{
							heroSpeciality = heroSpecialityReadOnly;
						}
					}
				}
				bool flag5 = mobileParty.EffectiveQuartermaster != mobileParty.LeaderHero;
				if (flag5)
				{
					Hero effectiveQuartermaster = mobileParty.EffectiveQuartermaster;
					bool flag6 = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(effectiveQuartermaster) == null;
					if (flag6)
					{
						HeroSpeciality heroSpecialityReadOnly2 = this.GetHeroSpecialityReadOnly(mobileParty.EffectiveQuartermaster, specialityId);
						bool flag7 = heroSpecialityReadOnly2 != null && (heroSpeciality == null || heroSpecialityReadOnly2.Level > heroSpeciality.Level);
						if (flag7)
						{
							heroSpeciality = heroSpecialityReadOnly2;
						}
					}
				}
				bool flag8 = mobileParty.EffectiveEngineer != mobileParty.LeaderHero;
				if (flag8)
				{
					Hero effectiveEngineer = mobileParty.EffectiveEngineer;
					bool flag9 = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(effectiveEngineer) == null;
					if (flag9)
					{
						HeroSpeciality heroSpecialityReadOnly3 = this.GetHeroSpecialityReadOnly(mobileParty.EffectiveEngineer, specialityId);
						bool flag10 = heroSpecialityReadOnly3 != null && (heroSpeciality == null || heroSpecialityReadOnly3.Level > heroSpeciality.Level);
						if (flag10)
						{
							heroSpeciality = heroSpecialityReadOnly3;
						}
					}
				}
				bool flag11 = mobileParty.EffectiveSurgeon != mobileParty.LeaderHero;
				if (flag11)
				{
					Hero effectiveSurgeon = mobileParty.EffectiveSurgeon;
					bool flag12 = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(effectiveSurgeon) == null;
					if (flag12)
					{
						HeroSpeciality heroSpecialityReadOnly4 = this.GetHeroSpecialityReadOnly(mobileParty.EffectiveSurgeon, specialityId);
						bool flag13 = heroSpecialityReadOnly4 != null && (heroSpeciality == null || heroSpecialityReadOnly4.Level > heroSpeciality.Level);
						if (flag13)
						{
							heroSpeciality = heroSpecialityReadOnly4;
						}
					}
				}
				bool flag14 = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(mobileParty) != null;
				if (flag14)
				{
					Hero captainOfBodyguard = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(mobileParty);
					bool flag15 = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(captainOfBodyguard) == null;
					if (flag15)
					{
						HeroSpeciality heroSpecialityReadOnly5 = this.GetHeroSpecialityReadOnly(captainOfBodyguard, specialityId);
						bool flag16 = heroSpecialityReadOnly5 != null && (heroSpeciality == null || heroSpecialityReadOnly5.Level > heroSpeciality.Level);
						if (flag16)
						{
							heroSpeciality = heroSpecialityReadOnly5;
						}
					}
				}
				bool flag17 = heroSpeciality == null;
				if (flag17)
				{
					result = null;
				}
				else
				{
					result = new HeroSpeciality(heroSpeciality);
				}
			}
			return result;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0004325C File Offset: 0x0004145C
		public HeroSpeciality GetArmySpeciality(MobileParty mobileParty, string specialityId)
		{
			Army army = mobileParty.Army;
			bool flag = ((army != null) ? army.Parties : null) == null || Extensions.IsEmpty<MobileParty>(army.Parties);
			HeroSpeciality result;
			if (flag)
			{
				result = null;
			}
			else
			{
				HeroSpeciality heroSpeciality = null;
				foreach (MobileParty mobileParty2 in army.Parties)
				{
					HeroSpeciality heroSpecialityReadOnly = this.GetHeroSpecialityReadOnly((mobileParty2 != null) ? mobileParty2.LeaderHero : null, specialityId);
					bool flag2 = heroSpecialityReadOnly != null && (heroSpeciality == null || heroSpecialityReadOnly.Level > heroSpeciality.Level);
					if (flag2)
					{
						heroSpeciality = heroSpecialityReadOnly;
					}
				}
				result = heroSpeciality;
			}
			return result;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00043320 File Offset: 0x00041520
		public int GetArmySpecialityLevel(MobileParty mobileParty, string specialityId)
		{
			Army army = mobileParty.Army;
			bool flag = ((army != null) ? army.Parties : null) == null || Extensions.IsEmpty<MobileParty>(army.Parties);
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = 0;
				foreach (MobileParty mobileParty2 in army.Parties)
				{
					int heroSpecialityLevel = this.GetHeroSpecialityLevel((mobileParty2 != null) ? mobileParty2.LeaderHero : null, specialityId);
					bool flag2 = heroSpecialityLevel > num;
					if (flag2)
					{
						num = heroSpecialityLevel;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000433D0 File Offset: 0x000415D0
		public HeroSpeciality GetPartySpeciality(MobileParty mobileParty, string specialityId)
		{
			bool flag = mobileParty == null;
			HeroSpeciality result;
			if (flag)
			{
				result = null;
			}
			else
			{
				HeroSpeciality heroSpeciality = null;
				foreach (TroopRosterElement troopRosterElement in mobileParty.MemberRoster.GetTroopRoster())
				{
					bool isHero = troopRosterElement.Character.IsHero;
					if (isHero)
					{
						Hero heroObject = troopRosterElement.Character.HeroObject;
						HeroSpeciality heroSpecialityReadOnly = this.GetHeroSpecialityReadOnly(heroObject, specialityId);
						bool flag2 = heroSpecialityReadOnly != null && (heroSpeciality == null || heroSpecialityReadOnly.Level > heroSpeciality.Level);
						if (flag2)
						{
							heroSpeciality = heroSpecialityReadOnly;
						}
					}
				}
				result = heroSpeciality;
			}
			return result;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00043494 File Offset: 0x00041694
		public List<HeroSpeciality> GetHeroSpecialitiesByClassReadOnly(Hero hero, SpecialityClass specialityClass)
		{
			bool flag = !this.heroToSpecialityDict.ContainsKey(hero);
			List<HeroSpeciality> result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = (from s in this.heroToSpecialityDict[hero]
				where s.Speciality.Class == specialityClass
				select s).ToList<HeroSpeciality>();
			}
			return result;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000434EC File Offset: 0x000416EC
		public List<HeroSpeciality> GetHeroSpecialitiesForFormationReadOnly(Hero hero, FormationClass troopFormationClass, BattleSideEnum battleSide, EffectRange effectRange)
		{
			bool flag = !this.heroToSpecialityDict.ContainsKey(hero);
			List<HeroSpeciality> result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = (from s in this.heroToSpecialityDict[hero]
				where (s.Speciality.FormationClasses.Contains(troopFormationClass) || s.Speciality.FormationClasses.Contains(10)) && (s.Speciality.SimulationSide == battleSide || s.Speciality.SimulationSide == 2) && (s.Speciality.EffectRange == effectRange || s.Speciality.EffectRange == EffectRange.All)
				select s).ToList<HeroSpeciality>();
			}
			return result;
		}

		// Token: 0x04000223 RID: 547
		[SaveableField(1)]
		internal Dictionary<string, Speciality> idToSpecialityDict;

		// Token: 0x04000224 RID: 548
		[SaveableField(2)]
		internal Dictionary<Hero, HashSet<HeroSpeciality>> heroToSpecialityDict;

		// Token: 0x04000225 RID: 549
		[SaveableField(3)]
		internal Dictionary<Hero, List<HeroSpeciality>> heroToSpecialityDictForSaveLoad;

		// Token: 0x04000226 RID: 550
		internal Dictionary<int, int> LevelToExpDict;

		// Token: 0x04000227 RID: 551
		internal bool hasCompletedHeroInitialSpecialitiesSet;

		// Token: 0x04000228 RID: 552
		private bool _donePlayerSpecialitiesInit;

		// Token: 0x020002E8 RID: 744
		public class SpecialityConfig
		{
			// Token: 0x17000401 RID: 1025
			// (get) Token: 0x06001673 RID: 5747 RVA: 0x000C7F1E File Offset: 0x000C611E
			// (set) Token: 0x06001674 RID: 5748 RVA: 0x000C7F26 File Offset: 0x000C6126
			public string Id { get; set; }

			// Token: 0x17000402 RID: 1026
			// (get) Token: 0x06001675 RID: 5749 RVA: 0x000C7F2F File Offset: 0x000C612F
			// (set) Token: 0x06001676 RID: 5750 RVA: 0x000C7F37 File Offset: 0x000C6137
			public int? Level { get; set; }
		}
	}
}
