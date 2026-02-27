using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.Popup.Core;

namespace YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection
{
	// Token: 0x020000E8 RID: 232
	public class GamePopupVM : ViewModel
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00048F50 File Offset: 0x00047150
		private float CurrentNotificationOnScreenTime
		{
			get
			{
				float num = 10f;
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

		// Token: 0x060005B0 RID: 1456 RVA: 0x00048FBC File Offset: 0x000471BC
		public GamePopupVM()
		{
			DialogPopupManagger.FiringQuickInformation += this.AddGameNotification;
			this._items = new List<GamePopupItemVM>();
			this.CurrentNotification = new GamePopupItemVM("NULL", 0, null, "NULL");
			this.GotNotification = false;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0004900E File Offset: 0x0004720E
		public void ClearNotifications()
		{
			this._items.Clear();
			this.GotNotification = false;
			this._timer = this.CurrentNotificationOnScreenTime * 2f;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00049038 File Offset: 0x00047238
		public void Tick(float dt)
		{
			this._timer += dt;
			bool flag = this.GotNotification && this._timer >= this.CurrentNotificationOnScreenTime;
			if (flag)
			{
				this._timer = 0f;
				bool flag2 = this._items.Count > 0;
				if (flag2)
				{
					this.CurrentNotification = this._items[0];
					this._items.RemoveAt(0);
				}
				else
				{
					this.GotNotification = false;
				}
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000490C0 File Offset: 0x000472C0
		public void AddGameNotification(string notificationText, int extraTimeInMs, BasicCharacterObject announcerCharacter, string soundId)
		{
			GamePopupItemVM gamePopupItemVM = new GamePopupItemVM(notificationText, extraTimeInMs, announcerCharacter, soundId);
			bool flag = !this._items.Any((GamePopupItemVM i) => i.GameNotificationText == notificationText) && (!this.GotNotification || this.CurrentNotification.GameNotificationText != notificationText);
			if (flag)
			{
				bool gotNotification = this.GotNotification;
				if (gotNotification)
				{
					this._items.Add(gamePopupItemVM);
				}
				else
				{
					this.CurrentNotification = gamePopupItemVM;
					this.TotalTime = this.CurrentNotificationOnScreenTime;
					this.GotNotification = true;
					this._timer = 0f;
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00049170 File Offset: 0x00047370
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x00049188 File Offset: 0x00047388
		public GamePopupItemVM CurrentNotification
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
					base.OnPropertyChangedWithValue<GamePopupItemVM>(value, "CurrentNotification");
					bool flag2 = value != null;
					if (flag2)
					{
						Action<GamePopupItemVM> receiveNewNotification = this.ReceiveNewNotification;
						bool flag3 = receiveNewNotification == null;
						if (!flag3)
						{
							receiveNewNotification(this.CurrentNotification);
						}
					}
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x000491F8 File Offset: 0x000473F8
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x00049210 File Offset: 0x00047410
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00049244 File Offset: 0x00047444
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0004925C File Offset: 0x0004745C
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

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00049290 File Offset: 0x00047490
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x000492A8 File Offset: 0x000474A8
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

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060005BC RID: 1468 RVA: 0x000492DC File Offset: 0x000474DC
		// (remove) Token: 0x060005BD RID: 1469 RVA: 0x00049314 File Offset: 0x00047514
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<GamePopupItemVM> ReceiveNewNotification;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060005BE RID: 1470 RVA: 0x0004934C File Offset: 0x0004754C
		// (remove) Token: 0x060005BF RID: 1471 RVA: 0x00049384 File Offset: 0x00047584
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action CloseDialogPopup;

		// Token: 0x060005C0 RID: 1472 RVA: 0x000493BC File Offset: 0x000475BC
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

		// Token: 0x060005C1 RID: 1473 RVA: 0x00049440 File Offset: 0x00047640
		public void ExecuteOpenEscapeMenu()
		{
			this.CloseDialogPopup();
		}

		// Token: 0x040002B6 RID: 694
		private readonly List<GamePopupItemVM> _items;

		// Token: 0x040002B7 RID: 695
		private bool _gotNotification;

		// Token: 0x040002B8 RID: 696
		private const float MinimumDisplayTimeInSeconds = 1f;

		// Token: 0x040002B9 RID: 697
		private const float ExtraDisplayTimeInSeconds = 1f;

		// Token: 0x040002BA RID: 698
		private float _timer;

		// Token: 0x040002BB RID: 699
		private int _notificationId;

		// Token: 0x040002BC RID: 700
		private GamePopupItemVM _currentNotification;

		// Token: 0x040002BD RID: 701
		private float _totalTime;
	}
}
