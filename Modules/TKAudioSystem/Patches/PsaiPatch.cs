using System;
using HarmonyLib;
using psai.Editor;
using psai.net;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKAudioSystem.Patches
{
	// Token: 0x02000081 RID: 129
	[HarmonyPatch]
	internal class PsaiPatch
	{
		// Token: 0x060002C0 RID: 704 RVA: 0x000294EC File Offset: 0x000276EC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MBMusicManager), "Initialize")]
		public static void OverrideCreation()
		{
			bool disableSound = NativeConfig.DisableSound;
			if (!disableSound)
			{
				PsaiCore.Instance.LoadSoundtrackFromProjectFile(BasePath.Name + "music/soundtrack.xml");
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00029520 File Offset: 0x00027720
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PsaiProject), "BuildPsaiDotNetSoundtrackFromProject")]
		public static void BuildPsaiDotNetSoundtrackFromProject(PsaiProject __instance)
		{
			PsaiProject psaiProject = PsaiProject.LoadProjectFromXmlFile(PathHelper.GetMusicPath("soundtrack.xml"));
			foreach (Theme theme in psaiProject.Themes)
			{
				foreach (Group group in theme.Groups)
				{
					foreach (Segment segment in group.Segments)
					{
						segment.Name = "@TK_" + segment.Name;
					}
				}
				TKLog.Instance.Debug(string.Format("[Music] Add: {0},{1}", theme.Id, theme.Name));
				__instance.Themes.Add(theme);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00029658 File Offset: 0x00027858
		private static int ReplaceTheme(int themeId)
		{
			int musicOverride = TKAudioSystem.GetMusicOverride(themeId);
			bool flag = musicOverride == -1;
			int result;
			if (flag)
			{
				result = themeId;
			}
			else
			{
				TKLog.Instance.Debug(string.Format("[Music] ReplaceTheme: {0},{1}", themeId, musicOverride));
				result = musicOverride;
			}
			return result;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0002969F File Offset: 0x0002789F
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PsaiCore), "TriggerMusicTheme", new Type[]
		{
			typeof(int),
			typeof(float)
		})]
		public static void TriggerMusicTheme(ref int themeId, float intensity)
		{
			themeId = PsaiPatch.ReplaceTheme(themeId);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000296AB File Offset: 0x000278AB
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PsaiCore), "TriggerMusicTheme", new Type[]
		{
			typeof(int),
			typeof(float),
			typeof(int)
		})]
		public static void TriggerMusicTheme(ref int themeId, float intensity, int musicDurationInSeconds)
		{
			themeId = PsaiPatch.ReplaceTheme(themeId);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000296B7 File Offset: 0x000278B7
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PsaiCore), "GetThemeInfo", new Type[]
		{
			typeof(int)
		})]
		public static void GetThemeInfo(ref int themeId)
		{
			themeId = PsaiPatch.ReplaceTheme(themeId);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x000296C3 File Offset: 0x000278C3
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PsaiCore), "MenuModeEnter", new Type[]
		{
			typeof(int),
			typeof(float)
		})]
		public static void GetThemeInfo(ref int menuThemeId, float menuThemeIntensity)
		{
			menuThemeId = PsaiPatch.ReplaceTheme(menuThemeId);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000296CF File Offset: 0x000278CF
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PsaiCore), "CutSceneEnter", new Type[]
		{
			typeof(int),
			typeof(float)
		})]
		public static void CutSceneEnter(ref int themeId, float intensity)
		{
			themeId = PsaiPatch.ReplaceTheme(themeId);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000296DB File Offset: 0x000278DB
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PsaiCore), "SetLastBasicMood", new Type[]
		{
			typeof(int)
		})]
		public static void SetLastBasicMood(ref int themeId)
		{
			themeId = PsaiPatch.ReplaceTheme(themeId);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000296E8 File Offset: 0x000278E8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(AudioPlaybackLayerChannelStandalone), "LoadSegment", new Type[]
		{
			typeof(Segment)
		})]
		public static bool LoadSegmentPatch(AudioPlaybackLayerChannelStandalone __instance, ref PsaiResult __result, Segment segment)
		{
			TKLog.Instance.Debug(string.Format("[Music] 播放: {0},{1}", segment.Id, segment.Name));
			bool flag = segment.Name.StartsWith("@TK_");
			bool result;
			if (flag)
			{
				int value = Traverse.Create(__instance).Field("index").GetValue<int>();
				Music.LoadClip(value, PathHelper.GetMusicPath() + segment.audioData.filePathRelativeToProjectDir.Replace(".ogg", ".wav"));
				TKLog.Instance.Debug("[Music] 修补播放: " + PathHelper.GetMusicPath() + segment.audioData.filePathRelativeToProjectDir.Replace(".ogg", ".wav"));
				__result = 1;
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}
	}
}
