using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Core.Extensions
{
	// Token: 0x02000295 RID: 661
	public class EventExpansions
	{
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x000C5EB8 File Offset: 0x000C40B8
		public static EventExpansions Instance
		{
			get
			{
				bool flag = EventExpansions._instance == null;
				if (flag)
				{
					EventExpansions._instance = new EventExpansions();
				}
				return EventExpansions._instance;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x000C5EE5 File Offset: 0x000C40E5
		public static IMbEvent<GameState> GameActiveStateChangedEvent
		{
			get
			{
				return EventExpansions.Instance._gameActiveStateChangedEvent;
			}
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x000C5EF1 File Offset: 0x000C40F1
		public void GameStateChanged(GameState state)
		{
			this._gameActiveStateChangedEvent.Invoke(state);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000C5F04 File Offset: 0x000C4104
		public void Tick(float dt)
		{
			GameStateManager gameStateManager = GameStateManager.Current;
			bool flag = ((gameStateManager != null) ? gameStateManager.ActiveState : null) != this._oldState;
			if (flag)
			{
				GameStateManager gameStateManager2 = GameStateManager.Current;
				this._oldState = ((gameStateManager2 != null) ? gameStateManager2.ActiveState : null);
				GameStateManager gameStateManager3 = GameStateManager.Current;
				bool flag2 = ((gameStateManager3 != null) ? gameStateManager3.ActiveState : null) != null;
				if (flag2)
				{
					this._gameActiveStateChangedEvent.Invoke(this._oldState);
				}
			}
		}

		// Token: 0x040009D6 RID: 2518
		private static EventExpansions _instance;

		// Token: 0x040009D7 RID: 2519
		private readonly MbEvent<GameState> _gameActiveStateChangedEvent = new MbEvent<GameState>();

		// Token: 0x040009D8 RID: 2520
		private GameState _oldState;
	}
}
