using System;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;

namespace YiGu.ThreeKingdoms.Modules.History
{
	// Token: 0x0200020E RID: 526
	public static class BattleRecordHelper
	{
		// Token: 0x06001182 RID: 4482 RVA: 0x000A8B1C File Offset: 0x000A6D1C
		public static string GetScaledTroopCount(int rawTroopCount)
		{
			int num = rawTroopCount * 50;
			if (!true)
			{
			}
			int num2;
			if (num < 2000)
			{
				if (num >= 100)
				{
					num2 = (int)Math.Round((double)num / 100.0) * 100;
				}
				else
				{
					num2 = (int)Math.Round((double)num / 50.0) * 50;
				}
			}
			else if (num >= 5000)
			{
				num2 = (int)Math.Round((double)num / 1000.0) * 1000;
			}
			else
			{
				num2 = (int)Math.Round((double)num / 500.0) * 500;
			}
			if (!true)
			{
			}
			int number = num2;
			return OfficialPositionUtilities.NumToChinese(number);
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x000A8BC4 File Offset: 0x000A6DC4
		public static string GetScaledHeroKillingCount(int rawTroopCount)
		{
			int num = 0;
			float num2 = MBRandom.RandomFloat * 2f + 3f;
			bool flag = rawTroopCount <= 5;
			if (flag)
			{
				num += (int)((float)rawTroopCount * num2);
			}
			else
			{
				num += (int)(5f * num2);
				rawTroopCount -= 5;
				float num3 = MBRandom.RandomFloat * 2f + 2f;
				bool flag2 = rawTroopCount <= 10;
				if (flag2)
				{
					num += (int)((float)rawTroopCount * num3);
				}
				else
				{
					num += (int)(10f * num3);
					rawTroopCount -= 10;
					float num4 = MBRandom.RandomFloat * 1f + 1.5f;
					num += (int)((float)rawTroopCount * num3);
				}
			}
			return OfficialPositionUtilities.NumToChinese(num);
		}
	}
}
