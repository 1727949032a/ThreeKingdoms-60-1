using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000068 RID: 104
	public class TKNotableSpawnModel : DefaultNotableSpawnModel
	{
		// Token: 0x06000239 RID: 569 RVA: 0x00020194 File Offset: 0x0001E394
		public override int GetTargetNotableCountForSettlement(Settlement settlement, Occupation occupation)
		{
			int result = 0;
			bool isTown = settlement.IsTown;
			if (isTown)
			{
				bool flag = occupation == 18;
				if (flag)
				{
					result = 4;
				}
				else
				{
					bool flag2 = occupation == 21;
					if (flag2)
					{
						result = 4;
					}
					else
					{
						bool flag3 = occupation == 17;
						if (flag3)
						{
							result = 2;
						}
						else
						{
							result = 2;
						}
					}
				}
			}
			else
			{
				bool isVillage = settlement.IsVillage;
				if (isVillage)
				{
					bool flag4 = occupation == 20;
					if (flag4)
					{
						result = 3;
					}
					else
					{
						bool flag5 = occupation == 22;
						if (flag5)
						{
							result = 5;
						}
					}
				}
			}
			return result;
		}
	}
}
