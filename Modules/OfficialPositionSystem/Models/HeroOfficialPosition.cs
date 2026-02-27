using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x0200013E RID: 318
	public class HeroOfficialPosition
	{
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x000535A4 File Offset: 0x000517A4
		public OfficialPosition[] OfficialPositions
		{
			get
			{
				return this.officialPositions;
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x000535BC File Offset: 0x000517BC
		public HeroOfficialPosition()
		{
			this.ToShowInGautletUI = false;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000535D0 File Offset: 0x000517D0
		public HeroOfficialPosition(OfficialPosition[] officialPositions, int merit, string force, bool isActive)
		{
			this.officialPositions = new OfficialPosition[Enum.GetNames(typeof(OfficialPositionIndex)).Length];
			officialPositions.CopyTo(this.officialPositions, 0);
			this.Merit = merit;
			this.Force = force;
			this.IsActive = isActive;
			this.ToShowInGautletUI = true;
			this.NobleScore = new BattleRecord(0);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00053638 File Offset: 0x00051838
		public HeroOfficialPosition(OfficialPosition[] officialPositions, int merit, string force, bool isActive, Hero governedByHero)
		{
			this.officialPositions = new OfficialPosition[Enum.GetNames(typeof(OfficialPositionIndex)).Length];
			officialPositions.CopyTo(this.officialPositions, 0);
			this.Merit = merit;
			this.Force = force;
			this.IsActive = isActive;
			this.ToShowInGautletUI = true;
			this.GovernedByHero = governedByHero;
			this.NobleScore = new BattleRecord(0);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000536A8 File Offset: 0x000518A8
		public static void StringifyAllHeroOfficialPositions()
		{
			foreach (KeyValuePair<string, HeroOfficialPosition[]> keyValuePair in TKCampaign.Current.OfficialPositionSystem.heroIDToHeroOfficialPositionDict)
			{
				TKLog.Instance.Debug("To Stringify HeroOfficialPositions for Hero: " + keyValuePair.Key);
				foreach (HeroOfficialPosition heroOfficialPosition in keyValuePair.Value)
				{
					TKLog.Instance.Debug("To Stringify HeroOfficialPositions for Hero for Kingdom: " + heroOfficialPosition.Force);
					heroOfficialPosition.StringifyHeroOfficialPositions();
				}
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00053760 File Offset: 0x00051960
		private void StringifyHeroOfficialPositions()
		{
			OfficialPosition[] array = this.officialPositions;
			bool flag = array != null && array.Length > 0;
			if (flag)
			{
				this.OfficialPositionIDs = new string[this.officialPositions.Length];
				for (int i = 0; i < this.officialPositions.Length; i++)
				{
					this.OfficialPositionIDs[i] = ((this.officialPositions[i] == null) ? string.Empty : this.officialPositions[i].ID);
				}
			}
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x000537DC File Offset: 0x000519DC
		public void ParseOfficialPositionsFromIDsAfterLoading()
		{
			bool flag = this.OfficialPositionIDs == null || this.OfficialPositionIDs.Length == 0;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug("[官职系统] 英雄官职ID数组为空，跳过解析");
				}
				this.officialPositions = Array.Empty<OfficialPosition>();
			}
			else
			{
				try
				{
					this.officialPositions = new OfficialPosition[this.OfficialPositionIDs.Length];
					for (int i = 0; i < this.OfficialPositionIDs.Length; i++)
					{
						string text = this.OfficialPositionIDs[i];
						string text2 = this.Force ?? "未知势力";
						bool flag2 = string.IsNullOrWhiteSpace(text);
						if (flag2)
						{
							this.officialPositions[i] = null;
							ILogger instance2 = TKLog.Instance;
							if (instance2 != null)
							{
								instance2.Warning(string.Format("[官职系统] 索引{0}的官职ID为空，势力：{1}", i, text2));
							}
						}
						else
						{
							try
							{
								OfficialPosition officialPositionByID = Campaign.Current.CampaignBehaviorManager.GetBehavior<OfficialPositionCoreBehavior>().GetOfficialPositionByID(text);
								this.officialPositions[i] = officialPositionByID;
								bool flag3 = officialPositionByID != null;
								if (flag3)
								{
									ILogger instance3 = TKLog.Instance;
									if (instance3 != null)
									{
										instance3.Debug(string.Format("[官职系统] 解析官职成功 - 势力：{0}，ID：{1}，官职名称：{2}", text2, text, officialPositionByID.Name));
									}
								}
								else
								{
									ILogger instance4 = TKLog.Instance;
									if (instance4 != null)
									{
										instance4.Warning(string.Concat(new string[]
										{
											"[官职系统] 解析官职失败 - 势力：",
											text2,
											"，ID：",
											text,
											"（未找到对应官职）"
										}));
									}
								}
							}
							catch (Exception ex)
							{
								this.officialPositions[i] = null;
								ILogger instance5 = TKLog.Instance;
								if (instance5 != null)
								{
									instance5.Error(string.Format("[官职系统] 解析索引{0}的官职ID({1})异常 - 势力：{2}，错误：{3}\n堆栈：{4}", new object[]
									{
										i,
										text,
										text2,
										ex.Message,
										ex.StackTrace
									}));
								}
							}
						}
					}
					ILogger instance6 = TKLog.Instance;
					if (instance6 != null)
					{
						instance6.Debug(string.Format("[官职系统] 完成官职ID解析，共处理{0}个ID", this.OfficialPositionIDs.Length));
					}
				}
				catch (Exception ex2)
				{
					ILogger instance7 = TKLog.Instance;
					if (instance7 != null)
					{
						instance7.Error("[官职系统] 解析英雄官职ID时发生致命异常：" + ex2.Message + "\n堆栈：" + ex2.StackTrace);
					}
					this.officialPositions = Array.Empty<OfficialPosition>();
				}
			}
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00053A40 File Offset: 0x00051C40
		public void SetHeroOP(OfficialPosition newOP, Hero governedByHero)
		{
			bool flag = newOP.IsMilitaryOP();
			if (flag)
			{
				this.SetHeroMilitaryOP(newOP);
			}
			else
			{
				bool flag2 = newOP.IsWartempOP();
				if (flag2)
				{
					this.SetHeroWarTempOP(newOP);
				}
				else
				{
					bool flag3 = newOP.IsPoliticalOP();
					if (flag3)
					{
						this.SetHeroPoliticalOP(newOP);
					}
				}
			}
			this.GovernedByHero = governedByHero;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00053A98 File Offset: 0x00051C98
		public int ApplyMeritChange(int meritChange)
		{
			this.Merit += meritChange;
			bool flag = this.Merit < 0;
			if (flag)
			{
				this.Merit = 0;
			}
			return this.Merit;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00053AD4 File Offset: 0x00051CD4
		public OfficialPosition GetHeroMilitaryOP()
		{
			bool flag = this.officialPositions[0] == null;
			OfficialPosition result;
			if (flag)
			{
				result = TKCampaign.Current.OfficialPositionSystem.idToPositionDict["sg_op_baishen"];
			}
			else
			{
				result = this.officialPositions[0];
			}
			return result;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00053B1A File Offset: 0x00051D1A
		public void SetHeroMilitaryOP(OfficialPosition militaryOP)
		{
			this.officialPositions[0] = militaryOP;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00053B28 File Offset: 0x00051D28
		public OfficialPosition GetHeroWarTempOP()
		{
			return this.officialPositions[1];
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00053B42 File Offset: 0x00051D42
		public void SetHeroWarTempOP(OfficialPosition warTempOP)
		{
			this.officialPositions[1] = warTempOP;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00053B50 File Offset: 0x00051D50
		public OfficialPosition GetHeroPoliticalOP()
		{
			return this.officialPositions[2];
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00053B6A File Offset: 0x00051D6A
		public void SetHeroPoliticalOP(OfficialPosition politicalOP)
		{
			this.officialPositions[2] = politicalOP;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00053B78 File Offset: 0x00051D78
		public OfficialPosition GetHeroNobleOP()
		{
			return this.officialPositions[3];
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00053B92 File Offset: 0x00051D92
		public void SetHeroNobleOP(OfficialPosition nobleOP)
		{
			this.officialPositions[3] = nobleOP;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00053BA0 File Offset: 0x00051DA0
		public bool IsOfficialForce()
		{
			return !(this.Force == OfficialPositionConstants.BelongToNoForce.ToString());
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00053BCA File Offset: 0x00051DCA
		public void OnNewBattleRecord(MapEvent.BattleTypes battleType, bool isWinner)
		{
			this.NobleScore.OnNewBattleRecord(battleType, isWinner);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00053BDC File Offset: 0x00051DDC
		public bool IsEligibleForNobleOp()
		{
			float num = 10f;
			Kingdom kingdom2 = Campaign.Current.Kingdoms.FirstOrDefault((Kingdom kingdom) => kingdom.Name.ToString() == this.Force);
			bool flag = kingdom2 == null;
			bool result;
			if (flag)
			{
				TKLog.Instance.Debug("IsEligibleForNobleOP does not belong to any kingdom.");
				result = false;
			}
			else
			{
				int num2 = kingdom2.Heroes.Count((Hero hero) => TKCampaign.Current.OfficialPositionSystem.GetHeroActiveNobleOP(hero) != null);
				int num3 = kingdom2.Settlements.Count((Settlement s) => s.IsVillage);
				bool flag2 = num3 == 0;
				if (flag2)
				{
					TKLog.Instance.Debug(string.Format("Kingdom {0} has no villages.", kingdom2.Name));
					result = false;
				}
				else
				{
					float num4 = 1f + (float)num2 / (float)num3;
					float num5 = num * (float)Math.Pow((double)num4, (double)num2);
					result = (this.NobleScore.Value >= num5);
				}
			}
			return result;
		}

		// Token: 0x04000383 RID: 899
		[SaveableField(1)]
		public string[] OfficialPositionIDs;

		// Token: 0x04000384 RID: 900
		[SaveableField(2)]
		public int Merit;

		// Token: 0x04000385 RID: 901
		[SaveableField(3)]
		public string Force;

		// Token: 0x04000386 RID: 902
		[SaveableField(4)]
		public bool IsActive;

		// Token: 0x04000387 RID: 903
		[SaveableField(5)]
		public bool ToShowInGautletUI;

		// Token: 0x04000388 RID: 904
		[SaveableField(6)]
		public Hero GovernedByHero;

		// Token: 0x04000389 RID: 905
		[SaveableField(7)]
		public BattleRecord NobleScore;

		// Token: 0x0400038A RID: 906
		private OfficialPosition[] officialPositions;
	}
}
