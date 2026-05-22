using System;
using System.Collections.Generic;

namespace Unity.Properties.Internal
{
	// Token: 0x02000032 RID: 50
	internal interface IAttributes
	{
		// Token: 0x06000095 RID: 149
		void AddAttribute(Attribute attribute);

		// Token: 0x06000096 RID: 150
		void AddAttributes(IEnumerable<Attribute> attributes);
	}
}
