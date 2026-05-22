using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000292 RID: 658
	internal interface IStyleDataGroup<T>
	{
		// Token: 0x060012FA RID: 4858
		T Copy();

		// Token: 0x060012FB RID: 4859
		void CopyFrom(ref T other);
	}
}
