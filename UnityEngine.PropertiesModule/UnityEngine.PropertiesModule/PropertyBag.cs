using System;
using Unity.Properties.Internal;

namespace Unity.Properties
{
	// Token: 0x0200001F RID: 31
	public static class PropertyBag
	{
		// Token: 0x0600004B RID: 75 RVA: 0x000027CD File Offset: 0x000009CD
		public static void Register<TContainer>(PropertyBag<TContainer> propertyBag)
		{
			PropertyBagStore.AddPropertyBag<TContainer>(propertyBag);
		}
	}
}
