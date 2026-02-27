using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Items;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x0200004A RID: 74
	internal class ChallengeOfferPopupHeroVM : ViewModel
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00012A9C File Offset: 0x00010C9C
		public ChallengeOfferPopupHeroVM(Hero hero)
		{
			this.Hero = hero;
			this._militaryTitle = hero.GetMilitaryTitle();
			this._nobleTitle = hero.GetNobleTitle();
			this._politicalTitle = hero.GetPoliticalTitle();
			this.Model = new HeroViewModel(0);
			this.CreateHeroModel();
			this.FillHeroInformation();
			this.CreateClanBanner();
			this.RefreshValues();
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00012B05 File Offset: 0x00010D05
		public Hero Hero { get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00012B10 File Offset: 0x00010D10
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00012B28 File Offset: 0x00010D28
		[DataSourceProperty]
		public string EncyclopediaLinkWithName
		{
			get
			{
				return this._encyclopediaLinkWithName;
			}
			set
			{
				bool flag = value != this._encyclopediaLinkWithName;
				if (flag)
				{
					this._encyclopediaLinkWithName = value;
					base.OnPropertyChangedWithValue<string>(value, "EncyclopediaLinkWithName");
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00012B5C File Offset: 0x00010D5C
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00012B74 File Offset: 0x00010D74
		[DataSourceProperty]
		public string AgeString
		{
			get
			{
				return this._ageString;
			}
			set
			{
				bool flag = value != this._ageString;
				if (flag)
				{
					this._ageString = value;
					base.OnPropertyChangedWithValue<string>(value, "AgeString");
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00012BA8 File Offset: 0x00010DA8
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00012BC0 File Offset: 0x00010DC0
		[DataSourceProperty]
		public string OccupationString
		{
			get
			{
				return this._occupationString;
			}
			set
			{
				bool flag = value != this._occupationString;
				if (flag)
				{
					this._occupationString = value;
					base.OnPropertyChangedWithValue<string>(value, "OccupationString");
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00012BF4 File Offset: 0x00010DF4
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00012C0C File Offset: 0x00010E0C
		[DataSourceProperty]
		public int Relation
		{
			get
			{
				return this._relation;
			}
			set
			{
				bool flag = value != this._relation;
				if (flag)
				{
					this._relation = value;
					base.OnPropertyChangedWithValue(value, "Relation");
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00012C40 File Offset: 0x00010E40
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00012C60 File Offset: 0x00010E60
		[DataSourceProperty]
		public string MilitaryTitle
		{
			get
			{
				return this._militaryTitle.ToString();
			}
			set
			{
				bool flag = value != this._militaryTitle.ToString();
				if (flag)
				{
					this._militaryTitle = new TextObject(value, null);
					base.OnPropertyChangedWithValue<string>(value, "MilitaryTitle");
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00012CA0 File Offset: 0x00010EA0
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00012CC0 File Offset: 0x00010EC0
		[DataSourceProperty]
		public string PoliticalTitle
		{
			get
			{
				return this._politicalTitle.ToString();
			}
			set
			{
				bool flag = value != this._politicalTitle.ToString();
				if (flag)
				{
					this._politicalTitle = new TextObject(value, null);
					base.OnPropertyChangedWithValue<string>(value, "PoliticalTitle");
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00012D00 File Offset: 0x00010F00
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00012D20 File Offset: 0x00010F20
		[DataSourceProperty]
		public string NobleTitle
		{
			get
			{
				return this._nobleTitle.ToString();
			}
			set
			{
				bool flag = value != this._nobleTitle.ToString();
				if (flag)
				{
					this._nobleTitle = new TextObject(value, null);
					base.OnPropertyChangedWithValue<string>(value, "NobleTitle");
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00012D60 File Offset: 0x00010F60
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00012D78 File Offset: 0x00010F78
		[DataSourceProperty]
		public string ClanName
		{
			get
			{
				return this._clanName;
			}
			set
			{
				bool flag = value != this._clanName;
				if (flag)
				{
					this._clanName = value;
					base.OnPropertyChangedWithValue<string>(value, "ClanName");
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00012DAC File Offset: 0x00010FAC
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00012DC4 File Offset: 0x00010FC4
		[DataSourceProperty]
		public ImageIdentifierVM ClanBanner
		{
			get
			{
				return this._clanBanner;
			}
			set
			{
				bool flag = value != this._clanBanner;
				if (flag)
				{
					this._clanBanner = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "ClanBanner");
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00012DF8 File Offset: 0x00010FF8
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00012E10 File Offset: 0x00011010
		[DataSourceProperty]
		public HeroViewModel Model
		{
			get
			{
				return this._model;
			}
			set
			{
				bool flag = value != this._model;
				if (flag)
				{
					this._model = value;
					base.OnPropertyChangedWithValue<HeroViewModel>(value, "Model");
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00012E44 File Offset: 0x00011044
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00012E5C File Offset: 0x0001105C
		[DataSourceProperty]
		public MBBindingList<EncyclopediaTraitItemVM> Traits
		{
			get
			{
				return this._traits;
			}
			set
			{
				bool flag = value != this._traits;
				if (flag)
				{
					this._traits = value;
					base.OnPropertyChangedWithValue<MBBindingList<EncyclopediaTraitItemVM>>(value, "Traits");
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00012E90 File Offset: 0x00011090
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00012EA8 File Offset: 0x000110A8
		[DataSourceProperty]
		public MBBindingList<ChallengeOfferPopupHeroAttributeVM> Skills
		{
			get
			{
				return this._skills;
			}
			set
			{
				bool flag = value != this._skills;
				if (flag)
				{
					this._skills = value;
					base.OnPropertyChangedWithValue<MBBindingList<ChallengeOfferPopupHeroAttributeVM>>(value, "Skills");
				}
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00012EDC File Offset: 0x000110DC
		public void Update()
		{
			TextObject textObject;
			bool flag = !this._modelCreated && !CampaignUIHelper.IsHeroInformationHidden(this.Hero, ref textObject);
			if (flag)
			{
				this._modelCreated = true;
				this.CreateHeroModel();
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00012F1C File Offset: 0x0001111C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.EncyclopediaLinkWithName = this.Hero.EncyclopediaLinkWithName.ToString();
			this.AgeString = ((int)this.Hero.Age).ToString();
			this.OccupationString = CampaignUIHelper.GetHeroOccupationName(this.Hero);
			this.Relation = (int)this.Hero.GetRelationWithPlayer();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00012F88 File Offset: 0x00011188
		public override void OnFinalize()
		{
			HeroViewModel model = this.Model;
			bool flag = model != null;
			if (flag)
			{
				model.OnFinalize();
			}
			MBBindingList<EncyclopediaTraitItemVM> traits = this.Traits;
			bool flag2 = traits != null;
			if (flag2)
			{
				traits.Clear();
			}
			MBBindingList<ChallengeOfferPopupHeroAttributeVM> skills = this.Skills;
			bool flag3 = skills != null;
			if (flag3)
			{
				skills.Clear();
			}
			base.OnFinalize();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00012FE3 File Offset: 0x000111E3
		public void ExecuteHeroLink()
		{
			Campaign.Current.EncyclopediaManager.GoToLink(this.Hero.EncyclopediaLink);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00013001 File Offset: 0x00011201
		public void ExecuteClanLink()
		{
			Campaign.Current.EncyclopediaManager.GoToLink(this.Hero.Clan.EncyclopediaLink);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00013024 File Offset: 0x00011224
		private void CreateClanBanner()
		{
			this.ClanName = this.Hero.Clan.Name.ToString();
			this.ClanBanner = new ImageIdentifierVM(BannerCode.CreateFrom(this.Hero.ClanBanner), true);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00013060 File Offset: 0x00011260
		private void CreateHeroModel()
		{
			this.Model.FillFrom(this.Hero, -1, false, true);
			this.Model.SetEquipment(this.Hero.BattleEquipment);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00013090 File Offset: 0x00011290
		private void FillHeroInformation()
		{
			this.Traits = new MBBindingList<EncyclopediaTraitItemVM>();
			this.Skills = new MBBindingList<ChallengeOfferPopupHeroAttributeVM>();
			foreach (CharacterAttribute attribute in Attributes.All)
			{
				this.Skills.Add(new ChallengeOfferPopupHeroAttributeVM(this.Hero, attribute));
			}
			foreach (TraitObject traitObject in CampaignUIHelper.GetHeroTraits())
			{
				bool flag = this.Hero.GetTraitLevel(traitObject) != 0;
				if (flag)
				{
					this.Traits.Add(new EncyclopediaTraitItemVM(traitObject, this.Hero));
				}
			}
		}

		// Token: 0x040000B4 RID: 180
		private string _ageString;

		// Token: 0x040000B5 RID: 181
		private ImageIdentifierVM _clanBanner;

		// Token: 0x040000B6 RID: 182
		private string _clanName;

		// Token: 0x040000B7 RID: 183
		private string _encyclopediaLinkWithName;

		// Token: 0x040000B8 RID: 184
		private TextObject _militaryTitle;

		// Token: 0x040000B9 RID: 185
		private HeroViewModel _model;

		// Token: 0x040000BA RID: 186
		private bool _modelCreated;

		// Token: 0x040000BB RID: 187
		private TextObject _nobleTitle;

		// Token: 0x040000BC RID: 188
		private string _occupationString;

		// Token: 0x040000BD RID: 189
		private TextObject _politicalTitle;

		// Token: 0x040000BE RID: 190
		private int _relation;

		// Token: 0x040000BF RID: 191
		private MBBindingList<ChallengeOfferPopupHeroAttributeVM> _skills;

		// Token: 0x040000C0 RID: 192
		private MBBindingList<EncyclopediaTraitItemVM> _traits;
	}
}
