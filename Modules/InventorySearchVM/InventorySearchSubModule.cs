using System;
using System.Reflection;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.ScreenSystem;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.InventorySearchVM
{
	// Token: 0x02000206 RID: 518
	public class InventorySearchSubModule : ModuleBase
	{
		// Token: 0x06001101 RID: 4353 RVA: 0x000A3418 File Offset: 0x000A1618
		public override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			bool flag = !(game.GameType is Campaign);
			bool flag2 = !flag;
			if (flag2)
			{
				CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
				this._searchEnabler = new SearchEnablerBehavior();
				campaignGameStarter.AddBehavior(this._searchEnabler);
			}
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x000A3464 File Offset: 0x000A1664
		public override void OnApplicationTick(float dt)
		{
			GauntletInventoryScreen gauntletInventoryScreen = ScreenManager.TopScreen as GauntletInventoryScreen;
			bool flag = gauntletInventoryScreen != null;
			bool flag2 = flag;
			if (flag2)
			{
				SPInventoryVM spinventoryVM = (SPInventoryVM)this._field.GetValue(gauntletInventoryScreen);
				bool flag3 = this._lastScreen != gauntletInventoryScreen;
				bool flag4 = flag3;
				if (flag4)
				{
					bool flag5 = spinventoryVM.IsSearchAvailable != this._searchEnabler.IsSearchAvailable;
					bool flag6 = flag5;
					if (flag6)
					{
						spinventoryVM.IsSearchAvailable = this._searchEnabler.IsSearchAvailable;
						this._field.SetValue(gauntletInventoryScreen, spinventoryVM);
					}
					this._lastScreen = gauntletInventoryScreen;
				}
				else
				{
					bool flag7 = spinventoryVM.IsSearchAvailable != this._searchEnabler.IsSearchAvailable;
					bool flag8 = flag7;
					if (flag8)
					{
						this._searchEnabler.IsSearchAvailable = spinventoryVM.IsSearchAvailable;
						this._lastScreen = null;
					}
				}
			}
		}

		// Token: 0x04000795 RID: 1941
		private SearchEnablerBehavior _searchEnabler;

		// Token: 0x04000796 RID: 1942
		private readonly FieldInfo _field = typeof(GauntletInventoryScreen).GetField("_dataSource", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000797 RID: 1943
		private GauntletInventoryScreen _lastScreen;
	}
}
