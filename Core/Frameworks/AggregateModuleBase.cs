using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Core.Frameworks
{
	// Token: 0x02000293 RID: 659
	public abstract class AggregateModuleBase : MBSubModuleBase
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x000C53E1 File Offset: 0x000C35E1
		// (set) Token: 0x0600153C RID: 5436 RVA: 0x000C53E9 File Offset: 0x000C35E9
		public IEnumerable<ModuleBase> Modules
		{
			get
			{
				return this._modules;
			}
			private set
			{
				this._modules = value;
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x000C53F4 File Offset: 0x000C35F4
		protected virtual IEnumerable<ModuleBase> CreateModules()
		{
			return Enumerable.Empty<ModuleBase>();
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x000C540C File Offset: 0x000C360C
		private void InitModules()
		{
			foreach (ModuleBase moduleBase in this.Modules)
			{
				bool flag = moduleBase.GetType().BaseType != typeof(ModuleBase);
				if (flag)
				{
					throw new ArgumentException(string.Format("{0} is not subclass of {1}", moduleBase.GetType().FullName, typeof(ModuleBase).FullName));
				}
			}
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x000C54A0 File Offset: 0x000C36A0
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			this.Modules = this.CreateModules();
			this.InitModules();
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnSubModuleLoad();
			}
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x000C5510 File Offset: 0x000C3710
		protected override void OnSubModuleUnloaded()
		{
			base.OnSubModuleUnloaded();
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnSubModuleUnloaded();
			}
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x000C556C File Offset: 0x000C376C
		protected override void OnBeforeInitialModuleScreenSetAsRoot()
		{
			base.OnBeforeInitialModuleScreenSetAsRoot();
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnBeforeInitialModuleScreenSetAsRoot();
			}
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x000C55C8 File Offset: 0x000C37C8
		public override void OnConfigChanged()
		{
			base.OnConfigChanged();
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnConfigChanged();
			}
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x000C5624 File Offset: 0x000C3824
		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnGameStart(game, gameStarterObject);
			}
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x000C5684 File Offset: 0x000C3884
		protected override void OnApplicationTick(float dt)
		{
			base.OnApplicationTick(dt);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnApplicationTick(dt);
			}
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x000C56E0 File Offset: 0x000C38E0
		protected override void AfterAsyncTickTick(float dt)
		{
			base.AfterAsyncTickTick(dt);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.AfterAsyncTickTick(dt);
			}
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000C573C File Offset: 0x000C393C
		protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
		{
			base.InitializeGameStarter(game, starterObject);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.InitializeGameStarter(game, starterObject);
			}
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x000C579C File Offset: 0x000C399C
		public override void OnGameLoaded(Game game, object initializerObject)
		{
			base.OnGameLoaded(game, initializerObject);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnGameLoaded(game, initializerObject);
			}
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x000C57FC File Offset: 0x000C39FC
		public override void OnNewGameCreated(Game game, object initializerObject)
		{
			base.OnNewGameCreated(game, initializerObject);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnNewGameCreated(game, initializerObject);
			}
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x000C585C File Offset: 0x000C3A5C
		public override void BeginGameStart(Game game)
		{
			base.BeginGameStart(game);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.BeginGameStart(game);
			}
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000C58B8 File Offset: 0x000C3AB8
		public override void OnCampaignStart(Game game, object starterObject)
		{
			base.OnCampaignStart(game, starterObject);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnCampaignStart(game, starterObject);
			}
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000C5918 File Offset: 0x000C3B18
		public override void RegisterSubModuleObjects(bool isSavedCampaign)
		{
			base.RegisterSubModuleObjects(isSavedCampaign);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.RegisterSubModuleObjects(isSavedCampaign);
			}
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x000C5974 File Offset: 0x000C3B74
		public override void AfterRegisterSubModuleObjects(bool isSavedCampaign)
		{
			base.AfterRegisterSubModuleObjects(isSavedCampaign);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.AfterRegisterSubModuleObjects(isSavedCampaign);
			}
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x000C59D0 File Offset: 0x000C3BD0
		public override void OnMultiplayerGameStart(Game game, object starterObject)
		{
			base.OnMultiplayerGameStart(game, starterObject);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnMultiplayerGameStart(game, starterObject);
			}
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x000C5A30 File Offset: 0x000C3C30
		public override void OnGameInitializationFinished(Game game)
		{
			base.OnGameInitializationFinished(game);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnGameInitializationFinished(game);
			}
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x000C5A8C File Offset: 0x000C3C8C
		public override void OnAfterGameInitializationFinished(Game game, object starterObject)
		{
			base.OnAfterGameInitializationFinished(game, starterObject);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnAfterGameInitializationFinished(game, starterObject);
			}
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x000C5AEC File Offset: 0x000C3CEC
		public override bool DoLoading(Game game)
		{
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.DoLoading(game);
			}
			return base.DoLoading(game);
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x000C5B4C File Offset: 0x000C3D4C
		public override void OnGameEnd(Game game)
		{
			base.OnGameEnd(game);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnGameEnd(game);
			}
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x000C5BA8 File Offset: 0x000C3DA8
		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnMissionBehaviorInitialize(mission);
			}
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x000C5C04 File Offset: 0x000C3E04
		public override void OnBeforeMissionBehaviorInitialize(Mission mission)
		{
			base.OnBeforeMissionBehaviorInitialize(mission);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnBeforeMissionBehaviorInitialize(mission);
			}
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x000C5C60 File Offset: 0x000C3E60
		public override void OnInitialState()
		{
			base.OnInitialState();
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnInitialState();
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x000C5CBC File Offset: 0x000C3EBC
		protected override void OnNetworkTick(float dt)
		{
			base.OnNetworkTick(dt);
			foreach (ModuleBase moduleBase in this.Modules)
			{
				moduleBase.OnNetworkTick(dt);
			}
		}

		// Token: 0x040009D5 RID: 2517
		private IEnumerable<ModuleBase> _modules;
	}
}
