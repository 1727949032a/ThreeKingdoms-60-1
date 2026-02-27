using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel.Models;

namespace YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel
{
	// Token: 0x02000238 RID: 568
	public class FriendlyDuelMissionLogic : MissionLogic
	{
		// Token: 0x0600127B RID: 4731 RVA: 0x000B1067 File Offset: 0x000AF267
		public FriendlyDuelMissionLogic(Hero enemy, bool noHorse)
		{
			this._enemy = enemy;
			this._noHorse = noHorse;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x000B1094 File Offset: 0x000AF294
		public override void AfterStart()
		{
			base.AfterStart();
			base.Mission.SetMissionMode(3, true);
			this.InitializeMissionTeams();
			this._playerAgent = this.SpawnCharacter("spawnpoint_player", 2, Hero.MainHero);
			this.SpawnCharacter("spawnpoint_enemy", 1, this._enemy).Defensiveness = 1f;
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x000B10F4 File Offset: 0x000AF2F4
		private void InitializeMissionTeams()
		{
			base.Mission.Teams.Add(0, Hero.MainHero.MapFaction.Color, Hero.MainHero.MapFaction.Color2, Hero.MainHero.Clan.Banner, true, false, true);
			base.Mission.Teams.Add(1, this._enemy.MapFaction.Color, this._enemy.MapFaction.Color2, this._enemy.Clan.Banner, true, false, true);
			base.Mission.PlayerTeam = base.Mission.Teams.Defender;
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000B11A8 File Offset: 0x000AF3A8
		private Agent SpawnCharacter(string spawnPointTag, Agent.ControllerType controllerType, Hero hero)
		{
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag(spawnPointTag);
			MatrixFrame matrixFrame = (gameEntity != null) ? gameEntity.GetGlobalFrame() : MatrixFrame.Identity;
			Vec2 vec = matrixFrame.rotation.f.AsVec2.Normalized();
			CharacterObject characterObject = hero.CharacterObject;
			Equipment equipment = characterObject.FirstBattleEquipment.Clone(false);
			bool noHorse = this._noHorse;
			if (noHorse)
			{
				for (EquipmentIndex equipmentIndex = 0; equipmentIndex < 5; equipmentIndex++)
				{
					bool isEmpty = equipment[equipmentIndex].IsEmpty;
					if (!isEmpty)
					{
						bool isRangedWeapon = equipment[equipmentIndex].Item.PrimaryWeapon.IsRangedWeapon;
						if (isRangedWeapon)
						{
							equipment[equipmentIndex] = default(EquipmentElement);
						}
					}
				}
			}
			AgentBuildData agentBuildData = new AgentBuildData(characterObject).BodyProperties(characterObject.GetBodyPropertiesMax()).Team((characterObject == CharacterObject.PlayerCharacter) ? base.Mission.PlayerTeam : base.Mission.PlayerEnemyTeam).InitialPosition(ref matrixFrame.origin).InitialDirection(ref vec).NoHorses(this._noHorse).Equipment(equipment).TroopOrigin(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor)));
			Agent agent = base.Mission.SpawnAgent(agentBuildData, false);
			agent.FadeIn();
			bool flag = characterObject == CharacterObject.PlayerCharacter;
			if (flag)
			{
				agent.Controller = 2;
			}
			bool isAIControlled = agent.IsAIControlled;
			if (isAIControlled)
			{
				agent.SetWatchState(2);
			}
			return agent;
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000B134B File Offset: 0x000AF54B
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			this._winner = ((affectedAgent == this._playerAgent) ? FriendlyDuelWinnerType.Enemy : FriendlyDuelWinnerType.Player);
			this._soloEnd = true;
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x000B1368 File Offset: 0x000AF568
		public override void OnMissionTick(float dt)
		{
			bool flag = !this._soloEnd;
			if (!flag)
			{
				bool flag2 = this._checkRetreatingTimer.ElapsedTime > 3f && !this._soloWinnerTip;
				if (flag2)
				{
					this._checkRetreatingTimer.Reset();
					bool flag3 = this._winner == FriendlyDuelWinnerType.Player;
					if (flag3)
					{
						MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_won", null), 0, null, "");
					}
					else
					{
						MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_lost", null), 0, null, "");
					}
					this._checkRetreatingTimer.Reset();
					this._soloWinnerTip = true;
				}
				else
				{
					bool flag4 = this._checkRetreatingTimer.ElapsedTime > 4f;
					if (flag4)
					{
						GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4)));
						bool flag5 = this._winner == FriendlyDuelWinnerType.Player;
						if (flag5)
						{
							MBInformationManager.AddQuickInformation(new TextObject("{=*}战斗胜利，按 {leave_key} 离开战斗", null), 0, null, "");
						}
						else
						{
							MBInformationManager.AddQuickInformation(new TextObject("{=*}战斗失败，按 {leave_key} 离开战斗", null), 0, null, "");
						}
						this._checkRetreatingTimer.Reset();
					}
				}
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x000B1498 File Offset: 0x000AF698
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = true;
			bool soloEnd = this._soloEnd;
			InquiryData result;
			if (soloEnd)
			{
				base.Mission.EndMission();
				result = null;
			}
			else
			{
				result = new InquiryData("", "你确定要放弃比试吗？", true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(this.OnPlayerGiveup), null, "", 0f, null, null, null);
			}
			return result;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000B1517 File Offset: 0x000AF717
		private void OnPlayerGiveup()
		{
			this._winner = FriendlyDuelWinnerType.Enemy;
			base.Mission.EndMission();
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x000B152D File Offset: 0x000AF72D
		protected override void OnEndMission()
		{
			FriendlyDuel.OnEndSolo(this._winner);
		}

		// Token: 0x04000854 RID: 2132
		private Hero _enemy;

		// Token: 0x04000855 RID: 2133
		private bool _noHorse;

		// Token: 0x04000856 RID: 2134
		private Agent _playerAgent;

		// Token: 0x04000857 RID: 2135
		private FriendlyDuelWinnerType _winner = FriendlyDuelWinnerType.None;

		// Token: 0x04000858 RID: 2136
		private bool _soloEnd;

		// Token: 0x04000859 RID: 2137
		private BasicMissionTimer _checkRetreatingTimer = new BasicMissionTimer();

		// Token: 0x0400085A RID: 2138
		private bool _soloWinnerTip;
	}
}
