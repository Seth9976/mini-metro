using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001DD RID: 477
	internal static class PointerDeviceState
	{
		// Token: 0x06000BE6 RID: 3046 RVA: 0x00032468 File Offset: 0x00030668
		internal static void RemovePanelData(IPanel panel)
		{
			for (int i = 0; i < PointerId.maxPointers; i++)
			{
				bool flag = PointerDeviceState.s_PlayerPointerLocations[i].Panel == panel;
				if (flag)
				{
					PointerDeviceState.s_PlayerPointerLocations[i].SetLocation(Vector2.zero, null);
				}
				bool flag2 = PointerDeviceState.s_PlayerPanelWithSoftPointerCapture[i] == panel;
				if (flag2)
				{
					PointerDeviceState.s_PlayerPanelWithSoftPointerCapture[i] = null;
				}
			}
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x000324D0 File Offset: 0x000306D0
		public static void SavePointerPosition(int pointerId, Vector2 position, IPanel panel, ContextType contextType)
		{
			if (contextType > ContextType.Editor)
			{
			}
			PointerDeviceState.s_PlayerPointerLocations[pointerId].SetLocation(position, panel);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x000324FD File Offset: 0x000306FD
		public static void PressButton(int pointerId, int buttonId)
		{
			Debug.Assert(buttonId >= 0);
			Debug.Assert(buttonId < 32);
			PointerDeviceState.s_PressedButtons[pointerId] |= 1 << buttonId;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0003252D File Offset: 0x0003072D
		public static void ReleaseButton(int pointerId, int buttonId)
		{
			Debug.Assert(buttonId >= 0);
			Debug.Assert(buttonId < 32);
			PointerDeviceState.s_PressedButtons[pointerId] &= ~(1 << buttonId);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0003255E File Offset: 0x0003075E
		public static void ReleaseAllButtons(int pointerId)
		{
			PointerDeviceState.s_PressedButtons[pointerId] = 0;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0003256C File Offset: 0x0003076C
		public static Vector2 GetPointerPosition(int pointerId, ContextType contextType)
		{
			if (contextType > ContextType.Editor)
			{
			}
			return PointerDeviceState.s_PlayerPointerLocations[pointerId].Position;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00032598 File Offset: 0x00030798
		public static IPanel GetPanel(int pointerId, ContextType contextType)
		{
			if (contextType > ContextType.Editor)
			{
			}
			return PointerDeviceState.s_PlayerPointerLocations[pointerId].Panel;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x000325C4 File Offset: 0x000307C4
		private static bool HasFlagFast(PointerDeviceState.LocationFlag flagSet, PointerDeviceState.LocationFlag flag)
		{
			return (flagSet & flag) == flag;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000325DC File Offset: 0x000307DC
		public static bool HasLocationFlag(int pointerId, ContextType contextType, PointerDeviceState.LocationFlag flag)
		{
			if (contextType > ContextType.Editor)
			{
			}
			return PointerDeviceState.HasFlagFast(PointerDeviceState.s_PlayerPointerLocations[pointerId].Flags, flag);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00032610 File Offset: 0x00030810
		public static int GetPressedButtons(int pointerId)
		{
			return PointerDeviceState.s_PressedButtons[pointerId];
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0003262C File Offset: 0x0003082C
		internal static bool HasAdditionalPressedButtons(int pointerId, int exceptButtonId)
		{
			return (PointerDeviceState.s_PressedButtons[pointerId] & ~(1 << exceptButtonId)) != 0;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00032650 File Offset: 0x00030850
		internal static void SetPlayerPanelWithSoftPointerCapture(int pointerId, IPanel panel)
		{
			PointerDeviceState.s_PlayerPanelWithSoftPointerCapture[pointerId] = panel;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0003265C File Offset: 0x0003085C
		internal static IPanel GetPlayerPanelWithSoftPointerCapture(int pointerId)
		{
			return PointerDeviceState.s_PlayerPanelWithSoftPointerCapture[pointerId];
		}

		// Token: 0x0400061E RID: 1566
		private static PointerDeviceState.PointerLocation[] s_PlayerPointerLocations = new PointerDeviceState.PointerLocation[PointerId.maxPointers];

		// Token: 0x0400061F RID: 1567
		private static int[] s_PressedButtons = new int[PointerId.maxPointers];

		// Token: 0x04000620 RID: 1568
		private static readonly IPanel[] s_PlayerPanelWithSoftPointerCapture = new IPanel[PointerId.maxPointers];

		// Token: 0x020001DE RID: 478
		[Flags]
		internal enum LocationFlag
		{
			// Token: 0x04000622 RID: 1570
			None = 0,
			// Token: 0x04000623 RID: 1571
			OutsidePanel = 1
		}

		// Token: 0x020001DF RID: 479
		private struct PointerLocation
		{
			// Token: 0x17000258 RID: 600
			// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x000326A4 File Offset: 0x000308A4
			// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x000326AC File Offset: 0x000308AC
			internal Vector2 Position { readonly get; private set; }

			// Token: 0x17000259 RID: 601
			// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x000326B5 File Offset: 0x000308B5
			// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x000326BD File Offset: 0x000308BD
			internal IPanel Panel { readonly get; private set; }

			// Token: 0x1700025A RID: 602
			// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x000326C6 File Offset: 0x000308C6
			// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x000326CE File Offset: 0x000308CE
			internal PointerDeviceState.LocationFlag Flags { readonly get; private set; }

			// Token: 0x06000BFA RID: 3066 RVA: 0x000326D8 File Offset: 0x000308D8
			internal void SetLocation(Vector2 position, IPanel panel)
			{
				this.Position = position;
				this.Panel = panel;
				this.Flags = PointerDeviceState.LocationFlag.None;
				bool flag = panel == null || !panel.visualTree.layout.Contains(position);
				if (flag)
				{
					this.Flags |= PointerDeviceState.LocationFlag.OutsidePanel;
				}
			}
		}
	}
}
