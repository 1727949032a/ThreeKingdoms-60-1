using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models
{
	// Token: 0x0200013F RID: 319
	public class HeroOfficialPositionVM : ViewModel
	{
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00053CFC File Offset: 0x00051EFC
		[DataSourceProperty]
		public string GovernedByHero
		{
			get
			{
				return this.governedByHero.EncyclopediaLinkWithName.ToString();
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00053D20 File Offset: 0x00051F20
		[DataSourceProperty]
		public bool NotGovernedByHero
		{
			get
			{
				return !this.hasGovernedByHero;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00053D3C File Offset: 0x00051F3C
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x00053D5C File Offset: 0x00051F5C
		[DataSourceProperty]
		public string Merit
		{
			get
			{
				return this.merit.ToString();
			}
			set
			{
				bool flag = int.Parse(value) != this.merit;
				if (flag)
				{
					this.merit = int.Parse(value);
					base.OnPropertyChangedWithValue(int.Parse(value), "Merit");
				}
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00053DA0 File Offset: 0x00051FA0
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x00053DB8 File Offset: 0x00051FB8
		[DataSourceProperty]
		public string Force
		{
			get
			{
				return this.force;
			}
			set
			{
				bool flag = value != this.force;
				if (flag)
				{
					this.force = value;
					base.OnPropertyChangedWithValue<string>(value, "Force");
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00053DEC File Offset: 0x00051FEC
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00053E04 File Offset: 0x00052004
		[DataSourceProperty]
		public bool IsActive
		{
			get
			{
				return this.isActive;
			}
			set
			{
				bool flag = value != this.isActive;
				if (flag)
				{
					this.isActive = value;
					base.OnPropertyChangedWithValue(value, "IsActive");
				}
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00053E38 File Offset: 0x00052038
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x00053E50 File Offset: 0x00052050
		[DataSourceProperty]
		public bool ToShowInGautletUI
		{
			get
			{
				return this.toShowInGautletUI;
			}
			set
			{
				bool flag = value != this.toShowInGautletUI;
				if (flag)
				{
					this.toShowInGautletUI = value;
					base.OnPropertyChangedWithValue(value, "ToShowInGautletUI");
				}
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00053E84 File Offset: 0x00052084
		public OfficialPosition[] OfficialPositions
		{
			get
			{
				return this.officialPositions;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00053E9C File Offset: 0x0005209C
		public Settlement Fief
		{
			get
			{
				return this.fief;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00053EB4 File Offset: 0x000520B4
		public TextObject WangName
		{
			get
			{
				return this.wangName;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00053ECC File Offset: 0x000520CC
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x00054058 File Offset: 0x00052258
		public List<StringItemWithHintVM> OfficialPositionNames
		{
			get
			{
				bool flag = this.officialPositions == null || this.officialPositions.Length == 0;
				List<StringItemWithHintVM> result;
				if (flag)
				{
					result = null;
				}
				else
				{
					List<StringItemWithHintVM> list = new List<StringItemWithHintVM>();
					foreach (OfficialPosition officialPosition in this.officialPositions)
					{
						bool flag2 = officialPosition != null;
						if (flag2)
						{
							bool flag3 = officialPosition.IsMilitaryOP();
							if (flag3)
							{
								list.Add(new StringItemWithHintVM(officialPosition.Name.ToString(), this.GetOfficialPositionHint(officialPosition)));
							}
							else
							{
								bool flag4 = officialPosition.IsWartempOP();
								if (flag4)
								{
									list.Add(new StringItemWithHintVM(officialPosition.Name.ToString(), this.GetOfficialPositionHint(officialPosition)));
								}
								else
								{
									bool flag5 = officialPosition.IsPoliticalOP();
									if (flag5)
									{
										Settlement governSettlement = Campaign.Current.PoliticalOPComponent().GetGovernSettlement(this.hero);
										bool flag6 = governSettlement != null;
										if (!flag6)
										{
											throw new NotImplementedException();
										}
										list.Add(new StringItemWithHintVM(governSettlement.Name.ToString() + officialPosition.Name.ToString(), this.GetOfficialPositionHint(officialPosition)));
									}
									else
									{
										bool flag7 = officialPosition.IsNobleOP();
										if (!flag7)
										{
											throw new NotImplementedException();
										}
										list.Add(new StringItemWithHintVM(officialPosition.Name.ToString(), this.GetOfficialPositionHint(officialPosition)));
									}
								}
							}
						}
						else
						{
							list.Add(null);
						}
					}
					result = list;
				}
				return result;
			}
			set
			{
				bool flag = value != null;
				if (flag)
				{
					List<OfficialPosition> list = new List<OfficialPosition>();
					foreach (StringItemWithHintVM stringItemWithHintVM in value)
					{
						list.Add(TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByName(stringItemWithHintVM.Text));
					}
					this.officialPositions = list.ToArray();
					base.OnPropertyChangedWithValue<List<OfficialPosition>>(list, "OfficialPositionNames");
				}
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x000540EC File Offset: 0x000522EC
		public void ExecuteLink(string link)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(link);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00054100 File Offset: 0x00052300
		public HeroOfficialPositionVM(HeroOfficialPosition heroOfficialPosition, Hero hero)
		{
			this.officialPositions = heroOfficialPosition.OfficialPositions;
			this.merit = heroOfficialPosition.Merit;
			this.force = heroOfficialPosition.Force;
			this.isActive = heroOfficialPosition.IsActive;
			this.toShowInGautletUI = heroOfficialPosition.ToShowInGautletUI;
			ValueTuple<OfficialPosition, Settlement, TextObject> heroNobleOP = Campaign.Current.NobleOPComponent().GetHeroNobleOP(hero, null);
			this.fief = heroNobleOP.Item2;
			this.wangName = heroNobleOP.Item3;
			this.hero = hero;
			bool flag = heroOfficialPosition.GovernedByHero == null;
			if (flag)
			{
				bool flag2 = this.hero.Clan != null;
				if (flag2)
				{
					bool isKingdomLeader = this.hero.IsKingdomLeader;
					if (isKingdomLeader)
					{
						this.governedByHero = Hero.MainHero;
						this.hasGovernedByHero = false;
					}
					else
					{
						bool flag3 = this.hero.IsClanLeader && this.hero.Clan.Kingdom != null;
						if (flag3)
						{
							this.governedByHero = this.hero.Clan.Kingdom.Leader;
							this.hasGovernedByHero = true;
						}
						else
						{
							bool flag4 = this.hero.IsClanLeader && this.hero.Clan.Kingdom == null;
							if (flag4)
							{
								this.governedByHero = Hero.MainHero;
								this.hasGovernedByHero = false;
							}
							else
							{
								this.governedByHero = this.hero.Clan.Leader;
								this.hasGovernedByHero = true;
							}
						}
					}
				}
				else
				{
					this.governedByHero = Hero.MainHero;
					this.hasGovernedByHero = false;
				}
			}
			else
			{
				this.governedByHero = heroOfficialPosition.GovernedByHero;
				this.hasGovernedByHero = true;
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000542B0 File Offset: 0x000524B0
		private TextObject GetOfficialPositionHint(OfficialPosition officialPosition)
		{
			bool flag = officialPosition.InfluenceBuff > 0f;
			TextObject result;
			if (flag)
			{
				result = new TextObject(string.Format("召集军团时的影响力损耗降低{0}%。", (int)(officialPosition.InfluenceBuff * 100f)), null);
			}
			else
			{
				result = new TextObject("", null);
			}
			return result;
		}

		// Token: 0x0400038B RID: 907
		private int merit;

		// Token: 0x0400038C RID: 908
		private string force;

		// Token: 0x0400038D RID: 909
		private bool isActive;

		// Token: 0x0400038E RID: 910
		private bool toShowInGautletUI;

		// Token: 0x0400038F RID: 911
		private OfficialPosition[] officialPositions;

		// Token: 0x04000390 RID: 912
		private Hero hero;

		// Token: 0x04000391 RID: 913
		private Hero governedByHero;

		// Token: 0x04000392 RID: 914
		private bool hasGovernedByHero;

		// Token: 0x04000393 RID: 915
		private Settlement fief;

		// Token: 0x04000394 RID: 916
		private TextObject wangName;
	}
}
