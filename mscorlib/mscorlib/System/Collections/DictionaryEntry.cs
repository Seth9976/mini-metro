using System;

namespace System.Collections
{
	/// <summary>Defines a dictionary key/value pair that can be set or retrieved.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020006F2 RID: 1778
	[Serializable]
	public struct DictionaryEntry
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Collections.DictionaryEntry" /> type with the specified key and value.</summary>
		/// <param name="key">The object defined in each key/value pair. </param>
		/// <param name="value">The definition associated with <paramref name="key" />. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is null and the .NET Framework version is 1.0 or 1.1. </exception>
		// Token: 0x0600390E RID: 14606 RVA: 0x000DD286 File Offset: 0x000DB486
		public DictionaryEntry(object key, object value)
		{
			this._key = key;
			this._value = value;
		}

		/// <summary>Gets or sets the key in the key/value pair.</summary>
		/// <returns>The key in the key/value pair.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x000DD296 File Offset: 0x000DB496
		public object Key
		{
			get
			{
				return this._key;
			}
		}

		/// <summary>Gets or sets the value in the key/value pair.</summary>
		/// <returns>The value in the key/value pair.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06003910 RID: 14608 RVA: 0x000DD29E File Offset: 0x000DB49E
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04001F75 RID: 8053
		private object _key;

		// Token: 0x04001F76 RID: 8054
		private object _value;
	}
}
