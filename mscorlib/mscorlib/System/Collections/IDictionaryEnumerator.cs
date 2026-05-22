using System;

namespace System.Collections
{
	/// <summary>Enumerates the elements of a nongeneric dictionary.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020006F7 RID: 1783
	public interface IDictionaryEnumerator : IEnumerator
	{
		/// <summary>Gets the key of the current dictionary entry.</summary>
		/// <returns>The key of the current element of the enumeration.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.IDictionaryEnumerator" /> is positioned before the first entry of the dictionary or after the last entry. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06003926 RID: 14630
		object Key { get; }

		/// <summary>Gets the value of the current dictionary entry.</summary>
		/// <returns>The value of the current element of the enumeration.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.IDictionaryEnumerator" /> is positioned before the first entry of the dictionary or after the last entry. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06003927 RID: 14631
		object Value { get; }

		/// <summary>Gets both the key and the value of the current dictionary entry.</summary>
		/// <returns>A <see cref="T:System.Collections.DictionaryEntry" /> containing both the key and the value of the current dictionary entry.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.IDictionaryEnumerator" /> is positioned before the first entry of the dictionary or after the last entry. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06003928 RID: 14632
		DictionaryEntry Entry { get; }
	}
}
