using System;

namespace Unity.Properties
{
	// Token: 0x02000006 RID: 6
	public class DelegateProperty<TContainer, TValue> : Property<TContainer, TValue>
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		public override string Name { get; }

		// Token: 0x06000006 RID: 6 RVA: 0x00002058 File Offset: 0x00000258
		public DelegateProperty(string name, PropertyGetter<TContainer, TValue> getter, PropertySetter<TContainer, TValue> setter = null)
		{
			this.Name = name;
			if (getter == null)
			{
				throw new ArgumentException("getter");
			}
			this.m_Getter = getter;
			this.m_Setter = setter;
		}

		// Token: 0x04000001 RID: 1
		private readonly PropertyGetter<TContainer, TValue> m_Getter;

		// Token: 0x04000002 RID: 2
		private readonly PropertySetter<TContainer, TValue> m_Setter;
	}
}
