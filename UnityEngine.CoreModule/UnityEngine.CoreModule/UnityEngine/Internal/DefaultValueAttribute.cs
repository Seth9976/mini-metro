using System;

namespace UnityEngine.Internal
{
	// Token: 0x0200024C RID: 588
	[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.GenericParameter)]
	[Serializable]
	public class DefaultValueAttribute : Attribute
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x0001490F File Offset: 0x00012B0F
		public DefaultValueAttribute(string value)
		{
			this.DefaultValue = value;
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x00014920 File Offset: 0x00012B20
		public object Value
		{
			get
			{
				return this.DefaultValue;
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00014938 File Offset: 0x00012B38
		public override bool Equals(object obj)
		{
			DefaultValueAttribute defaultValueAttribute = obj as DefaultValueAttribute;
			bool flag = defaultValueAttribute == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.DefaultValue == null;
				if (flag3)
				{
					flag2 = defaultValueAttribute.Value == null;
				}
				else
				{
					flag2 = this.DefaultValue.Equals(defaultValueAttribute.Value);
				}
			}
			return flag2;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00014988 File Offset: 0x00012B88
		public override int GetHashCode()
		{
			bool flag = this.DefaultValue == null;
			int num;
			if (flag)
			{
				num = base.GetHashCode();
			}
			else
			{
				num = this.DefaultValue.GetHashCode();
			}
			return num;
		}

		// Token: 0x04000612 RID: 1554
		private object DefaultValue;
	}
}
