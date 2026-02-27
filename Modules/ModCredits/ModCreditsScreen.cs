using System;
using System.Collections.Generic;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade.ViewModelCollection.Credits;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace YiGu.ThreeKingdoms.Modules.ModCredits
{
	// Token: 0x020001CB RID: 459
	public class ModCreditsScreen : ScreenBase
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x0008A28C File Offset: 0x0008848C
		protected override void OnInitialize()
		{
			base.OnInitialize();
			this._creditsCategory = UIResourceManager.SpriteData.SpriteCategories["ui_credits"];
			this._creditsCategory.Load(UIResourceManager.ResourceContext, UIResourceManager.UIResourceDepot);
			this._dataSource = new CreditsVM();
			this._dataSource.FillFromFile(ModuleHelper.GetModuleFullPath("YiGuThreeKingdoms") + "ModuleData/Credits.xml");
			this._layer = new GauntletLayer(100, "GauntletLayer", false);
			IGauntletMovie gauntletMovie = this._layer.LoadMovie("CreditsScreen", this._dataSource);
			this.ReplaceLogo(gauntletMovie.RootWidget);
			this._layer.IsFocusLayer = true;
			base.AddLayer(this._layer);
			ScreenManager.TrySetFocus(this._layer);
			this._layer.InputRestrictions.SetInputRestrictions(true, 7);
			this._layer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0008A388 File Offset: 0x00088588
		private void ReplaceLogo(Widget widget)
		{
			bool flag = widget == null;
			if (!flag)
			{
				List<Widget> children = widget.Children;
				bool flag2 = children != null && children.Count > 0;
				if (flag2)
				{
					foreach (Widget widget2 in widget.Children)
					{
						this.ReplaceLogo(widget2);
					}
				}
				Sprite sprite = widget.Sprite;
				bool flag3 = ((sprite != null) ? sprite.Name : null) == "credits_logo";
				if (flag3)
				{
					widget.Sprite = UIResourceManager.SpriteData.SpriteNames["credits_logo_mod"];
				}
			}
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0008A448 File Offset: 0x00088648
		protected override void OnFinalize()
		{
			base.OnFinalize();
			this._creditsCategory.Unload();
			this._dataSource.OnFinalize();
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0008A46C File Offset: 0x0008866C
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			bool flag = this._layer.Input.IsHotKeyPressed("Exit");
			if (flag)
			{
				ScreenManager.PopScreen();
			}
		}

		// Token: 0x040006B7 RID: 1719
		private CreditsVM _dataSource;

		// Token: 0x040006B8 RID: 1720
		private GauntletLayer _layer;

		// Token: 0x040006B9 RID: 1721
		private SpriteCategory _creditsCategory;
	}
}
