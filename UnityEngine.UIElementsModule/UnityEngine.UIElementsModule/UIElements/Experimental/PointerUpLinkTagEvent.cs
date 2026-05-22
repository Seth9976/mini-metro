using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200042B RID: 1067
	public class PointerUpLinkTagEvent : PointerEventBase<PointerUpLinkTagEvent>
	{
		// Token: 0x06001C4D RID: 7245 RVA: 0x000859A2 File Offset: 0x00083BA2
		static PointerUpLinkTagEvent()
		{
			EventBase<PointerUpLinkTagEvent>.SetCreateFunction(() => new PointerUpLinkTagEvent());
		}

		// Token: 0x17000676 RID: 1654
		// (set) Token: 0x06001C4E RID: 7246 RVA: 0x000859BB File Offset: 0x00083BBB
		private string linkID
		{
			[CompilerGenerated]
			set
			{
				this.<linkID>k__BackingField = value;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (set) Token: 0x06001C4F RID: 7247 RVA: 0x000859C4 File Offset: 0x00083BC4
		private string linkText
		{
			[CompilerGenerated]
			set
			{
				this.<linkText>k__BackingField = value;
			}
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000859CD File Offset: 0x00083BCD
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x0002F6C6 File Offset: 0x0002D8C6
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x000859E0 File Offset: 0x00083BE0
		public static PointerUpLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText)
		{
			PointerUpLinkTagEvent pooled = PointerEventBase<PointerUpLinkTagEvent>.GetPooled(evt);
			pooled.linkID = linkID;
			pooled.linkText = linkText;
			return pooled;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00085A0A File Offset: 0x00083C0A
		public PointerUpLinkTagEvent()
		{
			this.LocalInit();
		}
	}
}
