using System;

namespace System.Xml
{
	// Token: 0x02000023 RID: 35
	internal interface IDtdParserAdapterV1 : IDtdParserAdapterWithValidation, IDtdParserAdapter
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C6 RID: 198
		bool V1CompatibilityMode { get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C7 RID: 199
		bool Normalization { get; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C8 RID: 200
		bool Namespaces { get; }
	}
}
