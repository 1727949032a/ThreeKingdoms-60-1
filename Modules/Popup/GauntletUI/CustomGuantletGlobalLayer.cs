using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace YiGu.ThreeKingdoms.Modules.Popup.GauntletUI
{
	// Token: 0x020000EC RID: 236
	public class CustomGuantletGlobalLayer : GlobalLayer
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00049C66 File Offset: 0x00047E66
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x00049C6D File Offset: 0x00047E6D
		public static CustomGuantletGlobalLayer Current { get; private set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00049C75 File Offset: 0x00047E75
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00049C7D File Offset: 0x00047E7D
		public ScreenBase BelongingScreen { get; private set; }

		// Token: 0x060005DE RID: 1502 RVA: 0x00049C88 File Offset: 0x00047E88
		public CustomGuantletGlobalLayer(ScreenBase screen, string movieName, ViewModel dataSource)
		{
			this.BelongingScreen = screen;
			this.dataSource = dataSource;
			base.Layer = new GauntletLayer(201, "GauntletLayer", false)
			{
				IsFocusLayer = true
			};
			this.layer = (base.Layer as GauntletLayer);
			this.movie = this.layer.LoadMovie(movieName, this.dataSource);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00049CF4 File Offset: 0x00047EF4
		public virtual void Show()
		{
			base.Layer.InputRestrictions.SetInputRestrictions(true, 7);
			ScreenManager.AddGlobalLayer(this, true);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00049D14 File Offset: 0x00047F14
		public virtual void Hide()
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
			ScreenManager.RemoveGlobalLayer(this);
			this.layer = null;
		}

		// Token: 0x040002D0 RID: 720
		private ViewModel dataSource;

		// Token: 0x040002D1 RID: 721
		private GauntletLayer layer;

		// Token: 0x040002D2 RID: 722
		private IGauntletMovie movie;
	}
}
