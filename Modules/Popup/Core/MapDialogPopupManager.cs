using System;
using System.Collections.Generic;
using System.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ScreenSystem;
using YiGu.ThreeKingdoms.Modules.Popup.GauntletUI;
using YiGu.ThreeKingdoms.Modules.Popup.Map;

namespace YiGu.ThreeKingdoms.Modules.Popup.Core
{
	// Token: 0x020000F0 RID: 240
	public class MapDialogPopupManager
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060005FF RID: 1535 RVA: 0x0004A4B4 File Offset: 0x000486B4
		// (remove) Token: 0x06000600 RID: 1536 RVA: 0x0004A4E8 File Offset: 0x000486E8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<string, int, BasicCharacterObject, string, string, string> FiringQuickInformation;

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0004A51C File Offset: 0x0004871C
		public static MapDialogPopupManager Instance
		{
			get
			{
				bool flag = MapDialogPopupManager.instance == null;
				if (flag)
				{
					MapDialogPopupManager.instance = new MapDialogPopupManager();
				}
				return MapDialogPopupManager.instance;
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0004A555 File Offset: 0x00048755
		public static void StartMapDialogPopupSequence(string mapDialogSequenceFileId, string dialogStartToken = "", Action<Dictionary<string, DialogPopupItemBase>> OnDialogLoadedCompleted = null, Action OnDialogEnded = null)
		{
			Campaign.Current.SetTimeSpeed(0);
			MapDialogPopupManager.dialogPopupGlobalLayer = new GauntletDialogPopupGlobalLayer(ScreenManager.TopScreen, mapDialogSequenceFileId, dialogStartToken, OnDialogLoadedCompleted, OnDialogEnded);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0004A578 File Offset: 0x00048778
		public static CustomGuantletGlobalLayer CreateAndShowGuantletGlobalLayer(string movieName, ViewModel dataSource)
		{
			CustomGuantletGlobalLayer customGuantletGlobalLayer = new CustomGuantletGlobalLayer(ScreenManager.TopScreen, movieName, dataSource);
			customGuantletGlobalLayer.Show();
			return customGuantletGlobalLayer;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0004A5A0 File Offset: 0x000487A0
		public static void SetLayerFocus(CustomGuantletGlobalLayer layer, bool isFocused)
		{
			if (isFocused)
			{
				ScreenManager.SetSuspendLayer(layer.Layer, false);
				layer.Layer.IsFocusLayer = true;
				ScreenManager.TrySetFocus(layer.Layer);
				layer.Layer.InputRestrictions.SetInputRestrictions(true, 7);
			}
			else
			{
				layer.Layer.InputRestrictions.ResetInputRestrictions();
				ScreenManager.SetSuspendLayer(layer.Layer, true);
				layer.Layer.IsFocusLayer = false;
				ScreenManager.TryLoseFocus(layer.Layer);
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0004A62C File Offset: 0x0004882C
		public static void EndMapDialogPopupSequence()
		{
			bool flag = MapDialogPopupManager.dialogPopupGlobalLayer != null;
			if (flag)
			{
				MapDialogPopupManager.dialogPopupGlobalLayer.CloseDialogPopup();
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0004A654 File Offset: 0x00048854
		public static void AddQuickInformation(TextObject message, int extraTimeInMs = 0, BasicCharacterObject announcerCharacter = null, string characterSpriteName = "", string characterDisplayName = "", string soundEventPath = "")
		{
			bool flag = MapDialogPopupManager.FiringQuickInformation != null;
			if (flag)
			{
				MapDialogPopupManager.FiringQuickInformation(message.ToString(), extraTimeInMs, announcerCharacter, characterSpriteName, characterDisplayName, soundEventPath);
			}
		}

		// Token: 0x040002E3 RID: 739
		private static MapDialogPopupManager instance;

		// Token: 0x040002E4 RID: 740
		private static GauntletDialogPopupGlobalLayer dialogPopupGlobalLayer;
	}
}
