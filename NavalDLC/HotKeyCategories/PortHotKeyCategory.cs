using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.HotKeyCategories
{
	// Token: 0x020000EF RID: 239
	public class PortHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600112E RID: 4398 RVA: 0x0007CC48 File Offset: 0x0007AE48
		public PortHotKeyCategory() : base("PortHotKeyCategory", 0, 0)
		{
			this.RegisterHotKeys();
			this.RegisterGameAxisKeys();
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0007CC64 File Offset: 0x0007AE64
		private void RegisterHotKeys()
		{
			base.RegisterHotKey(new HotKey("SelectLeftRoster", "PortHotKeyCategory", 254, 0, 0), true);
			base.RegisterHotKey(new HotKey("SelectRightRoster", "PortHotKeyCategory", 255, 0, 0), true);
			base.RegisterHotKey(new HotKey("ControllerDeviateLeft", "PortHotKeyCategory", 248, 0, 0), true);
			base.RegisterHotKey(new HotKey("ControllerDeviateRight", "PortHotKeyCategory", 249, 0, 0), true);
			base.RegisterHotKey(new HotKey("ControllerZoomIn", "PortHotKeyCategory", 255, 0, 0), true);
			base.RegisterHotKey(new HotKey("ControllerZoomOut", "PortHotKeyCategory", 254, 0, 0), true);
			List<Key> list = new List<Key>
			{
				new Key(225),
				new Key(252)
			};
			base.RegisterHotKey(new HotKey("ToggleCameraMovement", "PortHotKeyCategory", list, 0, 0), true);
			list = new List<Key>
			{
				new Key(19),
				new Key(253)
			};
			base.RegisterHotKey(new HotKey("ResetCamera", "PortHotKeyCategory", list, 0, 0), true);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0007CD9C File Offset: 0x0007AF9C
		private void RegisterGameAxisKeys()
		{
			GameAxisKey gameAxisKey = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisX"));
			GameAxisKey gameAxisKey2 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("CameraAxisY"));
			GameAxisKey gameAxisKey3 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisX"));
			GameAxisKey gameAxisKey4 = GenericGameKeyContext.Current.RegisteredGameAxisKeys.First((GameAxisKey g) => g.Id.Equals("MovementAxisY"));
			base.RegisterGameAxisKey(gameAxisKey, true);
			base.RegisterGameAxisKey(gameAxisKey2, true);
			base.RegisterGameAxisKey(gameAxisKey3, true);
			base.RegisterGameAxisKey(gameAxisKey4, true);
		}

		// Token: 0x040009DC RID: 2524
		public const string CategoryId = "PortHotKeyCategory";

		// Token: 0x040009DD RID: 2525
		public const string SelectLeftRoster = "SelectLeftRoster";

		// Token: 0x040009DE RID: 2526
		public const string SelectRightRoster = "SelectRightRoster";

		// Token: 0x040009DF RID: 2527
		public const string ToggleCameraMovement = "ToggleCameraMovement";

		// Token: 0x040009E0 RID: 2528
		public const string ResetCamera = "ResetCamera";

		// Token: 0x040009E1 RID: 2529
		public const string ControllerDeviateLeft = "ControllerDeviateLeft";

		// Token: 0x040009E2 RID: 2530
		public const string ControllerDeviateRight = "ControllerDeviateRight";

		// Token: 0x040009E3 RID: 2531
		public const string ControllerZoomIn = "ControllerZoomIn";

		// Token: 0x040009E4 RID: 2532
		public const string ControllerZoomOut = "ControllerZoomOut";

		// Token: 0x040009E5 RID: 2533
		public const string ControllerHorizontalRotationAxis = "CameraAxisX";

		// Token: 0x040009E6 RID: 2534
		public const string ControllerVerticalRotationAxis = "CameraAxisY";

		// Token: 0x040009E7 RID: 2535
		public const string CameraTargetDeviationAxis = "MovementAxisX";

		// Token: 0x040009E8 RID: 2536
		public const string ZoomAxis = "MovementAxisY";
	}
}
