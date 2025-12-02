using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000092 RID: 146
	public class ShipActuators
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x00043201 File Offset: 0x00041401
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x00043209 File Offset: 0x00041409
		public float VisualRudderLocalRotation { get; private set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00043212 File Offset: 0x00041412
		public MBReadOnlyList<MissionSail> Sails
		{
			get
			{
				return this._sails;
			}
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0004321C File Offset: 0x0004141C
		public ShipActuators(MissionShip ownerShip)
		{
			this._ownerMissionShip = ownerShip;
			this._cachedOwnerScene = ownerShip.GameEntity.Scene;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this.OnShipObjectUpdated();
			this._rowersPhase = 3.1415927f;
			this._evenCycle = true;
			this._nearbyShips = new MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>>();
			this._timeLeftToUpdateNearbyShips = 0f;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x000432D6 File Offset: 0x000414D6
		public void OnShipObjectUpdated()
		{
			this.LoadRudder();
			this.LoadOars();
			this.LoadSails();
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x000432EC File Offset: 0x000414EC
		public ShipForceRecord OnParallelFixedTick(float fixedDt, in ShipActuatorRecord actuatorInput)
		{
			MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
			TWSharedMutexReadLock twsharedMutexReadLock;
			twsharedMutexReadLock..ctor(Scene.PhysicsAndRayCastLock);
			Vec3 linearVelocityMT;
			Vec3 angularVelocityMT;
			try
			{
				linearVelocityMT = GameEntityPhysicsExtensions.GetLinearVelocityMT(this._ownerMissionShip.GameEntity);
				angularVelocityMT = GameEntityPhysicsExtensions.GetAngularVelocityMT(this._ownerMissionShip.GameEntity);
			}
			finally
			{
				twsharedMutexReadLock.Dispose();
			}
			float shipForwardSpeed = Vec3.DotProduct(linearVelocityMT, bodyWorldTransform.rotation.f);
			this.FixedUpdateRowers(fixedDt, actuatorInput, bodyWorldTransform, shipForwardSpeed);
			if (this._sails.Count > 0)
			{
				this.FixedUpdateSails(fixedDt, actuatorInput, linearVelocityMT, angularVelocityMT);
			}
			this.FixedUpdateRudder(fixedDt, actuatorInput, bodyWorldTransform, linearVelocityMT, shipForwardSpeed);
			MBReadOnlyList<ShipForce> leftOarForces = this._leftOarForces;
			MBReadOnlyList<ShipForce> rightOarForces = this._rightOarForces;
			MBReadOnlyList<ShipForce> sailForces = this._sailForces;
			return new ShipForceRecord(leftOarForces, rightOarForces, ref sailForces, ref this._rudderShipForce);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000433C4 File Offset: 0x000415C4
		public void OnTickParallel(float dt)
		{
			this.OnTickRowers(dt);
			this.OnTickRudder(dt);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000433D4 File Offset: 0x000415D4
		private void CalculateOarSoundPositionsAndParams()
		{
			if (this._ownerMissionShip.ShouldUpdateSoundPos)
			{
				if (this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators > 0.01f)
				{
					MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
					for (int i = 0; i < 2; i++)
					{
						if (this._rowingSoundEventData[i].NumberOfActiveOars > 0)
						{
							MBList<ShipForce> mblist = (i == 0) ? this._leftOarForces : this._rightOarForces;
							float num = (i == 0) ? this._leftOarsPhaseController.VisualPhase : this._rightOarsPhaseController.VisualPhase;
							ShipForce shipForce = mblist[this._rowingSoundEventData[i].ClosestOarIndex];
							Vec3 vec = bodyWorldTransform.TransformToParent(ref shipForce.LocalPosition);
							shipForce = mblist[this._rowingSoundEventData[i].FurthestOarIndex];
							Vec3 vec2 = bodyWorldTransform.TransformToParent(ref shipForce.LocalPosition);
							this._rowingSoundEventData[i].RowingSoundEventPositions = this.CalculateRowingSoundPosition(vec, vec2);
							if (MBMath.IsBetweenInclusive(num, -1.3962634f, 1.3962634f))
							{
								if (!this._rowingSoundEventData[i].IsOarsInWater)
								{
									this._rowingSoundEventData[i].SoundEventRowingPowerParam = this.CalculateOarRowingPowerSoundParameter((OarSidePhaseController.OarSide)i, this._rowingSoundEventData[i].RowingSoundEventPositions);
									if (this._rowingSoundEventData[i].SoundEventRowingPowerParam > 0f)
									{
										this._rowingSoundEventData[i].ShouldTriggerOarSound = true;
										this._rowingSoundEventData[i].IsOarsInWater = true;
									}
								}
							}
							else
							{
								this._rowingSoundEventData[i].IsOarsInWater = false;
							}
						}
					}
					return;
				}
				this._rowingSoundEventData[0].IsOarsInWater = false;
				this._rowingSoundEventData[0].ShouldTriggerOarSound = false;
				this._rowingSoundEventData[1].IsOarsInWater = false;
				this._rowingSoundEventData[1].ShouldTriggerOarSound = false;
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000435C8 File Offset: 0x000417C8
		internal void Update(float dt)
		{
			for (int i = 0; i < this._sails.Count; i++)
			{
				this._sails[i].Update(dt);
			}
			this.UpdateSoundEventPositions();
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00043604 File Offset: 0x00041804
		private void FixedUpdateSails(float fixedDt, in ShipActuatorRecord actuatorInput, in Vec3 shipLinearVelocityGlobal, in Vec3 shipAngularVelocityGlobal)
		{
			for (int i = 0; i < this._sails.Count; i++)
			{
				MissionSail missionSail = this._sails[i];
				missionSail.FixedUpdate(fixedDt, actuatorInput, shipLinearVelocityGlobal, shipAngularVelocityGlobal);
				this._sailForces[i] = missionSail.Force;
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00043654 File Offset: 0x00041854
		private void UpdateSoundEventPositions()
		{
			if (this._ownerMissionShip.ShouldUpdateSoundPos)
			{
				if (this._rudderSoundEvent == null)
				{
					this._rudderSoundEvent = SoundEvent.CreateEvent(ShipActuators._rudderSoundEventId, this._cachedOwnerScene);
					this._shipPresenceSoundEvent = SoundEvent.CreateEvent(ShipActuators._shipPresenceSoundEventId, this._cachedOwnerScene);
					this._rudderSoundEvent.Play();
					this._shipPresenceSoundEvent.Play();
				}
				for (int i = 0; i < 2; i++)
				{
					if (this._rowingSoundEventData[i].ShouldTriggerOarSound)
					{
						SoundEvent oarsSoundEvents = this._rowingSoundEventData[i].OarsSoundEvents;
						if (oarsSoundEvents != null)
						{
							oarsSoundEvents.Stop();
						}
						this._rowingSoundEventData[i].OarsSoundEvents = SoundEvent.CreateEvent(ShipActuators._rowingSoundEventIds[i], this._cachedOwnerScene);
						this._rowingSoundEventData[i].OarsSoundEvents.SetParameter("RowingPower", this._rowingSoundEventData[i].SoundEventRowingPowerParam);
						this._rowingSoundEventData[i].OarsSoundEvents.SetParameter("OarsmanLevel", (float)this._rowingSoundEventData[i].NumberOfActiveOars);
						this._rowingSoundEventData[i].OarsSoundEvents.SetPosition(this._rowingSoundEventData[i].RowingSoundEventPositions);
						this._rowingSoundEventData[i].OarsSoundEvents.Play();
						this._rowingSoundEventData[i].ShouldTriggerOarSound = false;
					}
					else
					{
						SoundEvent oarsSoundEvents2 = this._rowingSoundEventData[i].OarsSoundEvents;
						if (oarsSoundEvents2 != null)
						{
							oarsSoundEvents2.SetPosition(this._rowingSoundEventData[i].RowingSoundEventPositions);
						}
					}
				}
				MatrixFrame globalFrame = this._ownerMissionShip.GlobalFrame;
				Vec3 centerOfMass = this._ownerMissionShip.GameEntity.CenterOfMass;
				Vec3 position = globalFrame.TransformToParent(ref centerOfMass);
				position.z += 3f;
				this._shipPresenceSoundEvent.SetPosition(position);
				this._shipPresenceSoundEvent.SetParameter("ForceContinuous", this._shipPresenceSoundParam);
				this._rudderSoundEvent.SetPosition(globalFrame.TransformToParent(ref this._rudderShipForce.LocalPosition));
				this._rudderSoundEvent.SetParameter("RudderStress", this._rudderStressSoundParam);
				return;
			}
			SoundEvent oarsSoundEvents3 = this._rowingSoundEventData[0].OarsSoundEvents;
			if (oarsSoundEvents3 != null)
			{
				oarsSoundEvents3.Stop();
			}
			SoundEvent oarsSoundEvents4 = this._rowingSoundEventData[1].OarsSoundEvents;
			if (oarsSoundEvents4 != null)
			{
				oarsSoundEvents4.Stop();
			}
			SoundEvent rudderSoundEvent = this._rudderSoundEvent;
			if (rudderSoundEvent != null)
			{
				rudderSoundEvent.Stop();
			}
			SoundEvent shipPresenceSoundEvent = this._shipPresenceSoundEvent;
			if (shipPresenceSoundEvent != null)
			{
				shipPresenceSoundEvent.Stop();
			}
			this._rowingSoundEventData[0].OarsSoundEvents = null;
			this._rowingSoundEventData[1].OarsSoundEvents = null;
			this._rudderSoundEvent = null;
			this._shipPresenceSoundEvent = null;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0004391C File Offset: 0x00041B1C
		private Vec3 CalculateRowingSoundPosition(in Vec3 closestOarGlobalPos, in Vec3 furthestOarGlobalPos)
		{
			Vec3 origin = SoundManager.GetListenerFrame().origin;
			Vec3 vec = furthestOarGlobalPos - closestOarGlobalPos;
			float num = Vec3.DotProduct(origin - closestOarGlobalPos, vec) / vec.LengthSquared;
			return closestOarGlobalPos + MathF.Clamp(num, 0f, 1f) * vec;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00043980 File Offset: 0x00041B80
		private float CalculateOarRowingPowerSoundParameter(OarSidePhaseController.OarSide oarSide, in Vec3 soundPos)
		{
			MBList<ShipForce> mblist = null;
			MBList<ValueTuple<GameEntity, MissionOar>> mblist2 = null;
			if (oarSide != OarSidePhaseController.OarSide.Left)
			{
				if (oarSide == OarSidePhaseController.OarSide.Right)
				{
					mblist = this._rightOarForces;
					mblist2 = this._rightSideOars;
				}
			}
			else
			{
				mblist = this._leftOarForces;
				mblist2 = this._leftSideOars;
			}
			MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
			float num = 0f;
			float num2 = 0f;
			float num3 = -1f;
			for (int i = 0; i < mblist.Count; i++)
			{
				float num4 = mblist2[i].Item2.IsExtracted ? 5000f : 0f;
				Vec3 vec = soundPos;
				float num5 = vec.Distance(bodyWorldTransform.TransformToParent(ref mblist[i].LocalPosition));
				if (num5 < 0.010000001f && num4 > 0f)
				{
					num3 = num4;
					break;
				}
				if (num5 > 0.010000001f)
				{
					float num6 = 1f / num5;
					num += num6 * num4;
					num2 += num6;
				}
			}
			if (num3 == -1f && num2 != 0f)
			{
				num3 = num / num2;
			}
			return MathF.Min(num3 * 0.1f, 500f);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00043AAC File Offset: 0x00041CAC
		private void LoadOars()
		{
			MBList<ShipOarDeck> mblist = MBExtensions.CollectScriptComponentsIncludingChildrenRecursive<ShipOarDeck>(this._ownerMissionShip.GameEntity);
			this._leftOarsPhaseController = new OarSidePhaseController(this._ownerMissionShip, OarSidePhaseController.OarSide.Left);
			this._leftSideOars.Clear();
			this._leftOarForces.Clear();
			this._rightOarsPhaseController = new OarSidePhaseController(this._ownerMissionShip, OarSidePhaseController.OarSide.Right);
			this._rightSideOars.Clear();
			this._rightOarForces.Clear();
			this._maxOarLength = 0f;
			for (int i = 0; i < mblist.Count; i++)
			{
				ShipOarDeck shipOarDeck = mblist[i];
				OarDeckParameters parameters = shipOarDeck.GetParameters();
				this._maxOarLength = MathF.Max(this._maxOarLength, parameters.OarLength);
				List<WeakGameEntity> list = shipOarDeck.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_left");
				List<WeakGameEntity> list2 = shipOarDeck.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_right");
				foreach (WeakGameEntity weakGameEntity in list)
				{
					GameEntity gameEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
					MissionOar missionOar = MissionOar.CreateShipOar(this._ownerMissionShip, gameEntity, parameters, this._leftOarsPhaseController);
					this.GetOarScriptFromEntity(weakGameEntity).InitializeOar(missionOar);
					this._leftSideOars.Add(new ValueTuple<GameEntity, MissionOar>(gameEntity, missionOar));
					this._leftOarForces.Add(ShipForce.None(ShipForce.SourceType.Oar));
				}
				foreach (WeakGameEntity weakGameEntity2 in list2)
				{
					GameEntity gameEntity2 = GameEntity.CreateFromWeakEntity(weakGameEntity2);
					MissionOar missionOar2 = MissionOar.CreateShipOar(this._ownerMissionShip, gameEntity2, parameters, this._rightOarsPhaseController);
					this.GetOarScriptFromEntity(weakGameEntity2).InitializeOar(missionOar2);
					this._rightSideOars.Add(new ValueTuple<GameEntity, MissionOar>(gameEntity2, missionOar2));
					this._rightOarForces.Add(ShipForce.None(ShipForce.SourceType.Oar));
				}
			}
			OarDeckParameters oarDeckParameters;
			OarDeckParameters averageOarDeckParameters;
			ShipActuators.GenerateAverageSideDeckParameters(out oarDeckParameters, out averageOarDeckParameters, this._leftSideOars, this._rightSideOars);
			this._leftOarsPhaseController.SetAverageOarDeckParameters(oarDeckParameters);
			this._rightOarsPhaseController.SetAverageOarDeckParameters(averageOarDeckParameters);
			this._rowingSoundEventData[0].ClosestOarIndex = 0;
			this._rowingSoundEventData[1].ClosestOarIndex = 0;
			this._rowingSoundEventData[0].FurthestOarIndex = 0;
			this._rowingSoundEventData[1].FurthestOarIndex = 0;
			this._leftSideAverageOarLocalPos = Vec3.Zero;
			this._rightSideAverageOarLocalPos = Vec3.Zero;
			for (int j = 0; j < this._leftSideOars.Count; j++)
			{
				Vec3 bladeContact = this._leftSideOars[j].Item2.BladeContact;
				if (bladeContact.DistanceSquared(this._rudderStockLocalPosition) > this._leftSideOars[this._rowingSoundEventData[0].FurthestOarIndex].Item2.BladeContact.DistanceSquared(this._rudderStockLocalPosition))
				{
					this._rowingSoundEventData[0].FurthestOarIndex = j;
				}
				this._leftSideAverageOarLocalPos += bladeContact;
			}
			this._leftSideAverageOarLocalPos /= (float)this._leftSideOars.Count;
			for (int k = 0; k < this._leftSideOars.Count; k++)
			{
				Vec3 bladeContact2 = this._leftSideOars[k].Item2.BladeContact;
				Vec3 bladeContact3 = this._leftSideOars[this._rowingSoundEventData[0].FurthestOarIndex].Item2.BladeContact;
				if (bladeContact2.DistanceSquared(bladeContact3) > this._leftSideOars[this._rowingSoundEventData[0].ClosestOarIndex].Item2.BladeContact.DistanceSquared(bladeContact3))
				{
					this._rowingSoundEventData[0].ClosestOarIndex = k;
				}
			}
			for (int l = 0; l < this._rightSideOars.Count; l++)
			{
				Vec3 bladeContact4 = this._rightSideOars[l].Item2.BladeContact;
				if (bladeContact4.DistanceSquared(this._rudderStockLocalPosition) > this._rightSideOars[this._rowingSoundEventData[1].FurthestOarIndex].Item2.BladeContact.DistanceSquared(this._rudderStockLocalPosition))
				{
					this._rowingSoundEventData[1].FurthestOarIndex = l;
				}
				this._rightSideAverageOarLocalPos += bladeContact4;
			}
			this._rightSideAverageOarLocalPos /= (float)this._rightSideOars.Count;
			for (int m = 0; m < this._rightSideOars.Count; m++)
			{
				Vec3 bladeContact5 = this._rightSideOars[m].Item2.BladeContact;
				Vec3 bladeContact6 = this._rightSideOars[this._rowingSoundEventData[1].FurthestOarIndex].Item2.BladeContact;
				if (bladeContact5.DistanceSquared(bladeContact6) > this._rightSideOars[this._rowingSoundEventData[1].ClosestOarIndex].Item2.BladeContact.DistanceSquared(bladeContact6))
				{
					this._rowingSoundEventData[1].ClosestOarIndex = m;
				}
			}
			float num = 1f;
			float oarsmenSpeedMultiplier = 1f;
			if (this._ownerMissionShip.ShipOrigin != null)
			{
				num = 1f + this._ownerMissionShip.ShipOrigin.MaxOarForceFactor;
				oarsmenSpeedMultiplier = 1f + this._ownerMissionShip.ShipOrigin.MaxOarPowerFactor;
			}
			this._oarsmenForceMultiplier = this._ownerMissionShip.MissionShipObject.OarsmenForceMultiplier * num;
			this._oarsmenSpeedMultiplier = oarsmenSpeedMultiplier;
			this._oarFrictionMultiplier = this._ownerMissionShip.MissionShipObject.OarFrictionMultiplier;
			Vec3 vec = MissionOar.ComputeBladeContactVelocityAux(oarDeckParameters, 0f, 6.2831855f, 1f);
			this._oarsTipSpeedReferenceMultiplier = MathF.Abs(this._ownerMissionShip.MissionShipObject.OarsTipSpeed / vec.y);
			this._oarAppliedForceMultiplierForStoryMission = 1f;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x000440E0 File Offset: 0x000422E0
		public void OnShipRemoved(MissionShip ship)
		{
			this._nearbyShips.Clear();
			this._timeLeftToUpdateNearbyShips = 0f;
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000440F8 File Offset: 0x000422F8
		private static OarDeckParameters GenerateAverageSideDeckParametersAux([TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> sideOars)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			foreach (ValueTuple<GameEntity, MissionOar> valueTuple in sideOars)
			{
				OarDeckParameters deckParameters = valueTuple.Item2.DeckParameters;
				num += deckParameters.VerticalBaseAngle;
				num2 += deckParameters.LateralBaseAngle;
				num3 += deckParameters.VerticalRotationAngle;
				num4 += deckParameters.LateralRotationAngle;
				num5 += deckParameters.OarLength;
				num6 += deckParameters.RetractionRate;
				num7 += deckParameters.RetractionOffset;
			}
			float num8 = 1f / (float)sideOars.Count;
			num *= num8;
			num2 *= num8;
			num3 *= num8;
			num4 *= num8;
			num5 *= num8;
			num6 *= num8;
			num7 *= num8;
			return new OarDeckParameters(num, num2, num3, num4, num5, num6, num7);
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0004420C File Offset: 0x0004240C
		private static void GenerateAverageSideDeckParameters(out OarDeckParameters leftSideAverageDeckParameters, out OarDeckParameters rightSideAverageDeckParameters, [TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> leftSideOars, [TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> rightSideOars)
		{
			leftSideAverageDeckParameters = ShipActuators.GenerateAverageSideDeckParametersAux(leftSideOars);
			rightSideAverageDeckParameters = ShipActuators.GenerateAverageSideDeckParametersAux(rightSideOars);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00044220 File Offset: 0x00042420
		private void LoadSails()
		{
			this._sails.Clear();
			this._sailForces.Clear();
			WeakGameEntity gameEntity = this._ownerMissionShip.GameEntity;
			foreach (ShipSail shipSail in this._ownerMissionShip.MissionShipObject.Sails)
			{
				string text = "sail_center_" + shipSail.Index;
				List<WeakGameEntity> list = gameEntity.CollectChildrenEntitiesWithTag(text);
				if (list.Count > 0)
				{
					SailVisual firstScriptOfType = list[0].GetFirstScriptOfType<SailVisual>();
					firstScriptOfType.SoundsEnabled = true;
					list[0].CreateAndAddScriptComponent("MissionSail", true);
					MissionSail firstScriptOfType2 = list[0].GetFirstScriptOfType<MissionSail>();
					firstScriptOfType2.InitWithVariables(shipSail, this._ownerMissionShip, firstScriptOfType);
					this._sails.Add(firstScriptOfType2);
					this._sailForces.Add(ShipForce.None());
				}
				else
				{
					Debug.FailedAssert("Unable to find a sail entity on ship prefab (" + gameEntity.GetPrefabName() + ") with tag: " + text, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\ShipActuators\\ShipActuators.cs", "LoadSails", 643);
				}
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00044368 File Offset: 0x00042568
		private void LoadRudder()
		{
			WeakGameEntity gameEntity = this._ownerMissionShip.GameEntity;
			if (this._ownerMissionShip.MissionShipObject.HasValidRudderStockPosition)
			{
				this._rudderStockLocalPosition = this._ownerMissionShip.MissionShipObject.RudderStockPosition;
				return;
			}
			List<WeakGameEntity> list = gameEntity.CollectChildrenEntitiesWithTag("rudder_stock");
			if (list.Count > 0)
			{
				this._rudderStockLocalPosition = list[0].GetFrame().origin;
				return;
			}
			Debug.FailedAssert("Stock position is not defined for ship: " + gameEntity.Name, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\ShipActuators\\ShipActuators.cs", "LoadRudder", 665);
			this._rudderStockLocalPosition = Vec3.Zero;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0004440C File Offset: 0x0004260C
		private void OnTickRowers(float dt)
		{
			this._leftOarsPhaseController.OnTick(dt);
			this._rightOarsPhaseController.OnTick(dt);
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				this._leftSideOars[i].Item2.OnTick(dt);
			}
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				this._rightSideOars[j].Item2.OnTick(dt);
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0004448C File Offset: 0x0004268C
		public static void BlendPhaseTo(ref ShipActuators.OarPhaseData phaseData, float targetPhase, float alphaInRadOverSeconds, float maxAlphaInRadOverSeconds, float fixedDt, bool toFullStop, bool isPartialStop, bool playerShip)
		{
			targetPhase = MBMath.WrapAngleSafe(targetPhase);
			float num = MathF.Abs(MBMath.GetSmallestDifferenceBetweenTwoAngles(phaseData.CurPhase, targetPhase));
			if (phaseData.LockedToTargetPhase && num > alphaInRadOverSeconds * fixedDt * 2f)
			{
				phaseData.LockedToTargetPhase = false;
			}
			bool flag = false;
			if (!phaseData.LockedToTargetPhase)
			{
				if (toFullStop)
				{
					alphaInRadOverSeconds = maxAlphaInRadOverSeconds * 1.4f;
				}
				else if (isPartialStop)
				{
					alphaInRadOverSeconds = maxAlphaInRadOverSeconds * 1.4f;
				}
				else
				{
					alphaInRadOverSeconds = maxAlphaInRadOverSeconds * 1.3f;
					flag = true;
				}
			}
			if (!phaseData.LockedToTargetPhase)
			{
				float smallestDifferenceBetweenTwoAngles = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase + alphaInRadOverSeconds * fixedDt), targetPhase);
				float smallestDifferenceBetweenTwoAngles2 = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase - alphaInRadOverSeconds * fixedDt), targetPhase);
				float smallestDifferenceBetweenTwoAngles3 = MBMath.GetSmallestDifferenceBetweenTwoAngles(phaseData.CurPhase, targetPhase);
				float num2 = flag ? 0.005f : 0.3f;
				float num3 = MathF.Abs(smallestDifferenceBetweenTwoAngles3) / alphaInRadOverSeconds;
				float num4 = (toFullStop || isPartialStop) ? 0.03f : 0.1f;
				float num5;
				if ((MathF.Abs(smallestDifferenceBetweenTwoAngles3) > 1.5707964f) ? (MathF.Sign(phaseData.LastNonZeroRevolutionRate) >= 0) : (MathF.Abs(smallestDifferenceBetweenTwoAngles) < MathF.Abs(smallestDifferenceBetweenTwoAngles2)))
				{
					if (num3 > num2)
					{
						num5 = alphaInRadOverSeconds;
					}
					else
					{
						num5 = alphaInRadOverSeconds * MathF.Max(num3 / num2, num4);
					}
				}
				else if (num3 > num2)
				{
					num5 = -alphaInRadOverSeconds;
				}
				else
				{
					num5 = -alphaInRadOverSeconds * MathF.Max(num3 / num2, num4);
				}
				if (MathF.Abs(smallestDifferenceBetweenTwoAngles3 / num5) <= 0f)
				{
					phaseData.LockedToTargetPhase = true;
				}
				float smallestDifferenceBetweenTwoAngles4 = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase + num5 * fixedDt), targetPhase);
				float smallestDifferenceBetweenTwoAngles5 = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase - num5 * fixedDt), targetPhase);
				if (smallestDifferenceBetweenTwoAngles4 * smallestDifferenceBetweenTwoAngles5 <= 0f && MathF.Abs(smallestDifferenceBetweenTwoAngles3) <= MathF.Abs(num5 * fixedDt))
				{
					phaseData.LockedToTargetPhase = true;
				}
				phaseData.CurPhase += num5 * fixedDt;
				phaseData.CurPhase = MBMath.WrapAngleSafe(phaseData.CurPhase);
			}
			if (phaseData.LockedToTargetPhase)
			{
				phaseData.CurPhase = targetPhase;
			}
			phaseData.CurPhase = MBMath.WrapAngleSafe(phaseData.CurPhase);
			float num6 = 1f;
			float num7 = 0.9599311f;
			if (!phaseData.LockedToTargetPhase && toFullStop && phaseData.CurPhase < num7 && phaseData.CurPhase > -num7)
			{
				num6 = 0f;
			}
			phaseData.CycleArcSizeMult = MathF.Lerp(phaseData.CycleArcSizeMult, num6, fixedDt * 1.2f, 1E-05f);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000446E8 File Offset: 0x000428E8
		private static float GetRowSpeedAccordingToPhase(float phase, bool forwards, bool partialTurn, bool onPointTurn)
		{
			ShipActuators.OarAnimKeyFrame[] array;
			if (onPointTurn)
			{
				array = ShipActuators.OarRowSpeedAnimationManager.OnPointTurnPhaseSpeedAnim;
				forwards = true;
			}
			else
			{
				array = (partialTurn ? ShipActuators.OarRowSpeedAnimationManager.PartialPhaseSpeedAnim : ShipActuators.OarRowSpeedAnimationManager.ForwardPhaseSpeedAnim);
			}
			float num = ((forwards ? phase : MBMath.WrapAngleSafe(6.2831855f - phase)) + 3.1415927f) / 6.2831855f;
			if (num >= 1f)
			{
				num -= 1f;
			}
			float result = 1f;
			if (forwards)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame = array[i];
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame2 = array[i + 1];
					if (oarAnimKeyFrame.KeyProgress <= num && num < oarAnimKeyFrame2.KeyProgress)
					{
						float num2 = oarAnimKeyFrame2.KeyProgress - oarAnimKeyFrame.KeyProgress;
						float num3 = (num - oarAnimKeyFrame.KeyProgress) / num2;
						result = MathF.Lerp(oarAnimKeyFrame.Speed, oarAnimKeyFrame2.Speed, num3, 1E-05f);
						break;
					}
				}
			}
			else
			{
				for (int j = array.Length - 1; j >= 1; j--)
				{
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame3 = array[j];
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame4 = array[j - 1];
					if (oarAnimKeyFrame4.KeyProgress <= num && num < oarAnimKeyFrame3.KeyProgress)
					{
						float num4 = oarAnimKeyFrame3.KeyProgress - oarAnimKeyFrame4.KeyProgress;
						float num5 = (num - oarAnimKeyFrame4.KeyProgress) / num4;
						result = MathF.Lerp(oarAnimKeyFrame4.Speed, oarAnimKeyFrame3.Speed, num5, 1E-05f);
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00044840 File Offset: 0x00042A40
		private void FixedUpdateRowers(float fixedDt, in ShipActuatorRecord actuatorInput, in MatrixFrame shipEntityGlobalFrame, float shipForwardSpeed)
		{
			if (this._ownerMissionShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Floating && this._ownerMissionShip.FireHitPoints > 0f)
			{
				this._timeLeftToUpdateNearbyShips -= fixedDt;
				if (this._timeLeftToUpdateNearbyShips < 0f)
				{
					this._timeLeftToUpdateNearbyShips = MBRandom.RandomFloatRanged(0.15f, 0.2f);
					BoundingBox physicsBoundingBoxWithChildren = this._ownerMissionShip.Physics.PhysicsBoundingBoxWithChildren;
					Vec2 vec = Vec2.Abs(physicsBoundingBoxWithChildren.max.AsVec2);
					physicsBoundingBoxWithChildren = this._ownerMissionShip.Physics.PhysicsBoundingBoxWithChildren;
					float distanceLimit = Vec2.Max(vec, Vec2.Abs(physicsBoundingBoxWithChildren.min.AsVec2)).Length + this._maxOarLength;
					this._nearbyShips.Clear();
					NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
					if (navalShipsLogic != null)
					{
						navalShipsLogic.FillClosestShips(shipEntityGlobalFrame, distanceLimit, this._nearbyShips, this._ownerMissionShip);
					}
				}
				int num = this._leftSideOars.Count + this._rightSideOars.Count;
				float num2 = (float)this.ComputeUsedOarCount() / (float)num;
				num2 = num2 * 0.9f + 0.1f;
				float num3 = 1f;
				this.FixedUpdateSideOars(fixedDt, shipEntityGlobalFrame, this._nearbyShips, this._leftSideOars, ref num3);
				this.FixedUpdateSideOars(fixedDt, shipEntityGlobalFrame, this._nearbyShips, this._rightSideOars, ref num3);
				float num4;
				float num5;
				this.UpdateRowerParameters(actuatorInput.RowerThrust, actuatorInput.RowerRotation, shipForwardSpeed, out num4, out num5);
				float num6 = (num4 >= 0f) ? this._rowersPhase : MBMath.WrapAngleSafe(6.2831855f - this._rowersPhase);
				float num7 = (num5 >= 0f) ? this._rowersPhase : MBMath.WrapAngleSafe(6.2831855f - this._rowersPhase);
				if (num4 == 0f && num5 == 0f)
				{
					num6 = 3.1415927f;
					num7 = 3.1415927f;
				}
				else if (num4 == 0f)
				{
					num6 = 3.1415927f;
				}
				else if (num5 == 0f)
				{
					num7 = 3.1415927f;
				}
				if (num4 != 0f)
				{
					this._leftPhaseData.LastNonZeroRevolutionRate = num4;
				}
				if (num5 != 0f)
				{
					this._rightPhaseData.LastNonZeroRevolutionRate = num5;
				}
				float num8 = MathF.Abs(num5);
				float num9 = MathF.Abs(num4);
				if (num8 == 1f && num9 == 1f)
				{
					this._evenCycle = true;
				}
				bool partialTurn = false;
				if (!this._evenCycle)
				{
					if (num8 < 1f && num8 > 0f)
					{
						num7 = 3.1415927f;
						partialTurn = true;
					}
					else if (num9 < 1f && num9 > 0f)
					{
						num6 = 3.1415927f;
						partialTurn = true;
					}
				}
				else if (num8 < 1f && num8 > 0f)
				{
					partialTurn = true;
				}
				else if (num9 < 1f && num9 > 0f)
				{
					partialTurn = true;
				}
				float num10 = MathF.Clamp(this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1.2f);
				bool onPointTurn = num4 * num5 < 0f;
				float num11 = ShipActuators.GetRowSpeedAccordingToPhase(num6, num4 >= 0f, partialTurn, onPointTurn);
				float num12 = ShipActuators.GetRowSpeedAccordingToPhase(num7, num5 >= 0f, partialTurn, onPointTurn);
				if (num8 < 1f && num8 > 0f)
				{
					num12 = float.MaxValue;
				}
				else if (num9 < 1f && num9 > 0f)
				{
					num11 = float.MaxValue;
				}
				float num13 = MathF.Min(num11, num12);
				float num14 = 6.2831855f * this._oarsTipSpeedReferenceMultiplier * this._oarsmenSpeedMultiplier;
				num14 *= num13;
				float num15;
				if (num4 == 0f && num5 == 0f)
				{
					num15 = 0f;
				}
				else
				{
					num15 = MathF.Lerp(this._lastFramePhaseRate, num14, 5f * fixedDt, 1E-05f);
				}
				ValueTuple<float, float> valueTuple = this.ComputeAverageOarTipPointForwardVelocities();
				float item = valueTuple.Item1;
				float item2 = valueTuple.Item2;
				float maxTipSpeed = this._ownerMissionShip.MissionShipObject.OarsTipSpeed / MathF.Max(num10, 0.5f);
				ValueTuple<float, float> valueTuple2 = this._leftOarsPhaseController.ComputeForceAndSlowDownFactor(num4, item, num6, num15, this._oarsmenForceMultiplier * num3, this._oarFrictionMultiplier * num10, maxTipSpeed);
				float item3 = valueTuple2.Item1;
				float item4 = valueTuple2.Item2;
				ValueTuple<float, float> valueTuple3 = this._rightOarsPhaseController.ComputeForceAndSlowDownFactor(num5, item2, num7, num15, this._oarsmenForceMultiplier * num3, this._oarFrictionMultiplier * num10, maxTipSpeed);
				float item5 = valueTuple3.Item1;
				float item6 = valueTuple3.Item2;
				float num16 = MathF.Min(item4, item6);
				num15 *= num16;
				this._lastFramePhaseRate = num15;
				this._rowersPhase += num15 * fixedDt;
				if (this._rowersPhase >= 3.1415927f)
				{
					this._evenCycle = !this._evenCycle;
				}
				this._rowersPhase = MBMath.WrapAngleSafe(this._rowersPhase);
				float num17 = num15;
				float num18 = num15;
				if (num4 == 0f)
				{
					num17 = 0f;
				}
				else if (num5 == 0f)
				{
					num18 = 0f;
				}
				bool isPartialStop = false;
				bool isPartialStop2 = false;
				if (!this._evenCycle)
				{
					if (num8 < 1f && num8 > 0f)
					{
						num18 = 0f;
						num7 = 3.1415927f;
						isPartialStop2 = true;
					}
					else if (num9 < 1f && num9 > 0f)
					{
						num17 = 0f;
						num6 = 3.1415927f;
						isPartialStop = true;
					}
				}
				else
				{
					if (num5 < 1f && num5 > 0f && this._rowersPhase > 1.5707964f)
					{
						num7 = 3.1415927f;
						isPartialStop2 = true;
					}
					else if (num5 > -1f && num5 < 0f && this._rowersPhase > 1.5707964f)
					{
						num7 = 3.1415927f;
						isPartialStop2 = true;
					}
					if (num4 < 1f && num4 > 0f && this._rowersPhase > 1.5707964f)
					{
						num6 = 3.1415927f;
						isPartialStop = true;
					}
					else if (num4 > -1f && num4 < 0f && this._rowersPhase > 1.5707964f)
					{
						num6 = 3.1415927f;
						isPartialStop = true;
					}
				}
				bool toFullStop = false;
				if (num4 == 0f && num5 == 0f)
				{
					toFullStop = true;
					this._rowersPhase = 3.1415927f;
				}
				ShipActuators.BlendPhaseTo(ref this._leftPhaseData, num6, num17, num14, fixedDt, toFullStop, isPartialStop, this._ownerMissionShip.IsPlayerShip);
				ShipActuators.BlendPhaseTo(ref this._rightPhaseData, num7, num18, num14, fixedDt, toFullStop, isPartialStop2, this._ownerMissionShip.IsPlayerShip);
				this._leftOarsPhaseController.SetPhaseData(this._leftPhaseData.CurPhase, num17, this._leftPhaseData.CycleArcSizeMult);
				this._rightOarsPhaseController.SetPhaseData(this._rightPhaseData.CurPhase, num18, this._rightPhaseData.CycleArcSizeMult);
				Vec3 f = shipEntityGlobalFrame.rotation.f;
				f.z = 0f;
				f.Normalize();
				this._rowingSoundEventData[0].NumberOfActiveOars = 0;
				this._rowingSoundEventData[1].NumberOfActiveOars = 0;
				for (int i = 0; i < this._leftSideOars.Count; i++)
				{
					Vec3 bladeContact = this._leftSideOars[i].Item2.BladeContact;
					Vec3 vec2 = num2 * item3 * this._oarAppliedForceMultiplierForStoryMission * num10 * f;
					this._leftOarForces[i] = new ShipForce(ref bladeContact, ref vec2, ShipForce.SourceType.Oar, 1f);
					ShipActuators.RowingSoundEventData[] rowingSoundEventData = this._rowingSoundEventData;
					int num19 = 0;
					rowingSoundEventData[num19].NumberOfActiveOars = rowingSoundEventData[num19].NumberOfActiveOars + (this._leftSideOars[i].Item2.IsExtracted ? 1 : 0);
				}
				for (int j = 0; j < this._rightSideOars.Count; j++)
				{
					Vec3 bladeContact2 = this._rightSideOars[j].Item2.BladeContact;
					Vec3 vec3 = num2 * item5 * this._oarAppliedForceMultiplierForStoryMission * num10 * f;
					this._rightOarForces[j] = new ShipForce(ref bladeContact2, ref vec3, ShipForce.SourceType.Oar, 1f);
					ShipActuators.RowingSoundEventData[] rowingSoundEventData2 = this._rowingSoundEventData;
					int num20 = 1;
					rowingSoundEventData2[num20].NumberOfActiveOars = rowingSoundEventData2[num20].NumberOfActiveOars + (this._rightSideOars[j].Item2.IsExtracted ? 1 : 0);
				}
				this.CalculateOarSoundPositionsAndParams();
				return;
			}
			this.StopRovers();
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00045048 File Offset: 0x00043248
		private void StopRovers()
		{
			this._leftOarsPhaseController.Stop();
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				this._leftOarForces[i] = ShipForce.None();
			}
			this._rightOarsPhaseController.Stop();
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				this._rightOarForces[j] = ShipForce.None();
			}
			for (int k = 0; k < 2; k++)
			{
				SoundEvent oarsSoundEvents = this._rowingSoundEventData[k].OarsSoundEvents;
				if (oarsSoundEvents != null)
				{
					oarsSoundEvents.Stop();
				}
				this._rowingSoundEventData[k].OarsSoundEvents = null;
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000450F4 File Offset: 0x000432F4
		private void FixedUpdateRudder(float fixedDt, in ShipActuatorRecord actuatorInput, in MatrixFrame shipEntityGlobalFrame, in Vec3 shipLinearVelocityGlobal, float shipForwardSpeed)
		{
			Vec3 u = shipEntityGlobalFrame.rotation.u;
			MatrixFrame matrixFrame = shipEntityGlobalFrame;
			Vec3 vec = matrixFrame.TransformToParent(ref this._rudderStockLocalPosition);
			Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = GameEntityPhysicsExtensions.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this._ownerMissionShip.GameEntity, vec);
			Mat3 rotation = shipEntityGlobalFrame.rotation;
			Vec3 vec2 = rotation.TransformToLocal(ref linearVelocityAtGlobalPointForEntityWithDynamicBody);
			float lengthSquared = vec2.LengthSquared;
			if (lengthSquared < 16f)
			{
				if (lengthSquared <= 1f)
				{
					vec2 = Vec3.Zero;
				}
				else
				{
					float length = vec2.Length;
					float num = 1f - (length - 1f) / 3f;
					vec2 = Vec3.Lerp(vec2, new Vec3(0f, (float)MathF.Sign(vec2.y) * length, 0f, -1f), num);
				}
			}
			Vec3 vec3 = vec2;
			vec3.z = 0f;
			vec3 = ((vec3.LengthSquared > 0.0001f) ? vec3 : new Vec3(0f, -1f, 0f, -1f));
			vec3.Normalize();
			Vec3 vec4 = vec3;
			if (vec4.y >= 0f)
			{
				vec4 = -vec4;
			}
			float rudderRotationMax = this._ownerMissionShip.MissionShipObject.RudderRotationMax;
			float num2 = -vec4.AsVec2.AngleBetween(new Vec2(0f, -1f));
			float num3 = 0.8f;
			num2 = MathF.Clamp(num2, -rudderRotationMax * num3, rudderRotationMax * num3);
			float num4 = fixedDt * this._ownerMissionShip.MissionShipObject.RudderRotationRate * 2f;
			this._lastTargetRudderStabilityLocalRotation = num2;
			if (this._lastTargetRudderStabilityLocalRotation > num2)
			{
				this._lastTargetRudderStabilityLocalRotation -= num4;
				if (this._lastTargetRudderStabilityLocalRotation < num2)
				{
					this._lastTargetRudderStabilityLocalRotation = num2;
				}
			}
			else if (this._lastTargetRudderStabilityLocalRotation < num2)
			{
				this._lastTargetRudderStabilityLocalRotation += num4;
				if (this._lastTargetRudderStabilityLocalRotation > num2)
				{
					this._lastTargetRudderStabilityLocalRotation = num2;
				}
			}
			num2 = this._lastTargetRudderStabilityLocalRotation;
			float num5 = actuatorInput.RudderRotation;
			num5 = (float)MathF.Sign(num5) * MathF.Pow(num5, 2f);
			int num6 = -MathF.Sign(num5);
			float num7 = num5 * (float)MathF.Sign((shipForwardSpeed > -1f) ? 1f : shipForwardSpeed) * this._ownerMissionShip.MissionShipObject.RudderRotationMax;
			float num8 = fixedDt * this._ownerMissionShip.MissionShipObject.RudderRotationRate * ((this._lastAddedFromInputRudderLocalRotation * num7 <= 0f) ? 1f : 1f);
			if (this._lastAddedFromInputRudderLocalRotation > num7)
			{
				this._lastAddedFromInputRudderLocalRotation -= num8;
				if (this._lastAddedFromInputRudderLocalRotation < num7)
				{
					this._lastAddedFromInputRudderLocalRotation = num7;
				}
			}
			else if (this._lastAddedFromInputRudderLocalRotation < num7)
			{
				this._lastAddedFromInputRudderLocalRotation += num8;
				if (this._lastAddedFromInputRudderLocalRotation > num7)
				{
					this._lastAddedFromInputRudderLocalRotation = num7;
				}
			}
			this._lastAddedFromInputRudderLocalRotation = MathF.Clamp(num2 + this._lastAddedFromInputRudderLocalRotation, -rudderRotationMax, rudderRotationMax) - num2;
			float num9 = MathF.Clamp(this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1f);
			float rudderSurfaceArea = this._ownerMissionShip.MissionShipObject.RudderBladeLength * this._ownerMissionShip.MissionShipObject.RudderBladeHeight;
			float rudderDeflectionCoef = this._ownerMissionShip.MissionShipObject.RudderDeflectionCoef;
			float rudderForceMax = this._ownerMissionShip.MissionShipObject.RudderForceMax;
			Vec3 vec5 = Vec3.Zero;
			float num10 = this._lastAddedFromInputRudderLocalRotation;
			int num11 = (this._lastAddedFromInputRudderLocalRotation == 0f) ? 1 : (MathF.Ceiling(MathF.Abs(this._lastAddedFromInputRudderLocalRotation) / 0.0017453292f) + 1);
			num11 = MBMath.ClampInt(num11, 1, 250);
			for (int i = 0; i <= num11; i++)
			{
				float num12 = (float)i / (float)num11 * this._lastAddedFromInputRudderLocalRotation;
				float num13 = num2 + num12;
				num13 = MathF.Clamp(num13, -rudderRotationMax, rudderRotationMax);
				ValueTuple<Vec3, Vec3> valueTuple = ShipActuators.ComputeRudderDeflectionForce(num13, vec4, vec2, vec3, rudderSurfaceArea);
				Vec3 item = valueTuple.Item1;
				Vec3 item2 = valueTuple.Item2;
				if (MathF.Sign(item2.x) == num6)
				{
					Vec3 vec6 = item + item2;
					vec6 *= MathF.Abs(u.z);
					vec6 *= rudderDeflectionCoef;
					vec6 *= num9;
					rotation = shipEntityGlobalFrame.rotation;
					vec5 = rotation.TransformToParent(ref vec6);
					num10 = num13 - num2;
					if (MathF.Abs(vec6.x) >= rudderForceMax)
					{
						vec5 *= rudderForceMax / MathF.Abs(vec6.x);
						break;
					}
				}
			}
			this._lastAddedFromInputRudderLocalRotation = num10;
			float num14 = fixedDt * this._ownerMissionShip.MissionShipObject.RudderRotationRate * 0.5f;
			if (this._lastAddedFromInputRudderLocalRotation > num10)
			{
				this._lastAddedFromInputRudderLocalRotation -= num14;
				if (this._lastAddedFromInputRudderLocalRotation < num10)
				{
					this._lastAddedFromInputRudderLocalRotation = num10;
				}
			}
			else if (this._lastAddedFromInputRudderLocalRotation < num10)
			{
				this._lastAddedFromInputRudderLocalRotation += num14;
				if (this._lastAddedFromInputRudderLocalRotation > num10)
				{
					this._lastAddedFromInputRudderLocalRotation = num10;
				}
			}
			num10 = this._lastAddedFromInputRudderLocalRotation;
			this._lastRudderLocalRotation = this._rudderLocalRotation;
			float num15 = MathF.Clamp(num2 + num10, -rudderRotationMax, rudderRotationMax);
			this._rudderLocalRotation = MathF.Lerp(this._rudderLocalRotation, num15, fixedDt * 5f, 1E-05f);
			vec5 *= 1f + this._ownerMissionShip.ShipOrigin.RudderSurfaceAreaFactor;
			Vec3 vec7;
			vec7..ctor(0f, -1f, 0f, -1f);
			vec7.RotateAboutZ(this._rudderLocalRotation);
			Vec3 vec8 = this._rudderStockLocalPosition + vec7 * (this._ownerMissionShip.MissionShipObject.RudderBladeLength * 0.5f);
			this._rudderShipForce = new ShipForce(ref vec8, ref vec5, ShipForce.SourceType.Rudder, rudderDeflectionCoef);
			this._shipPresenceSoundParam = MathF.Min(MathF.Abs(this._rudderShipForce.Force.Length / 10000f), 1f);
			this._rudderStressSoundParam = this._rudderShipForce.Force.LengthSquared / (rudderForceMax * rudderForceMax);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000456FC File Offset: 0x000438FC
		private void OnTickRudder(float dt)
		{
			float num;
			float num2;
			this._cachedOwnerScene.GetInterpolationFactorForBodyWorldTransformSmoothing(ref num, ref num2);
			this.VisualRudderLocalRotation = MathF.Lerp(this._lastRudderLocalRotation, this._rudderLocalRotation, num, 1E-05f);
			Vec3 vec = this._ownerMissionShip.GameEntity.GetGlobalFrame().TransformToParent(ref this._rudderStockLocalPosition);
			float num3 = MathF.Clamp(this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1f);
			float num4 = 0.15f * dt * num3;
			float num5 = this._shipPresenceSoundParam * 0.25f + 0.1f;
			this._cachedOwnerScene.AddWaterWakeWithCapsule(vec, num5 * 1.5f, vec, num5, num4, 0f);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000457B8 File Offset: 0x000439B8
		private int ComputeExtractedOarCount()
		{
			int num = 0;
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				if (this._leftSideOars[i].Item2.IsExtracted)
				{
					num++;
				}
			}
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				if (this._rightSideOars[j].Item2.IsExtracted)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0004582C File Offset: 0x00043A2C
		private int ComputeUsedOarCount()
		{
			int num = 0;
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				if (this._leftSideOars[i].Item2.IsUsed)
				{
					num++;
				}
			}
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				if (this._rightSideOars[j].Item2.IsUsed)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000458A0 File Offset: 0x00043AA0
		private ValueTuple<float, float> ComputeAverageOarTipPointForwardVelocities()
		{
			MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
			Vec3 centerOfMass = this._ownerMissionShip.GameEntity.CenterOfMass;
			Vec3 vec = bodyWorldTransform.TransformToParent(ref centerOfMass);
			Vec3 linearVelocity = this._ownerMissionShip.Physics.LinearVelocity;
			Vec3 angularVelocity = this._ownerMissionShip.Physics.AngularVelocity;
			Vec3 vec2 = bodyWorldTransform.TransformToParent(ref this._leftSideAverageOarLocalPos) - vec;
			Vec3 vec3 = Vec3.CrossProduct(angularVelocity, vec2);
			float item = Vec3.DotProduct(linearVelocity + vec3, bodyWorldTransform.rotation.f);
			Vec3 vec4 = bodyWorldTransform.TransformToParent(ref this._rightSideAverageOarLocalPos) - vec;
			Vec3 vec5 = Vec3.CrossProduct(angularVelocity, vec4);
			float item2 = Vec3.DotProduct(linearVelocity + vec5, bodyWorldTransform.rotation.f);
			return new ValueTuple<float, float>(item, item2);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0004597C File Offset: 0x00043B7C
		private void FixedUpdateSideOars(float fixedDt, in MatrixFrame shipGlobalFrame, [TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})] MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> nearbyShips, [TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> shipOars, ref float maxForceMultiplierFromUser)
		{
			for (int i = 0; i < shipOars.Count; i++)
			{
				MissionOar item = shipOars[i].Item2;
				item.FixedUpdate(fixedDt, shipGlobalFrame, nearbyShips);
				maxForceMultiplierFromUser = MathF.Max(maxForceMultiplierFromUser, item.ForceMultiplierFromUserAgent);
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x000459C4 File Offset: 0x00043BC4
		private void UpdateRowerParameters(float rowersThrustRate, float rowersRotationRate, float shipForwardSpeed, out float leftRowersNeededRevolutionRate, out float rightRowersNeededRevolutionRate)
		{
			if (rowersThrustRate != 0f || rowersRotationRate == 0f)
			{
				leftRowersNeededRevolutionRate = rowersThrustRate;
				rightRowersNeededRevolutionRate = rowersThrustRate;
				if (rowersRotationRate != 0f)
				{
					float num = 0.5f;
					if (shipForwardSpeed * rowersThrustRate < 0f && MathF.Abs(shipForwardSpeed) > 2f)
					{
						num = 0f;
					}
					if (rowersThrustRate * rowersRotationRate > 0f)
					{
						leftRowersNeededRevolutionRate = num;
						return;
					}
					rightRowersNeededRevolutionRate = num;
				}
				return;
			}
			if (MathF.Abs(shipForwardSpeed) <= 2f)
			{
				leftRowersNeededRevolutionRate = -rowersRotationRate;
				rightRowersNeededRevolutionRate = rowersRotationRate;
				return;
			}
			if (rowersRotationRate > 0f)
			{
				rightRowersNeededRevolutionRate = rowersRotationRate;
				leftRowersNeededRevolutionRate = 0f;
				return;
			}
			leftRowersNeededRevolutionRate = -rowersRotationRate;
			rightRowersNeededRevolutionRate = 0f;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00045A64 File Offset: 0x00043C64
		private IShipOarScriptComponent GetOarScriptFromEntity(WeakGameEntity oarEntity)
		{
			IShipOarScriptComponent shipOarScriptComponent = null;
			WeakGameEntity weakGameEntity = oarEntity;
			while (weakGameEntity.IsValid && shipOarScriptComponent == null)
			{
				shipOarScriptComponent = weakGameEntity.GetFirstScriptOfType<ShipOarMachine>();
				if (shipOarScriptComponent == null)
				{
					shipOarScriptComponent = weakGameEntity.GetFirstScriptOfType<ShipUnmannedOar>();
				}
				weakGameEntity = weakGameEntity.Parent;
			}
			return shipOarScriptComponent;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00045AA0 File Offset: 0x00043CA0
		internal static float ComputeActuatorParameter(float value, float target, float dt, float incrementRate)
		{
			float num = target - value;
			float num2 = Math.Min(Math.Abs(num), dt * incrementRate);
			return value + (float)MathF.Sign(num) * num2;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00045ACC File Offset: 0x00043CCC
		private static ValueTuple<Vec3, Vec3> ComputeRudderDeflectionForce(float totalTargetRot, in Vec3 unClampedRudderStabilityDirectionLocal, in Vec3 rudderStockLocalVelocity, in Vec3 rudderStockLocalVelocityDirection, float rudderSurfaceArea)
		{
			Vec3 vec;
			vec..ctor(0f, -1f, 0f, -1f);
			vec.RotateAboutZ(totalTargetRot);
			Vec2 asVec = vec.AsVec2;
			Vec3 vec2 = unClampedRudderStabilityDirectionLocal;
			float num = asVec.AngleBetween(vec2.AsVec2);
			if (num < -1.5707964f)
			{
				num += 3.1415927f;
			}
			else if (num > 1.5707964f)
			{
				num -= 3.1415927f;
			}
			float num2 = 0.5f * NavalPhysics.GetWaterDensity();
			vec2 = rudderStockLocalVelocity;
			float num3 = num2 * vec2.LengthSquared;
			float num4 = MathF.Abs(num);
			float num5 = (float)MathF.Sign((num == 0f) ? 1f : num);
			float num6 = 0.72f * (6.2831855f * num);
			float num7 = 1.1f * MathF.Sin(2f * num4) * num5;
			float num8 = MathF.Sin(num4);
			float num9 = MBMath.SmoothStep(0.20943952f, 0.61086524f, num4);
			float num10 = MBMath.Lerp(num6, num7, num9, 1E-05f);
			float num11 = (0.06f + 0.1f * num10 * num10 + 1.1f * num8) * num8;
			float num12 = num10 * num3 * rudderSurfaceArea;
			float num13 = num11 * num3 * rudderSurfaceArea;
			Vec3 vec3 = -rudderStockLocalVelocityDirection;
			Vec3 vec4 = vec3;
			vec4.RotateAboutZ(1.5707964f);
			Vec3 item = num13 * vec3;
			Vec3 item2 = num12 * vec4;
			return new ValueTuple<Vec3, Vec3>(item, item2);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00045C28 File Offset: 0x00043E28
		public void SetOarAppliedForceMultiplierForStoryMission(float newOarAppliedForceMultiplierForStoryMission)
		{
			this._oarAppliedForceMultiplierForStoryMission = newOarAppliedForceMultiplierForStoryMission;
		}

		// Token: 0x040005BB RID: 1467
		private static readonly int[] _rowingSoundEventIds = new int[]
		{
			SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/rowing/rowing_left_side"),
			SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/rowing/rowing_right_side")
		};

		// Token: 0x040005BC RID: 1468
		public const string SailTagPrefix = "sail_center_";

		// Token: 0x040005BD RID: 1469
		public const string RudderStockPositionTag = "rudder_stock";

		// Token: 0x040005BE RID: 1470
		private const float MinSpeedToUseBothOarsToTurn = 2f;

		// Token: 0x040005BF RID: 1471
		private static readonly int _rudderSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/ship_steering");

		// Token: 0x040005C0 RID: 1472
		private static readonly int _shipPresenceSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/basic_ship_presence");

		// Token: 0x040005C2 RID: 1474
		private float _rudderLocalRotation;

		// Token: 0x040005C3 RID: 1475
		private float _lastRudderLocalRotation;

		// Token: 0x040005C4 RID: 1476
		private float _lastAddedFromInputRudderLocalRotation;

		// Token: 0x040005C5 RID: 1477
		private float _lastTargetRudderStabilityLocalRotation;

		// Token: 0x040005C6 RID: 1478
		private Vec3 _rudderStockLocalPosition;

		// Token: 0x040005C7 RID: 1479
		private readonly MissionShip _ownerMissionShip;

		// Token: 0x040005C8 RID: 1480
		private readonly Scene _cachedOwnerScene;

		// Token: 0x040005C9 RID: 1481
		private float _rowersPhase;

		// Token: 0x040005CA RID: 1482
		private float _lastFramePhaseRate;

		// Token: 0x040005CB RID: 1483
		private bool _evenCycle;

		// Token: 0x040005CC RID: 1484
		private ShipActuators.OarPhaseData _leftPhaseData;

		// Token: 0x040005CD RID: 1485
		private ShipActuators.OarPhaseData _rightPhaseData;

		// Token: 0x040005CE RID: 1486
		private readonly MBList<MissionSail> _sails = new MBList<MissionSail>();

		// Token: 0x040005CF RID: 1487
		[TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})]
		private readonly MBList<ValueTuple<GameEntity, MissionOar>> _leftSideOars = new MBList<ValueTuple<GameEntity, MissionOar>>();

		// Token: 0x040005D0 RID: 1488
		[TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})]
		private readonly MBList<ValueTuple<GameEntity, MissionOar>> _rightSideOars = new MBList<ValueTuple<GameEntity, MissionOar>>();

		// Token: 0x040005D1 RID: 1489
		private MBList<ShipForce> _leftOarForces = new MBList<ShipForce>();

		// Token: 0x040005D2 RID: 1490
		private MBList<ShipForce> _rightOarForces = new MBList<ShipForce>();

		// Token: 0x040005D3 RID: 1491
		private MBList<ShipForce> _sailForces = new MBList<ShipForce>();

		// Token: 0x040005D4 RID: 1492
		private ShipForce _rudderShipForce;

		// Token: 0x040005D5 RID: 1493
		private OarSidePhaseController _leftOarsPhaseController;

		// Token: 0x040005D6 RID: 1494
		private OarSidePhaseController _rightOarsPhaseController;

		// Token: 0x040005D7 RID: 1495
		private float _oarsmenForceMultiplier;

		// Token: 0x040005D8 RID: 1496
		private float _oarsmenSpeedMultiplier;

		// Token: 0x040005D9 RID: 1497
		private float _oarsTipSpeedReferenceMultiplier;

		// Token: 0x040005DA RID: 1498
		private float _oarFrictionMultiplier;

		// Token: 0x040005DB RID: 1499
		private float _oarAppliedForceMultiplierForStoryMission;

		// Token: 0x040005DC RID: 1500
		private float _maxOarLength;

		// Token: 0x040005DD RID: 1501
		[TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})]
		private readonly MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> _nearbyShips;

		// Token: 0x040005DE RID: 1502
		private float _timeLeftToUpdateNearbyShips;

		// Token: 0x040005DF RID: 1503
		private readonly NavalShipsLogic _navalShipsLogic;

		// Token: 0x040005E0 RID: 1504
		private Vec3 _leftSideAverageOarLocalPos;

		// Token: 0x040005E1 RID: 1505
		private Vec3 _rightSideAverageOarLocalPos;

		// Token: 0x040005E2 RID: 1506
		private SoundEvent _rudderSoundEvent;

		// Token: 0x040005E3 RID: 1507
		private SoundEvent _shipPresenceSoundEvent;

		// Token: 0x040005E4 RID: 1508
		private ShipActuators.RowingSoundEventData[] _rowingSoundEventData = new ShipActuators.RowingSoundEventData[2];

		// Token: 0x040005E5 RID: 1509
		private float _rudderStressSoundParam;

		// Token: 0x040005E6 RID: 1510
		private float _shipPresenceSoundParam;

		// Token: 0x020001E3 RID: 483
		private struct RowingSoundEventData
		{
			// Token: 0x04000D76 RID: 3446
			internal float SoundEventRowingPowerParam;

			// Token: 0x04000D77 RID: 3447
			internal int NumberOfActiveOars;

			// Token: 0x04000D78 RID: 3448
			internal bool ShouldTriggerOarSound;

			// Token: 0x04000D79 RID: 3449
			internal bool IsOarsInWater;

			// Token: 0x04000D7A RID: 3450
			internal Vec3 RowingSoundEventPositions;

			// Token: 0x04000D7B RID: 3451
			internal int FurthestOarIndex;

			// Token: 0x04000D7C RID: 3452
			internal int ClosestOarIndex;

			// Token: 0x04000D7D RID: 3453
			internal SoundEvent OarsSoundEvents;
		}

		// Token: 0x020001E4 RID: 484
		public struct OarPhaseData
		{
			// Token: 0x04000D7E RID: 3454
			public float CurPhase;

			// Token: 0x04000D7F RID: 3455
			public float LastNonZeroRevolutionRate;

			// Token: 0x04000D80 RID: 3456
			public bool LockedToTargetPhase;

			// Token: 0x04000D81 RID: 3457
			public float CycleArcSizeMult;
		}

		// Token: 0x020001E5 RID: 485
		public struct OarAnimKeyFrame
		{
			// Token: 0x060018A0 RID: 6304 RVA: 0x000A1431 File Offset: 0x0009F631
			public OarAnimKeyFrame(float keyProgress, float speed)
			{
				this.KeyProgress = keyProgress;
				this.Speed = speed;
			}

			// Token: 0x04000D82 RID: 3458
			public float KeyProgress;

			// Token: 0x04000D83 RID: 3459
			public float Speed;
		}

		// Token: 0x020001E6 RID: 486
		private static class OarRowSpeedAnimationManager
		{
			// Token: 0x04000D84 RID: 3460
			public static ShipActuators.OarAnimKeyFrame[] ForwardPhaseSpeedAnim = new ShipActuators.OarAnimKeyFrame[]
			{
				new ShipActuators.OarAnimKeyFrame(0f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.15f, 1.6f),
				new ShipActuators.OarAnimKeyFrame(0.25f, 1.2f),
				new ShipActuators.OarAnimKeyFrame(0.3f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.65f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.7f, 1.4f),
				new ShipActuators.OarAnimKeyFrame(0.75f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.9f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(1f, 1.5f)
			};

			// Token: 0x04000D85 RID: 3461
			public static ShipActuators.OarAnimKeyFrame[] PartialPhaseSpeedAnim = new ShipActuators.OarAnimKeyFrame[]
			{
				new ShipActuators.OarAnimKeyFrame(0f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.15f, 1.6f),
				new ShipActuators.OarAnimKeyFrame(0.25f, 1.2f),
				new ShipActuators.OarAnimKeyFrame(0.3f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.65f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.7f, 1.4f),
				new ShipActuators.OarAnimKeyFrame(0.75f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.9f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(1f, 1.5f)
			};

			// Token: 0x04000D86 RID: 3462
			public static ShipActuators.OarAnimKeyFrame[] OnPointTurnPhaseSpeedAnim = new ShipActuators.OarAnimKeyFrame[]
			{
				new ShipActuators.OarAnimKeyFrame(0f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.15f, 1.6f),
				new ShipActuators.OarAnimKeyFrame(0.25f, 1.2f),
				new ShipActuators.OarAnimKeyFrame(0.3f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.65f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.7f, 1.4f),
				new ShipActuators.OarAnimKeyFrame(0.75f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.9f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(1f, 1.5f)
			};
		}
	}
}
