using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Views
{
	// Token: 0x02000245 RID: 581
	[DefaultView]
	public class BattleDuelView : MissionView
	{
		// Token: 0x060012B6 RID: 4790 RVA: 0x000B2CD2 File Offset: 0x000B0ED2
		public override void AfterStart()
		{
			base.AfterStart();
			this._behavior = base.Mission.GetMissionBehavior<BattleDuelMissionLogic>();
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000B2CF0 File Offset: 0x000B0EF0
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._dataSource = new BattleDuelVM(new Action(this.ConfirmDuel), new Action(this.CancelDuel));
			this._dataSource.SetConfirmInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
			this._dataSource.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
			this._gauntletLayer = new GauntletLayer(100, "GauntletLayer", false);
			this._gauntletLayer.LoadMovie("BattleDuel", this._dataSource);
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
			base.MissionScreen.AddLayer(this._gauntletLayer);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x000B2DBF File Offset: 0x000B0FBF
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			base.MissionScreen.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer = null;
			this._dataSource.OnFinalize();
			this._dataSource = null;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000B2DF8 File Offset: 0x000B0FF8
		public void ShowUI()
		{
			UISoundsHelper.PlayUISound("event:/ui/default");
			MBCommon.PauseGameEngine();
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, 7);
			this._gauntletLayer.IsFocusLayer = true;
			ScreenManager.TrySetFocus(this._gauntletLayer);
			this._dataSource.IsEnabled = true;
			this._dataSource.SetCharacter(false, base.Mission.PlayerTeam.Leader);
			this._dataSource.SetCharacter(true, base.Mission.PlayerEnemyTeam.Leader);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x000B2E8C File Offset: 0x000B108C
		public void HideUI()
		{
			UISoundsHelper.PlayUISound("event:/ui/default");
			MBCommon.UnPauseGameEngine();
			this._gauntletLayer.InputRestrictions.ResetInputRestrictions();
			this._gauntletLayer.IsFocusLayer = false;
			ScreenManager.TryLoseFocus(this._gauntletLayer);
			this._dataSource.IsEnabled = false;
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x000B2EE2 File Offset: 0x000B10E2
		public void ConfirmDuel()
		{
			BattleDuelMissionLogic behavior = this._behavior;
			if (behavior != null)
			{
				behavior.RequestDuel(this._dataSource.AgentSelf, this._dataSource.AgentEnemy);
			}
			this.HideUI();
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x000B2F14 File Offset: 0x000B1114
		public void CancelDuel()
		{
			this.HideUI();
		}

		// Token: 0x04000892 RID: 2194
		private BattleDuelVM _dataSource;

		// Token: 0x04000893 RID: 2195
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000894 RID: 2196
		private BattleDuelMissionLogic _behavior;
	}
}
