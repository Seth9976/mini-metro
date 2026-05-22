using System;
using System.Collections;

namespace System.Runtime.Serialization
{
	/// <summary>Provides a formatter-friendly mechanism for parsing the data in <see cref="T:System.Runtime.Serialization.SerializationInfo" />. This class cannot be inherited.</summary>
	// Token: 0x020004B2 RID: 1202
	public sealed class SerializationInfoEnumerator : IEnumerator
	{
		// Token: 0x060026B4 RID: 9908 RVA: 0x0009A0BB File Offset: 0x000982BB
		internal SerializationInfoEnumerator(string[] members, object[] info, Type[] types, int numItems)
		{
			this._members = members;
			this._data = info;
			this._types = types;
			this._numItems = numItems - 1;
			this._currItem = -1;
			this._current = false;
		}

		/// <summary>Updates the enumerator to the next item.</summary>
		/// <returns>true if a new element is found; otherwise, false.</returns>
		// Token: 0x060026B5 RID: 9909 RVA: 0x0009A0F0 File Offset: 0x000982F0
		public bool MoveNext()
		{
			if (this._currItem < this._numItems)
			{
				this._currItem++;
				this._current = true;
			}
			else
			{
				this._current = false;
			}
			return this._current;
		}

		/// <summary>Gets the current item in the collection.</summary>
		/// <returns>A <see cref="T:System.Runtime.Serialization.SerializationEntry" /> that contains the current serialization data.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumeration has not started or has already ended. </exception>
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x0009A124 File Offset: 0x00098324
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		/// <summary>Gets the item currently being examined.</summary>
		/// <returns>The item currently being examined.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration. </exception>
		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x0009A134 File Offset: 0x00098334
		public SerializationEntry Current
		{
			get
			{
				if (!this._current)
				{
					throw new InvalidOperationException("Enumeration has either not started or has already finished.");
				}
				return new SerializationEntry(this._members[this._currItem], this._data[this._currItem], this._types[this._currItem]);
			}
		}

		/// <summary>Resets the enumerator to the first item.</summary>
		// Token: 0x060026B8 RID: 9912 RVA: 0x0009A180 File Offset: 0x00098380
		public void Reset()
		{
			this._currItem = -1;
			this._current = false;
		}

		/// <summary>Gets the name for the item currently being examined.</summary>
		/// <returns>The item name.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration. </exception>
		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060026B9 RID: 9913 RVA: 0x0009A190 File Offset: 0x00098390
		public string Name
		{
			get
			{
				if (!this._current)
				{
					throw new InvalidOperationException("Enumeration has either not started or has already finished.");
				}
				return this._members[this._currItem];
			}
		}

		/// <summary>Gets the value of the item currently being examined.</summary>
		/// <returns>The value of the item currently being examined.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration. </exception>
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x0009A1B2 File Offset: 0x000983B2
		public object Value
		{
			get
			{
				if (!this._current)
				{
					throw new InvalidOperationException("Enumeration has either not started or has already finished.");
				}
				return this._data[this._currItem];
			}
		}

		/// <summary>Gets the type of the item currently being examined.</summary>
		/// <returns>The type of the item currently being examined.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator has not started enumerating items or has reached the end of the enumeration. </exception>
		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060026BB RID: 9915 RVA: 0x0009A1D4 File Offset: 0x000983D4
		public Type ObjectType
		{
			get
			{
				if (!this._current)
				{
					throw new InvalidOperationException("Enumeration has either not started or has already finished.");
				}
				return this._types[this._currItem];
			}
		}

		// Token: 0x0400133E RID: 4926
		private readonly string[] _members;

		// Token: 0x0400133F RID: 4927
		private readonly object[] _data;

		// Token: 0x04001340 RID: 4928
		private readonly Type[] _types;

		// Token: 0x04001341 RID: 4929
		private readonly int _numItems;

		// Token: 0x04001342 RID: 4930
		private int _currItem;

		// Token: 0x04001343 RID: 4931
		private bool _current;
	}
}
