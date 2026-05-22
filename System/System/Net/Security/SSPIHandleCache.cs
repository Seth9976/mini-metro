using System;
using System.Threading;

namespace System.Net.Security
{
	// Token: 0x020005FB RID: 1531
	internal static class SSPIHandleCache
	{
		// Token: 0x060028C7 RID: 10439 RVA: 0x000A16B4 File Offset: 0x0009F8B4
		internal static void CacheCredential(SafeFreeCredentials newHandle)
		{
			try
			{
				SafeCredentialReference safeCredentialReference = SafeCredentialReference.CreateReference(newHandle);
				if (safeCredentialReference != null)
				{
					int num = Interlocked.Increment(ref SSPIHandleCache.s_current) & 31;
					safeCredentialReference = Interlocked.Exchange<SafeCredentialReference>(ref SSPIHandleCache.s_cacheSlots[num], safeCredentialReference);
					if (safeCredentialReference != null)
					{
						safeCredentialReference.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				if (!ExceptionCheck.IsFatal(ex))
				{
					NetEventSource.Fail(null, "Attempted to throw: {e}", "CacheCredential");
				}
			}
		}

		// Token: 0x04001AE0 RID: 6880
		private static SafeCredentialReference[] s_cacheSlots = new SafeCredentialReference[32];

		// Token: 0x04001AE1 RID: 6881
		private static int s_current = -1;
	}
}
