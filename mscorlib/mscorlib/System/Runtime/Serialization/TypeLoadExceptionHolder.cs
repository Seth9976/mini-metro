using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004CB RID: 1227
	internal class TypeLoadExceptionHolder
	{
		// Token: 0x06002769 RID: 10089 RVA: 0x0009CB13 File Offset: 0x0009AD13
		internal TypeLoadExceptionHolder(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x0009CB22 File Offset: 0x0009AD22
		internal string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x04001384 RID: 4996
		private string m_typeName;
	}
}
