using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.TKEra.Models;
using YiGu.ThreeKingdoms.Utils.Extensions;

namespace YiGu.ThreeKingdoms.Modules.TKEra
{
	// Token: 0x0200007C RID: 124
	public static class ThreeKingdomsEraConverter
	{
		// Token: 0x060002AB RID: 683 RVA: 0x000289A4 File Offset: 0x00026BA4
		public static string GetThreeKingdomsCampaignTimeStr(CampaignTime campaignTime, Kingdom kingdom)
		{
			ValueTuple<string, string, string> threeKingdomsSeasonMonthDay = ThreeKingdomsEraConverter.GetThreeKingdomsSeasonMonthDay(campaignTime, kingdom);
			return string.Concat(new string[]
			{
				ThreeKingdomsEraConverter.GetThreeKingdomsEra(campaignTime, kingdom),
				" ",
				threeKingdomsSeasonMonthDay.Item1,
				"\n",
				threeKingdomsSeasonMonthDay.Item2,
				" ",
				threeKingdomsSeasonMonthDay.Item3
			});
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00028A08 File Offset: 0x00026C08
		public static string GetThreeKingdomsEra(CampaignTime campaignTime, Kingdom kingdom)
		{
			int getYear = campaignTime.GetYear;
			bool flag = getYear <= ThreeKingdomsEraConverter._hanEras.Last<ThreeKingdomsEra>().EndYear;
			string result;
			if (flag)
			{
				result = ThreeKingdomsEraConverter.ConvertToThreeKingdomsEra(getYear, ThreeKingdomsEraConverter._hanEras);
			}
			else
			{
				bool flag2 = kingdom == null;
				if (flag2)
				{
					result = ThreeKingdomsEraConverter.ConvertToThreeKingdomsEra(getYear, ThreeKingdomsEraConverter._hanEras);
				}
				else
				{
					string stringId = kingdom.StringId;
					string a = stringId;
					if (!(a == "caocao"))
					{
						if (!(a == "liubei"))
						{
							if (!(a == "sunce"))
							{
								result = ThreeKingdomsEraConverter.ConvertToThreeKingdomsEra(getYear, ThreeKingdomsEraConverter._hanEras);
							}
							else
							{
								result = ThreeKingdomsEraConverter.ConvertToThreeKingdomsEra(getYear, ThreeKingdomsEraConverter._wuEras);
							}
						}
						else
						{
							result = ThreeKingdomsEraConverter.ConvertToThreeKingdomsEra(getYear, ThreeKingdomsEraConverter._jiHanEras);
						}
					}
					else
					{
						result = ThreeKingdomsEraConverter.ConvertToThreeKingdomsEra(getYear, ThreeKingdomsEraConverter._weiEras);
					}
				}
			}
			return result;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00028AD0 File Offset: 0x00026CD0
		public static string GetThreeKingdomsSeasonMonth(CampaignTime campaignTime, Kingdom kingdom)
		{
			int getYear = campaignTime.GetYear;
			string a = campaignTime.GetSeasonOfYear.ToString();
			if (!true)
			{
			}
			int num;
			if (!(a == "Spring"))
			{
				if (!(a == "Summer"))
				{
					if (!(a == "Autumn"))
					{
						if (!(a == "Winter"))
						{
							num = 1;
						}
						else
						{
							num = ((11 + campaignTime.GetWeekOfSeason > 12) ? (11 + campaignTime.GetWeekOfSeason - 12) : (11 + campaignTime.GetWeekOfSeason));
						}
					}
					else
					{
						num = 8 + campaignTime.GetWeekOfSeason;
					}
				}
				else
				{
					num = 5 + campaignTime.GetWeekOfSeason;
				}
			}
			else
			{
				num = 2 + campaignTime.GetWeekOfSeason;
			}
			if (!true)
			{
			}
			int value = num;
			int value2 = campaignTime.GetDayOfWeek % 30 + 1;
			string a2 = campaignTime.GetSeasonOfYear.ToString();
			if (!true)
			{
			}
			string text;
			if (!(a2 == "Spring"))
			{
				if (!(a2 == "Summer"))
				{
					if (!(a2 == "Autumn"))
					{
						if (!(a2 == "Winter"))
						{
							text = "";
						}
						else
						{
							text = "冬";
						}
					}
					else
					{
						text = "秋";
					}
				}
				else
				{
					text = "夏";
				}
			}
			else
			{
				text = "春";
			}
			if (!true)
			{
			}
			string str = text;
			string str2 = value.ToChinese();
			string text2 = value2.ToChinese();
			return str + str2 + "月";
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00028C54 File Offset: 0x00026E54
		public static ValueTuple<string, string, string> GetThreeKingdomsSeasonMonthDay(CampaignTime campaignTime, Kingdom kingdom)
		{
			int getYear = campaignTime.GetYear;
			string a = campaignTime.GetSeasonOfYear.ToString();
			if (!true)
			{
			}
			int num;
			if (!(a == "Spring"))
			{
				if (!(a == "Summer"))
				{
					if (!(a == "Autumn"))
					{
						if (!(a == "Winter"))
						{
							num = 1;
						}
						else
						{
							num = ((11 + campaignTime.GetWeekOfSeason > 12) ? (11 + campaignTime.GetWeekOfSeason - 12) : (11 + campaignTime.GetWeekOfSeason));
						}
					}
					else
					{
						num = 8 + campaignTime.GetWeekOfSeason;
					}
				}
				else
				{
					num = 5 + campaignTime.GetWeekOfSeason;
				}
			}
			else
			{
				num = 2 + campaignTime.GetWeekOfSeason;
			}
			if (!true)
			{
			}
			int value = num;
			int getDayOfWeek = campaignTime.GetDayOfWeek;
			if (!true)
			{
			}
			string text;
			switch (getDayOfWeek)
			{
			case 1:
				text = "上旬";
				break;
			case 2:
				text = "上旬";
				break;
			case 3:
				text = "中旬";
				break;
			case 4:
				text = "中旬";
				break;
			case 5:
				text = "中旬";
				break;
			case 6:
				text = "下旬";
				break;
			case 7:
				text = "下旬";
				break;
			default:
				text = "上旬";
				break;
			}
			if (!true)
			{
			}
			string item = text;
			string a2 = campaignTime.GetSeasonOfYear.ToString();
			if (!true)
			{
			}
			if (!(a2 == "Spring"))
			{
				if (!(a2 == "Summer"))
				{
					if (!(a2 == "Autumn"))
					{
						if (!(a2 == "Winter"))
						{
							text = "";
						}
						else
						{
							text = "冬";
						}
					}
					else
					{
						text = "秋";
					}
				}
				else
				{
					text = "夏";
				}
			}
			else
			{
				text = "春";
			}
			if (!true)
			{
			}
			string item2 = text;
			string str = value.ToChinese();
			string text2 = getDayOfWeek.ToChinese();
			return new ValueTuple<string, string, string>(item2, str + "月", item);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00028E54 File Offset: 0x00027054
		private static string ConvertToThreeKingdomsEra(int gameYear, List<ThreeKingdomsEra> eras)
		{
			foreach (ThreeKingdomsEra threeKingdomsEra in eras)
			{
				bool flag = gameYear >= threeKingdomsEra.StartYear && gameYear <= threeKingdomsEra.EndYear;
				if (flag)
				{
					int num = gameYear - threeKingdomsEra.StartYear + 1;
					bool flag2 = num == 1;
					if (flag2)
					{
						return threeKingdomsEra.EraName + "元年";
					}
					return threeKingdomsEra.EraName + num.ToChinese() + "年";
				}
			}
			bool flag3 = gameYear > eras.Last<ThreeKingdomsEra>().EndYear;
			string result;
			if (flag3)
			{
				int num2 = gameYear - eras.Last<ThreeKingdomsEra>().StartYear + 1;
				bool flag4 = num2 == 1;
				if (flag4)
				{
					result = eras.Last<ThreeKingdomsEra>().EraName + "元年";
				}
				else
				{
					result = eras.Last<ThreeKingdomsEra>().EraName + num2.ToChinese() + "年";
				}
			}
			else
			{
				result = "未知纪年";
			}
			return result;
		}

		// Token: 0x0400013C RID: 316
		private static List<ThreeKingdomsEra> _hanEras = new List<ThreeKingdomsEra>
		{
			new ThreeKingdomsEra
			{
				EraName = "中平",
				StartYear = 184,
				EndYear = 189
			},
			new ThreeKingdomsEra
			{
				EraName = "光熹",
				StartYear = 189,
				EndYear = 189
			},
			new ThreeKingdomsEra
			{
				EraName = "昭宁",
				StartYear = 189,
				EndYear = 189
			},
			new ThreeKingdomsEra
			{
				EraName = "永汉",
				StartYear = 189,
				EndYear = 189
			},
			new ThreeKingdomsEra
			{
				EraName = "中平",
				StartYear = 189,
				EndYear = 189
			},
			new ThreeKingdomsEra
			{
				EraName = "初平",
				StartYear = 190,
				EndYear = 193
			},
			new ThreeKingdomsEra
			{
				EraName = "兴平",
				StartYear = 194,
				EndYear = 195
			},
			new ThreeKingdomsEra
			{
				EraName = "建安",
				StartYear = 196,
				EndYear = 220
			}
		};

		// Token: 0x0400013D RID: 317
		private static List<ThreeKingdomsEra> _weiEras = new List<ThreeKingdomsEra>
		{
			new ThreeKingdomsEra
			{
				EraName = "黄初",
				StartYear = 220,
				EndYear = 226
			},
			new ThreeKingdomsEra
			{
				EraName = "太和",
				StartYear = 227,
				EndYear = 233
			},
			new ThreeKingdomsEra
			{
				EraName = "青龙",
				StartYear = 233,
				EndYear = 237
			},
			new ThreeKingdomsEra
			{
				EraName = "景初",
				StartYear = 237,
				EndYear = 239
			},
			new ThreeKingdomsEra
			{
				EraName = "正始",
				StartYear = 240,
				EndYear = 249
			},
			new ThreeKingdomsEra
			{
				EraName = "嘉平",
				StartYear = 249,
				EndYear = 254
			},
			new ThreeKingdomsEra
			{
				EraName = "正元",
				StartYear = 254,
				EndYear = 256
			},
			new ThreeKingdomsEra
			{
				EraName = "甘露",
				StartYear = 256,
				EndYear = 260
			},
			new ThreeKingdomsEra
			{
				EraName = "景元",
				StartYear = 260,
				EndYear = 264
			}
		};

		// Token: 0x0400013E RID: 318
		private static List<ThreeKingdomsEra> _wuEras = new List<ThreeKingdomsEra>
		{
			new ThreeKingdomsEra
			{
				EraName = "黄武",
				StartYear = 222,
				EndYear = 229
			},
			new ThreeKingdomsEra
			{
				EraName = "黄龙",
				StartYear = 229,
				EndYear = 231
			},
			new ThreeKingdomsEra
			{
				EraName = "嘉禾",
				StartYear = 232,
				EndYear = 238
			},
			new ThreeKingdomsEra
			{
				EraName = "赤乌",
				StartYear = 238,
				EndYear = 251
			},
			new ThreeKingdomsEra
			{
				EraName = "神凤",
				StartYear = 252,
				EndYear = 252
			},
			new ThreeKingdomsEra
			{
				EraName = "太平",
				StartYear = 256,
				EndYear = 258
			},
			new ThreeKingdomsEra
			{
				EraName = "永安",
				StartYear = 258,
				EndYear = 264
			},
			new ThreeKingdomsEra
			{
				EraName = "元兴",
				StartYear = 264,
				EndYear = 265
			},
			new ThreeKingdomsEra
			{
				EraName = "甘露",
				StartYear = 265,
				EndYear = 266
			}
		};

		// Token: 0x0400013F RID: 319
		private static List<ThreeKingdomsEra> _jiHanEras = new List<ThreeKingdomsEra>
		{
			new ThreeKingdomsEra
			{
				EraName = "章武",
				StartYear = 221,
				EndYear = 223
			},
			new ThreeKingdomsEra
			{
				EraName = "建兴",
				StartYear = 223,
				EndYear = 237
			},
			new ThreeKingdomsEra
			{
				EraName = "延熙",
				StartYear = 238,
				EndYear = 257
			},
			new ThreeKingdomsEra
			{
				EraName = "景耀",
				StartYear = 258,
				EndYear = 263
			},
			new ThreeKingdomsEra
			{
				EraName = "炎兴",
				StartYear = 263,
				EndYear = 263
			}
		};
	}
}
