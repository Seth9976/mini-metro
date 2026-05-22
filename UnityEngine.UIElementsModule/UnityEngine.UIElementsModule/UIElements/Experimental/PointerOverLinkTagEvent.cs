using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x02000423 RID: 1059
	[EventCategory(EventCategory.EnterLeave)]
	public class PointerOverLinkTagEvent : PointerEventBase<PointerOverLinkTagEvent>
	{
		// Token: 0x06001C27 RID: 7207 RVA: 0x00085795 File Offset: 0x00083995
		static PointerOverLinkTagEvent()
		{
			EventBase<PointerOverLinkTagEvent>.SetCreateFunction(() => new PointerOverLinkTagEvent());
		}

		// Token: 0x17000670 RID: 1648
		// (set) Token: 0x06001C28 RID: 7208 RVA: 0x000857AE File Offset: 0x000839AE
		private string linkID
		{
			[CompilerGenerated]
			set
			{
				this.<linkID>k__BackingField = value;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (set) Token: 0x06001C29 RID: 7209 RVA: 0x000857B7 File Offset: 0x000839B7
		private string linkText
		{
			[CompilerGenerated]
			set
			{
				this.<linkText>k__BackingField = value;
			}
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x000857C0 File Offset: 0x000839C0
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x0002F6C6 File Offset: 0x0002D8C6
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000857D4 File Offset: 0x000839D4
		public static PointerOverLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText)
		{
			PointerOverLinkTagEvent pooled = PointerEventBase<PointerOverLinkTagEvent>.GetPooled(evt);
			pooled.linkID = linkID;
			pooled.linkText = linkText;
			return pooled;
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000857FE File Offset: 0x000839FE
		public PointerOverLinkTagEvent()
		{
			this.LocalInit();
		}
	}
}
