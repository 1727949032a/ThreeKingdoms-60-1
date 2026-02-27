using System;
using System.Collections.Generic;
using System.Text;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models
{
	// Token: 0x020000BA RID: 186
	public class HeroSpecialityVM : ViewModel
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0003F29C File Offset: 0x0003D49C
		[DataSourceProperty]
		public string NameWithLevel
		{
			get
			{
				return this.heroSpeciality.Speciality.Name.ToString() + " " + OfficialPositionUtilities.NumberToRoman(this.heroSpeciality.Level);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0003F2E0 File Offset: 0x0003D4E0
		[DataSourceProperty]
		public HintViewModel EffectDescription
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				List<string> effectDescriptions = this.heroSpeciality.GetEffectDescriptions();
				foreach (string text in effectDescriptions)
				{
					stringBuilder.AppendLine(text ?? "");
					stringBuilder.AppendLine();
				}
				stringBuilder.AppendLine(string.Format("当前Exp: {0}", this.heroSpeciality.Exp));
				stringBuilder.AppendLine("下一阶共需Exp：" + ((this.heroSpeciality.NextLeveExp <= 0) ? "已是最高等阶" : this.heroSpeciality.NextLeveExp.ToString()));
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(string.Format("最高等阶：{0}", this.heroSpeciality.MaxLevel));
				bool flag = !string.IsNullOrEmpty(this.heroSpeciality.Speciality.Description.ToString());
				if (flag)
				{
					stringBuilder.AppendLine();
					stringBuilder.AppendLine(string.Format("{0}", this.heroSpeciality.Speciality.Description));
				}
				return new HintViewModel(new TextObject(stringBuilder.ToString(), null), null);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0003F440 File Offset: 0x0003D640
		[DataSourceProperty]
		public string SpecialityBackgroundColor
		{
			get
			{
				bool flag = this.heroSpeciality.Level <= 0;
				string result;
				if (flag)
				{
					result = "#373737FF";
				}
				else
				{
					bool flag2 = this.heroSpeciality.Level <= 2;
					if (flag2)
					{
						result = "#FFFF00FF";
					}
					else
					{
						bool flag3 = this.heroSpeciality.Level <= 4;
						if (flag3)
						{
							result = "#00FF00FF";
						}
						else
						{
							bool flag4 = this.heroSpeciality.Level <= 6;
							if (flag4)
							{
								result = "#A600FFFF";
							}
							else
							{
								bool flag5 = this.heroSpeciality.Level <= 8;
								if (flag5)
								{
									result = "#00A2FFFF";
								}
								else
								{
									result = "#FF2020FF";
								}
							}
						}
					}
				}
				return result;
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0003F4EF File Offset: 0x0003D6EF
		public HeroSpecialityVM(HeroSpeciality heroSpeciality)
		{
			this.heroSpeciality = new HeroSpeciality(heroSpeciality);
		}

		// Token: 0x040001B6 RID: 438
		private HeroSpeciality heroSpeciality;
	}
}
