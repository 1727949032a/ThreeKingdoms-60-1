using System;
using SandBox.View.Map;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.MountAndBlade.GauntletUI.SceneNotification;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;
using YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection;

namespace YiGu.ThreeKingdoms.Modules.Popup.Map
{
	// Token: 0x020000EA RID: 234
	[OverrideView(typeof(GauntletMapPopupView))]
	public class GauntletGamePopup : MapView
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00049985 File Offset: 0x00047B85
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0004998C File Offset: 0x00047B8C
		public static GauntletGamePopup Current { get; private set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00049994 File Offset: 0x00047B94
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0004999C File Offset: 0x00047B9C
		public ScreenBase BelongingScreen { get; private set; }

		// Token: 0x060005D2 RID: 1490 RVA: 0x000499A5 File Offset: 0x00047BA5
		public GauntletGamePopup(ScreenBase screen)
		{
			this.BelongingScreen = screen;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x000499B8 File Offset: 0x00047BB8
		protected override void CreateLayout()
		{
			Game.Current.GameStateManager.RegisterActiveStateDisableRequest(this);
			base.CreateLayout();
			this.dataSource = new GamePopupVM();
			this.dataSource.ReceiveNewNotification += this.OnReceiveNewNotification;
			this.dataSource.CloseDialogPopup += this.OnFinalize;
			base.Layer = new GauntletLayer(203, "GauntletLayer", false)
			{
				IsFocusLayer = true
			};
			this.layer = (base.Layer as GauntletLayer);
			this.movie = this.layer.LoadMovie("MapDialogView", this.dataSource);
			base.Layer.InputRestrictions.SetInputRestrictions(true, 7);
			this.BelongingScreen.AddLayer(base.Layer);
			ScreenManager.TrySetFocus(base.Layer);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00049A98 File Offset: 0x00047C98
		private void OnReceiveNewNotification(GamePopupItemVM notification)
		{
			bool flag = !string.IsNullOrEmpty(notification.NotificationSoundId);
			if (flag)
			{
				SoundEvent.PlaySound2D(notification.NotificationSoundId);
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00049AC8 File Offset: 0x00047CC8
		protected override void OnFinalize()
		{
			Game.Current.GameStateManager.UnregisterActiveStateDisableRequest(this);
			base.OnFinalize();
			base.Layer.InputRestrictions.ResetInputRestrictions();
			this.BelongingScreen.RemoveLayer(base.Layer);
			ScreenManager.TryLoseFocus(base.Layer);
			base.Layer = null;
			this.layer = null;
			this.dataSource = null;
			this.movie = null;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00049B3C File Offset: 0x00047D3C
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			bool isLoadingWindowActive = LoadingWindow.IsLoadingWindowActive;
			bool isActive = GauntletSceneNotification.Current.IsActive;
			bool flag = isActive != this._isSuspended;
			if (flag)
			{
				ScreenManager.SetSuspendLayer(GauntletGamePopup.Current.layer, isActive);
				this._isSuspended = isActive;
			}
			bool flag2 = isLoadingWindowActive;
			if (flag2)
			{
				dt = 0f;
			}
			bool flag3 = !this._isSuspended;
			if (flag3)
			{
				this.dataSource.Tick(dt);
			}
		}

		// Token: 0x040002CA RID: 714
		private GamePopupVM dataSource;

		// Token: 0x040002CB RID: 715
		private GauntletLayer layer;

		// Token: 0x040002CC RID: 716
		private IGauntletMovie movie;

		// Token: 0x040002CD RID: 717
		private bool _isSuspended;
	}
}
