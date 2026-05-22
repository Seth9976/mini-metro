using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D0 RID: 464
	public class NavigationMoveEvent : NavigationEventBase<NavigationMoveEvent>
	{
		// Token: 0x06000BB8 RID: 3000 RVA: 0x00031F8B File Offset: 0x0003018B
		static NavigationMoveEvent()
		{
			EventBase<NavigationMoveEvent>.SetCreateFunction(() => new NavigationMoveEvent());
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00031FA4 File Offset: 0x000301A4
		internal static NavigationMoveEvent.Direction DetermineMoveDirection(float x, float y, float deadZone = 0.6f)
		{
			bool flag = new Vector2(x, y).sqrMagnitude < deadZone * deadZone;
			NavigationMoveEvent.Direction direction;
			if (flag)
			{
				direction = NavigationMoveEvent.Direction.None;
			}
			else
			{
				bool flag2 = Mathf.Abs(x) > Mathf.Abs(y);
				if (flag2)
				{
					bool flag3 = x > 0f;
					if (flag3)
					{
						direction = NavigationMoveEvent.Direction.Right;
					}
					else
					{
						direction = NavigationMoveEvent.Direction.Left;
					}
				}
				else
				{
					bool flag4 = y > 0f;
					if (flag4)
					{
						direction = NavigationMoveEvent.Direction.Up;
					}
					else
					{
						direction = NavigationMoveEvent.Direction.Down;
					}
				}
			}
			return direction;
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0003200F File Offset: 0x0003020F
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x00032017 File Offset: 0x00030217
		public NavigationMoveEvent.Direction direction { get; private set; }

		// Token: 0x17000255 RID: 597
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x00032020 File Offset: 0x00030220
		private Vector2 move
		{
			[CompilerGenerated]
			set
			{
				this.<move>k__BackingField = value;
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0003202C File Offset: 0x0003022C
		public static NavigationMoveEvent GetPooled(Vector2 moveVector, EventModifiers modifiers = EventModifiers.None)
		{
			NavigationMoveEvent pooled = NavigationEventBase<NavigationMoveEvent>.GetPooled(NavigationDeviceType.Unknown, modifiers);
			pooled.direction = NavigationMoveEvent.DetermineMoveDirection(moveVector.x, moveVector.y, 0.6f);
			pooled.move = moveVector;
			return pooled;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0003206C File Offset: 0x0003026C
		internal static NavigationMoveEvent GetPooled(Vector2 moveVector, NavigationDeviceType deviceType, EventModifiers modifiers = EventModifiers.None)
		{
			NavigationMoveEvent pooled = NavigationEventBase<NavigationMoveEvent>.GetPooled(deviceType, modifiers);
			pooled.direction = NavigationMoveEvent.DetermineMoveDirection(moveVector.x, moveVector.y, 0.6f);
			pooled.move = moveVector;
			return pooled;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000320AC File Offset: 0x000302AC
		public static NavigationMoveEvent GetPooled(NavigationMoveEvent.Direction direction, EventModifiers modifiers = EventModifiers.None)
		{
			NavigationMoveEvent pooled = NavigationEventBase<NavigationMoveEvent>.GetPooled(NavigationDeviceType.Unknown, modifiers);
			pooled.direction = direction;
			pooled.move = Vector2.zero;
			return pooled;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000320DC File Offset: 0x000302DC
		internal static NavigationMoveEvent GetPooled(NavigationMoveEvent.Direction direction, NavigationDeviceType deviceType, EventModifiers modifiers = EventModifiers.None)
		{
			NavigationMoveEvent pooled = NavigationEventBase<NavigationMoveEvent>.GetPooled(deviceType, modifiers);
			pooled.direction = direction;
			pooled.move = Vector2.zero;
			return pooled;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0003210B File Offset: 0x0003030B
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0003211C File Offset: 0x0003031C
		public NavigationMoveEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0003212D File Offset: 0x0003032D
		private void LocalInit()
		{
			this.direction = NavigationMoveEvent.Direction.None;
			this.move = Vector2.zero;
		}

		// Token: 0x020001D1 RID: 465
		public enum Direction
		{
			// Token: 0x04000610 RID: 1552
			None,
			// Token: 0x04000611 RID: 1553
			Left,
			// Token: 0x04000612 RID: 1554
			Up,
			// Token: 0x04000613 RID: 1555
			Right,
			// Token: 0x04000614 RID: 1556
			Down,
			// Token: 0x04000615 RID: 1557
			Next,
			// Token: 0x04000616 RID: 1558
			Previous
		}
	}
}
