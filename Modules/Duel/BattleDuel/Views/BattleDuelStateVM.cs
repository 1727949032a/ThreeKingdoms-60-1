using System;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Views
{
	// Token: 0x02000244 RID: 580
	public class BattleDuelStateVM : ViewModel
	{
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x000B2BAA File Offset: 0x000B0DAA
		// (set) Token: 0x060012AE RID: 4782 RVA: 0x000B2BB4 File Offset: 0x000B0DB4
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				bool flag = this._isEnabled != value;
				if (flag)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060012AF RID: 4783 RVA: 0x000B2BE8 File Offset: 0x000B0DE8
		// (set) Token: 0x060012B0 RID: 4784 RVA: 0x000B2BF0 File Offset: 0x000B0DF0
		[DataSourceProperty]
		public string RemainingTime
		{
			get
			{
				return this._remainingTime;
			}
			set
			{
				bool flag = this._remainingTime != value;
				if (flag)
				{
					this._remainingTime = value;
					base.OnPropertyChangedWithValue<string>(value, "RemainingTime");
				}
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x000B2C24 File Offset: 0x000B0E24
		// (set) Token: 0x060012B2 RID: 4786 RVA: 0x000B2C2C File Offset: 0x000B0E2C
		[DataSourceProperty]
		public string ScoreSelf
		{
			get
			{
				return this._scoreSelf;
			}
			set
			{
				bool flag = this._scoreSelf != value;
				if (flag)
				{
					this._scoreSelf = value;
					base.OnPropertyChangedWithValue<string>(value, "ScoreSelf");
				}
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x000B2C60 File Offset: 0x000B0E60
		// (set) Token: 0x060012B4 RID: 4788 RVA: 0x000B2C68 File Offset: 0x000B0E68
		[DataSourceProperty]
		public string ScoreEnemy
		{
			get
			{
				return this._scoreEnemy;
			}
			set
			{
				bool flag = this._scoreEnemy != value;
				if (flag)
				{
					this._scoreEnemy = value;
					base.OnPropertyChangedWithValue<string>(value, "ScoreEnemy");
				}
			}
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x000B2C9C File Offset: 0x000B0E9C
		public BattleDuelStateVM()
		{
			this.IsEnabled = false;
			this.RemainingTime = "剩余时间0秒";
			this.ScoreSelf = "我方伤害：0";
			this.ScoreEnemy = "敌方伤害：0";
		}

		// Token: 0x0400088E RID: 2190
		private bool _isEnabled;

		// Token: 0x0400088F RID: 2191
		private string _remainingTime;

		// Token: 0x04000890 RID: 2192
		private string _scoreSelf;

		// Token: 0x04000891 RID: 2193
		private string _scoreEnemy;
	}
}
