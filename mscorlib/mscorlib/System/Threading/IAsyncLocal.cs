using System;

namespace System.Threading
{
	// Token: 0x020001FC RID: 508
	internal interface IAsyncLocal
	{
		// Token: 0x06001356 RID: 4950
		void OnValueChanged(object previousValue, object currentValue, bool contextChanged);
	}
}
