using System;

namespace GAudio.Attributes
{
	// Token: 0x02000490 RID: 1168
	public class BindedObjectProperty : BindedValueProperty
	{
		// Token: 0x06002E71 RID: 11889 RVA: 0x0010B051 File Offset: 0x00109251
		public BindedObjectProperty(string propertyPath, Type outerType, string toggleName = null)
			: base(propertyPath, outerType, toggleName)
		{
		}
	}
}
