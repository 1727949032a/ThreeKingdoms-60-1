using System;
using System.Collections.Generic;
using Bannerlord.UIExtenderEx;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.BaigongForgingRecordSystem;
using YiGu.ThreeKingdoms.Modules.BodyCover;
using YiGu.ThreeKingdoms.Modules.BodyGuard;
using YiGu.ThreeKingdoms.Modules.Duel;
using YiGu.ThreeKingdoms.Modules.EliteParty;
using YiGu.ThreeKingdoms.Modules.HeroJoin;
using YiGu.ThreeKingdoms.Modules.HistoryKingdoms;
using YiGu.ThreeKingdoms.Modules.HistoryQuest;
using YiGu.ThreeKingdoms.Modules.InventorySearchVM;
using YiGu.ThreeKingdoms.Modules.KingdomDecisionSystem;
using YiGu.ThreeKingdoms.Modules.KingdomHeroAndClanSystem;
using YiGu.ThreeKingdoms.Modules.LordRecruitment;
using YiGu.ThreeKingdoms.Modules.ModCredits;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.Popup;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SubCommanders;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem;
using YiGu.ThreeKingdoms.Modules.TKModels;
using YiGu.ThreeKingdoms.Modules.TwoLittleCharacters;
using YiGu.ThreeKingdoms.Modules.WageControl;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms
{
	// Token: 0x02000006 RID: 6
	public class SubModule : AggregateModuleBase
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002EF4 File Offset: 0x000010F4
		protected override IEnumerable<ModuleBase> CreateModules()
		{
			return new List<ModuleBase>
			{
				new OfficialPositionSubModule(),
				new SubCommandersSubModule(),
				new SpecialitySubModule(),
				new PopupSubModule(),
				new ElitePartySubModule(),
				new BodyCoverSubModule(),
				new DuelSubModule(),
				new ModCreditsSubModule(),
				new BodyGuardSubModule(),
				new TKModelsSubModule(),
				new HeroJoinSubModule(),
				new TwoLittleCharactersSubModule(),
				new KingdomDecisionSubModule(),
				new LordRecruitmentSubModule(),
				new BaigongForgingRecordSystemSubModule(),
				new ThreeKingdomsCountrySystemSubModule(),
				new HistoryKingdomsSubModule(),
				new KingdomHeroAndClanSystemSubModule(),
				new InventorySearchSubModule(),
				new HistoryQuessSubModule(),
				new WageControlSubModule()
			};
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003008 File Offset: 0x00001208
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			List<InitialStateOption> privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<Module, List<InitialStateOption>>(Module.CurrentModule, "_initialStateOptions");
			InitialStateOption initialStateOptionWithId = Module.CurrentModule.GetInitialStateOptionWithId("StoryModeNewGame");
			bool flag = initialStateOptionWithId != null;
			if (flag)
			{
				privateFieldValue.Remove(initialStateOptionWithId);
			}
			TKLog.GetLogger("log").Debug("SubModule loaded");
			AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs args)
			{
				Exception ex = args.ExceptionObject as Exception;
				bool flag2 = ex != null;
				if (flag2)
				{
					string text = "捕获全局异常: " + ex.Message + "\n" + ex.StackTrace;
					TKLog.GetLogger("log").Error(ex, text);
				}
				else
				{
					ILogger logger = TKLog.GetLogger("log");
					string str = "OnSubModuleLoad Has err:";
					object exceptionObject = args.ExceptionObject;
					logger.Error(str + ((exceptionObject != null) ? exceptionObject.ToString() : null));
				}
			};
			this._harmony.PatchAll();
			TKLog.GetLogger("log").Debug("PatchAll");
			this._extender.Register(typeof(SubModule).Assembly);
			this._extender.Enable();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000030D6 File Offset: 0x000012D6
		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			TKReflectionHelper.SetStaticPropertyValue<bool>(typeof(NativeConfig), "CheatMode", false);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000030F8 File Offset: 0x000012F8
		public override void OnGameLoaded(Game game, object initializerObject)
		{
			base.OnGameLoaded(game, initializerObject);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003104 File Offset: 0x00001304
		public override void OnGameInitializationFinished(Game game)
		{
			Campaign campaign = game.GameType as Campaign;
			bool flag = campaign != null;
			if (flag)
			{
				TKCampaign.Initialize();
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000312E File Offset: 0x0000132E
		protected override void OnApplicationTick(float dt)
		{
			base.OnApplicationTick(dt);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003139 File Offset: 0x00001339
		public override void OnGameEnd(Game game)
		{
			base.OnGameEnd(game);
		}

		// Token: 0x04000011 RID: 17
		private Harmony _harmony = new Harmony("Yigu.ThreeKingdoms");

		// Token: 0x04000012 RID: 18
		private readonly UIExtender _extender = UIExtender.Create(PathHelper.ModuleName);
	}
}
