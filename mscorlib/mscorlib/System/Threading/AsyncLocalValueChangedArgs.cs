using System;

namespace System.Threading
{
	// Token: 0x020001FD RID: 509
	public readonly struct AsyncLocalValueChangedArgs<T>
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0004F4AA File Offset: 0x0004D6AA
		public T PreviousValue { get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x0004F4B2 File Offset: 0x0004D6B2
		public T CurrentValue { get; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0004F4BA File Offset: 0x0004D6BA
		public bool ThreadContextChanged { get; }

		// Token: 0x0600135A RID: 4954 RVA: 0x0004F4C2 File Offset: 0x0004D6C2
		internal AsyncLocalValueChangedArgs(T previousValue, T currentValue, bool contextChanged)
		{
			this = default(AsyncLocalValueChangedArgs<T>);
			this.PreviousValue = previousValue;
			this.CurrentValue = currentValue;
			this.ThreadContextChanged = contextChanged;
		}
	}
}
