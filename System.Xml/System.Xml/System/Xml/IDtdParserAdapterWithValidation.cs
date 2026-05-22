using System;

namespace System.Xml
{
	// Token: 0x02000022 RID: 34
	internal interface IDtdParserAdapterWithValidation : IDtdParserAdapter
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C4 RID: 196
		bool DtdValidation { get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C5 RID: 197
		IValidationEventHandling ValidationEventHandling { get; }
	}
}
