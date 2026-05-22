using System;
using System.Threading;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200017C RID: 380
	internal sealed class ExclusiveReference
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x00022BAC File Offset: 0x00020DAC
		public RegexRunner Get()
		{
			if (Interlocked.Exchange(ref this._locked, 1) != 0)
			{
				return null;
			}
			RegexRunner @ref = this._ref;
			if (@ref == null)
			{
				this._locked = 0;
				return null;
			}
			this._obj = @ref;
			return @ref;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00022BE8 File Offset: 0x00020DE8
		public void Release(RegexRunner obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._obj == obj)
			{
				this._obj = null;
				this._locked = 0;
				return;
			}
			if (this._obj == null && Interlocked.Exchange(ref this._locked, 1) == 0)
			{
				if (this._ref == null)
				{
					this._ref = obj;
				}
				this._locked = 0;
				return;
			}
		}

		// Token: 0x040005FA RID: 1530
		private RegexRunner _ref;

		// Token: 0x040005FB RID: 1531
		private RegexRunner _obj;

		// Token: 0x040005FC RID: 1532
		private volatile int _locked;
	}
}
