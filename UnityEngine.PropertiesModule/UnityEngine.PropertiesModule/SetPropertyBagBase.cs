using System;
using System.Collections.Generic;

namespace Unity.Properties
{
	// Token: 0x02000021 RID: 33
	public class SetPropertyBagBase<TSet, TElement> : PropertyBag<TSet>, IPropertyBag<TSet>, IPropertyBag where TSet : ISet<TElement>
	{
		// Token: 0x0400001B RID: 27
		private readonly SetPropertyBagBase<TSet, TElement>.SetElementProperty m_Property = new SetPropertyBagBase<TSet, TElement>.SetElementProperty();

		// Token: 0x02000022 RID: 34
		private class SetElementProperty : Property<TSet, TElement>
		{
			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000055 RID: 85 RVA: 0x000028B7 File Offset: 0x00000AB7
			public override string Name
			{
				get
				{
					return this.m_Value.ToString();
				}
			}

			// Token: 0x0400001C RID: 28
			internal TElement m_Value;
		}
	}
}
