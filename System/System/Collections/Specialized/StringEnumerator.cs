using System;

namespace System.Collections.Specialized
{
	/// <summary>Supports a simple iteration over a <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
	// Token: 0x02000378 RID: 888
	public class StringEnumerator
	{
		// Token: 0x060016C5 RID: 5829 RVA: 0x0005D327 File Offset: 0x0005B527
		internal StringEnumerator(StringCollection mappings)
		{
			this._temp = mappings;
			this._baseEnumerator = this._temp.GetEnumerator();
		}

		/// <summary>Gets the current element in the collection.</summary>
		/// <returns>The current element in the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element. </exception>
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0005D347 File Offset: 0x0005B547
		public string Current
		{
			get
			{
				return (string)this._baseEnumerator.Current;
			}
		}

		/// <summary>Advances the enumerator to the next element of the collection.</summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
		// Token: 0x060016C7 RID: 5831 RVA: 0x0005D359 File Offset: 0x0005B559
		public bool MoveNext()
		{
			return this._baseEnumerator.MoveNext();
		}

		// Token: 0x04000CCE RID: 3278
		private IEnumerator _baseEnumerator;

		// Token: 0x04000CCF RID: 3279
		private IEnumerable _temp;
	}
}
