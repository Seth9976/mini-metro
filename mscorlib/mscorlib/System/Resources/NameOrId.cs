using System;

namespace System.Resources
{
	// Token: 0x020005D4 RID: 1492
	internal class NameOrId
	{
		// Token: 0x06002CB3 RID: 11443 RVA: 0x000AFE27 File Offset: 0x000AE027
		public NameOrId(string name)
		{
			this.name = name;
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000AFE36 File Offset: 0x000AE036
		public NameOrId(int id)
		{
			this.id = id;
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x000AFE45 File Offset: 0x000AE045
		public bool IsName
		{
			get
			{
				return this.name != null;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06002CB6 RID: 11446 RVA: 0x000AFE50 File Offset: 0x000AE050
		public int Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000AFE58 File Offset: 0x000AE058
		public override string ToString()
		{
			if (this.name != null)
			{
				return "Name(" + this.name + ")";
			}
			return "Id(" + this.id.ToString() + ")";
		}

		// Token: 0x04001772 RID: 6002
		private string name;

		// Token: 0x04001773 RID: 6003
		private int id;
	}
}
