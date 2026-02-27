using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches.Debugger
{
	// Token: 0x02000044 RID: 68
	public class TournamentManager_ResolveTournament_Patch
	{
		// Token: 0x060000ED RID: 237 RVA: 0x00011870 File Offset: 0x0000FA70
		[HarmonyPrefix]
		[HarmonyPatch("ResolveTournament")]
		public static bool Prefix(TournamentManager __instance, TournamentGame tournament, Town town)
		{
			bool result;
			try
			{
				bool flag = __instance == null || tournament == null || town == null;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = !town.IsUnderSiege;
					if (flag2)
					{
						MBList<CharacterObject> participantCharacters = tournament.GetParticipantCharacters(tournament.Town.Settlement, false);
						object[] array = new object[3];
						array[0] = participantCharacters;
						array[1] = tournament.Town;
						object[] array2 = array;
						TKReflectionHelper.InvokeNonPublicMethod<TournamentManager>(__instance, "SimulateTournament", array2);
						CharacterObject characterObject = array2[2] as CharacterObject;
						bool flag3 = __instance != null && tournament != null && characterObject.HeroObject != null && characterObject.IsHero;
						if (flag3)
						{
							bool flag4 = characterObject == null || tournament == null;
							if (flag4)
							{
								return false;
							}
							__instance.AddLeaderboardEntry(characterObject.HeroObject);
							__instance.GivePrizeToWinner(tournament, characterObject.HeroObject, false);
						}
						CampaignEventDispatcher.Instance.OnTournamentFinished(characterObject, participantCharacters, tournament.Town, tournament.Prize);
					}
					else
					{
						CampaignEventDispatcher.Instance.OnTournamentCancelled(town);
					}
					__instance.RemoveTournament(tournament);
					result = false;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Debug("TournamentManager|ResolveTournament出现报错：exception=" + (((ex != null) ? ex.ToString() : null) ?? "Unknown exception"));
				throw ex;
			}
			return result;
		}
	}
}
