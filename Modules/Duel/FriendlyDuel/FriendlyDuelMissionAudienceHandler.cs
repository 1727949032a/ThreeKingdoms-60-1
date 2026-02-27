using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel
{
	// Token: 0x02000237 RID: 567
	public class FriendlyDuelMissionAudienceHandler : MissionView
	{
		// Token: 0x0600126F RID: 4719 RVA: 0x000B0884 File Offset: 0x000AEA84
		public FriendlyDuelMissionAudienceHandler(float density)
		{
			this._density = density;
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x000B08A8 File Offset: 0x000AEAA8
		public override void EarlyStart()
		{
			this._allOneShotSoundEventsAreDisabled = true;
			this._audienceMidPoints = base.Mission.Scene.FindEntitiesWithTag("audience_mid_point").ToList<GameEntity>();
			this._arenaSoundEntity = base.Mission.Scene.FindEntityWithTag("arena_sound");
			this._culture = Game.Current.ObjectManager.GetObject<CultureObject>("yongliang");
			this._audienceList = new List<KeyValuePair<GameEntity, float>>();
			bool flag = this._audienceMidPoints.Count > 0;
			if (flag)
			{
				this.OnInit();
			}
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x000B0938 File Offset: 0x000AEB38
		public void OnInit()
		{
			this._minChance = MathF.Max(this._density - 0.5f, 0f);
			this._maxChance = this._density;
			this.GetAudienceEntities();
			this.SpawnAudienceAgents();
			this._lastOneShotSoundEventStarted = MissionTime.Zero;
			this._allOneShotSoundEventsAreDisabled = false;
			this._ambientSoundEvent = SoundManager.CreateEvent("event:/mission/ambient/detail/arena/arena", base.Mission.Scene);
			this._ambientSoundEvent.Play();
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x000B09B8 File Offset: 0x000AEBB8
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = affectorAgent != null && affectorAgent.IsHuman && affectedAgent.IsHuman;
			if (flag)
			{
				this.Cheer(false);
			}
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x000B09E8 File Offset: 0x000AEBE8
		private void Cheer(bool onEnd = false)
		{
			bool flag = !this._allOneShotSoundEventsAreDisabled;
			if (flag)
			{
				string text = null;
				if (onEnd)
				{
					text = "event:/mission/ambient/detail/arena/cheer_big";
					this._allOneShotSoundEventsAreDisabled = true;
				}
				else
				{
					bool flag2 = this._lastOneShotSoundEventStarted.ElapsedSeconds > 4f && this._lastOneShotSoundEventStarted.ElapsedSeconds < 10f;
					if (flag2)
					{
						text = "event:/mission/ambient/detail/arena/cheer_medium";
					}
					else
					{
						bool flag3 = this._lastOneShotSoundEventStarted.ElapsedSeconds > 10f;
						if (flag3)
						{
							text = "event:/mission/ambient/detail/arena/cheer_small";
						}
					}
				}
				bool flag4 = text != null;
				if (flag4)
				{
					Vec3 vec = (this._arenaSoundEntity != null) ? this._arenaSoundEntity.GlobalPosition : (this._audienceMidPoints.Any<GameEntity>() ? Extensions.GetRandomElement<GameEntity>(this._audienceMidPoints).GlobalPosition : Vec3.Zero);
					SoundManager.StartOneShotEvent(text, ref vec);
					this._lastOneShotSoundEventStarted = MissionTime.Now;
				}
			}
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x000B0AD8 File Offset: 0x000AECD8
		private void GetAudienceEntities()
		{
			this._maxDist = 0f;
			this._minDist = float.MaxValue;
			this._maxHeight = 0f;
			this._minHeight = float.MaxValue;
			foreach (GameEntity gameEntity in base.Mission.Scene.FindEntitiesWithTag("audience"))
			{
				float distanceSquareToArena = this.GetDistanceSquareToArena(gameEntity);
				this._maxDist = ((distanceSquareToArena > this._maxDist) ? distanceSquareToArena : this._maxDist);
				this._minDist = ((distanceSquareToArena < this._minDist) ? distanceSquareToArena : this._minDist);
				float z = gameEntity.GetFrame().origin.z;
				this._maxHeight = ((z > this._maxHeight) ? z : this._maxHeight);
				this._minHeight = ((z < this._minHeight) ? z : this._minHeight);
				this._audienceList.Add(new KeyValuePair<GameEntity, float>(gameEntity, distanceSquareToArena));
				gameEntity.SetVisibilityExcludeParents(false);
			}
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x000B0BF8 File Offset: 0x000AEDF8
		private float GetDistanceSquareToArena(GameEntity audienceEntity)
		{
			float num = float.MaxValue;
			foreach (GameEntity gameEntity in this._audienceMidPoints)
			{
				float num2 = gameEntity.GlobalPosition.DistanceSquared(audienceEntity.GlobalPosition);
				bool flag = num2 < num;
				if (flag)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000B0C7C File Offset: 0x000AEE7C
		private CharacterObject GetRandomAudienceCharacterToSpawn()
		{
			CharacterObject characterObject = MBRandom.ChooseWeighted<CharacterObject>(new List<ValueTuple<CharacterObject, float>>
			{
				new ValueTuple<CharacterObject, float>(this._culture.Townswoman, 0.2f),
				new ValueTuple<CharacterObject, float>(this._culture.Townsman, 0.2f),
				new ValueTuple<CharacterObject, float>(this._culture.Armorer, 0.1f),
				new ValueTuple<CharacterObject, float>(this._culture.Merchant, 0.1f),
				new ValueTuple<CharacterObject, float>(this._culture.Musician, 0.1f),
				new ValueTuple<CharacterObject, float>(this._culture.Weaponsmith, 0.1f),
				new ValueTuple<CharacterObject, float>(this._culture.RansomBroker, 0.1f),
				new ValueTuple<CharacterObject, float>(this._culture.Barber, 0.05f),
				new ValueTuple<CharacterObject, float>(this._culture.FemaleDancer, 0.05f)
			});
			bool flag = characterObject == null;
			if (flag)
			{
				characterObject = ((MBRandom.RandomFloat < 0.65f) ? this._culture.Townsman : this._culture.Townswoman);
			}
			return characterObject;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x000B0DC8 File Offset: 0x000AEFC8
		private void SpawnAudienceAgents()
		{
			for (int i = this._audienceList.Count - 1; i >= 0; i--)
			{
				KeyValuePair<GameEntity, float> keyValuePair = this._audienceList[i];
				float num = this._minChance + (1f - (keyValuePair.Value - this._minDist) / (this._maxDist - this._minDist)) * (this._maxChance - this._minChance);
				float num2 = this._minChance + (1f - MathF.Pow((keyValuePair.Key.GetFrame().origin.z - this._minHeight) / (this._maxHeight - this._minHeight), 2f)) * (this._maxChance - this._minChance);
				float num3 = num * 0.4f + num2 * 0.6f;
				bool flag = MBRandom.RandomFloat < num3;
				if (flag)
				{
					MatrixFrame globalFrame = keyValuePair.Key.GetGlobalFrame();
					CharacterObject randomAudienceCharacterToSpawn = this.GetRandomAudienceCharacterToSpawn();
					AgentBuildData agentBuildData = new AgentBuildData(randomAudienceCharacterToSpawn).InitialPosition(ref globalFrame.origin);
					Vec2 vec;
					vec..ctor(-globalFrame.rotation.f.AsVec2.x, -globalFrame.rotation.f.AsVec2.y);
					AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(ref vec).TroopOrigin(new SimpleAgentOrigin(randomAudienceCharacterToSpawn, -1, null, default(UniqueTroopDescriptor))).Team(Team.Invalid).CanSpawnOutsideOfMissionBoundary(true);
					Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false);
					MBAnimation.PrefetchAnimationClip(agent.ActionSet, this._spectatorAction);
					agent.SetActionChannel(0, this._spectatorAction, true, 0UL, 0f, MBRandom.RandomFloatRanged(0.75f, 1f), -0.2f, 0.4f, MBRandom.RandomFloatRanged(0.01f, 1f), false, -0.2f, 0, true);
					agent.Controller = 0;
					agent.ToggleInvulnerable();
				}
			}
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x000B0FC8 File Offset: 0x000AF1C8
		public override void OnMissionTick(float dt)
		{
			bool flag = this._audienceMidPoints == null;
			if (!flag)
			{
				bool missionEnded = base.Mission.MissionEnded;
				if (missionEnded)
				{
					this.Cheer(true);
				}
			}
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x000B1000 File Offset: 0x000AF200
		public override void OnMissionModeChange(MissionMode oldMissionMode, bool atStart)
		{
			bool flag = oldMissionMode == 2 && Mission.Current.Mode == null && Agent.Main != null && Agent.Main.IsActive();
			if (flag)
			{
				this.Cheer(true);
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x000B1040 File Offset: 0x000AF240
		public override void OnMissionScreenFinalize()
		{
			SoundEvent ambientSoundEvent = this._ambientSoundEvent;
			bool flag = ambientSoundEvent == null;
			if (!flag)
			{
				ambientSoundEvent.Release();
			}
		}

		// Token: 0x04000845 RID: 2117
		private CultureObject _culture;

		// Token: 0x04000846 RID: 2118
		private float _minChance;

		// Token: 0x04000847 RID: 2119
		private float _maxChance;

		// Token: 0x04000848 RID: 2120
		private float _minDist;

		// Token: 0x04000849 RID: 2121
		private float _maxDist;

		// Token: 0x0400084A RID: 2122
		private float _minHeight;

		// Token: 0x0400084B RID: 2123
		private float _maxHeight;

		// Token: 0x0400084C RID: 2124
		private List<GameEntity> _audienceMidPoints;

		// Token: 0x0400084D RID: 2125
		private List<KeyValuePair<GameEntity, float>> _audienceList;

		// Token: 0x0400084E RID: 2126
		private readonly float _density;

		// Token: 0x0400084F RID: 2127
		private GameEntity _arenaSoundEntity;

		// Token: 0x04000850 RID: 2128
		private SoundEvent _ambientSoundEvent;

		// Token: 0x04000851 RID: 2129
		private MissionTime _lastOneShotSoundEventStarted;

		// Token: 0x04000852 RID: 2130
		private bool _allOneShotSoundEventsAreDisabled;

		// Token: 0x04000853 RID: 2131
		private ActionIndexCache _spectatorAction = ActionIndexCache.Create("act_arena_spectator");
	}
}
