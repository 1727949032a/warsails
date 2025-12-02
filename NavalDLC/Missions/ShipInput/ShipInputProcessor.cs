using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipInput
{
	// Token: 0x02000084 RID: 132
	public class ShipInputProcessor
	{
		// Token: 0x060008FA RID: 2298 RVA: 0x0003D538 File Offset: 0x0003B738
		public ShipInputProcessor(MissionShip ownerShip)
		{
			this._ownerShip = ownerShip;
			this._rowerThrust = 0f;
			this._rowerRotation = 0f;
			this._rudderRotation = 0f;
			this._squareSailSetting = 0f;
			this._lateenSailSetting = 0f;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0003D58C File Offset: 0x0003B78C
		public ShipActuatorRecord OnParallelFixedTick(float fixedDt, in ShipInputRecord inputRecord)
		{
			ShipInputRecord shipInputRecord = inputRecord;
			if (shipInputRecord.RowerLongitudinal == RowerLongitudinalInput.Forward)
			{
				this._rowerThrust = 1f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.RowerLongitudinal == RowerLongitudinalInput.Backward)
				{
					this._rowerThrust = -1f;
				}
				else
				{
					this._rowerThrust = 0f;
				}
			}
			float rowerThrustDoubleTap = 0f;
			shipInputRecord = inputRecord;
			if (shipInputRecord.RowerLongitudinalDoubleTap == RowerLongitudinalInput.Forward)
			{
				rowerThrustDoubleTap = 1f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.RowerLongitudinalDoubleTap == RowerLongitudinalInput.Backward)
				{
					rowerThrustDoubleTap = -1f;
				}
			}
			shipInputRecord = inputRecord;
			if (shipInputRecord.RowerLateral == RowerLateralInput.Left)
			{
				this._rowerRotation = 1f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.RowerLateral == RowerLateralInput.Right)
				{
					this._rowerRotation = -1f;
				}
				else
				{
					shipInputRecord = inputRecord;
					if (shipInputRecord.RowerLateral == RowerLateralInput.Stop)
					{
						this._rowerRotation = 0f;
					}
					else
					{
						this._rowerRotation = 0f;
					}
				}
			}
			shipInputRecord = inputRecord;
			this._rudderRotation = shipInputRecord.RudderLateral;
			shipInputRecord = inputRecord;
			if (shipInputRecord.Sail == SailInput.Raised)
			{
				this._squareSailSetting = 0f;
				this._lateenSailSetting = 0f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.Sail == SailInput.SquareSailsRaised)
				{
					this._squareSailSetting = 0f;
					this._lateenSailSetting = 1f;
				}
				else
				{
					shipInputRecord = inputRecord;
					if (shipInputRecord.Sail == SailInput.Full)
					{
						this._squareSailSetting = 1f;
						this._lateenSailSetting = 1f;
					}
				}
			}
			this._squareSailSetting = MathF.Clamp(this._squareSailSetting, 0f, 1f);
			this._lateenSailSetting = MathF.Clamp(this._lateenSailSetting, 0f, 1f);
			return new ShipActuatorRecord(this._rowerThrust, rowerThrustDoubleTap, this._rowerRotation, this._rudderRotation, this._squareSailSetting, this._lateenSailSetting);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0003D761 File Offset: 0x0003B961
		public void Deallocate()
		{
			this._ownerShip = null;
		}

		// Token: 0x04000525 RID: 1317
		private MissionShip _ownerShip;

		// Token: 0x04000526 RID: 1318
		private float _rowerThrust;

		// Token: 0x04000527 RID: 1319
		private float _rowerRotation;

		// Token: 0x04000528 RID: 1320
		private float _rudderRotation;

		// Token: 0x04000529 RID: 1321
		private float _squareSailSetting;

		// Token: 0x0400052A RID: 1322
		private float _lateenSailSetting;
	}
}
