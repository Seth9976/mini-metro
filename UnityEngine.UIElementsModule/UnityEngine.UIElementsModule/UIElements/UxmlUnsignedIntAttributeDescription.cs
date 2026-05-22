using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200033F RID: 831
	public class UxmlUnsignedIntAttributeDescription : TypedUxmlAttributeDescription<uint>
	{
		// Token: 0x06001757 RID: 5975 RVA: 0x000631D5 File Offset: 0x000613D5
		public UxmlUnsignedIntAttributeDescription()
		{
			base.type = "unsignedInt";
			base.typeNamespace = "http://www.w3.org/2001/XMLSchema";
			base.defaultValue = 0U;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x00063200 File Offset: 0x00061400
		public override uint GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			return base.GetValueFromBag<uint>(bag, cc, (string s, uint i) => UxmlUnsignedIntAttributeDescription.ConvertValueToUInt(s, i), base.defaultValue);
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x00063240 File Offset: 0x00061440
		private static uint ConvertValueToUInt(string v, uint defaultValue)
		{
			uint num;
			bool flag = v == null || !uint.TryParse(v, out num);
			uint num2;
			if (flag)
			{
				num2 = defaultValue;
			}
			else
			{
				num2 = num;
			}
			return num2;
		}
	}
}
