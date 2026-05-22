using System;

namespace Unity.Properties
{
	// Token: 0x02000005 RID: 5
	// (Invoke) Token: 0x06000004 RID: 4
	public delegate void PropertySetter<TContainer, in TValue>(ref TContainer container, TValue value);
}
