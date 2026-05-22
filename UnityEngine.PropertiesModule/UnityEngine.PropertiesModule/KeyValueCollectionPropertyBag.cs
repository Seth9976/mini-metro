using System;
using System.Collections.Generic;

namespace Unity.Properties
{
	// Token: 0x0200001A RID: 26
	public class KeyValueCollectionPropertyBag<TDictionary, TKey, TValue> : PropertyBag<TDictionary>, IPropertyBag<TDictionary>, IPropertyBag where TDictionary : IDictionary<TKey, TValue>
	{
		// Token: 0x04000015 RID: 21
		private readonly KeyValueCollectionPropertyBag<TDictionary, TKey, TValue>.KeyValuePairProperty m_KeyValuePairProperty = new KeyValueCollectionPropertyBag<TDictionary, TKey, TValue>.KeyValuePairProperty();

		// Token: 0x0200001B RID: 27
		private class KeyValuePairProperty : Property<TDictionary, KeyValuePair<TKey, TValue>>
		{
			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600003E RID: 62 RVA: 0x00002710 File Offset: 0x00000910
			public override string Name
			{
				get
				{
					TKey key = this.Key;
					return key.ToString();
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600003F RID: 63 RVA: 0x00002731 File Offset: 0x00000931
			public TKey Key { get; }
		}
	}
}
