using System;

namespace System.Xml
{
	// Token: 0x0200001E RID: 30
	internal interface IDtdDefaultAttributeInfo : IDtdAttributeInfo
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000099 RID: 153
		string DefaultValueExpanded { get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600009A RID: 154
		object DefaultValueTyped { get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600009B RID: 155
		int ValueLineNumber { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600009C RID: 156
		int ValueLinePosition { get; }
	}
}
