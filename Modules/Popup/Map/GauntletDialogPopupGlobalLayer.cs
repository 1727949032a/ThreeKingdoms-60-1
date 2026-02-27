using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;
using YiGu.ThreeKingdoms.Modules.Popup.Core;
using YiGu.ThreeKingdoms.Modules.Popup.ViewModelCollection;
using YiGu.ThreeKingdoms.Modules.Popup.Widgets;

namespace YiGu.ThreeKingdoms.Modules.Popup.Map
{
	// Token: 0x020000E9 RID: 233
	public class GauntletDialogPopupGlobalLayer : GlobalLayer
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0004944F File Offset: 0x0004764F
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x00049456 File Offset: 0x00047656
		public static GauntletDialogPopupGlobalLayer Current { get; private set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0004945E File Offset: 0x0004765E
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00049466 File Offset: 0x00047666
		public ScreenBase BelongingScreen { get; private set; }

		// Token: 0x060005C6 RID: 1478 RVA: 0x00049470 File Offset: 0x00047670
		public GauntletDialogPopupGlobalLayer(ScreenBase screen, string dialogFileName, string dialogStartToken = "", Action<Dictionary<string, DialogPopupItemBase>> OnDialogLoadedCompleted = null, Action OnMapPopupEnd = null)
		{
			SpriteData spriteData = UIResourceManager.SpriteData;
			TwoDimensionEngineResourceContext resourceContext = UIResourceManager.ResourceContext;
			ResourceDepot uiresourceDepot = UIResourceManager.UIResourceDepot;
			this._avatar_category = spriteData.SpriteCategories["ui_sg_intro_avatars"];
			this._avatar_category.Load(resourceContext, uiresourceDepot);
			this._images_Category = spriteData.SpriteCategories["ui_sg_intro_maps"];
			this._images_Category.Load(resourceContext, uiresourceDepot);
			this.BelongingScreen = screen;
			this.OnMapPopupEnd = (Action)Delegate.Combine(this.OnMapPopupEnd, OnMapPopupEnd);
			this.dataSource = new DialogPopupVM();
			this.dataSource.ReceiveNewNotification += this.OnReceiveNewNotification;
			this.dataSource.OnDialogLoadedCompleted += OnDialogLoadedCompleted;
			bool flag = this.BelongingScreen is MapScreen;
			if (flag)
			{
				this.dataSource.FastMoveCameraToPosition += (this.BelongingScreen as MapScreen).FastMoveCameraToPosition;
				this.dataSource.ResetCamera += (this.BelongingScreen as MapScreen).ResetCamera;
				this.dataSource.SetCameraView((this.BelongingScreen as MapScreen)._mapCameraView);
				Campaign.Current.SetTimeSpeed(0);
				this.ToggleMapBarInteraction(false);
			}
			this.dataSource.CloseDialogPopup += this.CloseDialogPopup;
			this.dataSource.ForceCloseDialogPopup += this.ForceCloseDialogPopup;
			this.dataSource.InitializeAndStartDialog(dialogFileName, dialogStartToken);
			base.Layer = new GauntletLayer(201, "GauntletLayer", false)
			{
				IsFocusLayer = true
			};
			this.layer = (base.Layer as GauntletLayer);
			this.movie = this.layer.LoadMovie("MapDialogView", this.dataSource);
			this.dialogWidget = ((from childWidget in this.movie.RootWidget.AllChildren
			where childWidget is MapPopupWidget
			select childWidget).ElementAt(0) as MapPopupWidget);
			this.eventImageWidget = ((from childWidget in this.movie.RootWidget.AllChildren
			where childWidget is MapPopupWidget
			select childWidget).ElementAt(1) as MapPopupWidget);
			ScreenManager.AddGlobalLayer(this, true);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000496D8 File Offset: 0x000478D8
		private void OnReceiveNewNotification(DialogPopupItemVM notification)
		{
			bool flag = !string.IsNullOrEmpty(notification.NotificationSoundId);
			if (flag)
			{
				SoundEvent.PlaySound2D(notification.NotificationSoundId);
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00049706 File Offset: 0x00047906
		public void ReshowDialogPopup()
		{
			this.dataSource.BeginClose = false;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00049716 File Offset: 0x00047916
		public void CloseDialogPopup()
		{
			this.dataSource.BeginClose = true;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00049726 File Offset: 0x00047926
		public void ForceCloseDialogPopup()
		{
			this.dataSource.BeginClose = true;
			this.OnFinalize();
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00049740 File Offset: 0x00047940
		public void OnFinalize()
		{
			bool flag = this.dataSource != null;
			if (flag)
			{
				this.dataSource.OnFinalize();
			}
			bool flag2 = this.movie != null;
			if (flag2)
			{
				this.movie.Release();
			}
			bool flag3 = this.layer != null;
			if (flag3)
			{
				base.Layer.InputRestrictions.ResetInputRestrictions();
			}
			bool flag4 = this._avatar_category != null;
			if (flag4)
			{
				this._avatar_category.Unload();
			}
			bool flag5 = this._images_Category != null;
			if (flag5)
			{
				this._images_Category.Unload();
			}
			ScreenManager.RemoveGlobalLayer(this);
			this.layer = null;
			bool flag6 = this.BelongingScreen is MapScreen;
			if (flag6)
			{
				this.ToggleMapBarInteraction(true);
			}
			bool flag7 = this.OnMapPopupEnd != null;
			if (flag7)
			{
				this.OnMapPopupEnd();
			}
			Campaign.Current.GameStarted = true;
			base.Layer.InputRestrictions.ResetInputRestrictions();
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00049844 File Offset: 0x00047A44
		private void ToggleMapBarInteraction(bool enableMapBarInteraction)
		{
			PropertyInfo property = typeof(MapScreen).GetProperty("IsEscapeMenuOpened", BindingFlags.Instance | BindingFlags.Public);
			bool flag = property != null;
			if (flag)
			{
				property.SetValue(this.BelongingScreen, !enableMapBarInteraction);
			}
			PropertyInfo property2 = typeof(MapScreen).GetProperty("IsInCampaignOptions", BindingFlags.Instance | BindingFlags.Public);
			bool flag2 = property2 != null;
			if (flag2)
			{
				property2.SetValue(this.BelongingScreen, !enableMapBarInteraction);
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000498C8 File Offset: 0x00047AC8
		protected override void OnTick(float dt)
		{
			bool flag = this.layer.HitTest();
			if (flag)
			{
				base.Layer.InputRestrictions.SetInputRestrictions(true, 7);
			}
			else
			{
				base.Layer.InputRestrictions.ResetInputRestrictions();
			}
			this.dataSource.Tick(dt);
			bool flag2 = this.dataSource.BeginClose && this.dialogWidget.AlphaFactor < 0.01f && this.eventImageWidget.AlphaFactor < 0.01f;
			if (flag2)
			{
				this.OnFinalize();
			}
			bool readyForNextItem = this.eventImageWidget.ReadyForNextItem;
			if (readyForNextItem)
			{
				this.dataSource.ExecuteNextDialogItem();
			}
			Campaign.Current.GameStarted = false;
		}

		// Token: 0x040002C0 RID: 704
		private DialogPopupVM dataSource;

		// Token: 0x040002C1 RID: 705
		private SpriteCategory _avatar_category;

		// Token: 0x040002C2 RID: 706
		private SpriteCategory _images_Category;

		// Token: 0x040002C3 RID: 707
		private GauntletLayer layer;

		// Token: 0x040002C4 RID: 708
		private IGauntletMovie movie;

		// Token: 0x040002C5 RID: 709
		private MapPopupWidget dialogWidget;

		// Token: 0x040002C6 RID: 710
		private MapPopupWidget eventImageWidget;

		// Token: 0x040002C7 RID: 711
		private Action OnMapPopupEnd;
	}
}
