using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.TKEra
{
	// Token: 0x0200007B RID: 123
	public static class Helper
	{
		// Token: 0x060002A8 RID: 680 RVA: 0x0002827C File Offset: 0x0002647C
		public static int GetYear(CampaignTime t)
		{
			return t.GetYear;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00028298 File Offset: 0x00026498
		public static TextObject TimeToText(CampaignTime t, Helper.TimeFormatDetail format)
		{
			int year = Helper.GetYear(t);
			CampaignTime.Seasons getSeasonOfYear = t.GetSeasonOfYear;
			int num = t.GetDayOfSeason + 1;
			TextObject textObject = GameTexts.FindText("str_yigu_date_format", null);
			TextObject textObject2 = new TextObject(year, null);
			textObject2.SetTextVariable("FIRST", (year == 1) ? 1 : 0);
			textObject.SetTextVariable("YEAR", textObject2);
			bool flag = format >= Helper.TimeFormatDetail.Season;
			if (flag)
			{
				textObject.SetTextVariable("SEASON", GameTexts.FindText("str_yigu_date_season_" + getSeasonOfYear.ToString(), null));
			}
			else
			{
				textObject.SetTextVariable("SEASON", "");
			}
			bool flag2 = format >= Helper.TimeFormatDetail.Day;
			if (flag2)
			{
				textObject.SetTextVariable("DAY", num.ToString());
				textObject.SetTextVariable("IS_DAY_DETAIL", 1);
			}
			else
			{
				textObject.SetTextVariable("DAY", "");
				textObject.SetTextVariable("IS_DAY_DETAIL", 0);
			}
			return textObject;
		}

		// Token: 0x0400013B RID: 315
		private const int YEAR_OFFSET = 0;

		// Token: 0x020002D6 RID: 726
		public enum TimeFormatDetail
		{
			// Token: 0x04000A83 RID: 2691
			Year,
			// Token: 0x04000A84 RID: 2692
			Season,
			// Token: 0x04000A85 RID: 2693
			Day
		}
	}
}
