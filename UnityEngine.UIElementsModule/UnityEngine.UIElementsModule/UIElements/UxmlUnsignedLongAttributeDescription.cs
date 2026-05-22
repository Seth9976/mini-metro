using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000341 RID: 833
	public class UxmlUnsignedLongAttributeDescription : TypedUxmlAttributeDescription<ulong>
	{
		// Token: 0x0600175D RID: 5981 RVA: 0x00063281 File Offset: 0x00061481
		public UxmlUnsignedLongAttributeDescription()
		{
			base.type = "unsignedLong";
			base.typeNamespace = "http://www.w3.org/2001/XMLSchema";
			base.defaultValue = 0UL;
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x000632AC File Offset: 0x000614AC
		public override ulong GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			return base.GetValueFromBag<ulong>(bag, cc, (string s, ulong l) => UxmlUnsignedLongAttributeDescription.ConvertValueToUlong(s, l), base.defaultValue);
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x000632EC File Offset: 0x000614EC
		private static ulong ConvertValueToUlong(string v, ulong defaultValue)
		{
			ulong num;
			bool flag = v == null || !ulong.TryParse(v, out num);
			ulong num2;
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
