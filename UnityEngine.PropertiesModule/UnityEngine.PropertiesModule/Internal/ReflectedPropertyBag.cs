using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000065 RID: 101
	[ReflectedPropertyBag]
	internal class ReflectedPropertyBag<TContainer> : ContainerPropertyBag<TContainer>
	{
		// Token: 0x060000ED RID: 237 RVA: 0x00003E64 File Offset: 0x00002064
		internal new void AddProperty<TValue>(Property<TContainer, TValue> property)
		{
			TContainer tcontainer = default(TContainer);
			IProperty<TContainer> property2;
			bool flag = base.TryGetProperty(ref tcontainer, property.Name, out property2);
			if (flag)
			{
				bool flag2 = property2.DeclaredValueType() == typeof(TValue);
				if (!flag2)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						"Detected multiple return types for PropertyBag=[",
						TypeUtility.GetTypeDisplayName(typeof(TContainer)),
						"] Property=[",
						property.Name,
						"]. The property will use the most derived Type=[",
						TypeUtility.GetTypeDisplayName(property2.DeclaredValueType()),
						"] and IgnoreType=[",
						TypeUtility.GetTypeDisplayName(property.DeclaredValueType()),
						"]."
					}));
				}
			}
			else
			{
				base.AddProperty<TValue>(property);
			}
		}
	}
}
