using System;
using System.Reflection;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000061 RID: 97
	public static class KingdomPropertyHelper
	{
		// Token: 0x06000226 RID: 550 RVA: 0x0001F44C File Offset: 0x0001D64C
		public static void SetMercenaryWallet(this Kingdom kingdom, int newValue)
		{
			bool flag = kingdom == null || KingdomPropertyHelper.KingdomMercenaryWalletField == null;
			if (!flag)
			{
				KingdomPropertyHelper.KingdomMercenaryWalletField.SetValue(kingdom, newValue);
			}
		}

		// Token: 0x04000112 RID: 274
		private static readonly FieldInfo KingdomMercenaryWalletField = typeof(Kingdom).GetField("<MercenaryWallet>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
