using System;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.History.Models
{
	// Token: 0x02000213 RID: 531
	public class HeroBiographyItemVM : ViewModel
	{
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x000A8E70 File Offset: 0x000A7070
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x000A8E88 File Offset: 0x000A7088
		[DataSourceProperty]
		public string BiographyText
		{
			get
			{
				return this._biographyText;
			}
			set
			{
				bool flag = value != this._biographyText;
				if (flag)
				{
					this._biographyText = value;
					base.OnPropertyChangedWithValue<string>(value, "BiographyText");
				}
			}
		}

		// Token: 0x040007D1 RID: 2001
		private string _biographyText;
	}
}
