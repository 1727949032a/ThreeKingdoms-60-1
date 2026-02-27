using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Tournaments;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.Popup.Core;
using YiGu.ThreeKingdoms.Modules.Popup.GauntletUI;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x02000050 RID: 80
	public class TournamentMarriageMissionController : MissionLogic, ITournamentGameBehavior, ICameraModeLogic
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00014880 File Offset: 0x00012A80
		public TournamentMarriageMissionController(MarriageTournament tournament, bool includePlayer, ItemObject prize)
		{
			this._tournament = tournament;
			this._participants = tournament.GetParticipantCharacters(tournament.Town.Settlement, includePlayer);
			this._timer = new Timer(0f, 4f, false);
			this._spawnIndex = 0;
			this._prize = prize;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000148EA File Offset: 0x00012AEA
		private bool _isPlayerAlive
		{
			get
			{
				Agent main = Agent.Main;
				return main != null && main.State == 1;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00014900 File Offset: 0x00012B00
		private int _remainingActiveAgentCnt
		{
			get
			{
				return this._currentTournamentAgents.Count((Agent agent) => agent != null && agent.IsHuman && agent.State == 1 && agent.CurrentMortalityState == 0);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0001493C File Offset: 0x00012B3C
		private int _remainingSealedAgentCnt
		{
			get
			{
				return this._currentTournamentAgents.Count((Agent agent) => agent != null && agent.IsHuman && !agent.IsPlayerControlled && agent.State == 1 && agent.CurrentMortalityState == 1);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00014978 File Offset: 0x00012B78
		private Agent _challengerAgent
		{
			get
			{
				return this._currentTournamentAgents.FirstOrDefault((Agent agent) => agent != null && agent.IsHuman && !agent.IsPlayerControlled && agent.State == 1 && agent.CurrentMortalityState == 0);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000149B4 File Offset: 0x00012BB4
		public SpectatorCameraTypes GetMissionCameraLockMode(bool lockedToMainPlayer)
		{
			return -1;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000149C7 File Offset: 0x00012BC7
		public void StartMatch(TournamentMatch match, bool isLastRound)
		{
			TKLog.Instance.Debug("start match");
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000149DA File Offset: 0x00012BDA
		public void SkipMatch(TournamentMatch match)
		{
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000149E0 File Offset: 0x00012BE0
		public bool IsMatchEnded()
		{
			return this._status == TournamentMarriageMissionController.Status.PlayerWin || this._status == TournamentMarriageMissionController.Status.PlayerLose;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00014A07 File Offset: 0x00012C07
		public void OnMatchEnded()
		{
			TKLog.Instance.Debug("on match ended");
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00014A1A File Offset: 0x00012C1A
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			base.Mission.CanAgentRout_AdditionalCondition += ((Agent _) => false);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00014A50 File Offset: 0x00012C50
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			bool flag = affectedAgent == null || !affectedAgent.IsHuman;
			if (!flag)
			{
				bool isPlayerControlled = affectedAgent.IsPlayerControlled;
				if (isPlayerControlled)
				{
					this._status = TournamentMarriageMissionController.Status.PlayerLose;
				}
				else
				{
					bool flag2 = this._remainingSealedAgentCnt == 0;
					if (flag2)
					{
						this._status = TournamentMarriageMissionController.Status.PlayerWin;
					}
					else
					{
						this._status = TournamentMarriageMissionController.Status.WaitNextChallenger;
					}
				}
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00014AB0 File Offset: 0x00012CB0
		public Agent UnsealOne()
		{
			Agent randomElementInefficiently = Extensions.GetRandomElementInefficiently<Agent>(from agent in this._currentTournamentAgents
			where agent != null && agent.IsHuman && !agent.IsPlayerControlled && agent.State == 1 && agent.CurrentMortalityState == 1
			select agent);
			randomElementInefficiently.SetAutomaticTargetSelection(true);
			Agent main = Agent.Main;
			bool flag = main != null && main.State == 1;
			if (flag)
			{
				randomElementInefficiently.SetTargetAgent(Agent.Main);
			}
			randomElementInefficiently.SetMortalityState(0);
			randomElementInefficiently.Team.SetIsEnemyOf(base.Mission.PlayerTeam, false);
			return randomElementInefficiently;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00014B3F File Offset: 0x00012D3F
		public void DeclineChallenge()
		{
			this._status = TournamentMarriageMissionController.Status.PlayerLose;
			this._layer.Hide();
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00014B58 File Offset: 0x00012D58
		public void AcceptChallenge()
		{
			this._status = TournamentMarriageMissionController.Status.Fighting;
			this._layer.Hide();
			this._challengerAgent.Team.SetIsEnemyOf(base.Mission.PlayerTeam, true);
			this._challengerAgent.SetTargetAgent(Agent.Main);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00014BA8 File Offset: 0x00012DA8
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			switch (this._status)
			{
			case TournamentMarriageMissionController.Status.WaitNextChallenger:
			{
				bool flag = this._timer.Check(base.Mission.CurrentTime);
				if (flag)
				{
					this.UnsealOne();
					this._status = TournamentMarriageMissionController.Status.WaitSpeak;
					this._timer.Reset(base.Mission.CurrentTime, 4f);
				}
				break;
			}
			case TournamentMarriageMissionController.Status.WaitSpeak:
			{
				bool flag2 = this._timer.Check(base.Mission.CurrentTime);
				if (flag2)
				{
					CharacterObject characterObject = this._challengerAgent.Character as CharacterObject;
					bool flag3 = characterObject != null;
					if (flag3)
					{
						MBInformationManager.AddQuickInformation(this.GetChallengeStatement(characterObject), 0, characterObject, "");
					}
					this._status = TournamentMarriageMissionController.Status.WaitPopup;
					this._timer.Reset(base.Mission.CurrentTime, 4f);
				}
				break;
			}
			case TournamentMarriageMissionController.Status.WaitPopup:
			{
				bool flag4 = this._timer.Check(base.Mission.CurrentTime);
				if (flag4)
				{
					CharacterObject characterObject2 = this._challengerAgent.Character as CharacterObject;
					bool flag5 = characterObject2 != null;
					if (flag5)
					{
						this._layer = MapDialogPopupManager.CreateAndShowGuantletGlobalLayer("ChallengeOfferPopup", new ChallengeOfferPopupVM(Hero.MainHero, characterObject2.HeroObject));
					}
					this._status = TournamentMarriageMissionController.Status.WaitPlayerChoice;
				}
				break;
			}
			case TournamentMarriageMissionController.Status.PlayerWin:
				Campaign.Current.TournamentManager.OnPlayerWinMatch(this._tournament.GetType());
				this._winner = CharacterObject.PlayerCharacter;
				this._status = TournamentMarriageMissionController.Status.End;
				this._timer.Reset(base.Mission.CurrentTime, 4f);
				break;
			case TournamentMarriageMissionController.Status.PlayerLose:
				CampaignEventDispatcher.Instance.OnPlayerEliminatedFromTournament(0, this._tournament.Town);
				this._winner = (this._challengerAgent.Character as CharacterObject);
				this._status = TournamentMarriageMissionController.Status.End;
				this._timer.Reset(base.Mission.CurrentTime, 4f);
				break;
			case TournamentMarriageMissionController.Status.End:
			{
				bool flag6 = this._timer.Check(base.Mission.CurrentTime);
				if (flag6)
				{
					CampaignEventDispatcher.Instance.OnTournamentFinished(this._winner, this._participants, this._tournament.Town, this._tournament.Prize);
					base.Mission.EndMission();
				}
				break;
			}
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00014E1C File Offset: 0x0001301C
		public Agent SpawnChallenger(CharacterObject characterObject)
		{
			MatrixFrame globalFrame = Extensions.GetRandomElement<GameEntity>(this._spawnPoints).GetGlobalFrame();
			globalFrame.Strafe((float)MBRandom.RandomInt(-2, 2) * 1f);
			globalFrame.Advance((float)MBRandom.RandomInt(0, 2) * 1f);
			globalFrame.rotation.Orthonormalize();
			Vec2 vec = globalFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			BattleSideEnum battleSideEnum = characterObject.IsPlayerCharacter ? 0 : 1;
			Mission.TeamCollection teams = base.Mission.Teams;
			BattleSideEnum battleSideEnum2 = battleSideEnum;
			Hero heroObject = characterObject.HeroObject;
			uint? num;
			if (heroObject == null)
			{
				num = null;
			}
			else
			{
				Clan clan = heroObject.Clan;
				num = ((clan != null) ? new uint?(clan.Color) : null);
			}
			uint num2 = num ?? BannerManager.GetColor(2 * this._spawnIndex);
			Hero heroObject2 = characterObject.HeroObject;
			uint? num3;
			if (heroObject2 == null)
			{
				num3 = null;
			}
			else
			{
				Clan clan2 = heroObject2.Clan;
				num3 = ((clan2 != null) ? new uint?(clan2.Color2) : null);
			}
			uint? num4 = num3;
			uint num7;
			if (num4 == null)
			{
				int num5 = 2;
				int num6 = this._spawnIndex + 1;
				this._spawnIndex = num6;
				num7 = BannerManager.GetColor(num5 * num6);
			}
			else
			{
				num7 = num4.GetValueOrDefault();
			}
			Hero heroObject3 = characterObject.HeroObject;
			Banner banner;
			if (heroObject3 == null)
			{
				banner = null;
			}
			else
			{
				Clan clan3 = heroObject3.Clan;
				banner = ((clan3 != null) ? clan3.Banner : null);
			}
			Team team = teams.Add(battleSideEnum2, num2, num7, banner ?? Banner.CreateRandomBanner(), true, false, true);
			AgentBuildData agentBuildData = new AgentBuildData(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).InitialPosition(ref globalFrame.origin).Team(team).NoHorses(true).ClothingColor1(team.Color).ClothingColor2(team.Color2).Banner(team.Banner).Equipment(characterObject.RandomBattleEquipment).InitialDirection(ref vec).Controller(characterObject.IsPlayerCharacter ? 2 : 1);
			Agent agent = base.Mission.SpawnAgent(agentBuildData, false);
			agent.AddComponent(new CampaignAgentComponent(agent));
			agent.AddComponent(new CommonAIComponent(agent));
			bool isPlayerCharacter = characterObject.IsPlayerCharacter;
			if (isPlayerCharacter)
			{
				agent.Health = (float)characterObject.HeroObject.HitPoints;
				base.Mission.PlayerTeam = team;
			}
			else
			{
				agent.SetWatchState(2);
			}
			agent.WieldInitialWeapons(2, 0);
			this._currentTournamentAgents.Add(agent);
			return agent;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00015094 File Offset: 0x00013294
		public override void AfterStart()
		{
			base.AfterStart();
			TKLog.Instance.Debug("easy controller afterstart");
			this._spawnPoints = new List<GameEntity>();
			for (int i = 0; i < 4; i++)
			{
				GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_arena_" + (i + 1).ToString());
				bool flag = gameEntity != null;
				if (flag)
				{
					this._spawnPoints.Add(gameEntity);
				}
			}
			bool flag2 = this._spawnPoints.Count < 4;
			if (flag2)
			{
				this._spawnPoints = base.Mission.Scene.FindEntitiesWithTag("sp_arena").ToList<GameEntity>();
			}
			foreach (CharacterObject characterObject in this._participants)
			{
				Agent agent = this.SpawnChallenger(characterObject);
				bool flag3 = !characterObject.IsPlayerCharacter;
				if (flag3)
				{
					agent.SetAutomaticTargetSelection(false);
					agent.SetTargetAgent(null);
					agent.SetMortalityState(1);
				}
			}
			base.Mission.PlayerTeam = Agent.Main.Team;
			base.Mission.SetMissionMode(7, true);
			this._spawnIndex = 0;
			this._status = TournamentMarriageMissionController.Status.WaitNextChallenger;
			this._timer.Reset(base.Mission.CurrentTime, 4f);
			this._timer.Reset(base.Mission.CurrentTime, 4f);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00015230 File Offset: 0x00013430
		public override InquiryData OnEndMissionRequest(out bool canPlayerLeave)
		{
			canPlayerLeave = true;
			return new InquiryData(new TextObject("结束比武招亲？", null).ToString(), new TextObject("结束比武招亲？", null).ToString(), true, true, new TextObject("是", null).ToString(), new TextObject("否", null).ToString(), delegate()
			{
				bool flag = this._status != TournamentMarriageMissionController.Status.PlayerWin;
				if (flag)
				{
					this._status = TournamentMarriageMissionController.Status.PlayerLose;
				}
			}, delegate()
			{
			}, "", 0f, null, null, null);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000152C4 File Offset: 0x000134C4
		public TextObject GetChallengeStatement(CharacterObject character)
		{
			bool flag = character.IsHero && character.HeroObject.IsFriend(Hero.MainHero);
			TextObject result;
			if (flag)
			{
				string[] array = new string[]
				{
					"既为倾城佳人，你我兄弟也要争上一争。",
					"你我兄弟公平竞技，切不可为此伤了和气。",
					"人生大事，可不会再让着你，小心了！",
					"兄弟情深，但今日一战，只为佳人，勿怪为兄手下不留情。",
					"佳人在侧，不得不争，得罪了。",
					"比武招亲，非死即伤，你我各凭本事，点到为止。",
					"哈哈，事先说好，无论输赢，不影响你我情分。",
					"快哉快哉，看看咱俩谁能抱得美人归啦！"
				};
				result = new TextObject(Extensions.GetRandomElement<string>(array), null);
			}
			else
			{
				bool flag2 = character.IsHero && character.HeroObject.IsEnemy(Hero.MainHero);
				if (flag2)
				{
					string[] array2 = new string[]
					{
						"竖子也妄攀龙附凤？当令尔等美梦顿醒。",
						"汝这匹夫，也敢与我较量。",
						"识相的就认输吧，还能留点面子。",
						"跟我抢女人，小心搭上性命。",
						"今日定教你铩羽而归。",
						"你我今日，新仇旧恨一起算！",
						"既要抢你女人，还要踢你屁股！",
						"美女配英雄，你这草包也配上台？"
					};
					result = new TextObject(Extensions.GetRandomElement<string>(array2), null);
				}
				else
				{
					string[] array3 = new string[]
					{
						"比武招亲，多说无益，各凭本事，请。",
						"勿复多言，来战吧。",
						"既是招亲较量，那就用实力来说话吧！",
						"窈窕淑女，君子好逑，你我剑下见真章吧。",
						"你这是来比武的，还是来送人头的？别怕，我会给你留点面子。",
						"你这小身板，能经得起我几拳？",
						"长剑一出，姻缘非我莫属。",
						"汝能在吾剑下走过几合？",
						"刀剑无眼，阁下小心了。",
						"你的鲜血当能博美人一笑。",
						"与吾同台，是汝之幸。",
						"蚍蜉撼树，不自量力。",
						"劝你早些放弃，免得贻笑大方。",
						"既爱美人，更喜拳脚，看我一招，将你放倒！"
					};
					result = new TextObject(Extensions.GetRandomElement<string>(array3), null);
				}
			}
			return result;
		}

		// Token: 0x040000D9 RID: 217
		private const float WAIT_TIME = 4f;

		// Token: 0x040000DA RID: 218
		private readonly List<Agent> _currentTournamentAgents = new List<Agent>();

		// Token: 0x040000DB RID: 219
		private readonly MBList<CharacterObject> _participants;

		// Token: 0x040000DC RID: 220
		private readonly Timer _timer;

		// Token: 0x040000DD RID: 221
		private readonly MarriageTournament _tournament;

		// Token: 0x040000DE RID: 222
		internal CustomGuantletGlobalLayer _layer;

		// Token: 0x040000DF RID: 223
		private ItemObject _prize;

		// Token: 0x040000E0 RID: 224
		private int _spawnIndex;

		// Token: 0x040000E1 RID: 225
		private List<GameEntity> _spawnPoints;

		// Token: 0x040000E2 RID: 226
		private TournamentMarriageMissionController.Status _status = TournamentMarriageMissionController.Status.WaitNextChallenger;

		// Token: 0x040000E3 RID: 227
		private CharacterObject _winner;

		// Token: 0x020002C9 RID: 713
		private enum Status
		{
			// Token: 0x04000A5B RID: 2651
			WaitNextChallenger,
			// Token: 0x04000A5C RID: 2652
			WaitSpeak,
			// Token: 0x04000A5D RID: 2653
			WaitPopup,
			// Token: 0x04000A5E RID: 2654
			WaitPlayerChoice,
			// Token: 0x04000A5F RID: 2655
			PlayerWin,
			// Token: 0x04000A60 RID: 2656
			PlayerLose,
			// Token: 0x04000A61 RID: 2657
			Fighting,
			// Token: 0x04000A62 RID: 2658
			End
		}
	}
}
