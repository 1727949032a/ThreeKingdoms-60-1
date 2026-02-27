using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000059 RID: 89
	public class TKAlleyModel : DefaultAlleyModel
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0001AE78 File Offset: 0x00019078
		private CharacterObject _thug
		{
			get
			{
				return MBObjectManager.Instance.GetObject<CharacterObject>("sg_liumang_01");
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0001AE9C File Offset: 0x0001909C
		private CharacterObject _expertThug
		{
			get
			{
				return MBObjectManager.Instance.GetObject<CharacterObject>("sg_liumang_02");
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0001AEC0 File Offset: 0x000190C0
		private CharacterObject _masterThug
		{
			get
			{
				return MBObjectManager.Instance.GetObject<CharacterObject>("sg_liumang_03");
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0001AEE4 File Offset: 0x000190E4
		public override TroopRoster GetTroopsOfAIOwnedAlley(Alley alley)
		{
			return this.GetTroopsOfAlleyInternal(alley);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0001AF00 File Offset: 0x00019100
		private TroopRoster GetTroopsOfAlleyInternal(Alley alley)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			Hero owner = alley.Owner;
			bool flag = owner.Power <= 100f;
			if (flag)
			{
				bool flag2 = (float)owner.RandomValue > 0.5f;
				if (flag2)
				{
					troopRoster.AddToCounts(this._thug, 3, false, 0, 0, true, -1);
				}
				else
				{
					troopRoster.AddToCounts(this._thug, 2, false, 0, 0, true, -1);
					troopRoster.AddToCounts(this._masterThug, 1, false, 0, 0, true, -1);
				}
			}
			else
			{
				bool flag3 = owner.Power <= 200f;
				if (flag3)
				{
					bool flag4 = (float)owner.RandomValue > 0.5f;
					if (flag4)
					{
						troopRoster.AddToCounts(this._thug, 2, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._expertThug, 1, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._masterThug, 2, false, 0, 0, true, -1);
					}
					else
					{
						troopRoster.AddToCounts(this._thug, 1, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._expertThug, 2, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._masterThug, 2, false, 0, 0, true, -1);
					}
				}
				else
				{
					bool flag5 = owner.Power <= 300f;
					if (flag5)
					{
						bool flag6 = (float)owner.RandomValue > 0.5f;
						if (flag6)
						{
							troopRoster.AddToCounts(this._thug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 2, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 2, false, 0, 0, true, -1);
						}
						else
						{
							troopRoster.AddToCounts(this._thug, 1, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 3, false, 0, 0, true, -1);
						}
					}
					else
					{
						bool flag7 = (float)owner.RandomValue > 0.5f;
						if (flag7)
						{
							troopRoster.AddToCounts(this._thug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 3, false, 0, 0, true, -1);
						}
						else
						{
							troopRoster.AddToCounts(this._thug, 1, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 4, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 4, false, 0, 0, true, -1);
						}
					}
				}
			}
			return troopRoster;
		}
	}
}
