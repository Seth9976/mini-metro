using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000383 RID: 899
	internal class VisualElementFocusChangeTarget : FocusChangeDirection
	{
		// Token: 0x06001837 RID: 6199 RVA: 0x000665F0 File Offset: 0x000647F0
		public static VisualElementFocusChangeTarget GetPooled(Focusable target)
		{
			VisualElementFocusChangeTarget visualElementFocusChangeTarget = VisualElementFocusChangeTarget.Pool.Get();
			visualElementFocusChangeTarget.target = target;
			return visualElementFocusChangeTarget;
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x00066616 File Offset: 0x00064816
		protected override void Dispose()
		{
			this.target = null;
			VisualElementFocusChangeTarget.Pool.Release(this);
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0006662D File Offset: 0x0006482D
		internal override void ApplyTo(FocusController focusController, Focusable f)
		{
			focusController.selectedTextElement = null;
			f.Focus();
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x0006663F File Offset: 0x0006483F
		public VisualElementFocusChangeTarget()
			: base(FocusChangeDirection.unspecified)
		{
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x00066653 File Offset: 0x00064853
		// (set) Token: 0x0600183C RID: 6204 RVA: 0x0006665B File Offset: 0x0006485B
		public Focusable target { get; private set; }

		// Token: 0x04000C32 RID: 3122
		private static readonly ObjectPool<VisualElementFocusChangeTarget> Pool = new ObjectPool<VisualElementFocusChangeTarget>(() => new VisualElementFocusChangeTarget(), 100);
	}
}
