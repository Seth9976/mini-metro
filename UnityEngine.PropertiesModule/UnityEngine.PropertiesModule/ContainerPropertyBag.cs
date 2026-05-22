using System;
using System.Collections.Generic;

namespace Unity.Properties
{
	// Token: 0x02000013 RID: 19
	public abstract class ContainerPropertyBag<TContainer> : PropertyBag<TContainer>
	{
		// Token: 0x0600002C RID: 44 RVA: 0x000025D4 File Offset: 0x000007D4
		static ContainerPropertyBag()
		{
			bool flag = !TypeTraits.IsContainer(typeof(TContainer));
			if (flag)
			{
				throw new InvalidOperationException(string.Format("Failed to create a property bag for Type=[{0}]. The type is not a valid container type.", typeof(TContainer)));
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002613 File Offset: 0x00000813
		protected void AddProperty<TValue>(Property<TContainer, TValue> property)
		{
			this.m_PropertiesList.Add(property);
			this.m_PropertiesHash.Add(property.Name, property);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002636 File Offset: 0x00000836
		public bool TryGetProperty(ref TContainer container, string name, out IProperty<TContainer> property)
		{
			return this.m_PropertiesHash.TryGetValue(name, out property);
		}

		// Token: 0x04000011 RID: 17
		private readonly List<IProperty<TContainer>> m_PropertiesList = new List<IProperty<TContainer>>();

		// Token: 0x04000012 RID: 18
		private readonly Dictionary<string, IProperty<TContainer>> m_PropertiesHash = new Dictionary<string, IProperty<TContainer>>();
	}
}
