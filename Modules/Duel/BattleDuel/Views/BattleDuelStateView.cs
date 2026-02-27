using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Mission;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Views
{
	// Token: 0x02000243 RID: 579
	[DefaultView]
	public class BattleDuelStateView : MissionView
	{
		// Token: 0x060012A2 RID: 4770 RVA: 0x000B2969 File Offset: 0x000B0B69
		public override void AfterStart()
		{
			base.AfterStart();
			this._escapeView = base.Mission.GetMissionBehavior<MissionGauntletEscapeMenuBase>();
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x000B2984 File Offset: 0x000B0B84
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._dataSource = new BattleDuelStateVM();
			this._gauntletLayer = new GauntletLayer(100, "GauntletLayer", false);
			this._gauntletLayer.LoadMovie("BattleDuelState", this._dataSource);
			base.MissionScreen.AddLayer(this._gauntletLayer);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x000B29E0 File Offset: 0x000B0BE0
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			base.MissionScreen.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer = null;
			this._dataSource.OnFinalize();
			this._dataSource = null;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x000B2A16 File Offset: 0x000B0C16
		public void ShowUI()
		{
			this._isShow = true;
			this._dataSource.IsEnabled = true;
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000B2A2D File Offset: 0x000B0C2D
		public void HideUI()
		{
			this._isShow = false;
			this._dataSource.IsEnabled = false;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000B2A44 File Offset: 0x000B0C44
		public void SetRemainingTime(int second)
		{
			this._dataSource.RemainingTime = string.Format("剩余时间{0}秒", second);
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x000B2A64 File Offset: 0x000B0C64
		public void SetScore(bool playerSide, int score)
		{
			if (playerSide)
			{
				this._dataSource.ScoreSelf = string.Format("我方分数: {0}", score);
			}
			else
			{
				this._dataSource.ScoreEnemy = string.Format("敌方分数: {0}", score);
			}
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000B2AB8 File Offset: 0x000B0CB8
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			bool flag = this._escapeView != null;
			if (flag)
			{
				bool flag2 = this._escapeView.IsActive || base.MissionScreen.GetDisplayDialog() || base.MissionScreen.IsRadialMenuActive || base.Mission.IsOrderMenuOpen || MBCommon.IsPaused;
				bool flag3 = flag2 && this._isShow;
				if (flag3)
				{
					this._dataSource.IsEnabled = false;
				}
				else
				{
					bool flag4 = !flag2 && this._isShow;
					if (flag4)
					{
						this._dataSource.IsEnabled = true;
					}
				}
			}
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000B2B5A File Offset: 0x000B0D5A
		public override void OnPhotoModeActivated()
		{
			base.OnPhotoModeActivated();
			this._gauntletLayer.UIContext.ContextAlpha = 0f;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x000B2B7A File Offset: 0x000B0D7A
		public override void OnPhotoModeDeactivated()
		{
			base.OnPhotoModeDeactivated();
			this._gauntletLayer.UIContext.ContextAlpha = 1f;
		}

		// Token: 0x0400088A RID: 2186
		private BattleDuelStateVM _dataSource;

		// Token: 0x0400088B RID: 2187
		private GauntletLayer _gauntletLayer;

		// Token: 0x0400088C RID: 2188
		private MissionGauntletEscapeMenuBase _escapeView;

		// Token: 0x0400088D RID: 2189
		private bool _isShow = false;
	}
}
