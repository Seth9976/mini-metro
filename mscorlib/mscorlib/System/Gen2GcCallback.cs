using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020000DE RID: 222
	internal sealed class Gen2GcCallback : CriticalFinalizerObject
	{
		// Token: 0x0600076A RID: 1898 RVA: 0x0001E7E3 File Offset: 0x0001C9E3
		private Gen2GcCallback()
		{
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001E7EB File Offset: 0x0001C9EB
		public static void Register(Func<object, bool> callback, object targetObj)
		{
			new Gen2GcCallback().Setup(callback, targetObj);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001E7F9 File Offset: 0x0001C9F9
		private void Setup(Func<object, bool> callback, object targetObj)
		{
			this._callback = callback;
			this._weakTargetObj = GCHandle.Alloc(targetObj, GCHandleType.Weak);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0001E810 File Offset: 0x0001CA10
		protected override void Finalize()
		{
			try
			{
				object target = this._weakTargetObj.Target;
				if (target == null)
				{
					this._weakTargetObj.Free();
				}
				else
				{
					try
					{
						if (!this._callback(target))
						{
							return;
						}
					}
					catch
					{
					}
					if (!Environment.HasShutdownStarted)
					{
						GC.ReRegisterForFinalize(this);
					}
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x04000331 RID: 817
		private Func<object, bool> _callback;

		// Token: 0x04000332 RID: 818
		private GCHandle _weakTargetObj;
	}
}
