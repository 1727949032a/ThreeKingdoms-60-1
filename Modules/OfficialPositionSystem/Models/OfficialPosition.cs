using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x02000141 RID: 321
	public class OfficialPosition : IComparable<OfficialPosition>
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0005440C File Offset: 0x0005260C
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x0005447D File Offset: 0x0005267D
		public int SupportWageFromForce
		{
			get
			{
				bool flag = this._supportWageFromForce != -1;
				int result;
				if (flag)
				{
					result = this._supportWageFromForce;
				}
				else
				{
					Hero mainHero = Hero.MainHero;
					MobileParty mobileParty = (mainHero != null) ? mainHero.PartyBelongedTo : null;
					bool flag2;
					if (mobileParty == null)
					{
						flag2 = (null != null);
					}
					else
					{
						PartyBase party = mobileParty.Party;
						flag2 = (((party != null) ? party.Owner : null) != null);
					}
					bool flag3 = !flag2 || !mobileParty.IsActive;
					if (flag3)
					{
						result = 0;
					}
					else
					{
						result = mobileParty.TotalWage;
					}
				}
				return result;
			}
			set
			{
				this._supportWageFromForce = value;
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00054488 File Offset: 0x00052688
		public bool ShouldSupportWageFromForceCoverAllCost()
		{
			return this._supportWageFromForce == -1;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x000544A4 File Offset: 0x000526A4
		public string InitAttachTo
		{
			get
			{
				return this.attachedTo_InitializeUsage_Only;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000544BC File Offset: 0x000526BC
		public string[] InitAvailableForces
		{
			get
			{
				return this.availableForces_InitializeUsage_Only;
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x000544D4 File Offset: 0x000526D4
		public OfficialPosition(string ID, uint Level, TextObject NameObject, string AttachedTo_InitUsage_Only, Dictionary<Kingdom, OfficialPosition> AttachedTo, string[] AvailableForces, int MeritNeeded, int SoldierNumberBonus, int CompanionNumberBonus, int ArmyNumberBonus, int DailyWage, int SupportWageFromForce, float SupportFoodRatioFromForce, bool CanPlayerControlHimself, bool CanPlayerInPolitics, OfficialPositionAward[] AwardsForPromotion, OfficialPositionBuff[] BuffsOfPromotion, OfficialPositionIndex Type, UnlockCondition unlockCondition, float InfluenceBuff)
		{
			this.ID = ID;
			this.Level = Level;
			this.Name = NameObject;
			this.attachedTo_InitializeUsage_Only = AttachedTo_InitUsage_Only;
			this.AttachedTo = AttachedTo;
			this.availableForces_InitializeUsage_Only = AvailableForces;
			this.MeritNeeded = MeritNeeded;
			this.PartySizeLimitBonus = SoldierNumberBonus;
			this.CompanionNumberBonus = CompanionNumberBonus;
			this.ArmyNumberBonus = ArmyNumberBonus;
			this.DailyWage = DailyWage;
			this.SupportWageFromForce = SupportWageFromForce;
			this.SupportFoodRatioFromForce = SupportFoodRatioFromForce;
			this.CanPlayerControlHimself = CanPlayerControlHimself;
			this.CanPlayerInPolitics = CanPlayerInPolitics;
			this.AwardsForPromotion = AwardsForPromotion;
			this.Type = Type;
			this.UnlockCondition = unlockCondition;
			this.Subordinates = new Dictionary<Kingdom, List<OfficialPosition>>();
			this.InfluenceBuff = InfluenceBuff;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0005458C File Offset: 0x0005278C
		public void DelayedInitialization()
		{
			Kingdom[] array = (from forceName in this.InitAvailableForces
			where OfficialPosition.TKForce2KingdomIdDict.ContainsKey(forceName)
			select Kingdom.All.FirstOrDefault((Kingdom kingdom) => kingdom.StringId == OfficialPosition.TKForce2KingdomIdDict[forceName]) into kingdom
			where kingdom != null
			select kingdom).ToArray<Kingdom>();
			bool flag = this.InitAvailableForces.Contains("汉");
			if (flag)
			{
				Kingdom[] first = (from force in Kingdom.All
				where !OfficialPosition.TKForce2KingdomIdDict.Values.Contains(force.StringId)
				select force).ToArray<Kingdom>();
				this.AvailableForces = first.Concat(array).ToArray<Kingdom>();
				TKLog.Official.Debug(string.Format("DelayedInitialization：官职{0} 可适用势力：{1}", this.Name, string.Join(",", (from k in this.AvailableForces
				select k.Name.ToString()).ToArray<string>())));
			}
			else
			{
				this.AvailableForces = array;
				TKLog.Official.Debug(string.Format("DelayedInitialization：官职{0} 可适用势力：{1}", this.Name, string.Join(",", (from k in this.AvailableForces
				select k.Name.ToString()).ToArray<string>())));
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00054720 File Offset: 0x00052920
		public int GetPriceForBribery()
		{
			return this.MeritNeeded * 100;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0005473C File Offset: 0x0005293C
		public bool IsMilitaryOP()
		{
			return this.Type == OfficialPositionIndex.Military;
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00054758 File Offset: 0x00052958
		public bool IsLowLevelMilitaryOP()
		{
			return this.IsMilitaryOP() && !this.CanPlayerControlHimself && !this.CanPlayerInPolitics && this.ID != "sg_op_baishen";
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00054798 File Offset: 0x00052998
		public bool IsMediumLevelMilitaryOP()
		{
			return this.IsMilitaryOP() && this.CanPlayerControlHimself && !this.CanPlayerInPolitics && this.Level > 0U;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x000547D0 File Offset: 0x000529D0
		public bool IsHighLevelMilitaryOP()
		{
			return this.IsMilitaryOP() && this.CanPlayerControlHimself && this.CanPlayerInPolitics;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x000547FC File Offset: 0x000529FC
		public bool IsWartempOP()
		{
			return this.Type == OfficialPositionIndex.WarTemp;
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00054818 File Offset: 0x00052A18
		public bool IsPoliticalOP()
		{
			return this.Type == OfficialPositionIndex.Political;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00054834 File Offset: 0x00052A34
		public bool IsNobleOP()
		{
			return this.Type == OfficialPositionIndex.Noble;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00054850 File Offset: 0x00052A50
		public void ApplyPromotionRewardsTo(Hero hero)
		{
			foreach (OfficialPositionAward officialPositionAward in this.AwardsForPromotion)
			{
				OfficialPositionAwardCategory awardCategory = officialPositionAward.AwardCategory;
				OfficialPositionAwardCategory officialPositionAwardCategory = awardCategory;
				if (officialPositionAwardCategory != OfficialPositionAwardCategory.Influence)
				{
					if (officialPositionAwardCategory == OfficialPositionAwardCategory.Gold)
					{
						bool flag = hero == Hero.MainHero;
						if (flag)
						{
							MBTextManager.SetTextVariable("Award_Value", officialPositionAward.AwardValue);
							MBInformationManager.AddQuickInformation(new TextObject("{=xxxxx}因官职升迁，被授予钱<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">{Award_Value}。", null), 0, null, "");
						}
					}
				}
				else
				{
					bool flag2 = hero == Hero.MainHero;
					if (flag2)
					{
						bool flag3 = Campaign.Current.GetCampaignBehavior<AuthorityBehavior>().CanPlayerGainInfluence();
						if (flag3)
						{
							GainKingdomInfluenceAction.ApplyForDefault(hero, (float)officialPositionAward.AwardValue);
							MBTextManager.SetTextVariable("Award_Value", officialPositionAward.AwardValue);
							MBInformationManager.AddQuickInformation(new TextObject("{=xxxxx}因官职升迁，被授予朝堂影响力<img src=\"General\\Icons\\Influence@2x\" extend=\"8\">{Award_Value}点。", null), 0, null, "");
						}
					}
					else
					{
						GainKingdomInfluenceAction.ApplyForDefault(hero, (float)officialPositionAward.AwardValue);
					}
				}
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0005494C File Offset: 0x00052B4C
		public bool IsActive(Kingdom kingdom)
		{
			return true;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00054960 File Offset: 0x00052B60
		public bool IsAvailableToForce(Kingdom kingdom)
		{
			return this.AvailableForces.Contains(kingdom);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00054988 File Offset: 0x00052B88
		public OfficialPosition GetAttachedTo(Kingdom kingdom)
		{
			bool flag = this.AttachedTo.ContainsKey(kingdom);
			OfficialPosition result;
			if (flag)
			{
				result = this.AttachedTo[kingdom];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x000549BC File Offset: 0x00052BBC
		public bool IsGovernedBy(Kingdom kingdom, OfficialPosition governedByOP)
		{
			bool flag = this.AttachedTo.ContainsKey(kingdom);
			return flag && this.AttachedTo[kingdom] == governedByOP;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000549F4 File Offset: 0x00052BF4
		public void UpdateAttachedTo(Kingdom kingdom, OfficialPosition newGovernedBy)
		{
			bool flag = this.AttachedTo.ContainsKey(kingdom);
			if (flag)
			{
				this.AttachedTo[kingdom] = newGovernedBy;
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00054A24 File Offset: 0x00052C24
		public List<OfficialPosition> GetSubordinates(Kingdom kingdom)
		{
			bool flag = this.Subordinates.ContainsKey(kingdom);
			List<OfficialPosition> result;
			if (flag)
			{
				result = this.Subordinates[kingdom];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00054A58 File Offset: 0x00052C58
		public bool IsGoverning(Kingdom kingdom, OfficialPosition governingOP)
		{
			bool flag = this.Subordinates.ContainsKey(kingdom);
			return flag && this.Subordinates[kingdom].Contains(governingOP);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00054A94 File Offset: 0x00052C94
		public void RemoveFromForce(Kingdom kingdom)
		{
			bool flag = this.AvailableForces.Contains(kingdom);
			if (flag)
			{
				this.AvailableForces = (from force in this.AvailableForces
				where force != kingdom
				select force).ToArray<Kingdom>();
			}
			OfficialPosition officialPosition;
			bool flag2 = this.AttachedTo.TryGetValue(kingdom, out officialPosition);
			if (flag2)
			{
				officialPosition.RemoveSubordinate(kingdom, this);
			}
			bool flag3 = this.Subordinates.ContainsKey(kingdom);
			if (flag3)
			{
				foreach (OfficialPosition officialPosition2 in this.Subordinates[kingdom])
				{
					bool flag4 = officialPosition != null;
					if (flag4)
					{
						officialPosition2.UpdateAttachedTo(kingdom, this.AttachedTo[kingdom]);
						officialPosition.AddSubordinate(kingdom, officialPosition2);
					}
					else
					{
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(kingdom.Leader);
						officialPosition2.UpdateAttachedTo(kingdom, heroActiveMilitaryOP);
						heroActiveMilitaryOP.AddSubordinate(kingdom, officialPosition2);
					}
				}
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00054BFC File Offset: 0x00052DFC
		public void AddSubordinate(Kingdom kingdom, OfficialPosition subordinateOP)
		{
			List<OfficialPosition> list;
			bool flag = this.Subordinates.TryGetValue(kingdom, out list);
			if (flag)
			{
				bool flag2 = !list.Contains(subordinateOP);
				if (flag2)
				{
					list.Add(subordinateOP);
				}
			}
			else
			{
				list = new List<OfficialPosition>
				{
					subordinateOP
				};
				this.Subordinates[kingdom] = list;
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00054C58 File Offset: 0x00052E58
		public void RemoveSubordinate(Kingdom kingdom, OfficialPosition subordinateOP)
		{
			List<OfficialPosition> list;
			bool flag = this.Subordinates.TryGetValue(kingdom, out list);
			if (flag)
			{
				list.Remove(subordinateOP);
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00054C84 File Offset: 0x00052E84
		public int CompareTo(OfficialPosition other)
		{
			bool flag = other == null;
			int result;
			if (flag)
			{
				result = 1;
			}
			else
			{
				result = string.Compare(this.ID, other.ID, StringComparison.Ordinal);
			}
			return result;
		}

		// Token: 0x040003A4 RID: 932
		private static Dictionary<string, string> TKForce2KingdomIdDict = new Dictionary<string, string>
		{
			{
				"汉",
				"liuxie"
			},
			{
				"季汉",
				"liubei"
			},
			{
				"吴",
				"sunce"
			},
			{
				"魏",
				"caocao"
			}
		};

		// Token: 0x040003A5 RID: 933
		[SaveableField(1)]
		public string ID;

		// Token: 0x040003A6 RID: 934
		[SaveableField(2)]
		public uint Level;

		// Token: 0x040003A7 RID: 935
		[SaveableField(3)]
		public TextObject Name;

		// Token: 0x040003A8 RID: 936
		[SaveableField(4)]
		public Kingdom[] AvailableForces;

		// Token: 0x040003A9 RID: 937
		[SaveableField(5)]
		public int MeritNeeded;

		// Token: 0x040003AA RID: 938
		[SaveableField(6)]
		public int PartySizeLimitBonus;

		// Token: 0x040003AB RID: 939
		[SaveableField(7)]
		public int CompanionNumberBonus;

		// Token: 0x040003AC RID: 940
		[SaveableField(8)]
		public int ArmyNumberBonus;

		// Token: 0x040003AD RID: 941
		[SaveableField(9)]
		public int DailyWage;

		// Token: 0x040003AE RID: 942
		[SaveableField(10)]
		public float SupportFoodRatioFromForce;

		// Token: 0x040003AF RID: 943
		[SaveableField(11)]
		private int _supportWageFromForce;

		// Token: 0x040003B0 RID: 944
		[SaveableField(12)]
		public bool CanPlayerControlHimself;

		// Token: 0x040003B1 RID: 945
		[SaveableField(13)]
		public bool CanPlayerInPolitics;

		// Token: 0x040003B2 RID: 946
		[SaveableField(14)]
		public OfficialPositionAward[] AwardsForPromotion;

		// Token: 0x040003B3 RID: 947
		[SaveableField(16)]
		public OfficialPositionIndex Type;

		// Token: 0x040003B4 RID: 948
		[SaveableField(17)]
		public UnlockCondition UnlockCondition;

		// Token: 0x040003B5 RID: 949
		[SaveableField(18)]
		public Dictionary<Kingdom, OfficialPosition> AttachedTo;

		// Token: 0x040003B6 RID: 950
		public TextObject SimplifiedTitle;

		// Token: 0x040003B7 RID: 951
		[SaveableField(19)]
		public Dictionary<Kingdom, List<OfficialPosition>> Subordinates;

		// Token: 0x040003B8 RID: 952
		[SaveableField(20)]
		private string attachedTo_InitializeUsage_Only;

		// Token: 0x040003B9 RID: 953
		[SaveableField(21)]
		private string[] availableForces_InitializeUsage_Only;

		// Token: 0x040003BA RID: 954
		[SaveableField(22)]
		public float InfluenceBuff;
	}
}
