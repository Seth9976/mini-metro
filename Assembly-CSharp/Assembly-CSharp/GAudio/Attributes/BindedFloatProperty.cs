using System;

namespace GAudio.Attributes
{
	// Token: 0x0200048E RID: 1166
	public class BindedFloatProperty : BindedValueProperty
	{
		// Token: 0x06002E6E RID: 11886 RVA: 0x0010B051 File Offset: 0x00109251
		public BindedFloatProperty(string propertyPath, Type outerType, string toggleName = null)
			: base(propertyPath, outerType, toggleName)
		{
		}
	}
}
