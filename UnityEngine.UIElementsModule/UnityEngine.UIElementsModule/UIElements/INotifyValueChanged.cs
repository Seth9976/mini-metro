using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000B4 RID: 180
	public interface INotifyValueChanged<T>
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000525 RID: 1317
		// (set) Token: 0x06000526 RID: 1318
		T value { get; set; }

		// Token: 0x06000527 RID: 1319
		void SetValueWithoutNotify(T newValue);
	}
}
