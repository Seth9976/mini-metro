using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x02000027 RID: 39
	internal class ClampedDragger<T> : Clickable where T : IComparable<T>
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000111 RID: 273 RVA: 0x00004630 File Offset: 0x00002830
		// (remove) Token: 0x06000112 RID: 274 RVA: 0x00004668 File Offset: 0x00002868
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action dragging;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000113 RID: 275 RVA: 0x000046A0 File Offset: 0x000028A0
		// (remove) Token: 0x06000114 RID: 276 RVA: 0x000046D8 File Offset: 0x000028D8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action draggingEnded;

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000470D File Offset: 0x0000290D
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00004715 File Offset: 0x00002915
		public ClampedDragger<T>.DragDirection dragDirection { get; set; }

		// Token: 0x17000051 RID: 81
		// (set) Token: 0x06000117 RID: 279 RVA: 0x0000471E File Offset: 0x0000291E
		private BaseSlider<T> slider
		{
			[CompilerGenerated]
			set
			{
				this.<slider>k__BackingField = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00004727 File Offset: 0x00002927
		// (set) Token: 0x06000119 RID: 281 RVA: 0x0000472F File Offset: 0x0000292F
		public Vector2 startMousePosition { get; private set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00004738 File Offset: 0x00002938
		public Vector2 delta
		{
			get
			{
				return base.lastMousePosition - this.startMousePosition;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000474B File Offset: 0x0000294B
		public ClampedDragger(BaseSlider<T> slider, Action clickHandler, Action dragHandler)
			: base(clickHandler, 250L, 30L)
		{
			this.dragDirection = ClampedDragger<T>.DragDirection.None;
			this.slider = slider;
			this.dragging += dragHandler;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00004777 File Offset: 0x00002977
		protected override void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId)
		{
			this.startMousePosition = localPosition;
			this.dragDirection = ClampedDragger<T>.DragDirection.None;
			base.ProcessDownEvent(evt, localPosition, pointerId);
			Action action = this.dragging;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000047A6 File Offset: 0x000029A6
		protected override void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId)
		{
			base.ProcessUpEvent(evt, localPosition, pointerId);
			Action action = this.draggingEnded;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000047C8 File Offset: 0x000029C8
		protected override void ProcessMoveEvent(EventBase evt, Vector2 localPosition)
		{
			base.ProcessMoveEvent(evt, localPosition);
			bool flag = this.dragDirection == ClampedDragger<T>.DragDirection.None;
			if (flag)
			{
				this.dragDirection = ClampedDragger<T>.DragDirection.Free;
			}
			bool flag2 = this.dragDirection == ClampedDragger<T>.DragDirection.Free;
			if (flag2)
			{
				bool flag3 = evt.eventTypeId == EventBase<PointerMoveEvent>.TypeId();
				if (flag3)
				{
					PointerMoveEvent pointerMoveEvent = (PointerMoveEvent)evt;
					bool flag4 = pointerMoveEvent.pointerId != PointerId.mousePointerId;
					if (flag4)
					{
						pointerMoveEvent.isHandledByDraggable = true;
					}
				}
				Action action = this.dragging;
				if (action != null)
				{
					action();
				}
			}
		}

		// Token: 0x02000028 RID: 40
		[Flags]
		public enum DragDirection
		{
			// Token: 0x04000085 RID: 133
			None = 0,
			// Token: 0x04000086 RID: 134
			LowToHigh = 1,
			// Token: 0x04000087 RID: 135
			HighToLow = 2,
			// Token: 0x04000088 RID: 136
			Free = 4
		}
	}
}
