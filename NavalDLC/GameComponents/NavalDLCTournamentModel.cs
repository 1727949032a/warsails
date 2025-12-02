using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000123 RID: 291
	public class NavalDLCTournamentModel : TournamentModel
	{
		// Token: 0x06001332 RID: 4914 RVA: 0x000868BC File Offset: 0x00084ABC
		public override MBList<ItemObject> GetEliteRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			MBList<ItemObject> eliteRewardItems = base.BaseModel.GetEliteRewardItems(town, regularRewardMinValue, regularRewardMaxValue);
			foreach (string text in new string[]
			{
				"head_breaker_2haxe",
				"world_chopper__1haxe"
			})
			{
				ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>(text);
				if (@object != null)
				{
					eliteRewardItems.Add(@object);
				}
			}
			return eliteRewardItems;
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00086920 File Offset: 0x00084B20
		public override MBList<ItemObject> GetRegularRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			return base.BaseModel.GetRegularRewardItems(town, regularRewardMinValue, regularRewardMaxValue);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00086930 File Offset: 0x00084B30
		public override TournamentGame CreateTournament(Town town)
		{
			return base.BaseModel.CreateTournament(town);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0008693E File Offset: 0x00084B3E
		public override int GetInfluenceReward(Hero winner, Town town)
		{
			return base.BaseModel.GetInfluenceReward(winner, town);
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0008694D File Offset: 0x00084B4D
		public override int GetNumLeaderboardVictoriesAtGameStart()
		{
			return base.BaseModel.GetNumLeaderboardVictoriesAtGameStart();
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0008695A File Offset: 0x00084B5A
		public override Equipment GetParticipantArmor(CharacterObject participant)
		{
			return base.BaseModel.GetParticipantArmor(participant);
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x00086968 File Offset: 0x00084B68
		public override int GetRenownReward(Hero winner, Town town)
		{
			return base.BaseModel.GetRenownReward(winner, town);
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x00086977 File Offset: 0x00084B77
		[return: TupleElementNames(new string[]
		{
			"skill",
			"xp"
		})]
		public override ValueTuple<SkillObject, int> GetSkillXpGainFromTournament(Town town)
		{
			return base.BaseModel.GetSkillXpGainFromTournament(town);
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x00086985 File Offset: 0x00084B85
		public override float GetTournamentEndChance(TournamentGame tournament)
		{
			return base.BaseModel.GetTournamentEndChance(tournament);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x00086993 File Offset: 0x00084B93
		public override float GetTournamentSimulationScore(CharacterObject character)
		{
			return base.BaseModel.GetTournamentSimulationScore(character);
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x000869A1 File Offset: 0x00084BA1
		public override float GetTournamentStartChance(Town town)
		{
			return base.BaseModel.GetTournamentStartChance(town);
		}
	}
}
