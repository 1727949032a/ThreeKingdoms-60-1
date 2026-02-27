using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.TKAudioSystem.CampaignMusic
{
	// Token: 0x02000086 RID: 134
	public static class TKCampaignMusicMode
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x00029AE0 File Offset: 0x00027CE0
		public static int GetCampaignTheme(string cultureId, bool isDark)
		{
			int result;
			if (isDark)
			{
				int musicCampaignDark = TKAudioSystem.GetMusicCampaignDark();
				result = ((musicCampaignDark != -1) ? musicCampaignDark : 7);
			}
			else
			{
				int campaignThemeWithCulture = TKCampaignMusicMode.GetCampaignThemeWithCulture(cultureId);
				bool flag = campaignThemeWithCulture == -1;
				int num;
				if (flag)
				{
					num = 1;
					TKCampaignMusicMode._factionSpecificCampaignThemeSelectionFactor += 0.1f;
					MBMath.ClampUnit(ref TKCampaignMusicMode._factionSpecificCampaignThemeSelectionFactor);
				}
				else
				{
					num = campaignThemeWithCulture;
					TKCampaignMusicMode._factionSpecificCampaignThemeSelectionFactor -= 0.1f;
					MBMath.ClampUnit(ref TKCampaignMusicMode._factionSpecificCampaignThemeSelectionFactor);
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00029B60 File Offset: 0x00027D60
		private static int GetCampaignThemeWithCulture(string cultureId)
		{
			bool flag = MBRandom.NondeterministicRandomFloat <= TKCampaignMusicMode._factionSpecificCampaignThemeSelectionFactor;
			if (flag)
			{
				TKCampaignMusicMode._factionSpecificCampaignThemeSelectionFactor -= 0.1f;
				MBMath.ClampUnit(ref TKCampaignMusicMode._factionSpecificCampaignThemeSelectionFactor);
				int musicCampaignWithCulture = TKAudioSystem.GetMusicCampaignWithCulture(cultureId, false);
				bool flag2 = musicCampaignWithCulture != -1;
				if (flag2)
				{
					return musicCampaignWithCulture;
				}
				if (!(cultureId == "empire"))
				{
					if (cultureId == "sturgia")
					{
						return 33;
					}
					if (cultureId == "aserai")
					{
						return 28;
					}
					if (cultureId == "vlandia")
					{
						return 34;
					}
					if (cultureId == "Khuzait")
					{
						return 32;
					}
					if (cultureId == "battania")
					{
						return 29;
					}
				}
				else
				{
					bool flag3 = MBRandom.NondeterministicRandomFloat >= 0.5f;
					if (flag3)
					{
						return 31;
					}
					return 30;
				}
			}
			return -1;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00029C58 File Offset: 0x00027E58
		public static int GetCampaignDramaticThemeWithCulture(string cultureId)
		{
			bool flag = MBRandom.NondeterministicRandomFloat <= TKCampaignMusicMode._factionSpecificCampaignDramaticThemeSelectionFactor;
			if (flag)
			{
				TKCampaignMusicMode._factionSpecificCampaignDramaticThemeSelectionFactor -= 0.1f;
				MBMath.ClampUnit(ref TKCampaignMusicMode._factionSpecificCampaignDramaticThemeSelectionFactor);
				int musicCampaignWithCulture = TKAudioSystem.GetMusicCampaignWithCulture(cultureId, true);
				bool flag2 = musicCampaignWithCulture != -1;
				if (flag2)
				{
					return musicCampaignWithCulture;
				}
				if (cultureId == "empire")
				{
					return 22;
				}
				if (cultureId == "sturgia")
				{
					return 18;
				}
				if (cultureId == "aserai")
				{
					return 3;
				}
				if (cultureId == "vlandia")
				{
					return 24;
				}
				if (cultureId == "Khuzait")
				{
					return 20;
				}
				if (cultureId == "battania")
				{
					return 16;
				}
			}
			TKCampaignMusicMode._factionSpecificCampaignDramaticThemeSelectionFactor += 0.1f;
			MBMath.ClampUnit(ref TKCampaignMusicMode._factionSpecificCampaignDramaticThemeSelectionFactor);
			return -1;
		}

		// Token: 0x0400014C RID: 332
		private static float _factionSpecificCampaignThemeSelectionFactor = 0.35f;

		// Token: 0x0400014D RID: 333
		private static float _factionSpecificCampaignDramaticThemeSelectionFactor = 0.35f;
	}
}
