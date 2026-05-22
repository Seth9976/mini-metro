using System;
using System.Collections;

namespace System.Net.Configuration
{
	// Token: 0x02000591 RID: 1425
	internal class ConnectionManagementData
	{
		// Token: 0x060025FA RID: 9722 RVA: 0x0009784C File Offset: 0x00095A4C
		public ConnectionManagementData(object parent)
		{
			this.data = new Hashtable(CaseInsensitiveHashCodeProvider.DefaultInvariant, CaseInsensitiveComparer.DefaultInvariant);
			if (parent != null && parent is ConnectionManagementData)
			{
				ConnectionManagementData connectionManagementData = (ConnectionManagementData)parent;
				foreach (object obj in connectionManagementData.data.Keys)
				{
					string text = (string)obj;
					this.data[text] = connectionManagementData.data[text];
				}
			}
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x000978E8 File Offset: 0x00095AE8
		public void Add(string address, string nconns)
		{
			if (nconns == null || nconns == "")
			{
				nconns = "2";
			}
			this.data[address] = uint.Parse(nconns);
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x00097918 File Offset: 0x00095B18
		public void Add(string address, int nconns)
		{
			this.data[address] = (uint)nconns;
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0009792C File Offset: 0x00095B2C
		public void Remove(string address)
		{
			this.data.Remove(address);
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0009793A File Offset: 0x00095B3A
		public void Clear()
		{
			this.data.Clear();
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x00097948 File Offset: 0x00095B48
		public uint GetMaxConnections(string hostOrIP)
		{
			object obj = this.data[hostOrIP];
			if (obj == null)
			{
				obj = this.data["*"];
			}
			if (obj == null)
			{
				return 2U;
			}
			return (uint)obj;
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06002600 RID: 9728 RVA: 0x00097981 File Offset: 0x00095B81
		public Hashtable Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x0400189F RID: 6303
		private Hashtable data;

		// Token: 0x040018A0 RID: 6304
		private const int defaultMaxConnections = 2;
	}
}
