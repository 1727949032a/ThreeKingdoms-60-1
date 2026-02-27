using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models
{
	// Token: 0x020000BB RID: 187
	public class Speciality : IEqualityComparer<Speciality>
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x0003F508 File Offset: 0x0003D708
		public float FirstEffectValue(int level)
		{
			switch (this.FirstEffectType)
			{
			case OfficialPositionSpecialityEffectType.Percentage:
			{
				bool flag = level <= 0;
				if (flag)
				{
					return 0f;
				}
				return (this.FirstEffectBaseValue + (float)(level - 1) * this.FirstEffectGrowthValue) / 100f;
			}
			case OfficialPositionSpecialityEffectType.Add:
			{
				bool flag2 = level <= 0;
				if (flag2)
				{
					return 0f;
				}
				return this.FirstEffectBaseValue + (float)(level - 1) * this.FirstEffectGrowthValue;
			}
			case OfficialPositionSpecialityEffectType.Boolean:
			{
				bool flag3 = level <= 0;
				if (flag3)
				{
					return 0f;
				}
				return 1f;
			}
			}
			return 0f;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0003F5C0 File Offset: 0x0003D7C0
		public float SecondEffectValue(int level)
		{
			switch (this.SecondEffectType)
			{
			case OfficialPositionSpecialityEffectType.Percentage:
			{
				bool flag = level <= 0;
				if (flag)
				{
					return 0f;
				}
				return (this.SecondEffectBaseValue + (float)(level - 1) * this.SecondEffectGrowthValue) / 100f;
			}
			case OfficialPositionSpecialityEffectType.Add:
			{
				bool flag2 = level <= 0;
				if (flag2)
				{
					return 0f;
				}
				return this.SecondEffectBaseValue + (float)(level - 1) * this.SecondEffectGrowthValue;
			}
			case OfficialPositionSpecialityEffectType.Boolean:
			{
				bool flag3 = level <= 0;
				if (flag3)
				{
					return 0f;
				}
				return 1f;
			}
			}
			return 0f;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0003F678 File Offset: 0x0003D878
		public float ThirdEffectValue(int level)
		{
			switch (this.ThirdEffectType)
			{
			case OfficialPositionSpecialityEffectType.Percentage:
			{
				bool flag = level <= 0;
				if (flag)
				{
					return 0f;
				}
				return (this.ThirdEffectBaseValue + (float)(level - 1) * this.ThirdEffectGrowthValue) / 100f;
			}
			case OfficialPositionSpecialityEffectType.Add:
			{
				bool flag2 = level <= 0;
				if (flag2)
				{
					return 0f;
				}
				return this.ThirdEffectBaseValue + (float)(level - 1) * this.ThirdEffectGrowthValue;
			}
			case OfficialPositionSpecialityEffectType.Boolean:
			{
				bool flag3 = level <= 0;
				if (flag3)
				{
					return 0f;
				}
				return 1f;
			}
			}
			return 0f;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0003F730 File Offset: 0x0003D930
		public bool Equals(Speciality x, Speciality y)
		{
			return x.ID == y.ID;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0003F754 File Offset: 0x0003D954
		public int GetHashCode(Speciality obj)
		{
			return obj.ID.GetHashCode();
		}

		// Token: 0x040001B7 RID: 439
		[SaveableField(1)]
		public string ID;

		// Token: 0x040001B8 RID: 440
		[SaveableField(2)]
		public TextObject Name;

		// Token: 0x040001B9 RID: 441
		[SaveableField(3)]
		public SpecialityClass Class;

		// Token: 0x040001BA RID: 442
		[SaveableField(4)]
		public List<FormationClass> FormationClasses;

		// Token: 0x040001BB RID: 443
		[SaveableField(5)]
		public EffectRange EffectRange;

		// Token: 0x040001BC RID: 444
		[SaveableField(6)]
		public BattleSideEnum SimulationSide;

		// Token: 0x040001BD RID: 445
		[SaveableField(7)]
		public TextObject Description;

		// Token: 0x040001BE RID: 446
		[SaveableField(8)]
		public OfficialPositionSpecialityEffectType FirstEffectType;

		// Token: 0x040001BF RID: 447
		[SaveableField(9)]
		public float FirstEffectBaseValue;

		// Token: 0x040001C0 RID: 448
		[SaveableField(10)]
		public float FirstEffectGrowthValue;

		// Token: 0x040001C1 RID: 449
		[SaveableField(11)]
		public TextObject FirstEffectDescription;

		// Token: 0x040001C2 RID: 450
		[SaveableField(12)]
		public OfficialPositionSpecialityEffectType SecondEffectType;

		// Token: 0x040001C3 RID: 451
		[SaveableField(13)]
		public float SecondEffectBaseValue;

		// Token: 0x040001C4 RID: 452
		[SaveableField(14)]
		public float SecondEffectGrowthValue;

		// Token: 0x040001C5 RID: 453
		[SaveableField(15)]
		public TextObject SecondEffectDescription;

		// Token: 0x040001C6 RID: 454
		[SaveableField(16)]
		public OfficialPositionSpecialityEffectType ThirdEffectType;

		// Token: 0x040001C7 RID: 455
		[SaveableField(17)]
		public float ThirdEffectBaseValue;

		// Token: 0x040001C8 RID: 456
		[SaveableField(18)]
		public float ThirdEffectGrowthValue;

		// Token: 0x040001C9 RID: 457
		[SaveableField(19)]
		public TextObject ThirdEffectDescription;

		// Token: 0x040001CA RID: 458
		[SaveableField(20)]
		public string EliteTroop;

		// Token: 0x040001CB RID: 459
		[SaveableField(21)]
		public bool ShouldBeAutoAssigned;

		// Token: 0x040001CC RID: 460
		public List<TraitObject> RelatedTraits;
	}
}
