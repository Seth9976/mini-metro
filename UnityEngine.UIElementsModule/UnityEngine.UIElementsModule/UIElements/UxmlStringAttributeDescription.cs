using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000337 RID: 823
	public class UxmlStringAttributeDescription : TypedUxmlAttributeDescription<string>
	{
		// Token: 0x0600173C RID: 5948 RVA: 0x00062EB1 File Offset: 0x000610B1
		public UxmlStringAttributeDescription()
		{
			base.type = "string";
			base.typeNamespace = "http://www.w3.org/2001/XMLSchema";
			base.defaultValue = "";
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x00062EE0 File Offset: 0x000610E0
		public override string GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			return base.GetValueFromBag<string>(bag, cc, (string s, string t) => s, base.defaultValue);
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x00062F20 File Offset: 0x00061120
		public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref string value)
		{
			return base.TryGetValueFromBag<string>(bag, cc, (string s, string t) => s, base.defaultValue, ref value);
		}
	}
}
