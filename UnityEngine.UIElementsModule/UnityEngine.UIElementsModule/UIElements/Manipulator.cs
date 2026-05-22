using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000236 RID: 566
	public abstract class Manipulator : IManipulator
	{
		// Token: 0x06000E1D RID: 3613
		protected abstract void RegisterCallbacksOnTarget();

		// Token: 0x06000E1E RID: 3614
		protected abstract void UnregisterCallbacksFromTarget();

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x0003965C File Offset: 0x0003785C
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x00039674 File Offset: 0x00037874
		public VisualElement target
		{
			get
			{
				return this.m_Target;
			}
			set
			{
				bool flag = this.target != null;
				if (flag)
				{
					this.UnregisterCallbacksFromTarget();
				}
				this.m_Target = value;
				bool flag2 = this.target != null;
				if (flag2)
				{
					this.RegisterCallbacksOnTarget();
				}
			}
		}

		// Token: 0x0400070B RID: 1803
		private VisualElement m_Target;
	}
}
