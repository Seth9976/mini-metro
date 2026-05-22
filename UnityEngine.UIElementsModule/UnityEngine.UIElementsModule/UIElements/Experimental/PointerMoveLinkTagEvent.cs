using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x02000425 RID: 1061
	[EventCategory(EventCategory.PointerMove)]
	public class PointerMoveLinkTagEvent : PointerEventBase<PointerMoveLinkTagEvent>
	{
		// Token: 0x06001C31 RID: 7217 RVA: 0x00085822 File Offset: 0x00083A22
		static PointerMoveLinkTagEvent()
		{
			EventBase<PointerMoveLinkTagEvent>.SetCreateFunction(() => new PointerMoveLinkTagEvent());
		}

		// Token: 0x17000672 RID: 1650
		// (set) Token: 0x06001C32 RID: 7218 RVA: 0x0008583B File Offset: 0x00083A3B
		private string linkID
		{
			[CompilerGenerated]
			set
			{
				this.<linkID>k__BackingField = value;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (set) Token: 0x06001C33 RID: 7219 RVA: 0x00085844 File Offset: 0x00083A44
		private string linkText
		{
			[CompilerGenerated]
			set
			{
				this.<linkText>k__BackingField = value;
			}
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x0008584D File Offset: 0x00083A4D
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x0002F6C6 File Offset: 0x0002D8C6
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00085860 File Offset: 0x00083A60
		public static PointerMoveLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText)
		{
			PointerMoveLinkTagEvent pooled = PointerEventBase<PointerMoveLinkTagEvent>.GetPooled(evt);
			pooled.linkID = linkID;
			pooled.linkText = linkText;
			return pooled;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0008588A File Offset: 0x00083A8A
		public PointerMoveLinkTagEvent()
		{
			this.LocalInit();
		}
	}
}
