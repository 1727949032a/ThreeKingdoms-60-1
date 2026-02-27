using System;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection
{
	// Token: 0x0200012B RID: 299
	public class OfficialPositionPanelIconStringItemWithHintVM : StringItemWithHintVM
	{
		// Token: 0x060006FF RID: 1791 RVA: 0x0004FB7E File Offset: 0x0004DD7E
		public OfficialPositionPanelIconStringItemWithHintVM(string text, TextObject hint) : base(text, hint)
		{
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x0004FB8C File Offset: 0x0004DD8C
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x0004FBA4 File Offset: 0x0004DDA4
		[DataSourceProperty]
		public int PositionYOffset
		{
			get
			{
				return this._positionYOffset;
			}
			set
			{
				bool flag = value != this._positionYOffset;
				if (flag)
				{
					this._positionYOffset = value;
					base.OnPropertyChangedWithValue(value, "PositionYOffset");
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0004FBD8 File Offset: 0x0004DDD8
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x0004FBF0 File Offset: 0x0004DDF0
		[DataSourceProperty]
		public string BrushName
		{
			get
			{
				return this._brushName;
			}
			set
			{
				bool flag = value != this._brushName;
				if (flag)
				{
					this._brushName = value;
					base.OnPropertyChangedWithValue<string>(value, "BrushName");
				}
			}
		}

		// Token: 0x0400032C RID: 812
		private int _positionYOffset;

		// Token: 0x0400032D RID: 813
		private string _brushName;
	}
}
