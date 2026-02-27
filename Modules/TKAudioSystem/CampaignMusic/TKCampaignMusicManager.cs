using System;
using psai.net;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKAudioSystem.CampaignMusic
{
	// Token: 0x02000085 RID: 133
	public static class TKCampaignMusicManager
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x00029A30 File Offset: 0x00027C30
		public static int GetCampaignMusicTheme(string cultureId, bool isDark, bool isWarMode)
		{
			TKLog.Instance.Debug(string.Format("[音乐] GetCampaignMusicTheme {0},{1},{2}", cultureId, isDark, isWarMode));
			int num = -1;
			bool flag = !isDark && isWarMode;
			if (flag)
			{
				num = TKCampaignMusicMode.GetCampaignDramaticThemeWithCulture(cultureId);
			}
			bool flag2 = num != -1;
			int result;
			if (flag2)
			{
				result = num;
			}
			else
			{
				result = TKCampaignMusicMode.GetCampaignTheme(cultureId, isDark);
			}
			return result;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00029A90 File Offset: 0x00027C90
		public static void StartTheme(int theme, float startIntensity, bool queueEndSegment = false)
		{
			PsaiCore.Instance.TriggerMusicTheme(theme, startIntensity);
			if (queueEndSegment)
			{
				PsaiCore.Instance.StopMusic(false, 3f);
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00029AC3 File Offset: 0x00027CC3
		public static void StartThemeWithConstantIntensity(int theme, bool queueEndSegment = false)
		{
			PsaiCore.Instance.HoldCurrentIntensity(true);
			TKCampaignMusicManager.StartTheme(theme, 0f, queueEndSegment);
		}
	}
}
