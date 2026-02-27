using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem
{
	// Token: 0x02000112 RID: 274
	public static class OfficialPositionUtilities
	{
		// Token: 0x06000659 RID: 1625 RVA: 0x0004CE24 File Offset: 0x0004B024
		public static void DoHealingAfterBattle(bool isExplicitHealingAmount = false, int healingAmount = 0)
		{
			TroopRoster memberRoster = PartyBase.MainParty.MemberRoster;
			bool flag = memberRoster.TotalHeroes > 0;
			if (flag)
			{
				float num = 1f;
				bool flag2 = PartyBase.MainParty.MobileParty.EffectiveSurgeon != null;
				if (flag2)
				{
					num += float.Parse(PartyBase.MainParty.MobileParty.EffectiveSurgeon.GetSkillValue(DefaultSkills.Medicine).ToString()) / (float)Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus;
				}
				for (int i = 0; i < memberRoster.Count; i++)
				{
					Hero heroObject = memberRoster.GetCharacterAtIndex(i).HeroObject;
					bool flag3 = heroObject != null && !heroObject.IsHealthFull();
					if (flag3)
					{
						bool flag4 = !isExplicitHealingAmount;
						if (flag4)
						{
							Random random = new Random();
							int num2 = random.Next(12, 24);
							healingAmount = (int)(num * (float)num2);
						}
						heroObject.Heal(healingAmount, heroObject == PartyBase.MainParty.MobileParty.EffectiveSurgeon);
						InformationManager.DisplayMessage(new InformationMessage(string.Format("包扎伤口，生命值恢复：{0}", healingAmount), Colors.Green));
					}
				}
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0004CF5C File Offset: 0x0004B15C
		public static string NumToChinese(int number)
		{
			bool flag = number < 0;
			number = Math.Abs(number);
			bool flag2 = number == 0;
			string result;
			if (flag2)
			{
				result = "零";
			}
			else
			{
				string text = number.ToString();
				string[] array = new string[]
				{
					"零",
					"一",
					"二",
					"三",
					"四",
					"五",
					"六",
					"七",
					"八",
					"九"
				};
				string[] array2 = new string[]
				{
					"",
					"十",
					"百",
					"千"
				};
				string[] array3 = new string[]
				{
					"",
					"万",
					"亿",
					"万亿"
				};
				string text2 = "";
				int num = 0;
				int num2 = text.Length % 4;
				int num3 = (num2 > 0) ? (text.Length / 4 + 1) : (text.Length / 4);
				bool flag3 = false;
				for (int i = num3; i > 0; i--)
				{
					int num4 = 4;
					bool flag4 = i == num3 && num2 != 0;
					if (flag4)
					{
						num4 = num2;
					}
					string text3 = text.Substring(num, num4);
					int length = text3.Length;
					for (int j = 0; j < length; j++)
					{
						int num5 = Convert.ToInt32(text3.Substring(j, 1));
						bool flag5 = num5 != 0;
						if (flag5)
						{
							bool flag6 = flag3;
							if (flag6)
							{
								text2 += array[0];
								flag3 = false;
							}
							bool flag7 = i == num3 && num5 == 1 && j == length - 2;
							if (!flag7)
							{
								text2 += array[num5];
							}
							text2 += array2[length - j - 1];
						}
						else
						{
							flag3 = true;
						}
					}
					num += num4;
					bool flag8 = i < num3;
					if (flag8)
					{
						bool flag9 = Convert.ToInt32(text3) != 0;
						if (flag9)
						{
							text2 += array3[i - 1];
						}
					}
					else
					{
						text2 += array3[i - 1];
					}
				}
				bool flag10 = text2.EndsWith(array[0]);
				if (flag10)
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				bool flag11 = flag;
				if (flag11)
				{
					text2 = "负" + text2;
				}
				result = text2;
			}
			return result;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0004D1E8 File Offset: 0x0004B3E8
		public static string NumberToRoman(int number)
		{
			if (!true)
			{
			}
			string result;
			switch (number)
			{
			case 1:
				result = "I";
				break;
			case 2:
				result = "II";
				break;
			case 3:
				result = "III";
				break;
			case 4:
				result = "IV";
				break;
			case 5:
				result = "V";
				break;
			case 6:
				result = "VI";
				break;
			case 7:
				result = "VII";
				break;
			case 8:
				result = "VIII";
				break;
			case 9:
				result = "IX";
				break;
			case 10:
				result = "X";
				break;
			default:
				result = string.Empty;
				break;
			}
			if (!true)
			{
			}
			return result;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0004D290 File Offset: 0x0004B490
		public static void SetGeneralNameWithTitleForText(Hero hero, TextObject textObject)
		{
			bool flag = hero == null;
			if (!flag)
			{
				bool flag2 = OfficialPositionUtilities.IsHeroGeneral(hero);
				if (flag2)
				{
					string generalNameWithTitle = DialogConstants.GeneralNameWithTitle;
					string str = hero.EncyclopediaLinkWithName.ToString();
					TextObject sg_GENERAL = OfficialPositionConstants.SG_GENERAL;
					textObject.SetTextVariable(generalNameWithTitle, str + ((sg_GENERAL != null) ? sg_GENERAL.ToString() : null));
				}
				else
				{
					bool flag3 = OfficialPositionUtilities.IsHeroDuDu(hero);
					if (flag3)
					{
						string generalNameWithTitle2 = DialogConstants.GeneralNameWithTitle;
						TextObject sg_DUDU = OfficialPositionConstants.SG_DUDU;
						textObject.SetTextVariable(generalNameWithTitle2, ((sg_DUDU != null) ? sg_DUDU.ToString() : null) + hero.EncyclopediaLinkWithName.ToString());
					}
					else
					{
						bool flag4 = OfficialPositionUtilities.IsHeroZhuGong(hero);
						if (flag4)
						{
							textObject.SetTextVariable(DialogConstants.GeneralNameWithTitle, OfficialPositionConstants.SG_ZHUGONG);
						}
					}
				}
			}
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0004D340 File Offset: 0x0004B540
		public static string GetGeneralNameWithTitle(Hero hero)
		{
			string result;
			if (hero != null)
			{
				if (!OfficialPositionUtilities.IsHeroGeneral(hero))
				{
					if (!OfficialPositionUtilities.IsHeroDuDu(hero))
					{
						if (!OfficialPositionUtilities.IsHeroZhuGong(hero))
						{
							result = string.Empty;
						}
						else
						{
							TextObject sg_ZHUGONG = OfficialPositionConstants.SG_ZHUGONG;
							result = ((sg_ZHUGONG != null) ? sg_ZHUGONG.ToString() : null) + hero.EncyclopediaLinkWithName.ToString();
						}
					}
					else
					{
						TextObject sg_DUDU = OfficialPositionConstants.SG_DUDU;
						result = ((sg_DUDU != null) ? sg_DUDU.ToString() : null) + hero.EncyclopediaLinkWithName.ToString();
					}
				}
				else
				{
					TextObject encyclopediaLinkWithName = hero.EncyclopediaLinkWithName;
					result = ((encyclopediaLinkWithName != null) ? encyclopediaLinkWithName.ToString() : null) + OfficialPositionConstants.SG_GENERAL.ToString();
				}
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0004D3E0 File Offset: 0x0004B5E0
		public static string GetGeneralNameWithMilitaryOP(Hero hero)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero);
			return (heroActiveMilitaryOP != null) ? string.Format("{0}{1}", heroActiveMilitaryOP.Name, hero.EncyclopediaLinkWithName) : hero.EncyclopediaLinkWithName.ToString();
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0004D42C File Offset: 0x0004B62C
		public static string GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero hero)
		{
			bool isKingdomLeader = hero.IsKingdomLeader;
			string result;
			if (isKingdomLeader)
			{
				result = OfficialPositionUtilities.GetHeroSGTitle(hero).ToString();
			}
			else
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero);
				bool flag = heroActiveMilitaryOP != null;
				if (flag)
				{
					bool flag2 = heroActiveMilitaryOP.IsMediumLevelMilitaryOP();
					if (flag2)
					{
						return string.Format("{0}校尉", hero.EncyclopediaLinkWithName);
					}
					bool flag3 = heroActiveMilitaryOP.IsHighLevelMilitaryOP();
					if (flag3)
					{
						return string.Format("{0}将军", hero.EncyclopediaLinkWithName);
					}
				}
				result = hero.EncyclopediaLinkWithName.ToString();
			}
			return result;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0004D4BA File Offset: 0x0004B6BA
		public static string GetGeneralNameWithMilitaryOp(Hero hero, OfficialPosition heroMilitaryOp)
		{
			return (heroMilitaryOp != null) ? string.Format("{0}{1}", heroMilitaryOp.Name, hero.EncyclopediaLinkWithName) : hero.EncyclopediaLinkWithName.ToString();
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0004D4E4 File Offset: 0x0004B6E4
		public static bool IsHeroGeneral(Hero hero)
		{
			if (hero != null)
			{
				Clan clan = hero.Clan;
				if (clan != null && clan.Kingdom != null && !hero.IsClanLeader)
				{
					return !hero.IsKingdomLeader;
				}
			}
			return false;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0004D51C File Offset: 0x0004B71C
		public static bool IsHeroDuDu(Hero hero)
		{
			if (hero != null)
			{
				Clan clan = hero.Clan;
				if (clan != null && clan.Kingdom != null && hero.IsClanLeader)
				{
					return !hero.IsKingdomLeader;
				}
			}
			return false;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0004D554 File Offset: 0x0004B754
		public static bool IsHeroZhuGong(Hero hero)
		{
			if (hero != null)
			{
				Clan clan = hero.Clan;
				if (clan != null && clan.Kingdom != null)
				{
					return hero.IsKingdomLeader;
				}
			}
			return false;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0004D580 File Offset: 0x0004B780
		public static TextObject GetHeroSGTitle(Hero hero)
		{
			return (hero == null) ? new TextObject("", null) : (OfficialPositionUtilities.IsHeroZhuGong(hero) ? OfficialPositionConstants.SG_ZHUGONG : (OfficialPositionUtilities.IsHeroDuDu(hero) ? OfficialPositionConstants.SG_DUDU : (OfficialPositionUtilities.IsHeroGeneral(hero) ? OfficialPositionConstants.SG_GENERAL : OfficialPositionConstants.SG_NOTABLE)));
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0004D5D0 File Offset: 0x0004B7D0
		public static uint GetHeroTopOfficialPositionLevel(this Hero hero)
		{
			uint num = 0U;
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveOfficialPosition != null && heroActiveOfficialPosition.OfficialPositions != null;
			if (flag)
			{
				foreach (OfficialPosition officialPosition in heroActiveOfficialPosition.OfficialPositions)
				{
					bool flag2 = officialPosition != null;
					if (flag2)
					{
						num = Math.Max(num, officialPosition.Level);
					}
				}
			}
			return num;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0004D64C File Offset: 0x0004B84C
		public static TextObject GetMilitaryTitle(this Hero hero)
		{
			TextObject result;
			try
			{
				result = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero).Name;
			}
			catch (Exception)
			{
				result = new TextObject("", null);
			}
			return result;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0004D694 File Offset: 0x0004B894
		public static TextObject GetNobleTitle(this Hero hero)
		{
			TextObject result;
			try
			{
				result = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveNobleOP(hero).Name;
			}
			catch (Exception)
			{
				result = new TextObject("", null);
			}
			return result;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0004D6DC File Offset: 0x0004B8DC
		public static TextObject GetPoliticalTitle(this Hero hero)
		{
			TextObject result;
			try
			{
				result = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(hero).Name;
			}
			catch (Exception)
			{
				result = new TextObject("", null);
			}
			return result;
		}

		// Token: 0x040002F9 RID: 761
		public static Dictionary<WeaponClass, string> WeaponClassToItemModifierGroupDict = new Dictionary<WeaponClass, string>
		{
			{
				0,
				string.Empty
			},
			{
				1,
				"knife_throwing"
			},
			{
				2,
				"sword"
			},
			{
				3,
				"two_handed"
			},
			{
				4,
				"axe"
			},
			{
				5,
				"axe"
			},
			{
				6,
				"mace"
			},
			{
				7,
				"cheap_weapon"
			},
			{
				8,
				"mace"
			},
			{
				9,
				"polearm"
			},
			{
				10,
				"polearm"
			},
			{
				11,
				"polearm"
			},
			{
				12,
				"arrow"
			},
			{
				13,
				"bolt"
			},
			{
				14,
				string.Empty
			},
			{
				15,
				"bow"
			},
			{
				16,
				"crossbow"
			},
			{
				17,
				"cheap_weapon"
			},
			{
				18,
				"cheap_weapon"
			},
			{
				19,
				"axe_throwing"
			},
			{
				20,
				"knife_throwing"
			},
			{
				21,
				"spear_dart_throwing"
			},
			{
				22,
				string.Empty
			},
			{
				23,
				string.Empty
			},
			{
				24,
				string.Empty
			},
			{
				25,
				string.Empty
			},
			{
				26,
				string.Empty
			}
		};
	}
}
