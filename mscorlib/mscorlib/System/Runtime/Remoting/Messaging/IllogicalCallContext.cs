using System;
using System.Collections;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200047A RID: 1146
	internal class IllogicalCallContext
	{
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06002557 RID: 9559 RVA: 0x000962FD File Offset: 0x000944FD
		private Hashtable Datastore
		{
			get
			{
				if (this.m_Datastore == null)
				{
					this.m_Datastore = new Hashtable();
				}
				return this.m_Datastore;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x00096318 File Offset: 0x00094518
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x00096320 File Offset: 0x00094520
		internal object HostContext
		{
			get
			{
				return this.m_HostContext;
			}
			set
			{
				this.m_HostContext = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x00096329 File Offset: 0x00094529
		internal bool HasUserData
		{
			get
			{
				return this.m_Datastore != null && this.m_Datastore.Count > 0;
			}
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x00096344 File Offset: 0x00094544
		public IllogicalCallContext CreateCopy()
		{
			IllogicalCallContext illogicalCallContext = new IllogicalCallContext();
			illogicalCallContext.HostContext = this.HostContext;
			if (this.HasUserData)
			{
				IDictionaryEnumerator enumerator = this.m_Datastore.GetEnumerator();
				while (enumerator.MoveNext())
				{
					illogicalCallContext.Datastore[(string)enumerator.Key] = enumerator.Value;
				}
			}
			return illogicalCallContext;
		}

		// Token: 0x040012A6 RID: 4774
		private Hashtable m_Datastore;

		// Token: 0x040012A7 RID: 4775
		private object m_HostContext;

		// Token: 0x0200047B RID: 1147
		internal struct Reader
		{
			// Token: 0x0600255D RID: 9565 RVA: 0x0009639E File Offset: 0x0009459E
			public Reader(IllogicalCallContext ctx)
			{
				this.m_ctx = ctx;
			}

			// Token: 0x040012A8 RID: 4776
			private IllogicalCallContext m_ctx;
		}
	}
}
