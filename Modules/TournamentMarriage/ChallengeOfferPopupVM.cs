using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x0200004B RID: 75
	internal class ChallengeOfferPopupVM : ViewModel
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00013174 File Offset: 0x00011374
		public ChallengeOfferPopupVM(Hero suitor, Hero maiden)
		{
			this._controller = Mission.Current.GetMissionBehavior<TournamentMarriageMissionController>();
			bool flag = suitor.Clan == Clan.PlayerClan;
			if (flag)
			{
				this.OffereeClanMember = new ChallengeOfferPopupHeroVM(suitor);
				this.OffererClanMember = new ChallengeOfferPopupHeroVM(maiden);
			}
			else
			{
				this.OffereeClanMember = new ChallengeOfferPopupHeroVM(maiden);
				this.OffererClanMember = new ChallengeOfferPopupHeroVM(suitor);
			}
			this._challenger = maiden;
			this.ConsequencesList = new MBBindingList<BindingListStringItem>();
			this.RefreshValues();
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00013200 File Offset: 0x00011400
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00013218 File Offset: 0x00011418
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				bool flag = value != this._titleText;
				if (flag)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0001324C File Offset: 0x0001144C
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00013264 File Offset: 0x00011464
		[DataSourceProperty]
		public string ClanText
		{
			get
			{
				return this._clanText;
			}
			set
			{
				bool flag = value != this._clanText;
				if (flag)
				{
					this._clanText = value;
					base.OnPropertyChangedWithValue<string>(value, "ClanText");
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00013298 File Offset: 0x00011498
		// (set) Token: 0x06000140 RID: 320 RVA: 0x000132B0 File Offset: 0x000114B0
		[DataSourceProperty]
		public string AgeText
		{
			get
			{
				return this._ageText;
			}
			set
			{
				bool flag = value != this._ageText;
				if (flag)
				{
					this._ageText = value;
					base.OnPropertyChangedWithValue<string>(value, "AgeText");
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000132E4 File Offset: 0x000114E4
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000132FC File Offset: 0x000114FC
		[DataSourceProperty]
		public string OccupationText
		{
			get
			{
				return this._occupationText;
			}
			set
			{
				bool flag = value != this._occupationText;
				if (flag)
				{
					this._occupationText = value;
					base.OnPropertyChangedWithValue<string>(value, "OccupationText");
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00013330 File Offset: 0x00011530
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00013348 File Offset: 0x00011548
		[DataSourceProperty]
		public string RelationText
		{
			get
			{
				return this._relationText;
			}
			set
			{
				bool flag = value != this._relationText;
				if (flag)
				{
					this._relationText = value;
					base.OnPropertyChangedWithValue<string>(value, "RelationText");
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0001337C File Offset: 0x0001157C
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00013394 File Offset: 0x00011594
		public string MilitaryText
		{
			get
			{
				return this._militaryText;
			}
			set
			{
				bool flag = value != this._militaryText;
				if (flag)
				{
					this._militaryText = value;
					base.OnPropertyChangedWithValue<string>(value, "MilitaryText");
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000133C8 File Offset: 0x000115C8
		// (set) Token: 0x06000148 RID: 328 RVA: 0x000133E0 File Offset: 0x000115E0
		public string NobleText
		{
			get
			{
				return this._nobleText;
			}
			set
			{
				bool flag = value != this._nobleText;
				if (flag)
				{
					this._nobleText = value;
					base.OnPropertyChangedWithValue<string>(value, "NobleText");
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00013414 File Offset: 0x00011614
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0001342C File Offset: 0x0001162C
		public string PoliticalText
		{
			get
			{
				return this._politicalText;
			}
			set
			{
				bool flag = value != this._politicalText;
				if (flag)
				{
					this._politicalText = value;
					base.OnPropertyChangedWithValue<string>(value, "PoliticalText");
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00013460 File Offset: 0x00011660
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00013478 File Offset: 0x00011678
		[DataSourceProperty]
		public string ConsequencesText
		{
			get
			{
				return this._consequencesText;
			}
			set
			{
				bool flag = value != this._consequencesText;
				if (flag)
				{
					this._consequencesText = value;
					base.OnPropertyChangedWithValue<string>(value, "ConsequencesText");
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000134AC File Offset: 0x000116AC
		// (set) Token: 0x0600014E RID: 334 RVA: 0x000134C4 File Offset: 0x000116C4
		[DataSourceProperty]
		public MBBindingList<BindingListStringItem> ConsequencesList
		{
			get
			{
				return this._consequencesList;
			}
			set
			{
				bool flag = value != this._consequencesList;
				if (flag)
				{
					this._consequencesList = value;
					base.OnPropertyChangedWithValue<MBBindingList<BindingListStringItem>>(value, "ConsequencesList");
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000134F8 File Offset: 0x000116F8
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00013510 File Offset: 0x00011710
		[DataSourceProperty]
		public string ButtonOkLabel
		{
			get
			{
				return this._buttonOkLabel;
			}
			set
			{
				bool flag = value != this._buttonOkLabel;
				if (flag)
				{
					this._buttonOkLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "ButtonOkLabel");
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00013544 File Offset: 0x00011744
		// (set) Token: 0x06000152 RID: 338 RVA: 0x0001355C File Offset: 0x0001175C
		[DataSourceProperty]
		public string ButtonCancelLabel
		{
			get
			{
				return this._buttonCancelLabel;
			}
			set
			{
				bool flag = value != this._buttonCancelLabel;
				if (flag)
				{
					this._buttonCancelLabel = value;
					base.OnPropertyChangedWithValue<string>(value, "ButtonCancelLabel");
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00013590 File Offset: 0x00011790
		// (set) Token: 0x06000154 RID: 340 RVA: 0x000135A8 File Offset: 0x000117A8
		[DataSourceProperty]
		public bool IsEncyclopediaOpen
		{
			get
			{
				return this._isEncyclopediaOpen;
			}
			set
			{
				bool flag = value != this._isEncyclopediaOpen;
				if (flag)
				{
					this._isEncyclopediaOpen = value;
					base.OnPropertyChangedWithValue(value, "IsEncyclopediaOpen");
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000135DC File Offset: 0x000117DC
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000135F4 File Offset: 0x000117F4
		[DataSourceProperty]
		public ChallengeOfferPopupHeroVM OffereeClanMember
		{
			get
			{
				return this._offereeClanMember;
			}
			set
			{
				bool flag = value != this._offereeClanMember;
				if (flag)
				{
					this._offereeClanMember = value;
					base.OnPropertyChangedWithValue<ChallengeOfferPopupHeroVM>(value, "OffereeClanMember");
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00013628 File Offset: 0x00011828
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00013640 File Offset: 0x00011840
		[DataSourceProperty]
		public ChallengeOfferPopupHeroVM OffererClanMember
		{
			get
			{
				return this._offererClanMember;
			}
			set
			{
				bool flag = value != this._offererClanMember;
				if (flag)
				{
					this._offererClanMember = value;
					base.OnPropertyChangedWithValue<ChallengeOfferPopupHeroVM>(value, "OffererClanMember");
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00013674 File Offset: 0x00011874
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0001368C File Offset: 0x0001188C
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				bool flag = value != this._cancelInputKey;
				if (flag)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000136C0 File Offset: 0x000118C0
		// (set) Token: 0x0600015C RID: 348 RVA: 0x000136D8 File Offset: 0x000118D8
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				bool flag = value != this._doneInputKey;
				if (flag)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001370C File Offset: 0x0001190C
		public void Update()
		{
			ChallengeOfferPopupHeroVM offereeClanMember = this.OffereeClanMember;
			bool flag = offereeClanMember != null;
			if (flag)
			{
				offereeClanMember.Update();
			}
			ChallengeOfferPopupHeroVM offererClanMember = this.OffererClanMember;
			bool flag2 = offererClanMember == null;
			if (!flag2)
			{
				offererClanMember.Update();
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00013748 File Offset: 0x00011948
		public void ExecuteAcceptOffer()
		{
			this._controller.AcceptChallenge();
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00013757 File Offset: 0x00011957
		public void ExecuteDeclineOffer()
		{
			this._controller.DeclineChallenge();
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00013768 File Offset: 0x00011968
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject textObject = GameTexts.FindText("str_marriage_offer_from_clan", null);
			textObject.SetTextVariable("CLAN_NAME", this.OffererClanMember.Hero.Clan.Name);
			this.MilitaryText = new TextObject("武职", null).ToString();
			this.NobleText = new TextObject("爵位", null).ToString();
			this.PoliticalText = new TextObject("朝中官职", null).ToString();
			this.TitleText = new TextObject(string.Format("{0}的挑战", this._challenger.Name), null).ToString();
			this.ClanText = GameTexts.FindText("str_clan", null).ToString();
			this.AgeText = new TextObject("{=jaaQijQs}Age", null).ToString();
			this.OccupationText = new TextObject("{=GZxFIeiJ}Occupation", null).ToString();
			this.RelationText = new TextObject("{=BlidMNGT}Relation", null).ToString();
			this.ConsequencesText = new TextObject("{=Lm6Mkhru}Consequences", null).ToString();
			this.ButtonOkLabel = new TextObject("{=Y94H6XnK}Accept", null).ToString();
			this.ButtonCancelLabel = new TextObject("{=cOgmdp9e}Decline", null).ToString();
			this.ConsequencesList.Clear();
			this.ConsequencesList.Add(new BindingListStringItem("失败者将从比武招亲中淘汰"));
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000138DC File Offset: 0x00011ADC
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			bool flag = doneInputKey != null;
			if (flag)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			bool flag2 = cancelInputKey != null;
			if (flag2)
			{
				cancelInputKey.OnFinalize();
			}
			ChallengeOfferPopupHeroVM offereeClanMember = this.OffereeClanMember;
			bool flag3 = offereeClanMember != null;
			if (flag3)
			{
				offereeClanMember.OnFinalize();
			}
			ChallengeOfferPopupHeroVM offererClanMember = this.OffererClanMember;
			bool flag4 = offererClanMember == null;
			if (!flag4)
			{
				offererClanMember.OnFinalize();
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00013953 File Offset: 0x00011B53
		public void ExecuteLink(string link)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(link);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00013967 File Offset: 0x00011B67
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00013978 File Offset: 0x00011B78
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x040000C2 RID: 194
		private readonly Hero _challenger;

		// Token: 0x040000C3 RID: 195
		private readonly TournamentMarriageMissionController _controller;

		// Token: 0x040000C4 RID: 196
		private string _ageText;

		// Token: 0x040000C5 RID: 197
		private string _buttonCancelLabel;

		// Token: 0x040000C6 RID: 198
		private string _buttonOkLabel;

		// Token: 0x040000C7 RID: 199
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x040000C8 RID: 200
		private string _clanText;

		// Token: 0x040000C9 RID: 201
		private MBBindingList<BindingListStringItem> _consequencesList;

		// Token: 0x040000CA RID: 202
		private string _consequencesText;

		// Token: 0x040000CB RID: 203
		private InputKeyItemVM _doneInputKey;

		// Token: 0x040000CC RID: 204
		private bool _isEncyclopediaOpen;

		// Token: 0x040000CD RID: 205
		private string _militaryText;

		// Token: 0x040000CE RID: 206
		private string _nobleText;

		// Token: 0x040000CF RID: 207
		private string _occupationText;

		// Token: 0x040000D0 RID: 208
		private ChallengeOfferPopupHeroVM _offereeClanMember;

		// Token: 0x040000D1 RID: 209
		private ChallengeOfferPopupHeroVM _offererClanMember;

		// Token: 0x040000D2 RID: 210
		private string _politicalText;

		// Token: 0x040000D3 RID: 211
		private string _relationText;

		// Token: 0x040000D4 RID: 212
		private string _titleText;
	}
}
