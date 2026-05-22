using System;
using System.Collections.Generic;
using Unity.Properties.Internal;

namespace Unity.Properties
{
	// Token: 0x02000009 RID: 9
	public abstract class Property<TContainer, TValue> : IProperty<TContainer>, IProperty, IAttributes
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8
		public abstract string Name { get; }

		// Token: 0x06000009 RID: 9 RVA: 0x00002086 File Offset: 0x00000286
		public Type DeclaredValueType()
		{
			return typeof(TValue);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002092 File Offset: 0x00000292
		protected void AddAttribute(Attribute attribute)
		{
			((IAttributes)this).AddAttribute(attribute);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000209C File Offset: 0x0000029C
		protected void AddAttributes(IEnumerable<Attribute> attributes)
		{
			((IAttributes)this).AddAttributes(attributes);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000020A8 File Offset: 0x000002A8
		void IAttributes.AddAttribute(Attribute attribute)
		{
			bool flag = attribute == null || attribute.GetType() == typeof(CreatePropertyAttribute);
			if (!flag)
			{
				bool flag2 = this.m_Attributes == null;
				if (flag2)
				{
					this.m_Attributes = new List<Attribute>();
				}
				this.m_Attributes.Add(attribute);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000020FC File Offset: 0x000002FC
		void IAttributes.AddAttributes(IEnumerable<Attribute> attributes)
		{
			bool flag = this.m_Attributes == null;
			if (flag)
			{
				this.m_Attributes = new List<Attribute>();
			}
			foreach (Attribute attribute in attributes)
			{
				bool flag2 = attribute == null || attribute.GetType() == typeof(CreatePropertyAttribute);
				if (!flag2)
				{
					this.m_Attributes.Add(attribute);
				}
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002188 File Offset: 0x00000388
		public bool HasAttribute<TAttribute>() where TAttribute : Attribute
		{
			int num = 0;
			for (;;)
			{
				int num2 = num;
				List<Attribute> attributes = this.m_Attributes;
				int? num3 = ((attributes != null) ? new int?(attributes.Count) : null);
				if (!((num2 < num3.GetValueOrDefault()) & (num3 != null)))
				{
					goto Block_3;
				}
				bool flag = this.m_Attributes[num] is TAttribute;
				if (flag)
				{
					break;
				}
				num++;
			}
			return true;
			Block_3:
			return false;
		}

		// Token: 0x04000004 RID: 4
		private List<Attribute> m_Attributes;
	}
}
