using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.Popup.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection
{
	// Token: 0x020000E4 RID: 228
	public class DialogPopupVM : ViewModel
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00047E74 File Offset: 0x00046074
		private float CurrentNotificationOnScreenTime
		{
			get
			{
				float num = 2f;
				num += (float)this.CurrentNotification.ExtraTimeInMs / 1000f;
				int numberOfWords = this.GetNumberOfWords(this.CurrentNotification.GameNotificationText);
				bool flag = numberOfWords > 4;
				if (flag)
				{
					num += (float)(numberOfWords - 4) / 5f;
				}
				return num + 1f / (float)(this._items.Count + 1);
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00047EE0 File Offset: 0x000460E0
		public DialogPopupVM()
		{
			MapDialogPopupManager.FiringQuickInformation += this.AddGameNotification;
			this._items = new List<DialogPopupItemVM>();
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00047F07 File Offset: 0x00046107
		public void SetCameraView(MapCameraView mapCameraView)
		{
			this.cameraView = mapCameraView;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00047F11 File Offset: 0x00046111
		public void InitializeAndStartDialog(string dialogFileName, string dialogStartToken)
		{
			this.LoadDialogSequence(dialogFileName, dialogStartToken);
			this.CurrentNotification = this.dialogSequenceStartItem.ToDialogPopupItemVM();
			this.CurrentDialogItem = this.dialogSequenceStartItem;
			this.GotNotification = true;
			this.BeginClose = false;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00047F4C File Offset: 0x0004614C
		private bool LoadDialogSequence(string dialogFileName, string dialogStartToken)
		{
			string codeDataCsvPath = PathHelper.GetCodeDataCsvPath(PopupSubModule.ModuleName, dialogFileName ?? "");
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[对话加载 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]：",
				dialogFileName,
				".csv"
			}));
			bool flag = File.Exists(codeDataCsvPath);
			if (flag)
			{
				try
				{
					CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);
					csvConfiguration.AllowComments = true;
					csvConfiguration.Comment = '#';
					csvConfiguration.Encoding = Encoding.UTF8;
					using (StreamReader streamReader = new StreamReader(codeDataCsvPath))
					{
						using (CsvReader csvReader = new CsvReader(streamReader, csvConfiguration, false))
						{
							DialogPopupItemCSVWrapper[] array = csvReader.GetRecords<DialogPopupItemCSVWrapper>().ToArray<DialogPopupItemCSVWrapper>();
							bool flag2 = array.Count<DialogPopupItemCSVWrapper>() < 1;
							if (flag2)
							{
								TKLog.Instance.Debug("对话加载加载失败：Reason=At least 1 line of dialog should be presented.");
								return false;
							}
							this.loadedDialogSequence = new DialogPopupItemBase[array.Length];
							this.loadedDialogsDict = new Dictionary<string, DialogPopupItemBase>();
							for (int i = 0; i < array.Length; i++)
							{
								DialogPopupItemBase dialogPopupItemBase = array[i].ConvertWrapper();
								dialogPopupItemBase.SetTokenIfEmpty(DialogPopupItemCSVWrapper.TokenRoot + i.ToString());
								bool flag3 = i == 0;
								if (flag3)
								{
									this.dialogSequenceStartItem = dialogPopupItemBase;
								}
								else
								{
									this.loadedDialogSequence[i - 1].SetNextItem(dialogPopupItemBase);
								}
								bool flag4 = i == array.Length - 1;
								if (flag4)
								{
									dialogPopupItemBase.SetAsLastDialogItem();
								}
								this.loadedDialogSequence[i] = dialogPopupItemBase;
								this.loadedDialogsDict.Add(dialogPopupItemBase.Token, dialogPopupItemBase);
							}
							bool flag5 = this.OnDialogLoadedCompleted != null;
							if (flag5)
							{
								this.OnDialogLoadedCompleted(this.loadedDialogsDict);
							}
							return true;
						}
					}
				}
				catch (Exception ex)
				{
					TKLog.Instance.Debug("对话加载加载失败：Reason=" + ex.ToString());
					return false;
				}
			}
			TKLog.Instance.Debug("对话加载失败：Reason=File_Not_Found. FilePath=" + codeDataCsvPath);
			return false;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000481D8 File Offset: 0x000463D8
		public void ClearNotifications()
		{
			this._items.Clear();
			this.GotNotification = false;
			this._timer = this.CurrentNotificationOnScreenTime * 2f;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00048204 File Offset: 0x00046404
		public void Tick(float dt)
		{
			bool flag = this.CurrentDialogItem != null;
			if (flag)
			{
				bool flag2 = this.CurrentDialogItem.MapLocationType == MapLocationType.Settlement && !string.IsNullOrEmpty(this.CurrentDialogItem.MapLocation);
				if (flag2)
				{
					this.ResetCamera(true, false);
					this.FastMoveCameraToPosition(Settlement.Find(this.CurrentDialogItem.MapLocation).Position2D);
				}
				bool flag3 = this.CurrentDialogItem.MapLocationType == MapLocationType.Character && !string.IsNullOrEmpty(this.CurrentDialogItem.MapLocation);
				if (flag3)
				{
					this.ResetCamera(true, false);
					this.FastMoveCameraToPosition(CharacterObject.PlayerCharacter.HeroObject.PartyBelongedTo.Position2D);
				}
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000482D8 File Offset: 0x000464D8
		public void AddGameNotification(string notificationText, int extraTimeInMs, BasicCharacterObject announcerCharacter, string characterSpriteName, string characterDisplayName, string soundId)
		{
			DialogPopupItemVM dialogPopupItemVM = new DialogPopupItemVM(notificationText, extraTimeInMs, announcerCharacter, characterSpriteName, characterDisplayName, soundId);
			bool flag = !this._items.Any((DialogPopupItemVM i) => i.GameNotificationText == notificationText) && (!this.GotNotification || this.CurrentNotification.GameNotificationText != notificationText);
			if (flag)
			{
				bool gotNotification = this.GotNotification;
				if (gotNotification)
				{
					this._items.Add(dialogPopupItemVM);
				}
				else
				{
					this.CurrentNotification = dialogPopupItemVM;
					this.TotalTime = this.CurrentNotificationOnScreenTime;
					this.GotNotification = true;
					this._timer = 0f;
				}
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0004838C File Offset: 0x0004658C
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.cameraView.TeleportCameraToMainParty();
			MapDialogPopupManager.FiringQuickInformation -= this.AddGameNotification;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x000483B4 File Offset: 0x000465B4
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x000483CC File Offset: 0x000465CC
		public DialogPopupItemVM CurrentNotification
		{
			get
			{
				return this._currentNotification;
			}
			set
			{
				bool flag = this._currentNotification != value;
				if (flag)
				{
					this._currentNotification = value;
					int notificationId = this.NotificationId;
					this.NotificationId = notificationId + 1;
					base.OnPropertyChangedWithValue<DialogPopupItemVM>(value, "CurrentNotification");
					bool flag2 = value != null;
					if (flag2)
					{
						Action<DialogPopupItemVM> receiveNewNotification = this.ReceiveNewNotification;
						bool flag3 = receiveNewNotification == null;
						if (!flag3)
						{
							receiveNewNotification(this.CurrentNotification);
						}
					}
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0004843C File Offset: 0x0004663C
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00048454 File Offset: 0x00046654
		private DialogPopupItemBase CurrentDialogItem
		{
			get
			{
				return this.currentDialogItem;
			}
			set
			{
				DialogPopupItemBase prevItem = this.currentDialogItem;
				this.currentDialogItem = value;
				this.GenerateMapPopupParams(prevItem, this.currentDialogItem);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00048480 File Offset: 0x00046680
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x00048498 File Offset: 0x00046698
		[DataSourceProperty]
		public bool GotNotification
		{
			get
			{
				return this._gotNotification;
			}
			set
			{
				bool flag = value != this._gotNotification;
				if (flag)
				{
					this._gotNotification = value;
					base.OnPropertyChangedWithValue(value, "GotNotification");
				}
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x000484CC File Offset: 0x000466CC
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x000484E4 File Offset: 0x000466E4
		[DataSourceProperty]
		public int NotificationId
		{
			get
			{
				return this._notificationId;
			}
			set
			{
				bool flag = value != this._notificationId;
				if (flag)
				{
					this._notificationId = value;
					base.OnPropertyChangedWithValue(value, "NotificationId");
				}
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00048518 File Offset: 0x00046718
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00048530 File Offset: 0x00046730
		[DataSourceProperty]
		public float TotalTime
		{
			get
			{
				return this._totalTime;
			}
			set
			{
				bool flag = value != this._totalTime;
				if (flag)
				{
					this._totalTime = value;
					base.OnPropertyChangedWithValue(value, "TotalTime");
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00048564 File Offset: 0x00046764
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x0004857C File Offset: 0x0004677C
		[DataSourceProperty]
		public bool MapEventFollowDialog
		{
			get
			{
				return this.mapEventToFollowDialog;
			}
			set
			{
				bool flag = value != this.mapEventToFollowDialog;
				if (flag)
				{
					this.mapEventToFollowDialog = value;
					base.OnPropertyChangedWithValue(value, "MapEventFollowDialog");
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x000485B0 File Offset: 0x000467B0
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x000485C8 File Offset: 0x000467C8
		[DataSourceProperty]
		public string MapDialogPopupType
		{
			get
			{
				return this.mapDialogPopupType;
			}
			set
			{
				bool flag = value != this.mapDialogPopupType;
				if (flag)
				{
					this.mapDialogPopupType = value;
					base.OnPropertyChangedWithValue<string>(value, "MapDialogPopupType");
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x000485FC File Offset: 0x000467FC
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x00048614 File Offset: 0x00046814
		[DataSourceProperty]
		public string EventImageCode
		{
			get
			{
				return this.eventImageCode;
			}
			set
			{
				bool flag = value != this.eventImageCode;
				if (flag)
				{
					this.eventImageCode = value;
					base.OnPropertyChangedWithValue<string>(value, "EventImageCode");
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00048648 File Offset: 0x00046848
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x00048660 File Offset: 0x00046860
		[DataSourceProperty]
		public bool BeginTransition
		{
			get
			{
				return this.beginTransition;
			}
			set
			{
				bool flag = value != this.beginTransition;
				if (flag)
				{
					this.beginTransition = value;
					base.OnPropertyChangedWithValue(value, "BeginTransition");
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00048694 File Offset: 0x00046894
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x000486AC File Offset: 0x000468AC
		[DataSourceProperty]
		public bool BeginClose
		{
			get
			{
				return this.beginClose;
			}
			set
			{
				bool flag = value != this.beginClose;
				if (flag)
				{
					this.beginClose = value;
					base.OnPropertyChangedWithValue(value, "BeginClose");
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x000486E0 File Offset: 0x000468E0
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x000486F8 File Offset: 0x000468F8
		[DataSourceProperty]
		public bool PrevDialogItemExist
		{
			get
			{
				return this.prevDialogItemExist;
			}
			set
			{
				bool flag = value != this.prevDialogItemExist;
				if (flag)
				{
					this.prevDialogItemExist = value;
					base.OnPropertyChangedWithValue(value, "PrevDialogItemExist");
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0004872C File Offset: 0x0004692C
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x00048744 File Offset: 0x00046944
		[DataSourceProperty]
		public bool PrevEventImageExist
		{
			get
			{
				return this.prevEventImageExist;
			}
			set
			{
				bool flag = value != this.prevEventImageExist;
				if (flag)
				{
					this.prevEventImageExist = value;
					base.OnPropertyChangedWithValue(value, "PrevEventImageExist");
				}
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00048778 File Offset: 0x00046978
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00048790 File Offset: 0x00046990
		[DataSourceProperty]
		public bool CurrentDialogItemExist
		{
			get
			{
				return this.currentDialogItemExist;
			}
			set
			{
				bool flag = value != this.currentDialogItemExist;
				if (flag)
				{
					this.currentDialogItemExist = value;
					base.OnPropertyChangedWithValue(value, "CurrentDialogItemExist");
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x000487C4 File Offset: 0x000469C4
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x000487DC File Offset: 0x000469DC
		[DataSourceProperty]
		public bool CurrentEventImageExist
		{
			get
			{
				return this.currentEventImageExist;
			}
			set
			{
				bool flag = value != this.currentEventImageExist;
				if (flag)
				{
					this.currentEventImageExist = value;
					base.OnPropertyChangedWithValue(value, "CurrentEventImageExist");
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000580 RID: 1408 RVA: 0x00048810 File Offset: 0x00046A10
		// (remove) Token: 0x06000581 RID: 1409 RVA: 0x00048848 File Offset: 0x00046A48
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<DialogPopupItemVM> ReceiveNewNotification;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000582 RID: 1410 RVA: 0x00048880 File Offset: 0x00046A80
		// (remove) Token: 0x06000583 RID: 1411 RVA: 0x000488B8 File Offset: 0x00046AB8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<Dictionary<string, DialogPopupItemBase>> OnDialogLoadedCompleted;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000584 RID: 1412 RVA: 0x000488F0 File Offset: 0x00046AF0
		// (remove) Token: 0x06000585 RID: 1413 RVA: 0x00048928 File Offset: 0x00046B28
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<Vec2> FastMoveCameraToPosition;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000586 RID: 1414 RVA: 0x00048960 File Offset: 0x00046B60
		// (remove) Token: 0x06000587 RID: 1415 RVA: 0x00048998 File Offset: 0x00046B98
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<bool, bool> ResetCamera;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000588 RID: 1416 RVA: 0x000489D0 File Offset: 0x00046BD0
		// (remove) Token: 0x06000589 RID: 1417 RVA: 0x00048A08 File Offset: 0x00046C08
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action CloseDialogPopup;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600058A RID: 1418 RVA: 0x00048A40 File Offset: 0x00046C40
		// (remove) Token: 0x0600058B RID: 1419 RVA: 0x00048A78 File Offset: 0x00046C78
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action ForceCloseDialogPopup;

		// Token: 0x0600058C RID: 1420 RVA: 0x00048AB0 File Offset: 0x00046CB0
		private void GenerateMapPopupParams(DialogPopupItemBase prevItem, DialogPopupItemBase currentItem)
		{
			bool flag = prevItem != null;
			if (flag)
			{
				this.PrevDialogItemExist = (prevItem.DialogText != null);
				this.PrevEventImageExist = !string.IsNullOrEmpty(prevItem.MapEventImage);
			}
			else
			{
				this.PrevDialogItemExist = false;
				this.PrevEventImageExist = false;
			}
			bool flag2 = currentItem != null;
			if (flag2)
			{
				this.CurrentDialogItemExist = (currentItem.DialogText != null);
				this.CurrentEventImageExist = !string.IsNullOrEmpty(currentItem.MapEventImage);
			}
			else
			{
				this.CurrentDialogItemExist = false;
				this.CurrentEventImageExist = false;
			}
			this.MapEventFollowDialog = (this.currentDialogItem.DialogPopupType == MapPopupType.Dialog_Plus_MapEvent);
			this.EventImageCode = this.currentDialogItem.MapEventImage;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00048B6C File Offset: 0x00046D6C
		private int GetNumberOfWords(string text)
		{
			string text2 = text.Trim();
			int num = 0;
			int i = 0;
			while (i < text2.Length)
			{
				while (i < text2.Length && !char.IsWhiteSpace(text2[i]))
				{
					i++;
				}
				num++;
				while (i < text2.Length && char.IsWhiteSpace(text2[i]))
				{
					i++;
				}
			}
			return num;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00048BF0 File Offset: 0x00046DF0
		public void ExecuteNextDialogItem()
		{
			this.NextItem();
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00048BFC File Offset: 0x00046DFC
		private void NextItem()
		{
			bool flag = this.CurrentDialogItem.NextItem == null;
			if (flag)
			{
				this.CloseDialogPopup();
			}
			else
			{
				this.CurrentNotification = this.CurrentDialogItem.NextItem.ToDialogPopupItemVM();
				this.CurrentDialogItem = this.CurrentDialogItem.NextItem;
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00048C57 File Offset: 0x00046E57
		public void ExecuteClosePopup()
		{
			this.ForceCloseDialogPopup();
		}

		// Token: 0x0400028C RID: 652
		private readonly List<DialogPopupItemVM> _items;

		// Token: 0x0400028D RID: 653
		private bool _gotNotification;

		// Token: 0x0400028E RID: 654
		private const float MinimumDisplayTimeInSeconds = 1f;

		// Token: 0x0400028F RID: 655
		private const float ExtraDisplayTimeInSeconds = 1f;

		// Token: 0x04000290 RID: 656
		private float _timer;

		// Token: 0x04000291 RID: 657
		private int _notificationId;

		// Token: 0x04000292 RID: 658
		private DialogPopupItemVM _currentNotification;

		// Token: 0x04000293 RID: 659
		private float _totalTime;

		// Token: 0x04000294 RID: 660
		private bool beginTransition;

		// Token: 0x04000295 RID: 661
		private bool beginClose;

		// Token: 0x04000296 RID: 662
		private bool mapEventToFollowDialog;

		// Token: 0x04000297 RID: 663
		private string mapDialogPopupType;

		// Token: 0x04000298 RID: 664
		private string eventImageCode;

		// Token: 0x04000299 RID: 665
		private DialogPopupItemBase[] loadedDialogSequence;

		// Token: 0x0400029A RID: 666
		private Dictionary<string, DialogPopupItemBase> loadedDialogsDict;

		// Token: 0x0400029B RID: 667
		private DialogPopupItemBase dialogSequenceStartItem;

		// Token: 0x0400029C RID: 668
		private DialogPopupItemBase currentDialogItem;

		// Token: 0x0400029D RID: 669
		private MapCameraView cameraView;

		// Token: 0x0400029E RID: 670
		private bool prevDialogItemExist;

		// Token: 0x0400029F RID: 671
		private bool prevEventImageExist;

		// Token: 0x040002A0 RID: 672
		private bool currentDialogItemExist;

		// Token: 0x040002A1 RID: 673
		private bool currentEventImageExist;
	}
}
