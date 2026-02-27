using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Bodyguard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200003D RID: 61
	[HarmonyPatch(typeof(PartyScreenLogic), "TransferTroop")]
	public class TransferTroopToPartyPatch
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00010968 File Offset: 0x0000EB68
		[HarmonyPrefix]
		private static bool Prefix(PartyScreenLogic __instance, PartyScreenLogic.PartyCommand command, bool invokeUpdate)
		{
			bool result;
			try
			{
				bool flag = command.RosterSide == null && command.Type == 1;
				if (flag)
				{
					CharacterObject character = command.Character;
					bool flag2 = TransferTroopToPartyPatch.LimitedTroopTypes.Contains(character.StringId);
					if (flag2)
					{
						PlayerBodyguardBehavior playerBodyguard = TKCampaign.Current.PlayerBodyguard;
						int bodyguardCountLimit = playerBodyguard.GetBodyguardCountLimit();
						int bodyguardCount = playerBodyguard.GetBodyguardCount();
						int num = bodyguardCountLimit - bodyguardCount;
						bool flag3 = command.TotalNumber > num;
						if (flag3)
						{
							InformationManager.DisplayMessage(new InformationMessage(string.Format("最多只能携带{0}个亲卫!", bodyguardCountLimit), Colors.Red));
							return false;
						}
					}
				}
				result = true;
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("TransferTroopToPartyPatch|Prefix has err:{0}", arg));
				result = true;
			}
			return result;
		}

		// Token: 0x040000AB RID: 171
		private static readonly HashSet<string> LimitedTroopTypes = new HashSet<string>
		{
			TKCharacterObjectHelper.BodyguardCharacterId
		};
	}
}
