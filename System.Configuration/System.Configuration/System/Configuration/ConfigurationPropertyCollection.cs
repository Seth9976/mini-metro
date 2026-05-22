using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Configuration
{
	/// <summary>Represents a collection of configuration-element properties.</summary>
	// Token: 0x0200001D RID: 29
	public class ConfigurationPropertyCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> class. </summary>
		// Token: 0x060000FE RID: 254 RVA: 0x00005811 File Offset: 0x00003A11
		public ConfigurationPropertyCollection()
		{
			this.collection = new List<ConfigurationProperty>();
		}

		/// <summary>Gets the number of properties in the collection.</summary>
		/// <returns>The number of properties in the collection.</returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00005824 File Offset: 0x00003A24
		public int Count
		{
			get
			{
				return this.collection.Count;
			}
		}

		/// <summary>Gets the collection item with the specified name.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationProperty" /> with the specified <paramref name="name" />.</returns>
		/// <param name="name">The <see cref="T:System.Configuration.ConfigurationProperty" /> to return. </param>
		// Token: 0x1700004E RID: 78
		public ConfigurationProperty this[string name]
		{
			get
			{
				foreach (ConfigurationProperty configurationProperty in this.collection)
				{
					if (configurationProperty.Name == name)
					{
						return configurationProperty;
					}
				}
				return null;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized (thread safe).</summary>
		/// <returns>true if access to the <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> is synchronized; otherwise, false.</returns>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00003728 File Offset: 0x00001928
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object to synchronize access to the collection.</summary>
		/// <returns>The object to synchronize access to the collection.</returns>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005898 File Offset: 0x00003A98
		public object SyncRoot
		{
			get
			{
				return this.collection;
			}
		}

		/// <summary>Adds a configuration property to the collection.</summary>
		/// <param name="property">The <see cref="T:System.Configuration.ConfigurationProperty" />  to add. </param>
		// Token: 0x06000103 RID: 259 RVA: 0x000058A0 File Offset: 0x00003AA0
		public void Add(ConfigurationProperty property)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			this.collection.Add(property);
		}

		/// <summary>Copies this collection to an array.</summary>
		/// <param name="array">The array to which to copy.</param>
		/// <param name="index">The index location at which to begin copying.</param>
		// Token: 0x06000104 RID: 260 RVA: 0x000058BC File Offset: 0x00003ABC
		void ICollection.CopyTo(Array array, int index)
		{
			((ICollection)this.collection).CopyTo(array, index);
		}

		/// <summary>Gets the <see cref="T:System.Collections.IEnumerator" /> object as it applies to the collection.</summary>
		/// <returns>The <see cref="T:System.Collections.IEnumerator" /> object as it applies to the collection</returns>
		// Token: 0x06000105 RID: 261 RVA: 0x000058CB File Offset: 0x00003ACB
		public IEnumerator GetEnumerator()
		{
			return this.collection.GetEnumerator();
		}

		/// <summary>Removes a configuration property from the collection.</summary>
		/// <returns>true if the specified <see cref="T:System.Configuration.ConfigurationProperty" /> was removed; otherwise, false.</returns>
		/// <param name="name">The <see cref="T:System.Configuration.ConfigurationProperty" /> to remove. </param>
		// Token: 0x06000106 RID: 262 RVA: 0x000058DD File Offset: 0x00003ADD
		public bool Remove(string name)
		{
			return this.collection.Remove(this[name]);
		}

		// Token: 0x04000072 RID: 114
		private List<ConfigurationProperty> collection;
	}
}
