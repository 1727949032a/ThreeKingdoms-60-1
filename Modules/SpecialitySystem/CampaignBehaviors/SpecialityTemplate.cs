using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000CA RID: 202
	internal struct SpecialityTemplate
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x000435E4 File Offset: 0x000417E4
		public SpecialityTemplate(string cultureStringId, string kingdomStringId, int maxSpecialitiesCount)
		{
			this.CultureStringId = cultureStringId;
			this.KingdomStringId = kingdomStringId;
			this.MaxSpecialitiesCount = maxSpecialitiesCount;
			this.remainingSpecialitiesCount = this.MaxSpecialitiesCount;
			this.specialityDistributes = new HashSet<SpecialityWeight>();
			this.specialityDistributesConsuming = new HashSet<SpecialityWeight>(this.specialityDistributes);
			this.allSpecialities = TKCampaign.Current.SpecialitySystem.GetAllSpecialitiesReadOnly();
			this.allSpecialitiesConsuming = new HashSet<Speciality>(this.allSpecialities);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00043658 File Offset: 0x00041858
		public SpecialityTemplate(string cultureStringId, string kingdomStringId, int maxSpecialitiesCount, HashSet<SpecialityWeight> specialityTemplates)
		{
			this.CultureStringId = cultureStringId;
			this.KingdomStringId = kingdomStringId;
			this.MaxSpecialitiesCount = maxSpecialitiesCount;
			this.remainingSpecialitiesCount = this.MaxSpecialitiesCount;
			this.specialityDistributes = ((specialityTemplates == null) ? new HashSet<SpecialityWeight>() : new HashSet<SpecialityWeight>(specialityTemplates));
			this.specialityDistributesConsuming = new HashSet<SpecialityWeight>(this.specialityDistributes);
			this.allSpecialities = TKCampaign.Current.SpecialitySystem.GetAllSpecialitiesReadOnly();
			this.allSpecialitiesConsuming = new HashSet<Speciality>(this.allSpecialities);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000436D8 File Offset: 0x000418D8
		public SpecialityTemplate(SpecialityTemplate specialityTemplate)
		{
			this.CultureStringId = specialityTemplate.CultureStringId;
			this.KingdomStringId = specialityTemplate.KingdomStringId;
			this.MaxSpecialitiesCount = specialityTemplate.MaxSpecialitiesCount;
			this.remainingSpecialitiesCount = this.MaxSpecialitiesCount;
			this.specialityDistributes = ((specialityTemplate.specialityDistributes == null) ? new HashSet<SpecialityWeight>() : new HashSet<SpecialityWeight>(specialityTemplate.specialityDistributes));
			this.specialityDistributesConsuming = new HashSet<SpecialityWeight>(this.specialityDistributes);
			this.allSpecialities = TKCampaign.Current.SpecialitySystem.GetAllSpecialitiesReadOnly();
			this.allSpecialitiesConsuming = new HashSet<Speciality>(this.allSpecialities);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00043770 File Offset: 0x00041970
		public bool IsValid()
		{
			return this.MaxSpecialitiesCount > 0 && this.specialityDistributes.Count > 0 && this.allSpecialities.Count > 0;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000437AA File Offset: 0x000419AA
		public void AddSpecialityTemplate(SpecialityWeight specialityTemplate)
		{
			this.specialityDistributes.Add(specialityTemplate);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000437BC File Offset: 0x000419BC
		public void ResetTemplateData(Hero hero = null)
		{
			this.remainingSpecialitiesCount = this.MaxSpecialitiesCount;
			this.specialityDistributesConsuming = new HashSet<SpecialityWeight>(this.specialityDistributes);
			this.allSpecialitiesConsuming = new HashSet<Speciality>(this.allSpecialities);
			bool flag = hero != null;
			if (flag)
			{
				foreach (HeroSpeciality heroSpeciality in hero.SpecialitiesReadOnly())
				{
					this.allSpecialitiesConsuming.Remove(heroSpeciality.Speciality);
				}
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00043858 File Offset: 0x00041A58
		public string PickUpSpeciality()
		{
			bool flag = this.remainingSpecialitiesCount <= 0;
			string empty;
			if (flag)
			{
				empty = string.Empty;
			}
			else
			{
				bool flag2 = this.allSpecialitiesConsuming.Count == 0;
				if (flag2)
				{
					empty = string.Empty;
				}
				else
				{
					bool flag3 = this.specialityDistributesConsuming.Count == 0;
					if (flag3)
					{
						empty = string.Empty;
					}
					else
					{
						while (this.allSpecialitiesConsuming.Count > 0 && this.specialityDistributesConsuming.Count > 0)
						{
							SpecialityTemplate.<>c__DisplayClass14_0 CS$<>8__locals1 = new SpecialityTemplate.<>c__DisplayClass14_0();
							CS$<>8__locals1.totalWeight = 0;
							CS$<>8__locals1.specialityWeightsArray = this.specialityDistributesConsuming.ToList<SpecialityWeight>();
							CS$<>8__locals1.specialityWeightsArray.ForEach(delegate(SpecialityWeight sw)
							{
								CS$<>8__locals1.totalWeight += sw.Weight;
							});
							int num = MBRandom.RandomInt(1, CS$<>8__locals1.totalWeight + 1);
							TKLog.Speciality.Debug(string.Format("TotalWeight={0}, RandomWeight={1}", CS$<>8__locals1.totalWeight, num));
							int i = 0;
							while (i < CS$<>8__locals1.specialityWeightsArray.Count)
							{
								num -= CS$<>8__locals1.specialityWeightsArray[i].Weight;
								bool flag4 = num <= 0;
								if (flag4)
								{
									Speciality speciality = (from s in this.allSpecialitiesConsuming
									where s.Class == CS$<>8__locals1.specialityWeightsArray[i].Class && s.ShouldBeAutoAssigned
									select s).FirstOrDefault<Speciality>();
									bool flag5 = speciality == null;
									if (flag5)
									{
										CS$<>8__locals1.specialityWeightsArray.RemoveAt(i);
										break;
									}
									this.allSpecialitiesConsuming.Remove(speciality);
									this.remainingSpecialitiesCount--;
									return speciality.ID;
								}
								else
								{
									int j = i;
									i = j + 1;
								}
							}
						}
						empty = string.Empty;
					}
				}
			}
			return empty;
		}

		// Token: 0x04000229 RID: 553
		public readonly string CultureStringId;

		// Token: 0x0400022A RID: 554
		public readonly string KingdomStringId;

		// Token: 0x0400022B RID: 555
		public readonly int MaxSpecialitiesCount;

		// Token: 0x0400022C RID: 556
		private int remainingSpecialitiesCount;

		// Token: 0x0400022D RID: 557
		private readonly HashSet<SpecialityWeight> specialityDistributes;

		// Token: 0x0400022E RID: 558
		private HashSet<SpecialityWeight> specialityDistributesConsuming;

		// Token: 0x0400022F RID: 559
		private readonly HashSet<Speciality> allSpecialities;

		// Token: 0x04000230 RID: 560
		private HashSet<Speciality> allSpecialitiesConsuming;
	}
}
