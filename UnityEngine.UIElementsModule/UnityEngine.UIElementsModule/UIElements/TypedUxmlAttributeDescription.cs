using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000336 RID: 822
	public abstract class TypedUxmlAttributeDescription<T> : UxmlAttributeDescription
	{
		// Token: 0x06001738 RID: 5944
		public abstract T GetValueFromBag(IUxmlAttributes bag, CreationContext cc);

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x00062E97 File Offset: 0x00061097
		// (set) Token: 0x0600173A RID: 5946 RVA: 0x00062E9F File Offset: 0x0006109F
		public T defaultValue { get; set; }
	}
}
