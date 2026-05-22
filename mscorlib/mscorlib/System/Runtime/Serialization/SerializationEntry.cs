using System;

namespace System.Runtime.Serialization
{
	/// <summary>Holds the value, <see cref="T:System.Type" />, and name of a serialized object. </summary>
	// Token: 0x020004B1 RID: 1201
	public readonly struct SerializationEntry
	{
		// Token: 0x060026B1 RID: 9905 RVA: 0x0009A094 File Offset: 0x00098294
		internal SerializationEntry(string entryName, object entryValue, Type entryType)
		{
			this._name = entryName;
			this._value = entryValue;
			this._type = entryType;
		}

		/// <summary>Gets the value contained in the object.</summary>
		/// <returns>The value contained in the object.</returns>
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x0009A0AB File Offset: 0x000982AB
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		/// <summary>Gets the name of the object.</summary>
		/// <returns>The name of the object.</returns>
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x0009A0B3 File Offset: 0x000982B3
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x0400133B RID: 4923
		private readonly string _name;

		// Token: 0x0400133C RID: 4924
		private readonly object _value;

		// Token: 0x0400133D RID: 4925
		private readonly Type _type;
	}
}
