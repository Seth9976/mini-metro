using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000351 RID: 849
	public interface IBaseUxmlFactory
	{
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600178D RID: 6029
		string uxmlQualifiedName { get; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600178E RID: 6030
		Type uxmlType { get; }

		// Token: 0x0600178F RID: 6031
		bool AcceptsAttributeBag(IUxmlAttributes bag, CreationContext cc);
	}
}
