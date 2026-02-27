using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection
{
	// Token: 0x020000E3 RID: 227
	public class DialogPopupItemVM : ViewModel
	{
		// Token: 0x0600054E RID: 1358 RVA: 0x00047C30 File Offset: 0x00045E30
		public DialogPopupItemVM(string notificationText, int extraTimeInMs, BasicCharacterObject announcerCharacter, string characterSpriteName, string characterDisplayName, string soundId)
		{
			this.GameNotificationText = notificationText;
			this.NotificationSoundId = soundId;
			bool flag = string.IsNullOrEmpty(characterSpriteName);
			if (flag)
			{
				this.Announcer = ((announcerCharacter != null) ? new ImageIdentifierVM(CharacterCode.CreateFrom(announcerCharacter)) : new ImageIdentifierVM(0));
			}
			else
			{
				this.Announcer = new ImageIdentifierVM(0);
			}
			this.AnnouncerSpriteName = characterSpriteName;
			this.CharacterNameText = characterDisplayName;
			this.ExtraTimeInMs = extraTimeInMs;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00047CAC File Offset: 0x00045EAC
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00047CC4 File Offset: 0x00045EC4
		[DataSourceProperty]
		public ImageIdentifierVM Announcer
		{
			get
			{
				return this._announcer;
			}
			set
			{
				bool flag = value != this._announcer;
				if (flag)
				{
					this._announcer = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "Announcer");
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00047CF8 File Offset: 0x00045EF8
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00047D10 File Offset: 0x00045F10
		[DataSourceProperty]
		public string AnnouncerSpriteName
		{
			get
			{
				return this._announcerSpriteName;
			}
			set
			{
				bool flag = value != this._announcerSpriteName;
				if (flag)
				{
					this._announcerSpriteName = value;
					base.OnPropertyChangedWithValue<string>(value, "AnnouncerSpriteName");
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00047D44 File Offset: 0x00045F44
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00047D5C File Offset: 0x00045F5C
		[DataSourceProperty]
		public int ExtraTimeInMs
		{
			get
			{
				return this._extraTimeInMs;
			}
			set
			{
				bool flag = value != this._extraTimeInMs;
				if (flag)
				{
					this._extraTimeInMs = value;
					base.OnPropertyChangedWithValue(value, "ExtraTimeInMs");
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00047D90 File Offset: 0x00045F90
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x00047DA8 File Offset: 0x00045FA8
		[DataSourceProperty]
		public string GameNotificationText
		{
			get
			{
				return this._gameNotificationText;
			}
			set
			{
				bool flag = value != this._gameNotificationText;
				if (flag)
				{
					this._gameNotificationText = value;
					base.OnPropertyChangedWithValue<string>(value, "GameNotificationText");
				}
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00047DDC File Offset: 0x00045FDC
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00047DF4 File Offset: 0x00045FF4
		[DataSourceProperty]
		public string CharacterNameText
		{
			get
			{
				return this._characterNameText;
			}
			set
			{
				bool flag = value != this._characterNameText;
				if (flag)
				{
					this._characterNameText = value;
					base.OnPropertyChangedWithValue<string>(value, "CharacterNameText");
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00047E28 File Offset: 0x00046028
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00047E40 File Offset: 0x00046040
		[DataSourceProperty]
		public string NotificationSoundId
		{
			get
			{
				return this._notificationSoundId;
			}
			set
			{
				bool flag = value != this._notificationSoundId;
				if (flag)
				{
					this._notificationSoundId = value;
					base.OnPropertyChangedWithValue<string>(value, "NotificationSoundId");
				}
			}
		}

		// Token: 0x04000280 RID: 640
		private string _gameNotificationText;

		// Token: 0x04000281 RID: 641
		private string _characterNameText;

		// Token: 0x04000282 RID: 642
		private string _notificationSoundId;

		// Token: 0x04000283 RID: 643
		private ImageIdentifierVM _announcer;

		// Token: 0x04000284 RID: 644
		private string _announcerSpriteName;

		// Token: 0x04000285 RID: 645
		private int _extraTimeInMs;
	}
}
