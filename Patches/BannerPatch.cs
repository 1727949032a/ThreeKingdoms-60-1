using System;
using System.Linq;
using HarmonyLib;
using SandBox.GauntletUI.BannerEditor;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000015 RID: 21
	[HarmonyPatch]
	internal class BannerPatch
	{
		// Token: 0x06000080 RID: 128 RVA: 0x0000C374 File Offset: 0x0000A574
		[HarmonyPostfix]
		[HarmonyPatch(typeof(BannerEditorVM), "RefreshValues")]
		private static void RefreshValuesPatch(BannerEditorVM __instance)
		{
			BannerIconGroup bannerIconGroup = BannerManager.Instance.BannerIconGroups.FirstOrDefault((BannerIconGroup x) => x.Id == 18002);
			bool flag = __instance.IconsList.Count > 0;
			if (flag)
			{
				for (int i = __instance.IconsList.Count - 1; i >= 0; i--)
				{
					bool flag2 = !bannerIconGroup.AllIcons.ContainsKey(__instance.IconsList[i].IconID);
					if (flag2)
					{
						__instance.IconsList.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000C41C File Offset: 0x0000A61C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(BannerEditorView), "OnTick", new Type[]
		{
			typeof(float)
		})]
		private static void OnTickPatch(BannerEditorView __instance, float dt)
		{
			bool flag = __instance.SceneLayer.Input.IsHotKeyPressed("Copy") || __instance.GauntletLayer.Input.IsHotKeyPressed("Copy");
			if (flag)
			{
				try
				{
					Input.SetClipboardText(__instance.Banner.Serialize());
				}
				catch
				{
					InformationManager.DisplayMessage(new InformationMessage("复制失败"));
				}
				finally
				{
					InformationManager.DisplayMessage(new InformationMessage("复制完成"));
				}
			}
			else
			{
				bool flag2 = __instance.SceneLayer.Input.IsHotKeyPressed("Paste") || __instance.GauntletLayer.Input.IsHotKeyPressed("Paste");
				if (flag2)
				{
					try
					{
						string clipboardText = Input.GetClipboardText();
						__instance.Banner.Deserialize(clipboardText);
						Traverse.Create(__instance).Method("RefreshShieldAndCharacter", Array.Empty<object>()).GetValue();
					}
					catch
					{
						InformationManager.DisplayMessage(new InformationMessage("粘贴失败"));
					}
					finally
					{
						InformationManager.DisplayMessage(new InformationMessage("粘贴完成"));
					}
				}
			}
		}
	}
}
