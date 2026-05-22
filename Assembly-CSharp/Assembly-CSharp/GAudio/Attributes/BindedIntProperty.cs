using System;

namespace GAudio.Attributes
{
	// Token: 0x0200048D RID: 1165
	public class BindedIntProperty : BindedValueProperty
	{
		// Token: 0x06002E6D RID: 11885 RVA: 0x0010B051 File Offset: 0x00109251
		public BindedIntProperty(string propertyPath, Type outerType, string toggleName = null)
			: base(propertyPath, outerType, toggleName)
		{
		}
	}
}
