using System;

namespace GAudio
{
	// Token: 0x02000433 RID: 1075
	public abstract class RetainableObject : IRetainable
	{
		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x00103647 File Offset: 0x00101847
		public int RetainCount
		{
			get
			{
				return this._retainCount;
			}
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x0010364F File Offset: 0x0010184F
		public void Retain()
		{
			this._retainCount++;
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x0010365F File Offset: 0x0010185F
		public void Release()
		{
			this._retainCount--;
			if (this._retainCount < 1)
			{
				this.Discard();
			}
		}

		// Token: 0x06002B86 RID: 11142
		protected abstract void Discard();

		// Token: 0x04001D64 RID: 7524
		protected int _retainCount;
	}
}
