using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200000F RID: 15
	public class ShipPlacementDetachment : IDetachment
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00005033 File Offset: 0x00003233
		public MBReadOnlyList<Formation> UserFormations
		{
			get
			{
				return this._userFormations;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000503B File Offset: 0x0000323B
		public bool IsLoose
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600007C RID: 124 RVA: 0x0000503E File Offset: 0x0000323E
		public bool IsActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00005041 File Offset: 0x00003241
		public bool HasAgent
		{
			get
			{
				return this.CountOfAgents > 0;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000504C File Offset: 0x0000324C
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00005054 File Offset: 0x00003254
		public int CountOfAgents { get; private set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000505D File Offset: 0x0000325D
		public bool HasAvailableSlots
		{
			get
			{
				return this._shipPlacementPositions.Count > this.CountOfAgents;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00005072 File Offset: 0x00003272
		public bool IsTickRequired
		{
			get
			{
				return this._isTickRequired || this._placementDetachmentTimer.Check(false);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000508C File Offset: 0x0000328C
		public ShipPlacementDetachment(in MissionShip ownerShip)
		{
			this._ownerShip = ownerShip;
			this._userFormations = new MBList<Formation>();
			this._shipPlacementPositions = new MBList<ShipPlacementDetachment.ShipPlacementPosition>();
			float num = 0f;
			foreach (MatrixFrame matrixFrame in ownerShip.OuterDeckLocalFrames)
			{
				num += matrixFrame.origin.z;
			}
			foreach (MatrixFrame matrixFrame2 in ownerShip.InnerDeckLocalFrames)
			{
				num += matrixFrame2.origin.z;
			}
			foreach (MatrixFrame matrixFrame3 in ownerShip.CrewSpawnLocalFrames)
			{
				num += matrixFrame3.origin.z;
			}
			int num2 = ownerShip.OuterDeckLocalFrames.Count + ownerShip.InnerDeckLocalFrames.Count + ownerShip.CrewSpawnLocalFrames.Count;
			float num3 = num / (float)((num2 > 0) ? num2 : 1);
			foreach (MatrixFrame matrixFrame4 in ownerShip.OuterDeckLocalFrames)
			{
				this._shipPlacementPositions.Add(new ShipPlacementDetachment.ShipPlacementPosition(matrixFrame4, true, matrixFrame4.origin.z - num3 >= 1f));
			}
			foreach (MatrixFrame matrixFrame5 in ownerShip.InnerDeckLocalFrames)
			{
				this._shipPlacementPositions.Add(new ShipPlacementDetachment.ShipPlacementPosition(matrixFrame5, false, matrixFrame5.origin.z - num3 >= 1f));
			}
			foreach (MatrixFrame matrixFrame6 in ownerShip.CrewSpawnLocalFrames)
			{
				this._shipPlacementPositions.Add(new ShipPlacementDetachment.ShipPlacementPosition(matrixFrame6, false, matrixFrame6.origin.z - num3 >= 1f));
			}
			this._agents = new Agent[this._shipPlacementPositions.Count];
			this._boardingDirection = Vec2.Zero;
			this._placementDetachmentTimer = new MissionTimer(5f);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00005350 File Offset: 0x00003550
		public void AddAgent(Agent agent, int slotIndex, Agent.AIScriptedFrameFlags customFlags = 0)
		{
			this._agents[slotIndex] = agent;
			int countOfAgents = this.CountOfAgents;
			this.CountOfAgents = countOfAgents + 1;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00005378 File Offset: 0x00003578
		public void AddAgentAtSlotIndex(Agent agent, int slotIndex)
		{
			this._agents[slotIndex] = agent;
			int countOfAgents = this.CountOfAgents;
			this.CountOfAgents = countOfAgents + 1;
			this._shipPlacementPositions[slotIndex].SetAgent(agent);
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.DetachUnit(agent, true);
			}
			agent.Detachment = this;
			agent.SetDetachmentWeight(1f);
			agent.SetDetachmentIndex(slotIndex);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000053DC File Offset: 0x000035DC
		public void AddAgent(Agent agent)
		{
			for (int i = 0; i < this._agents.Length; i++)
			{
				if (this._agents[i] == null)
				{
					this.AddAgentAtSlotIndex(agent, i);
					return;
				}
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000540F File Offset: 0x0000360F
		void IDetachment.FormationStartUsing(Formation formation)
		{
			this._userFormations.Add(formation);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000541D File Offset: 0x0000361D
		void IDetachment.FormationStopUsing(Formation formation)
		{
			this._userFormations.Remove(formation);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000542C File Offset: 0x0000362C
		public bool IsUsedByFormation(Formation formation)
		{
			return this._userFormations.Contains(formation);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000543A File Offset: 0x0000363A
		Agent IDetachment.GetMovingAgentAtSlotIndex(int slotIndex)
		{
			if (slotIndex >= this._agents.Length)
			{
				return null;
			}
			return this._agents[slotIndex];
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005451 File Offset: 0x00003651
		void IDetachment.GetSlotIndexWeightTuples(List<ValueTuple<int, float>> slotIndexWeightTuples)
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005453 File Offset: 0x00003653
		bool IDetachment.IsSlotAtIndexAvailableForAgent(int slotIndex, Agent agent)
		{
			return false;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005456 File Offset: 0x00003656
		bool IDetachment.IsAgentEligible(Agent agent)
		{
			return agent.Detachment == this;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005461 File Offset: 0x00003661
		void IDetachment.UnmarkDetachment()
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005463 File Offset: 0x00003663
		bool IDetachment.IsDetachmentRecentlyEvaluated()
		{
			return true;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005466 File Offset: 0x00003666
		void IDetachment.MarkSlotAtIndex(int slotIndex)
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005468 File Offset: 0x00003668
		bool IDetachment.IsAgentUsingOrInterested(Agent agent)
		{
			return agent.DetachmentIndex >= 0 && agent.DetachmentIndex < this._agents.Length && this._agents[agent.DetachmentIndex] == agent;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005498 File Offset: 0x00003698
		void IDetachment.OnFormationLeave(Formation formation)
		{
			for (int i = this._agents.Length - 1; i >= 0; i--)
			{
				Agent agent = this._agents[i];
				if (agent != null && agent.Formation == formation && !agent.IsPlayerControlled)
				{
					this._agents[i] = null;
					int countOfAgents = this.CountOfAgents;
					this.CountOfAgents = countOfAgents - 1;
					agent.SetCrouchMode(false);
					agent.EnforceShieldUsage(-1);
					agent.DisableScriptedMovement();
					agent.DisableScriptedCombatMovement();
					formation.AttachUnit(agent);
				}
			}
			for (int j = 0; j < this._shipPlacementPositions.Count; j++)
			{
				this._shipPlacementPositions[j].ResetPlacementPosition();
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005538 File Offset: 0x00003738
		public bool IsStandingPointAvailableForAgent(Agent agent)
		{
			return false;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000553B File Offset: 0x0000373B
		public List<float> GetTemplateCostsOfAgent(Agent candidate, List<float> oldValue)
		{
			return oldValue;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000553E File Offset: 0x0000373E
		float IDetachment.GetExactCostOfAgentAtSlot(Agent candidate, int slotIndex)
		{
			return float.MaxValue;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005545 File Offset: 0x00003745
		public float GetTemplateWeightOfAgent(Agent candidate)
		{
			return float.MaxValue;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000554C File Offset: 0x0000374C
		public float? GetWeightOfAgentAtNextSlot(List<Agent> newAgents, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00005568 File Offset: 0x00003768
		public float? GetWeightOfAgentAtNextSlot(List<ValueTuple<Agent, float>> agentTemplateScores, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005581 File Offset: 0x00003781
		public float? GetWeightOfAgentAtOccupiedSlot(Agent detachedAgent, List<Agent> newAgents, out Agent match)
		{
			match = null;
			return new float?(float.MaxValue);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005590 File Offset: 0x00003790
		public void RemoveAgent(Agent agent)
		{
			this._agents[agent.DetachmentIndex] = null;
			int countOfAgents = this.CountOfAgents;
			this.CountOfAgents = countOfAgents - 1;
			this._shipPlacementPositions[agent.DetachmentIndex].RemoveAgent();
			agent.SetCrouchMode(false);
			agent.EnforceShieldUsage(-1);
			agent.DisableScriptedMovement();
			agent.DisableScriptedCombatMovement();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000055EB File Offset: 0x000037EB
		public int GetNumberOfUsableSlots()
		{
			return this._shipPlacementPositions.Count - this.CountOfAgents;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000055FF File Offset: 0x000037FF
		public void SetUnderMissileFire(bool isUnderMissileFire)
		{
			if (this._isUnderMissileFire != isUnderMissileFire)
			{
				this._isUnderMissileFire = isUnderMissileFire;
				this._isTickRequired = true;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005618 File Offset: 0x00003818
		public void SetBoarding(bool isBoarding, Vec2 localDir)
		{
			if (this._isBoarding != isBoarding || (this._boardingDirection.IsNonZero() && !localDir.IsNonZero()) || (!this._boardingDirection.IsNonZero() && localDir.IsNonZero()))
			{
				if (!isBoarding || !localDir.IsNonZero())
				{
					for (int i = 0; i < this._shipPlacementPositions.Count; i++)
					{
						this._shipPlacementPositions[i].ResetExtraPosition();
					}
				}
				this._isBoarding = isBoarding;
				this._boardingDirection = localDir;
				this._isTickRequired = true;
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000056A4 File Offset: 0x000038A4
		public void Tick()
		{
			float num = 0f;
			int num2 = -1;
			float num3 = float.MaxValue;
			int num4 = -1;
			ShipPlacementDetachment.PositionCondition positionCondition = ShipPlacementDetachment.PositionCondition.Any;
			bool flag = false;
			float num5 = 0f;
			float num6 = 0f;
			ShipPlacementDetachment.PositionCondition positionCondition2 = ShipPlacementDetachment.PositionCondition.Any;
			bool flag2 = false;
			for (int i = 0; i < this._shipPlacementPositions.Count; i++)
			{
				if (this._isBoarding)
				{
					this._shipPlacementPositions[i].CalculateBoardingScore(this._boardingDirection, out num6, out num5, out positionCondition2, out flag2);
				}
				else if (this._isUnderMissileFire)
				{
					this._shipPlacementPositions[i].CalculateUnderMissileFireScore(out num6, out num5, out positionCondition2);
				}
				else
				{
					this._shipPlacementPositions[i].CalculateDefaultScore(out num6, out num5, out positionCondition2);
				}
				if (num5 > num)
				{
					num = num5;
					num2 = i;
					positionCondition = positionCondition2;
					flag = flag2;
				}
			}
			for (int j = 0; j < this._shipPlacementPositions.Count; j++)
			{
				if (this._shipPlacementPositions[j].AssignedAgent != null && !this._shipPlacementPositions[j].LentToOtherFrame && ShipPlacementDetachment.CheckCondition(positionCondition, this._shipPlacementPositions[j].AssignedAgent))
				{
					if (this._isBoarding)
					{
						this._shipPlacementPositions[j].CalculateBoardingScore(this._boardingDirection, out num6, out num5, out positionCondition2, out flag2);
					}
					else if (this._isUnderMissileFire)
					{
						this._shipPlacementPositions[j].CalculateUnderMissileFireScore(out num6, out num5, out positionCondition2);
					}
					else
					{
						this._shipPlacementPositions[j].CalculateDefaultScore(out num6, out num5, out positionCondition2);
					}
					if (num6 < num3)
					{
						num3 = num6;
						num4 = j;
					}
				}
			}
			if (num2 != num4 && num2 > -1 && num4 > -1 && num > num3)
			{
				Agent assignedAgent = this._shipPlacementPositions[num2].AssignedAgent;
				Agent assignedAgent2 = this._shipPlacementPositions[num4].AssignedAgent;
				if (flag)
				{
					this._shipPlacementPositions[num4].LendToExtraPosition(num2);
					this._shipPlacementPositions[num2].SetExtraAgent(assignedAgent2);
				}
				else
				{
					this._shipPlacementPositions[num2].SetAgent(assignedAgent2);
					this._agents[num2] = assignedAgent2;
					assignedAgent2.SetDetachmentIndex(num2);
					if (assignedAgent != null)
					{
						this._shipPlacementPositions[num4].SetAgent(assignedAgent);
						this._agents[num4] = assignedAgent;
						assignedAgent.SetDetachmentIndex(num4);
					}
					else
					{
						this._shipPlacementPositions[num4].RemoveAgent();
						this._agents[num4] = null;
					}
				}
				this._isTickRequired = true;
				return;
			}
			this._isTickRequired = false;
			this._placementDetachmentTimer.Reset();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005938 File Offset: 0x00003B38
		public WorldFrame? GetAgentFrame(Agent agent)
		{
			ShipPlacementDetachment.ShipPlacementPosition shipPlacementPosition = this._shipPlacementPositions[agent.DetachmentIndex];
			if (shipPlacementPosition.LentToOtherFrame)
			{
				shipPlacementPosition = this._shipPlacementPositions[shipPlacementPosition.ExtraFrameIndex];
			}
			agent.EnforceShieldUsage((this._isUnderMissileFire && !agent.HasAnyRangedWeaponCached) ? ((shipPlacementPosition.IsOuterPos && agent.HasShieldCached) ? 5 : 4) : -1);
			MatrixFrame matrixFrame = shipPlacementPosition.LocalFrame;
			if (this._isBoarding && shipPlacementPosition.HasExtraAgent)
			{
				Vec3 vec = new Vec3(matrixFrame.origin.x, matrixFrame.origin.y + ((agent == shipPlacementPosition.AssignedAgent) ? -0.5f : 0.5f), matrixFrame.origin.z, -1f);
				matrixFrame = new MatrixFrame(ref matrixFrame.rotation, ref vec);
			}
			MatrixFrame globalFrame = this._ownerShip.GlobalFrame;
			MatrixFrame matrixFrame2 = globalFrame.TransformToParent(ref matrixFrame);
			Mat3 mat;
			if ((shipPlacementPosition.IsOuterPos && (agent.HasAnyRangedWeaponCached || this._isBoarding)) || (this._isUnderMissileFire && agent.HasShieldCached))
			{
				if (matrixFrame.origin.x > 0f)
				{
					Vec3 vec = -this._ownerShip.GlobalFrame.rotation.f;
					globalFrame = this._ownerShip.GlobalFrame;
					MatrixFrame globalFrame2 = this._ownerShip.GlobalFrame;
					mat = new Mat3(ref vec, ref globalFrame.rotation.s, ref globalFrame2.rotation.u);
				}
				else
				{
					globalFrame = this._ownerShip.GlobalFrame;
					Vec3 vec = -this._ownerShip.GlobalFrame.rotation.s;
					MatrixFrame globalFrame2 = this._ownerShip.GlobalFrame;
					mat = new Mat3(ref globalFrame.rotation.f, ref vec, ref globalFrame2.rotation.u);
				}
			}
			else
			{
				mat = matrixFrame2.rotation;
			}
			bool crouchMode;
			if (this._isUnderMissileFire && !agent.HasAnyRangedWeaponCached && !agent.HasShieldCached)
			{
				Vec3 vec = agent.Position;
				crouchMode = (vec.DistanceSquared(matrixFrame2.origin) <= 1f);
			}
			else
			{
				crouchMode = false;
			}
			agent.SetCrouchMode(crouchMode);
			return new WorldFrame?(new WorldFrame(mat, ModuleExtensions.ToWorldPosition(matrixFrame2.origin)));
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005B6C File Offset: 0x00003D6C
		public float? GetWeightOfNextSlot(BattleSideEnum side)
		{
			return null;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005B82 File Offset: 0x00003D82
		public float GetWeightOfOccupiedSlot(Agent agent)
		{
			return float.MinValue;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005B89 File Offset: 0x00003D89
		float IDetachment.GetDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005B90 File Offset: 0x00003D90
		void IDetachment.ResetEvaluation()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005B92 File Offset: 0x00003D92
		bool IDetachment.IsEvaluated()
		{
			return true;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005B95 File Offset: 0x00003D95
		void IDetachment.SetAsEvaluated()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005B97 File Offset: 0x00003D97
		float IDetachment.GetDetachmentWeightFromCache()
		{
			return float.MinValue;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005B9E File Offset: 0x00003D9E
		float IDetachment.ComputeAndCacheDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005BA8 File Offset: 0x00003DA8
		public Agent PickLastAgent()
		{
			Agent agent = null;
			for (int i = this._agents.Length - 1; i >= 0; i--)
			{
				if (this._agents[i] != null)
				{
					agent = this._agents[i];
					this.RemoveAgent(agent);
					agent.Formation.AttachUnit(agent);
					return agent;
				}
			}
			return agent;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005BF5 File Offset: 0x00003DF5
		private static bool CheckCondition(ShipPlacementDetachment.PositionCondition positionCondition, Agent checkedAgent)
		{
			switch (positionCondition)
			{
			case ShipPlacementDetachment.PositionCondition.Any:
				return true;
			case ShipPlacementDetachment.PositionCondition.RangedOrShield:
				return checkedAgent.HasShieldCached || checkedAgent.HasAnyRangedWeaponCached;
			case ShipPlacementDetachment.PositionCondition.Ranged:
				return checkedAgent.HasAnyRangedWeaponCached;
			default:
				return false;
			}
		}

		// Token: 0x0400005E RID: 94
		private readonly Agent[] _agents;

		// Token: 0x0400005F RID: 95
		private readonly MBList<Formation> _userFormations;

		// Token: 0x04000060 RID: 96
		private readonly MBList<ShipPlacementDetachment.ShipPlacementPosition> _shipPlacementPositions;

		// Token: 0x04000061 RID: 97
		private readonly MissionShip _ownerShip;

		// Token: 0x04000062 RID: 98
		private bool _isUnderMissileFire;

		// Token: 0x04000063 RID: 99
		private bool _isBoarding;

		// Token: 0x04000064 RID: 100
		private Vec2 _boardingDirection;

		// Token: 0x04000065 RID: 101
		private MissionTimer _placementDetachmentTimer;

		// Token: 0x04000066 RID: 102
		private bool _isTickRequired = true;

		// Token: 0x02000165 RID: 357
		private class ShipPlacementPosition
		{
			// Token: 0x170003A6 RID: 934
			// (get) Token: 0x060016B1 RID: 5809 RVA: 0x0009CE5D File Offset: 0x0009B05D
			// (set) Token: 0x060016B2 RID: 5810 RVA: 0x0009CE65 File Offset: 0x0009B065
			public Agent AssignedAgent { get; private set; }

			// Token: 0x170003A7 RID: 935
			// (get) Token: 0x060016B3 RID: 5811 RVA: 0x0009CE6E File Offset: 0x0009B06E
			public MatrixFrame LocalFrame { get; }

			// Token: 0x170003A8 RID: 936
			// (get) Token: 0x060016B4 RID: 5812 RVA: 0x0009CE76 File Offset: 0x0009B076
			public bool IsOuterPos { get; }

			// Token: 0x170003A9 RID: 937
			// (get) Token: 0x060016B5 RID: 5813 RVA: 0x0009CE7E File Offset: 0x0009B07E
			// (set) Token: 0x060016B6 RID: 5814 RVA: 0x0009CE86 File Offset: 0x0009B086
			public bool HasExtraAgent { get; private set; }

			// Token: 0x170003AA RID: 938
			// (get) Token: 0x060016B7 RID: 5815 RVA: 0x0009CE8F File Offset: 0x0009B08F
			public bool LentToOtherFrame
			{
				get
				{
					return this.ExtraFrameIndex >= 0;
				}
			}

			// Token: 0x170003AB RID: 939
			// (get) Token: 0x060016B8 RID: 5816 RVA: 0x0009CE9D File Offset: 0x0009B09D
			// (set) Token: 0x060016B9 RID: 5817 RVA: 0x0009CEA5 File Offset: 0x0009B0A5
			public int ExtraFrameIndex { get; private set; } = -1;

			// Token: 0x060016BA RID: 5818 RVA: 0x0009CEAE File Offset: 0x0009B0AE
			public ShipPlacementPosition(MatrixFrame frame, bool isOuterPos, bool isHighPos)
			{
				this.LocalFrame = frame;
				this.IsOuterPos = isOuterPos;
				this._isHighPos = isHighPos;
				this.HasExtraAgent = false;
				this.AssignedAgent = null;
				this._extraAgent = null;
			}

			// Token: 0x060016BB RID: 5819 RVA: 0x0009CEE7 File Offset: 0x0009B0E7
			public void RemoveAgent()
			{
				this.AssignedAgent = null;
				this._extraAgent = null;
			}

			// Token: 0x060016BC RID: 5820 RVA: 0x0009CEF7 File Offset: 0x0009B0F7
			public void LendToExtraPosition(int extraFrameIndex)
			{
				this.ExtraFrameIndex = extraFrameIndex;
			}

			// Token: 0x060016BD RID: 5821 RVA: 0x0009CF00 File Offset: 0x0009B100
			public void ResetPlacementPosition()
			{
				this.AssignedAgent = null;
				this.ResetExtraPosition();
			}

			// Token: 0x060016BE RID: 5822 RVA: 0x0009CF0F File Offset: 0x0009B10F
			public void ResetExtraPosition()
			{
				this.ExtraFrameIndex = -1;
				this.HasExtraAgent = false;
				this._extraAgent = null;
			}

			// Token: 0x060016BF RID: 5823 RVA: 0x0009CF26 File Offset: 0x0009B126
			public void SetAgent(Agent agent)
			{
				this.AssignedAgent = agent;
			}

			// Token: 0x060016C0 RID: 5824 RVA: 0x0009CF2F File Offset: 0x0009B12F
			public void SetExtraAgent(Agent agent)
			{
				this.HasExtraAgent = (agent != null);
				this._extraAgent = agent;
			}

			// Token: 0x060016C1 RID: 5825 RVA: 0x0009CF44 File Offset: 0x0009B144
			public void CalculateDefaultScore(out float resultScore, out float resultPossibleGain, out ShipPlacementDetachment.PositionCondition outGainCondition)
			{
				float num = 1f * (this.IsOuterPos ? 10f : 1f) * (this._isHighPos ? 50f : 1f);
				resultScore = ((this.AssignedAgent == null) ? 0f : (this.AssignedAgent.HasAnyRangedWeaponCached ? num : 1f));
				resultPossibleGain = num - resultScore;
				outGainCondition = ShipPlacementDetachment.PositionCondition.Ranged;
			}

			// Token: 0x060016C2 RID: 5826 RVA: 0x0009CFB0 File Offset: 0x0009B1B0
			public void CalculateUnderMissileFireScore(out float resultScore, out float resultPossibleGain, out ShipPlacementDetachment.PositionCondition outGainCondition)
			{
				float num = 1f * (this.IsOuterPos ? 50f : 1f) * (this._isHighPos ? 50f : 1f);
				if (!this.IsOuterPos && !this._isHighPos)
				{
					num = 1f;
					resultScore = ((this.AssignedAgent != null) ? num : 0f);
					resultPossibleGain = num - resultScore;
					outGainCondition = ShipPlacementDetachment.PositionCondition.Any;
					return;
				}
				if (!this._isHighPos)
				{
					num = 50f;
					outGainCondition = ShipPlacementDetachment.PositionCondition.RangedOrShield;
					resultScore = ((this.AssignedAgent == null) ? 0f : (ShipPlacementDetachment.CheckCondition(outGainCondition, this.AssignedAgent) ? 50f : 1f));
					resultPossibleGain = num - resultScore;
					return;
				}
				if (!this.IsOuterPos)
				{
					num = 50f;
					outGainCondition = ShipPlacementDetachment.PositionCondition.Ranged;
					resultScore = ((this.AssignedAgent == null) ? 0f : (ShipPlacementDetachment.CheckCondition(outGainCondition, this.AssignedAgent) ? 50f : 1f));
					resultPossibleGain = num - resultScore;
					return;
				}
				num = 250f;
				outGainCondition = ShipPlacementDetachment.PositionCondition.Ranged;
				resultScore = ((this.AssignedAgent == null) ? 0f : (ShipPlacementDetachment.CheckCondition(outGainCondition, this.AssignedAgent) ? 250f : 1f));
				resultPossibleGain = num - resultScore;
			}

			// Token: 0x060016C3 RID: 5827 RVA: 0x0009D0E4 File Offset: 0x0009B2E4
			public void CalculateBoardingScore(Vec2 boardingLocalPosition, out float resultScore, out float resultPossibleGain, out ShipPlacementDetachment.PositionCondition outGainCondition, out bool requestExtraAgent)
			{
				requestExtraAgent = false;
				if (this._isHighPos)
				{
					float num = 1f;
					if (boardingLocalPosition.IsNonZero())
					{
						if (boardingLocalPosition.x * this.LocalFrame.origin.x >= 0f)
						{
							Vec2 vec = boardingLocalPosition.Normalized();
							MatrixFrame localFrame = this.LocalFrame;
							float num2 = vec.DotProduct(localFrame.origin.AsVec2.Normalized());
							if (num2 >= 0f)
							{
								num = MathF.Clamp(num2 * 10f, 1f, 10f);
							}
						}
					}
					else
					{
						num = 10f;
					}
					float num3 = 50f * (this.IsOuterPos ? 10f : 1f) * num;
					outGainCondition = ShipPlacementDetachment.PositionCondition.Ranged;
					resultScore = ((this.AssignedAgent == null) ? 0f : (ShipPlacementDetachment.CheckCondition(outGainCondition, this.AssignedAgent) ? num3 : 1f));
					resultPossibleGain = num3 - resultScore;
					return;
				}
				float num4;
				if (boardingLocalPosition.IsNonZero())
				{
					num4 = 0.1f;
					if (boardingLocalPosition.x * this.LocalFrame.origin.x >= 0f)
					{
						Vec2 vec = boardingLocalPosition.Normalized();
						MatrixFrame localFrame = this.LocalFrame;
						num4 = MathF.Clamp((vec.DotProduct(localFrame.origin.AsVec2.Normalized()) + 1f) * 10f, 1f, 15f);
						requestExtraAgent = (this.AssignedAgent != null && this._extraAgent == null);
					}
				}
				else
				{
					num4 = 10f;
				}
				float num5 = 100f * (this.IsOuterPos ? 10f : 1f) * num4;
				outGainCondition = ShipPlacementDetachment.PositionCondition.Any;
				resultScore = ((this.AssignedAgent == null) ? 0f : ((ShipPlacementDetachment.CheckCondition(outGainCondition, this.AssignedAgent) ? num5 : (num5 * 0.1f)) + ((this._extraAgent == null) ? 0f : (ShipPlacementDetachment.CheckCondition(outGainCondition, this._extraAgent) ? num5 : (num5 * 0.1f)))));
				resultPossibleGain = num5 * (requestExtraAgent ? 2f : 1f) - resultScore;
			}

			// Token: 0x04000B29 RID: 2857
			private bool _isHighPos;

			// Token: 0x04000B2A RID: 2858
			private Agent _extraAgent;
		}

		// Token: 0x02000166 RID: 358
		private enum PositionCondition
		{
			// Token: 0x04000B31 RID: 2865
			Any,
			// Token: 0x04000B32 RID: 2866
			RangedOrShield,
			// Token: 0x04000B33 RID: 2867
			Ranged
		}
	}
}
