using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000211 RID: 529
	public class FocusChangeDirection : IDisposable
	{
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0003507B File Offset: 0x0003327B
		public static FocusChangeDirection unspecified { get; } = new FocusChangeDirection(-1);

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x00035082 File Offset: 0x00033282
		public static FocusChangeDirection none { get; } = new FocusChangeDirection(0);

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x00035089 File Offset: 0x00033289
		protected static FocusChangeDirection lastValue { get; } = FocusChangeDirection.none;

		// Token: 0x06000D18 RID: 3352 RVA: 0x00035090 File Offset: 0x00033290
		protected FocusChangeDirection(int value)
		{
			this.m_Value = value;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x000350A4 File Offset: 0x000332A4
		public static implicit operator int(FocusChangeDirection fcd)
		{
			return (fcd != null) ? fcd.m_Value : 0;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x000350C2 File Offset: 0x000332C2
		void IDisposable.Dispose()
		{
			this.Dispose();
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00002F4A File Offset: 0x0000114A
		protected virtual void Dispose()
		{
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x000350CB File Offset: 0x000332CB
		internal virtual void ApplyTo(FocusController focusController, Focusable f)
		{
			focusController.SwitchFocus(f, this, false, DispatchMode.Default);
		}

		// Token: 0x04000677 RID: 1655
		private readonly int m_Value;
	}
}
