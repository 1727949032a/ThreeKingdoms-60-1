using System;
using Serilog;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000065 RID: 101
	public class TKMapDistanceModel : DefaultMapDistanceModel
	{
		// Token: 0x06000231 RID: 561 RVA: 0x0001F928 File Offset: 0x0001DB28
		public override float GetDistance(MobileParty fromParty, Settlement toSettlement)
		{
			float num = 1f;
			float result;
			try
			{
				num = base.GetDistance(fromParty, toSettlement);
				result = num;
			}
			catch (Exception ex)
			{
				string text = string.Format("Error when calculating distance between MobileParty={0}, Position={1}, Settlement={2}. ", fromParty.Name, fromParty.Position2D, toSettlement.Name);
				ILogger instance = TKLog.Instance;
				string str = text;
				Exception ex2 = ex;
				instance.Error(str + ((ex2 != null) ? ex2.ToString() : null));
				result = num;
			}
			return result;
		}
	}
}
