using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection;

namespace YiGu.ThreeKingdoms.Modules.Popup.Core
{
	// Token: 0x020000ED RID: 237
	public class DialogPopupItemBase
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00049D86 File Offset: 0x00047F86
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00049D8E File Offset: 0x00047F8E
		public string Token { get; private set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00049D97 File Offset: 0x00047F97
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00049D9F File Offset: 0x00047F9F
		public TextObject DialogText { get; private set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00049DA8 File Offset: 0x00047FA8
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00049DB0 File Offset: 0x00047FB0
		public string[] Speakers { get; private set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00049DB9 File Offset: 0x00047FB9
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00049DC1 File Offset: 0x00047FC1
		public string[] SpeakersSprites { get; private set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00049DCA File Offset: 0x00047FCA
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00049DD2 File Offset: 0x00047FD2
		public string MapEventImage { get; private set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00049DDB File Offset: 0x00047FDB
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x00049DE3 File Offset: 0x00047FE3
		public MapLocationType MapLocationType { get; private set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00049DEC File Offset: 0x00047FEC
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00049DF4 File Offset: 0x00047FF4
		public string MapLocation { get; private set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00049DFD File Offset: 0x00047FFD
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00049E05 File Offset: 0x00048005
		public DialogPopupItemBase NextItem { get; private set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00049E0E File Offset: 0x0004800E
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x00049E16 File Offset: 0x00048016
		public string SoundId { get; private set; }

		// Token: 0x060005F3 RID: 1523 RVA: 0x00049E20 File Offset: 0x00048020
		public DialogPopupItemBase(string token, string dialogText, string[] speakers, string[] speakersSprites, string mapEventImage, string mapLocationType, string mapLocation, string soundId)
		{
			this.Token = token;
			this.DialogText = (string.IsNullOrEmpty(dialogText) ? null : new TextObject(dialogText, null));
			this.Speakers = speakers;
			this.SpeakersSprites = speakersSprites;
			this.MapEventImage = mapEventImage;
			this.MapLocationType = (string.IsNullOrEmpty(mapLocationType) ? MapLocationType.None : ((MapLocationType)Enum.Parse(typeof(MapLocationType), mapLocationType)));
			this.MapLocation = mapLocation;
			this.SoundId = soundId;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00049EAC File Offset: 0x000480AC
		public void SetTokenIfEmpty(string token)
		{
			bool flag = string.IsNullOrEmpty(this.Token);
			if (flag)
			{
				this.Token = token;
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00049ED3 File Offset: 0x000480D3
		public void SetNextItem(DialogPopupItemBase nextItem)
		{
			this.NextItem = nextItem;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00049EDE File Offset: 0x000480DE
		public void SetAsLastDialogItem()
		{
			this.NextItem = null;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00049EEC File Offset: 0x000480EC
		public MapPopupType DialogPopupType
		{
			get
			{
				bool flag = (this.DialogText != null && this.Speakers != null && this.Speakers.Length != 0) || (this.SpeakersSprites != null && this.SpeakersSprites.Length != 0);
				MapPopupType result;
				if (flag)
				{
					bool flag2 = !string.IsNullOrEmpty(this.MapEventImage);
					if (flag2)
					{
						result = MapPopupType.Dialog_Plus_MapEvent;
					}
					else
					{
						result = MapPopupType.Dialog;
					}
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.MapEventImage);
					if (flag3)
					{
						result = MapPopupType.EventImage;
					}
					else
					{
						result = MapPopupType.Invalid;
					}
				}
				return result;
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00049F68 File Offset: 0x00048168
		public DialogPopupItemVM ToDialogPopupItemVM()
		{
			bool flag = this.DialogText == null;
			DialogPopupItemVM result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2;
				if (this.Speakers != null && this.Speakers.Length != 0)
				{
					flag2 = !this.Speakers.Any((string s) => !string.IsNullOrEmpty(s));
				}
				else
				{
					flag2 = true;
				}
				bool flag3 = flag2;
				bool flag4;
				if (this.SpeakersSprites != null && this.SpeakersSprites.Length != 0)
				{
					flag4 = !this.SpeakersSprites.Any((string s) => !string.IsNullOrEmpty(s));
				}
				else
				{
					flag4 = true;
				}
				bool flag5 = flag4;
				bool flag6 = flag3;
				if (flag6)
				{
					result = null;
				}
				else
				{
					bool flag7 = flag5;
					if (flag7)
					{
						CharacterObject characterById = this.GetCharacterById(this.Speakers[0]);
						result = new DialogPopupItemVM(this.DialogText.ToString(), 0, characterById, string.Empty, this.GetCharacterDisplayName(characterById, this.Speakers[0]), "");
					}
					else
					{
						string characterSpriteName = this.SpeakersSprites[0];
						CharacterObject characterById2 = this.GetCharacterById(this.Speakers[0]);
						result = new DialogPopupItemVM(this.DialogText.ToString(), 0, characterById2, characterSpriteName, this.GetCharacterDisplayName(characterById2, this.Speakers[0]), "");
					}
				}
			}
			return result;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0004A0B0 File Offset: 0x000482B0
		private CharacterObject GetCharacterById(string speakerId)
		{
			bool flag = string.IsNullOrEmpty(speakerId);
			CharacterObject result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = speakerId.ToLower() == "player";
				if (flag2)
				{
					result = CharacterObject.PlayerCharacter;
				}
				else
				{
					bool flag3 = speakerId.ToLower() == "governed_by_hero";
					if (flag3)
					{
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
						bool flag4 = heroActiveOfficialPosition != null && heroActiveOfficialPosition.GovernedByHero != null;
						if (flag4)
						{
							result = heroActiveOfficialPosition.GovernedByHero.CharacterObject;
						}
						else
						{
							result = null;
						}
					}
					else
					{
						bool flag5 = speakerId.ToLower() == "jun_si_ma";
						if (flag5)
						{
							HeroOfficialPosition heroActiveOfficialPosition2 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
							bool flag6 = heroActiveOfficialPosition2 != null && heroActiveOfficialPosition2.GovernedByHero != null;
							if (flag6)
							{
								result = this.GetRandomTopTierSoldier(heroActiveOfficialPosition2.GovernedByHero.Clan.Culture.EliteBasicTroop);
							}
							else
							{
								Kingdom kingdom = Clan.PlayerClan.Kingdom;
								bool flag7 = kingdom != null;
								if (flag7)
								{
									result = this.GetRandomTopTierSoldier(kingdom.Culture.EliteBasicTroop);
								}
								else
								{
									result = this.GetRandomTopTierSoldier(Clan.PlayerClan.Culture.EliteBasicTroop);
								}
							}
						}
						else
						{
							bool flag8 = speakerId.ToLower() == "jun_xun_guan" || speakerId.ToLower() == "chuan_ling";
							if (flag8)
							{
								HeroOfficialPosition heroActiveOfficialPosition3 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
								bool flag9 = heroActiveOfficialPosition3 != null && heroActiveOfficialPosition3.GovernedByHero != null;
								if (flag9)
								{
									result = this.GetRandomTopTierSoldier(heroActiveOfficialPosition3.GovernedByHero.Clan.Culture.BasicTroop);
								}
								else
								{
									Kingdom kingdom2 = Clan.PlayerClan.Kingdom;
									bool flag10 = kingdom2 != null;
									if (flag10)
									{
										result = this.GetRandomTopTierSoldier(kingdom2.Culture.BasicTroop);
									}
									else
									{
										result = this.GetRandomTopTierSoldier(Clan.PlayerClan.Culture.BasicTroop);
									}
								}
							}
							else
							{
								result = (from c in Campaign.Current.Characters
								where c.StringId == speakerId
								select c).First<CharacterObject>();
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0004A31C File Offset: 0x0004851C
		private string GetCharacterDisplayName(CharacterObject character, string speakerId)
		{
			HashSet<string> hashSet = new HashSet<string>
			{
				"jun_si_ma",
				"jun_xun_guan",
				"chuan_ling"
			};
			bool flag = hashSet.Contains(speakerId);
			string result;
			if (flag)
			{
				result = GameTexts.FindText("str_officialposition_character_ChuanLing", null).ToString();
			}
			else
			{
				result = ((character == null) ? "" : character.Name.ToString());
			}
			return result;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0004A390 File Offset: 0x00048590
		private CharacterObject GetRandomTopTierSoldier(CharacterObject basicTroop)
		{
			List<CharacterObject> list = CharacterHelper.GetTroopTree(basicTroop, -1f, float.MaxValue).ToList<CharacterObject>();
			int topTier = (from c in list
			select c.Tier).Max();
			list = (from c in list
			where c.Tier == topTier
			select c).ToList<CharacterObject>();
			return list[MBRandom.RandomInt(0, list.Count)];
		}
	}
}
