using System;

namespace GAudio.Attributes
{
	// Token: 0x0200048C RID: 1164
	public class BindedBoolProperty : BindedValueProperty
	{
		// Token: 0x06002E6C RID: 11884 RVA: 0x0010B051 File Offset: 0x00109251
		public BindedBoolProperty(string propertyPath, Type outerType, string toggleName = null)
			: base(propertyPath, outerType, toggleName)
		{
		}
	}
}
