using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000088 RID: 136
	public abstract class AbstractEventData
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x00017453 File Offset: 0x00015653
		public virtual void Reset()
		{
			this.m_Used = false;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001745C File Offset: 0x0001565C
		public virtual void Use()
		{
			this.m_Used = true;
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00017465 File Offset: 0x00015665
		public virtual bool used
		{
			get
			{
				return this.m_Used;
			}
		}

		// Token: 0x0400027F RID: 639
		protected bool m_Used;
	}
}
