using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models
{
	// Token: 0x020000B9 RID: 185
	public class HeroSpeciality : IEqualityComparer<HeroSpeciality>
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0003E9A0 File Offset: 0x0003CBA0
		public Hero OwnerHero
		{
			get
			{
				return this.ownerHero;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0003E9B8 File Offset: 0x0003CBB8
		public Speciality Speciality
		{
			get
			{
				return this.speciality;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0003E9D0 File Offset: 0x0003CBD0
		public int MaxLevel
		{
			get
			{
				return this.maxLevel;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0003E9E8 File Offset: 0x0003CBE8
		public int Level
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0003EA00 File Offset: 0x0003CC00
		public float FirstEffectValue
		{
			get
			{
				switch (this.speciality.FirstEffectType)
				{
				case OfficialPositionSpecialityEffectType.Percentage:
				{
					bool flag = this.level <= 0;
					if (flag)
					{
						return 0f;
					}
					return (this.speciality.FirstEffectBaseValue + (float)(this.level - 1) * this.speciality.FirstEffectGrowthValue) / 100f;
				}
				case OfficialPositionSpecialityEffectType.Add:
				{
					bool flag2 = this.level <= 0;
					if (flag2)
					{
						return 0f;
					}
					return this.speciality.FirstEffectBaseValue + (float)(this.level - 1) * this.speciality.FirstEffectGrowthValue;
				}
				case OfficialPositionSpecialityEffectType.Boolean:
				{
					bool flag3 = this.level <= 0;
					if (flag3)
					{
						return 0f;
					}
					return 1f;
				}
				}
				return 0f;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0003EAF0 File Offset: 0x0003CCF0
		public float SecondEffectValue
		{
			get
			{
				switch (this.speciality.SecondEffectType)
				{
				case OfficialPositionSpecialityEffectType.Percentage:
				{
					bool flag = this.level <= 0;
					if (flag)
					{
						return 0f;
					}
					return (this.speciality.SecondEffectBaseValue + (float)(this.level - 1) * this.speciality.SecondEffectGrowthValue) / 100f;
				}
				case OfficialPositionSpecialityEffectType.Add:
				{
					bool flag2 = this.level <= 0;
					if (flag2)
					{
						return 0f;
					}
					return this.speciality.SecondEffectBaseValue + (float)(this.level - 1) * this.speciality.SecondEffectGrowthValue;
				}
				case OfficialPositionSpecialityEffectType.Boolean:
				{
					bool flag3 = this.level <= 0;
					if (flag3)
					{
						return 0f;
					}
					return 1f;
				}
				}
				return 0f;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0003EBE0 File Offset: 0x0003CDE0
		public float ThirdEffectValue
		{
			get
			{
				switch (this.speciality.ThirdEffectType)
				{
				case OfficialPositionSpecialityEffectType.Percentage:
				{
					bool flag = this.level <= 0;
					if (flag)
					{
						return 0f;
					}
					return (this.speciality.ThirdEffectBaseValue + (float)(this.level - 1) * this.speciality.ThirdEffectGrowthValue) / 100f;
				}
				case OfficialPositionSpecialityEffectType.Add:
				{
					bool flag2 = this.level <= 0;
					if (flag2)
					{
						return 0f;
					}
					return this.speciality.ThirdEffectBaseValue + (float)(this.level - 1) * this.speciality.ThirdEffectGrowthValue;
				}
				case OfficialPositionSpecialityEffectType.Boolean:
				{
					bool flag3 = this.level <= 0;
					if (flag3)
					{
						return 0f;
					}
					return 1f;
				}
				}
				return 0f;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0003ECD0 File Offset: 0x0003CED0
		public int Exp
		{
			get
			{
				return this.exp;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0003ECE8 File Offset: 0x0003CEE8
		public int NextLeveExp
		{
			get
			{
				bool flag = this.level >= this.maxLevel;
				int result;
				if (flag)
				{
					result = 0;
				}
				else
				{
					result = TKCampaign.Current.SpecialitySystem.LevelToExpDict[this.level];
				}
				return result;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0003ED2F File Offset: 0x0003CF2F
		public HeroSpeciality(Hero ownerHero, Speciality speciality, int maxLevel, int level = 1, int exp = 0)
		{
			this.ownerHero = ownerHero;
			this.speciality = speciality;
			this.maxLevel = maxLevel;
			this.level = level;
			this.exp = exp;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0003ED60 File Offset: 0x0003CF60
		public HeroSpeciality(HeroSpeciality heroSpeciality)
		{
			this.ownerHero = heroSpeciality.OwnerHero;
			this.speciality = heroSpeciality.Speciality;
			this.maxLevel = heroSpeciality.maxLevel;
			this.level = heroSpeciality.level;
			this.exp = heroSpeciality.exp;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0003EDB4 File Offset: 0x0003CFB4
		public List<string> GetEffectDescriptions()
		{
			List<string> list = new List<string>();
			bool flag = !string.IsNullOrEmpty(this.Speciality.FirstEffectDescription.ToString());
			if (flag)
			{
				string text = this.Speciality.FirstEffectDescription.ToString();
				string text2 = string.Empty;
				bool flag2 = this.Speciality.FirstEffectType == OfficialPositionSpecialityEffectType.Percentage;
				if (flag2)
				{
					text2 = Math.Abs(this.FirstEffectValue * 100f).ToString() + "%";
				}
				else
				{
					bool flag3 = this.Speciality.FirstEffectType == OfficialPositionSpecialityEffectType.Add;
					if (flag3)
					{
						text2 = Math.Abs(this.FirstEffectValue).ToString();
					}
				}
				bool flag4 = !string.IsNullOrEmpty(text2);
				if (flag4)
				{
					text = text.Replace("<>", text2);
				}
				list.Add("效果一：" + text);
			}
			bool flag5 = !string.IsNullOrEmpty(this.Speciality.SecondEffectDescription.ToString());
			if (flag5)
			{
				string text3 = this.Speciality.SecondEffectDescription.ToString();
				string text4 = string.Empty;
				bool flag6 = this.Speciality.SecondEffectType == OfficialPositionSpecialityEffectType.Percentage;
				if (flag6)
				{
					text4 = Math.Abs(this.SecondEffectValue * 100f).ToString() + "%";
				}
				else
				{
					bool flag7 = this.Speciality.SecondEffectType == OfficialPositionSpecialityEffectType.Add;
					if (flag7)
					{
						text4 = Math.Abs(this.SecondEffectValue).ToString();
					}
				}
				bool flag8 = !string.IsNullOrEmpty(text4);
				if (flag8)
				{
					text3 = text3.Replace("<>", text4);
				}
				list.Add("效果二：" + text3);
			}
			bool flag9 = !string.IsNullOrEmpty(this.Speciality.ThirdEffectDescription.ToString());
			if (flag9)
			{
				string text5 = this.Speciality.ThirdEffectDescription.ToString();
				string text6 = string.Empty;
				bool flag10 = this.Speciality.ThirdEffectType == OfficialPositionSpecialityEffectType.Percentage;
				if (flag10)
				{
					text6 = Math.Abs(this.ThirdEffectValue * 100f).ToString() + "%";
				}
				else
				{
					bool flag11 = this.Speciality.ThirdEffectType == OfficialPositionSpecialityEffectType.Add;
					if (flag11)
					{
						text6 = Math.Abs(this.ThirdEffectValue).ToString();
					}
				}
				bool flag12 = !string.IsNullOrEmpty(text6);
				if (flag12)
				{
					text5 = text5.Replace("<>", text6);
				}
				list.Add("效果三：" + text5);
			}
			return list;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0003F050 File Offset: 0x0003D250
		public bool ApplyExp(int gainedExp)
		{
			bool flag = this.level >= this.MaxLevel;
			bool result;
			if (flag)
			{
				this.exp = 0;
				result = false;
			}
			else
			{
				int num = TKCampaign.Current.SpecialitySystem.LevelToExpDict[this.level];
				bool flag2 = this.level + 1 < this.MaxLevel;
				if (flag2)
				{
					num += TKCampaign.Current.SpecialitySystem.LevelToExpDict[this.level + 1];
				}
				bool flag3 = this.level + 2 < this.MaxLevel;
				if (flag3)
				{
					num += TKCampaign.Current.SpecialitySystem.LevelToExpDict[this.level + 2];
				}
				gainedExp = Math.Min(gainedExp, num);
				this.exp += gainedExp;
				bool flag4 = false;
				int num2 = 10;
				while (this.exp >= TKCampaign.Current.SpecialitySystem.LevelToExpDict[this.level] && this.level < this.MaxLevel && num2 > 0)
				{
					this.exp -= TKCampaign.Current.SpecialitySystem.LevelToExpDict[this.level];
					this.level++;
					num2--;
					MBHelper.DisplayMessage(string.Format("{0}的特性【{1}】升阶为{2}級。", this.ownerHero.Name, this.speciality.Name, this.level), new Color?(Colors.Yellow));
					flag4 = true;
				}
				result = flag4;
			}
			return result;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0003F1E8 File Offset: 0x0003D3E8
		public bool Equals(HeroSpeciality x, HeroSpeciality y)
		{
			bool flag = x == null && y == null;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = x == null || y == null;
				result = (!flag2 && x.ownerHero.Id == y.ownerHero.Id && x.speciality.ID == y.speciality.ID);
			}
			return result;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0003F25C File Offset: 0x0003D45C
		public int GetHashCode(HeroSpeciality obj)
		{
			return (obj.ownerHero.Id.ToString() + obj.speciality.ID).GetHashCode();
		}

		// Token: 0x040001B1 RID: 433
		[SaveableField(1)]
		private Hero ownerHero;

		// Token: 0x040001B2 RID: 434
		[SaveableField(2)]
		private Speciality speciality;

		// Token: 0x040001B3 RID: 435
		[SaveableField(3)]
		private int maxLevel;

		// Token: 0x040001B4 RID: 436
		[SaveableField(4)]
		private int level;

		// Token: 0x040001B5 RID: 437
		[SaveableField(5)]
		private int exp;
	}
}
