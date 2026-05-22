using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Persists an 8-byte <see cref="T:System.DateTime" /> constant for a field or parameter.</summary>
	// Token: 0x02000580 RID: 1408
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[Serializable]
	public sealed class DateTimeConstantAttribute : CustomConstantAttribute
	{
		/// <summary>Gets the number of 100-nanosecond ticks that represent the date and time of this instance.</summary>
		/// <returns>The number of 100-nanosecond ticks that represent the date and time of this instance.</returns>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06002B55 RID: 11093 RVA: 0x000AA39F File Offset: 0x000A859F
		public override object Value
		{
			get
			{
				return this._date;
			}
		}

		// Token: 0x040016A3 RID: 5795
		private DateTime _date;
	}
}
