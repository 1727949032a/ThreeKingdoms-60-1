using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.SystemComponet
{
	// Token: 0x02000088 RID: 136
	public class PoliticalZoningComponent : SettlementComponent
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x00029DD1 File Offset: 0x00027FD1
		protected override void OnInventoryUpdated(ItemRosterElement item, int count)
		{
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00029DD4 File Offset: 0x00027FD4
		public string CountyTag
		{
			get
			{
				return this._countyTag;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00029DDC File Offset: 0x00027FDC
		public string ProvinceCulture
		{
			get
			{
				return this._provinceCulture;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00029DE4 File Offset: 0x00027FE4
		public string SettlementType
		{
			get
			{
				return this._settlementType;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00029DEC File Offset: 0x00027FEC
		public string BaseName
		{
			get
			{
				return this._baseName;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00029DF4 File Offset: 0x00027FF4
		public string CountryName
		{
			get
			{
				return this._countryName;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00029DFC File Offset: 0x00027FFC
		public bool IsValid
		{
			get
			{
				return this._countyTag != "unknown" && this._countyTag != "invalid";
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00029E23 File Offset: 0x00028023
		public PoliticalZoningComponent(Settlement settlement)
		{
			this.ParseSettlementId(settlement.StringId);
			this.ParseSettlementName(settlement.Name.ToString());
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00029E4C File Offset: 0x0002804C
		private void ParseSettlementName(string settlementName)
		{
			try
			{
				string[] array = settlementName.Split(new char[]
				{
					'-'
				});
				this._countryName = array[0];
			}
			catch (Exception ex)
			{
				Debug.Print("Error parsing settlement name " + settlementName + ": " + ex.Message, 0, 12, 17592186044416UL);
				this.SetInvalidsValues();
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00029EC0 File Offset: 0x000280C0
		private void ParseSettlementId(string settlementId)
		{
			try
			{
				string[] array = settlementId.Split(new char[]
				{
					'_'
				});
				bool flag = array.Length < 4;
				if (flag)
				{
					this.SetInvalidValues();
				}
				else
				{
					this._settlementType = array[0];
					this._provinceCulture = array[1];
					this._countyTag = array[2];
					this._baseName = array[3];
					bool flag2 = array.Length > 4;
					if (flag2)
					{
						for (int i = 4; i < array.Length; i++)
						{
							this._baseName = this._baseName + "_" + array[i];
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Print("Error parsing settlement ID " + settlementId + ": " + ex.Message, 0, 12, 17592186044416UL);
				this.SetInvalidValues();
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00029FA0 File Offset: 0x000281A0
		private void SetInvalidValues()
		{
			this._settlementType = "invalid";
			this._provinceCulture = "invalid";
			this._countyTag = "invalid";
			this._baseName = "invalid";
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00029FCF File Offset: 0x000281CF
		private void SetInvalidsValues()
		{
			this._countryName = "invalid";
		}

		// Token: 0x0400014E RID: 334
		private string _countyTag;

		// Token: 0x0400014F RID: 335
		private string _provinceCulture;

		// Token: 0x04000150 RID: 336
		private string _settlementType;

		// Token: 0x04000151 RID: 337
		private string _baseName;

		// Token: 0x04000152 RID: 338
		private string _countryName;
	}
}
