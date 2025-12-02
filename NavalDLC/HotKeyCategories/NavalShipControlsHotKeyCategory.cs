using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.HotKeyCategories
{
	// Token: 0x020000EE RID: 238
	public class NavalShipControlsHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600112D RID: 4397 RVA: 0x0007C9D0 File Offset: 0x0007ABD0
		public NavalShipControlsHotKeyCategory() : base("NavalShipControlsHotKeyCategory", 0, 0)
		{
			GameAxisKey gameAxisKey = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisY"));
			GameAxisKey gameAxisKey2 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisX"));
			base.RegisterGameAxisKey(gameAxisKey, true);
			base.RegisterGameAxisKey(gameAxisKey2, true);
			base.RegisterHotKey(new HotKey("ToggleSail", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(44),
				new Key(240)
			}, 0, 0), true);
			base.RegisterHotKey(new HotKey("ToggleOarsmen", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(45),
				new Key(241)
			}, 0, 0), true);
			base.RegisterHotKey(new HotKey("CutLoose", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(45),
				new Key(241)
			}, 0, 0), true);
			base.RegisterHotKey(new HotKey("ChangeCamera", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(46),
				new Key(243)
			}, 0, 0), true);
			base.RegisterHotKey(new HotKey("SelectShip", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(18),
				new Key(252)
			}, 0, 0), true);
			base.RegisterHotKey(new HotKey("AttemptBoarding", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(19),
				new Key(253)
			}, 0, 0), true);
			base.RegisterHotKey(new HotKey("DelegateCommand", "NavalShipControlsHotKeyCategory", 34, 0, 0), true);
			base.RegisterHotKey(new HotKey("ToggleRangedWeaponDirectOrderMode", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(225),
				new Key(254)
			}, 0, 0), true);
			base.RegisterHotKey(new HotKey("ShootBallista", "NavalShipControlsHotKeyCategory", new List<Key>
			{
				new Key(224),
				new Key(255)
			}, 0, 0), true);
		}

		// Token: 0x040009D0 RID: 2512
		public const string CategoryId = "NavalShipControlsHotKeyCategory";

		// Token: 0x040009D1 RID: 2513
		public const string AccelerationAxis = "MovementAxisY";

		// Token: 0x040009D2 RID: 2514
		public const string TurnAxis = "MovementAxisX";

		// Token: 0x040009D3 RID: 2515
		public const string ToggleOarsmen = "ToggleOarsmen";

		// Token: 0x040009D4 RID: 2516
		public const string ToggleSail = "ToggleSail";

		// Token: 0x040009D5 RID: 2517
		public const string CutLoose = "CutLoose";

		// Token: 0x040009D6 RID: 2518
		public const string ChangeCamera = "ChangeCamera";

		// Token: 0x040009D7 RID: 2519
		public const string SelectShip = "SelectShip";

		// Token: 0x040009D8 RID: 2520
		public const string AttemptBoarding = "AttemptBoarding";

		// Token: 0x040009D9 RID: 2521
		public const string DelegateCommand = "DelegateCommand";

		// Token: 0x040009DA RID: 2522
		public const string ToggleRangedWeaponOrderMode = "ToggleRangedWeaponDirectOrderMode";

		// Token: 0x040009DB RID: 2523
		public const string ShootBallista = "ShootBallista";
	}
}
