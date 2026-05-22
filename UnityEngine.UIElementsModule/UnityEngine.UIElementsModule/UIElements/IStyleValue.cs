using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AF RID: 687
	internal interface IStyleValue<T>
	{
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060013F5 RID: 5109
		T value { get; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x060013F6 RID: 5110
		StyleKeyword keyword { get; }
	}
}
