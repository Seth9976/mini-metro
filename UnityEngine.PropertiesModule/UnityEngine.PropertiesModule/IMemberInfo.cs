using System;
using System.Collections.Generic;

namespace Unity.Properties
{
	// Token: 0x0200000A RID: 10
	internal interface IMemberInfo
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16
		string Name { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17
		bool IsReadOnly { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000012 RID: 18
		Type ValueType { get; }

		// Token: 0x06000013 RID: 19
		IEnumerable<Attribute> GetCustomAttributes();
	}
}
