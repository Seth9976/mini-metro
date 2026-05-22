using System;
using System.Collections;
using System.Runtime.Remoting.Channels;

namespace System.Runtime.Remoting
{
	// Token: 0x02000427 RID: 1063
	internal class ProviderData
	{
		// Token: 0x060023B0 RID: 9136 RVA: 0x00090D68 File Offset: 0x0008EF68
		public void CopyFrom(ProviderData other)
		{
			if (this.Ref == null)
			{
				this.Ref = other.Ref;
			}
			if (this.Id == null)
			{
				this.Id = other.Id;
			}
			if (this.Type == null)
			{
				this.Type = other.Type;
			}
			foreach (object obj in other.CustomProperties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (!this.CustomProperties.ContainsKey(dictionaryEntry.Key))
				{
					this.CustomProperties[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
			if (other.CustomData != null)
			{
				if (this.CustomData == null)
				{
					this.CustomData = new ArrayList();
				}
				foreach (object obj2 in other.CustomData)
				{
					SinkProviderData sinkProviderData = (SinkProviderData)obj2;
					this.CustomData.Add(sinkProviderData);
				}
			}
		}

		// Token: 0x04001205 RID: 4613
		internal string Ref;

		// Token: 0x04001206 RID: 4614
		internal string Type;

		// Token: 0x04001207 RID: 4615
		internal string Id;

		// Token: 0x04001208 RID: 4616
		internal Hashtable CustomProperties = new Hashtable();

		// Token: 0x04001209 RID: 4617
		internal IList CustomData;
	}
}
