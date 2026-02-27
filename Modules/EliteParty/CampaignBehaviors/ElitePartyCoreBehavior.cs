using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.EliteParty.Models;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.CampaignBehaviors
{
	// Token: 0x02000233 RID: 563
	public class ElitePartyCoreBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600124B RID: 4683 RVA: 0x000AF916 File Offset: 0x000ADB16
		public ElitePartyCoreBehavior()
		{
			this.idToSpecialityDict = new Dictionary<string, HashSet<ElitePartySpeciality>>();
			this.eliteParties = new Dictionary<PartyBase, Dictionary<HeroSpeciality, int>>();
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x000AF938 File Offset: 0x000ADB38
		public int TryGetPartyEliteLevel(PartyBase party, HeroSpeciality elitePartySpeciality)
		{
			bool flag = !this.eliteParties.ContainsKey(party);
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				KeyValuePair<HeroSpeciality, int> keyValuePair = (from kvp in this.eliteParties[party]
				where kvp.Key == elitePartySpeciality
				select kvp).FirstOrDefault<KeyValuePair<HeroSpeciality, int>>();
				bool flag2 = elitePartySpeciality.Equals(default(KeyValuePair<HeroSpeciality, int>));
				if (flag2)
				{
					result = 0;
				}
				else
				{
					result = keyValuePair.Value;
				}
			}
			return result;
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x000AF9C0 File Offset: 0x000ADBC0
		public Dictionary<string, List<string>> TryGetPlayerPartyEliteDescription()
		{
			bool flag = !this.eliteParties.ContainsKey(PartyBase.MainParty);
			Dictionary<string, List<string>> result;
			if (flag)
			{
				result = null;
			}
			else
			{
				Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
				foreach (KeyValuePair<HeroSpeciality, int> keyValuePair in this.eliteParties[PartyBase.MainParty])
				{
					HeroSpeciality key = keyValuePair.Key;
					int value = keyValuePair.Value;
					List<string> effectDescriptions = key.GetEffectDescriptions();
					dictionary[key.Speciality.Name.ToString()] = effectDescriptions;
				}
				result = dictionary;
			}
			return result;
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x000AFA7C File Offset: 0x000ADC7C
		public bool IsPlayerTroopElite()
		{
			return this.eliteParties.ContainsKey(PartyBase.MainParty);
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x000AFA9E File Offset: 0x000ADC9E
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnDailyTickParty));
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x000AFAD1 File Offset: 0x000ADCD1
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.Initialize();
			Campaign.Current.MobileParties.ForEach(delegate(MobileParty party)
			{
				this.OnDailyTickParty(party);
			});
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x000AFAF8 File Offset: 0x000ADCF8
		private void OnDailyTickParty(MobileParty mobileParty)
		{
			bool flag = mobileParty == null || mobileParty.LeaderHero == null;
			if (!flag)
			{
				List<HeroSpeciality> heroSpecialitiesByClassReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialitiesByClassReadOnly(mobileParty.LeaderHero, SpecialityClass.EliteParty);
				bool flag2 = heroSpecialitiesByClassReadOnly == null || heroSpecialitiesByClassReadOnly.Count == 0;
				if (!flag2)
				{
					Dictionary<HeroSpeciality, int> dictionary = new Dictionary<HeroSpeciality, int>();
					using (List<HeroSpeciality>.Enumerator enumerator = heroSpecialitiesByClassReadOnly.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							HeroSpeciality heroElitePartySpeciality = enumerator.Current;
							int num = 0;
							int number = (from troop in mobileParty.MemberRoster.GetTroopRoster()
							where troop.Character.StringId == heroElitePartySpeciality.Speciality.EliteTroop
							select troop).FirstOrDefault<TroopRosterElement>().Number;
							bool flag3 = number == 0;
							if (!flag3)
							{
								float num2 = (float)number / (float)mobileParty.MemberRoster.TotalRegulars;
								bool flag4 = num2 < 0.4f;
								if (!flag4)
								{
									bool flag5 = num2 >= 0.999f;
									if (flag5)
									{
										num = 4;
									}
									else
									{
										bool flag6 = num2 >= 0.8f;
										if (flag6)
										{
											num = 3;
										}
										else
										{
											bool flag7 = num2 >= 0.6f;
											if (flag7)
											{
												num = 2;
											}
											else
											{
												bool flag8 = num2 >= 0.3f;
												if (flag8)
												{
													num = 1;
												}
											}
										}
									}
									bool flag9 = num > 0;
									if (flag9)
									{
										dictionary[heroElitePartySpeciality] = num;
									}
								}
							}
						}
					}
					bool flag10 = dictionary.Count <= 0;
					if (flag10)
					{
						this.eliteParties.Remove(mobileParty.Party);
					}
					else
					{
						this.eliteParties[mobileParty.Party] = dictionary;
					}
				}
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x000AFCD8 File Offset: 0x000ADED8
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x000AFCDB File Offset: 0x000ADEDB
		public void Initialize()
		{
			this.LoadSpecialities();
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x000AFCE8 File Offset: 0x000ADEE8
		private void LoadSpecialities()
		{
			string codeDataCsvPath = PathHelper.GetCodeDataCsvPath(ElitePartySubModule.ModuleName, "天下骁锐");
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
							IEnumerable<ElitePartySpecialityCSVWrapper> records = csvReader.GetRecords<ElitePartySpecialityCSVWrapper>();
							foreach (ElitePartySpecialityCSVWrapper elitePartySpecialityCSVWrapper in records)
							{
								bool flag2 = string.IsNullOrEmpty(elitePartySpecialityCSVWrapper.ID) || string.IsNullOrEmpty(elitePartySpecialityCSVWrapper.SpecialityID);
								if (!flag2)
								{
									ElitePartySpeciality elitePartySpeciality = ElitePartyHelper.ConvertWrapper(elitePartySpecialityCSVWrapper);
									TKLog.Speciality.Debug(string.Concat(new string[]
									{
										"[精兵系统初始化 | 加載精兵特性]: New ElitePartySpeciality Loaded: ID=",
										elitePartySpeciality.ID,
										", Name=",
										elitePartySpeciality.Name.ToString(),
										", Description=",
										elitePartySpeciality.EffectDescription.ToString()
									}));
									HashSet<ElitePartySpeciality> hashSet;
									bool flag3 = !this.idToSpecialityDict.TryGetValue(elitePartySpeciality.ID, out hashSet);
									if (flag3)
									{
										hashSet = new HashSet<ElitePartySpeciality>();
										this.idToSpecialityDict[elitePartySpeciality.ID] = hashSet;
									}
									hashSet.Add(elitePartySpeciality);
								}
							}
						}
					}
					TKLog.Speciality.Debug("[精兵系统初始化完成]");
				}
				catch (Exception ex)
				{
					TKLog.Speciality.Debug("[精兵系统初始化失敗]: System Initialize failed. Reason=" + ex.ToString());
				}
			}
			else
			{
				TKLog.Speciality.Debug("[精兵系统初始化失敗]: System Initialize failed. Reason=File_Not_Found. FilePath=" + codeDataCsvPath);
			}
		}

		// Token: 0x04000836 RID: 2102
		private Dictionary<string, HashSet<ElitePartySpeciality>> idToSpecialityDict;

		// Token: 0x04000837 RID: 2103
		private Dictionary<PartyBase, Dictionary<HeroSpeciality, int>> eliteParties;
	}
}
