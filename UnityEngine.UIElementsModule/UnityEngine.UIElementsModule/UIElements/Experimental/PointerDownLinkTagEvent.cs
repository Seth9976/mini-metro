using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x02000429 RID: 1065
	public sealed class PointerDownLinkTagEvent : PointerEventBase<PointerDownLinkTagEvent>
	{
		// Token: 0x06001C43 RID: 7235 RVA: 0x00085916 File Offset: 0x00083B16
		static PointerDownLinkTagEvent()
		{
			EventBase<PointerDownLinkTagEvent>.SetCreateFunction(() => new PointerDownLinkTagEvent());
		}

		// Token: 0x17000674 RID: 1652
		// (set) Token: 0x06001C44 RID: 7236 RVA: 0x0008592F File Offset: 0x00083B2F
		private string linkID
		{
			[CompilerGenerated]
			set
			{
				this.<linkID>k__BackingField = value;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (set) Token: 0x06001C45 RID: 7237 RVA: 0x00085938 File Offset: 0x00083B38
		private string linkText
		{
			[CompilerGenerated]
			set
			{
				this.<linkText>k__BackingField = value;
			}
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x00085941 File Offset: 0x00083B41
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x0002F6C6 File Offset: 0x0002D8C6
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x00085954 File Offset: 0x00083B54
		public static PointerDownLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText)
		{
			PointerDownLinkTagEvent pooled = PointerEventBase<PointerDownLinkTagEvent>.GetPooled(evt);
			pooled.linkID = linkID;
			pooled.linkText = linkText;
			return pooled;
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x0008597E File Offset: 0x00083B7E
		public PointerDownLinkTagEvent()
		{
			this.LocalInit();
		}
	}
}
