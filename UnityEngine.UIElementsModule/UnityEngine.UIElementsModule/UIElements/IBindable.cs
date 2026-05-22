using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000063 RID: 99
	public interface IBindable
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003DF RID: 991
		IBinding binding { get; }

		// Token: 0x170000C4 RID: 196
		// (set) Token: 0x060003E0 RID: 992
		string bindingPath { set; }
	}
}
