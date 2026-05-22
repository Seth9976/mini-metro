using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001CF RID: 463
	[EventCategory(EventCategory.Navigation)]
	public abstract class NavigationEventBase<T> : EventBase<T>, INavigationEvent where T : NavigationEventBase<T>, new()
	{
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00031E7F File Offset: 0x0003007F
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x00031E87 File Offset: 0x00030087
		public EventModifiers modifiers { get; protected set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x00031E90 File Offset: 0x00030090
		public bool shiftKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Shift) > EventModifiers.None;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00031EB0 File Offset: 0x000300B0
		public bool altKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Alt) > EventModifiers.None;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00031ECD File Offset: 0x000300CD
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x00031ED5 File Offset: 0x000300D5
		internal NavigationDeviceType deviceType { get; private set; }

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00031EDE File Offset: 0x000300DE
		protected NavigationEventBase()
		{
			this.LocalInit();
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00031EEF File Offset: 0x000300EF
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00031F00 File Offset: 0x00030100
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
			base.propagateToIMGUI = false;
			this.modifiers = EventModifiers.None;
			this.deviceType = NavigationDeviceType.Unknown;
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00031F24 File Offset: 0x00030124
		public static T GetPooled(EventModifiers modifiers = EventModifiers.None)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.modifiers = modifiers;
			pooled.deviceType = NavigationDeviceType.Unknown;
			return pooled;
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00031F58 File Offset: 0x00030158
		internal static T GetPooled(NavigationDeviceType deviceType, EventModifiers modifiers = EventModifiers.None)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.modifiers = modifiers;
			pooled.deviceType = deviceType;
			return pooled;
		}
	}
}
