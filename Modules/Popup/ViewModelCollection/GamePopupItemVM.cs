using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection
{
	// Token: 0x020000E7 RID: 231
	public class GamePopupItemVM : ViewModel
	{
		// Token: 0x060005A4 RID: 1444 RVA: 0x00048D6C File Offset: 0x00046F6C
		public GamePopupItemVM(string notificationText, int extraTimeInMs, BasicCharacterObject announcerCharacter, string soundId)
		{
			this.GameNotificationText = notificationText;
			this.NotificationSoundId = soundId;
			this.Announcer = ((announcerCharacter != null) ? new ImageIdentifierVM(CharacterCode.CreateFrom(announcerCharacter)) : new ImageIdentifierVM(0));
			this.CharacterNameText = ((announcerCharacter != null) ? announcerCharacter.Name.ToString() : "");
			this.ExtraTimeInMs = extraTimeInMs;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00048DD4 File Offset: 0x00046FD4
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00048DEC File Offset: 0x00046FEC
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

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00048E20 File Offset: 0x00047020
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00048E38 File Offset: 0x00047038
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

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00048E6C File Offset: 0x0004706C
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00048E84 File Offset: 0x00047084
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00048EB8 File Offset: 0x000470B8
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00048ED0 File Offset: 0x000470D0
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

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00048F04 File Offset: 0x00047104
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00048F1C File Offset: 0x0004711C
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

		// Token: 0x040002AF RID: 687
		private string _gameNotificationText;

		// Token: 0x040002B0 RID: 688
		private string _characterNameText;

		// Token: 0x040002B1 RID: 689
		private string _notificationSoundId;

		// Token: 0x040002B2 RID: 690
		private ImageIdentifierVM _announcer;

		// Token: 0x040002B3 RID: 691
		private int _extraTimeInMs;
	}
}
