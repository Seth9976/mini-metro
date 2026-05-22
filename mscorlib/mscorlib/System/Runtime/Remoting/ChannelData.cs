using System;
using System.Collections;

namespace System.Runtime.Remoting
{
	// Token: 0x02000426 RID: 1062
	internal class ChannelData
	{
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060023AB RID: 9131 RVA: 0x00090B31 File Offset: 0x0008ED31
		internal ArrayList ServerProviders
		{
			get
			{
				if (this._serverProviders == null)
				{
					this._serverProviders = new ArrayList();
				}
				return this._serverProviders;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060023AC RID: 9132 RVA: 0x00090B4C File Offset: 0x0008ED4C
		public ArrayList ClientProviders
		{
			get
			{
				if (this._clientProviders == null)
				{
					this._clientProviders = new ArrayList();
				}
				return this._clientProviders;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x00090B67 File Offset: 0x0008ED67
		public Hashtable CustomProperties
		{
			get
			{
				if (this._customProperties == null)
				{
					this._customProperties = new Hashtable();
				}
				return this._customProperties;
			}
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x00090B84 File Offset: 0x0008ED84
		public void CopyFrom(ChannelData other)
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
			if (this.DelayLoadAsClientChannel == null)
			{
				this.DelayLoadAsClientChannel = other.DelayLoadAsClientChannel;
			}
			if (other._customProperties != null)
			{
				foreach (object obj in other._customProperties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (!this.CustomProperties.ContainsKey(dictionaryEntry.Key))
					{
						this.CustomProperties[dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
			if (this._serverProviders == null && other._serverProviders != null)
			{
				foreach (object obj2 in other._serverProviders)
				{
					ProviderData providerData = (ProviderData)obj2;
					ProviderData providerData2 = new ProviderData();
					providerData2.CopyFrom(providerData);
					this.ServerProviders.Add(providerData2);
				}
			}
			if (this._clientProviders == null && other._clientProviders != null)
			{
				foreach (object obj3 in other._clientProviders)
				{
					ProviderData providerData3 = (ProviderData)obj3;
					ProviderData providerData4 = new ProviderData();
					providerData4.CopyFrom(providerData3);
					this.ClientProviders.Add(providerData4);
				}
			}
		}

		// Token: 0x040011FE RID: 4606
		internal string Ref;

		// Token: 0x040011FF RID: 4607
		internal string Type;

		// Token: 0x04001200 RID: 4608
		internal string Id;

		// Token: 0x04001201 RID: 4609
		internal string DelayLoadAsClientChannel;

		// Token: 0x04001202 RID: 4610
		private ArrayList _serverProviders = new ArrayList();

		// Token: 0x04001203 RID: 4611
		private ArrayList _clientProviders = new ArrayList();

		// Token: 0x04001204 RID: 4612
		private Hashtable _customProperties = new Hashtable();
	}
}
