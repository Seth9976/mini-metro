using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200034A RID: 842
	public class UxmlHash128AttributeDescription : TypedUxmlAttributeDescription<Hash128>
	{
		// Token: 0x0600177D RID: 6013 RVA: 0x00063828 File Offset: 0x00061A28
		public UxmlHash128AttributeDescription()
		{
			base.type = "string";
			base.typeNamespace = "http://www.w3.org/2001/XMLSchema";
			base.defaultValue = default(Hash128);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00063868 File Offset: 0x00061A68
		public override Hash128 GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			return base.GetValueFromBag<Hash128>(bag, cc, (string s, Hash128 i) => Hash128.Parse(s), base.defaultValue);
		}
	}
}
