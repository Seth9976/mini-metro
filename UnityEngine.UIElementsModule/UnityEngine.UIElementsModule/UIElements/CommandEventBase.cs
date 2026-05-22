using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000176 RID: 374
	[EventCategory(EventCategory.Command)]
	public abstract class CommandEventBase<T> : EventBase<T>, ICommandEvent where T : CommandEventBase<T>, new()
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0002D570 File Offset: 0x0002B770
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0002D5AF File Offset: 0x0002B7AF
		public string commandName
		{
			get
			{
				bool flag = this.m_CommandName == null && base.imguiEvent != null;
				string text;
				if (flag)
				{
					text = base.imguiEvent.commandName;
				}
				else
				{
					text = this.m_CommandName;
				}
				return text;
			}
			protected set
			{
				this.m_CommandName = value;
			}
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002D5B9 File Offset: 0x0002B7B9
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002D5CA File Offset: 0x0002B7CA
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable;
			this.commandName = null;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002D5E0 File Offset: 0x0002B7E0
		public static T GetPooled(Event systemEvent)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.imguiEvent = systemEvent;
			return pooled;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0002D608 File Offset: 0x0002B808
		public static T GetPooled(string commandName)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.commandName = commandName;
			return pooled;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0002D62E File Offset: 0x0002B82E
		protected CommandEventBase()
		{
			this.LocalInit();
		}

		// Token: 0x04000580 RID: 1408
		private string m_CommandName;
	}
}
