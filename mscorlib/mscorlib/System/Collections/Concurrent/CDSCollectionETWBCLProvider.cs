using System;
using System.Diagnostics.Tracing;

namespace System.Collections.Concurrent
{
	// Token: 0x02000723 RID: 1827
	[EventSource(Name = "System.Collections.Concurrent.ConcurrentCollectionsEventSource", Guid = "35167F8E-49B2-4b96-AB86-435B59336B5E")]
	internal sealed class CDSCollectionETWBCLProvider : EventSource
	{
		// Token: 0x06003B14 RID: 15124 RVA: 0x000E2AE9 File Offset: 0x000E0CE9
		private CDSCollectionETWBCLProvider()
		{
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x000E2AF1 File Offset: 0x000E0CF1
		[Event(3, Level = EventLevel.Warning)]
		public void ConcurrentDictionary_AcquiringAllLocks(int numOfBuckets)
		{
			if (base.IsEnabled(EventLevel.Warning, EventKeywords.All))
			{
				base.WriteEvent(3, numOfBuckets);
			}
		}

		// Token: 0x04001FF2 RID: 8178
		public static CDSCollectionETWBCLProvider Log = new CDSCollectionETWBCLProvider();
	}
}
