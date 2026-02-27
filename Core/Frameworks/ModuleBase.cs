using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Core.Frameworks
{
	// Token: 0x02000294 RID: 660
	public abstract class ModuleBase
	{
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x000C5D24 File Offset: 0x000C3F24
		public virtual IEnumerable<CampaignBehaviorBase> CampaignBehaviors
		{
			get
			{
				return Enumerable.Empty<CampaignBehaviorBase>();
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x000C5D3C File Offset: 0x000C3F3C
		public virtual IEnumerable<GameModel> GameModels
		{
			get
			{
				return Enumerable.Empty<GameModel>();
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x000C5D54 File Offset: 0x000C3F54
		public virtual IEnumerable<MissionBehavior> MissionBehaviors
		{
			get
			{
				return Enumerable.Empty<MissionBehavior>();
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x000C5D6B File Offset: 0x000C3F6B
		public virtual void OnSubModuleLoad()
		{
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x000C5D6E File Offset: 0x000C3F6E
		public virtual void OnSubModuleUnloaded()
		{
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x000C5D71 File Offset: 0x000C3F71
		public virtual void OnBeforeInitialModuleScreenSetAsRoot()
		{
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x000C5D74 File Offset: 0x000C3F74
		public virtual void OnConfigChanged()
		{
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x000C5D77 File Offset: 0x000C3F77
		public virtual void OnApplicationTick(float dt)
		{
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x000C5D7A File Offset: 0x000C3F7A
		public virtual void AfterAsyncTickTick(float dt)
		{
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x000C5D7D File Offset: 0x000C3F7D
		public virtual void InitializeGameStarter(Game game, IGameStarter starterObject)
		{
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000C5D80 File Offset: 0x000C3F80
		public virtual void OnGameLoaded(Game game, object initializerObject)
		{
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000C5D83 File Offset: 0x000C3F83
		public virtual void OnNewGameCreated(Game game, object initializerObject)
		{
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x000C5D86 File Offset: 0x000C3F86
		public virtual void BeginGameStart(Game game)
		{
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x000C5D89 File Offset: 0x000C3F89
		public virtual void OnCampaignStart(Game game, object starterObject)
		{
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x000C5D8C File Offset: 0x000C3F8C
		public virtual void RegisterSubModuleObjects(bool isSavedCampaign)
		{
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x000C5D8F File Offset: 0x000C3F8F
		public virtual void AfterRegisterSubModuleObjects(bool isSavedCampaign)
		{
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x000C5D92 File Offset: 0x000C3F92
		public virtual void OnMultiplayerGameStart(Game game, object starterObject)
		{
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x000C5D95 File Offset: 0x000C3F95
		public virtual void OnGameInitializationFinished(Game game)
		{
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x000C5D98 File Offset: 0x000C3F98
		public virtual void OnAfterGameInitializationFinished(Game game, object starterObject)
		{
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x000C5D9B File Offset: 0x000C3F9B
		public virtual void DoLoading(Game game)
		{
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000C5D9E File Offset: 0x000C3F9E
		public virtual void OnGameEnd(Game game)
		{
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000C5DA1 File Offset: 0x000C3FA1
		public virtual void OnBeforeMissionBehaviorInitialize(Mission mission)
		{
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x000C5DA4 File Offset: 0x000C3FA4
		public virtual void OnInitialState()
		{
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x000C5DA7 File Offset: 0x000C3FA7
		public virtual void OnNetworkTick(float dt)
		{
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000C5DAC File Offset: 0x000C3FAC
		public virtual void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
			foreach (CampaignBehaviorBase campaignBehaviorBase in this.CampaignBehaviors)
			{
				if (campaignGameStarter != null)
				{
					campaignGameStarter.AddBehavior(campaignBehaviorBase);
				}
			}
			foreach (GameModel gameModel in this.GameModels)
			{
				if (campaignGameStarter != null)
				{
					campaignGameStarter.AddModel(gameModel);
				}
			}
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x000C5E54 File Offset: 0x000C4054
		public virtual void OnMissionBehaviorInitialize(Mission mission)
		{
			foreach (MissionBehavior missionBehavior in this.MissionBehaviors)
			{
				if (mission != null)
				{
					mission.AddMissionBehavior(missionBehavior);
				}
			}
		}
	}
}
