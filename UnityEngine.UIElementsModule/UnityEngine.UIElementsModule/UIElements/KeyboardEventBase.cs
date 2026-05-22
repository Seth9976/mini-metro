using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A4 RID: 420
	[EventCategory(EventCategory.Keyboard)]
	public abstract class KeyboardEventBase<T> : EventBase<T>, IKeyboardEvent where T : KeyboardEventBase<T>, new()
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x0002FF01 File Offset: 0x0002E101
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x0002FF09 File Offset: 0x0002E109
		public EventModifiers modifiers { get; protected set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0002FF12 File Offset: 0x0002E112
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0002FF1A File Offset: 0x0002E11A
		public char character { get; protected set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x0002FF23 File Offset: 0x0002E123
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x0002FF2B File Offset: 0x0002E12B
		public KeyCode keyCode { get; protected set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0002FF34 File Offset: 0x0002E134
		public bool shiftKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Shift) > EventModifiers.None;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0002FF54 File Offset: 0x0002E154
		public bool ctrlKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Control) > EventModifiers.None;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x0002FF74 File Offset: 0x0002E174
		public bool commandKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Command) > EventModifiers.None;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x0002FF94 File Offset: 0x0002E194
		public bool altKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Alt) > EventModifiers.None;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0002FFB4 File Offset: 0x0002E1B4
		internal bool functionKey
		{
			get
			{
				return (this.modifiers & EventModifiers.FunctionKey) > EventModifiers.None;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x0002FFD4 File Offset: 0x0002E1D4
		public bool actionKey
		{
			get
			{
				bool flag = Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer;
				bool flag2;
				if (flag)
				{
					flag2 = this.commandKey;
				}
				else
				{
					flag2 = this.ctrlKey;
				}
				return flag2;
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0003000D File Offset: 0x0002E20D
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0003001E File Offset: 0x0002E21E
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
			this.modifiers = EventModifiers.None;
			this.character = '\0';
			this.keyCode = KeyCode.None;
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00030044 File Offset: 0x0002E244
		public static T GetPooled(Event systemEvent)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.imguiEvent = systemEvent;
			bool flag = systemEvent != null;
			if (flag)
			{
				pooled.modifiers = systemEvent.modifiers;
				pooled.character = systemEvent.character;
				pooled.keyCode = systemEvent.keyCode;
			}
			return pooled;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x000300AA File Offset: 0x0002E2AA
		protected KeyboardEventBase()
		{
			this.LocalInit();
		}
	}
}
