using System;
using System.Collections.Generic;
using Unity;

namespace System.Runtime.Serialization
{
	/// <summary>Provides data for the <see cref="T:System.Exception.SerializeObjectState" /> event.</summary>
	// Token: 0x020004CC RID: 1228
	public sealed class SafeSerializationEventArgs : EventArgs
	{
		// Token: 0x0600276B RID: 10091 RVA: 0x0009CB2A File Offset: 0x0009AD2A
		internal SafeSerializationEventArgs(StreamingContext streamingContext)
		{
			this.m_serializedStates = new List<object>();
			base..ctor();
			this.m_streamingContext = streamingContext;
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600276C RID: 10092 RVA: 0x0009CB44 File Offset: 0x0009AD44
		internal IList<object> SerializedStates
		{
			get
			{
				return this.m_serializedStates;
			}
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal SafeSerializationEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001385 RID: 4997
		private StreamingContext m_streamingContext;

		// Token: 0x04001386 RID: 4998
		private List<object> m_serializedStates;
	}
}
