using System;

namespace System
{
	/// <summary>Marks the program elements that are no longer in use. This class cannot be inherited.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000123 RID: 291
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[Serializable]
	public sealed class ObsoleteAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ObsoleteAttribute" /> class with default properties.</summary>
		// Token: 0x060009D6 RID: 2518 RVA: 0x0002DF61 File Offset: 0x0002C161
		public ObsoleteAttribute()
		{
			this._message = null;
			this._error = false;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObsoleteAttribute" /> class with a specified workaround message.</summary>
		/// <param name="message">The text string that describes alternative workarounds. </param>
		// Token: 0x060009D7 RID: 2519 RVA: 0x0002DF77 File Offset: 0x0002C177
		public ObsoleteAttribute(string message)
		{
			this._message = message;
			this._error = false;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObsoleteAttribute" /> class with a workaround message and a Boolean value indicating whether the obsolete element usage is considered an error.</summary>
		/// <param name="message">The text string that describes alternative workarounds. </param>
		/// <param name="error">The Boolean value that indicates whether the obsolete element usage is considered an error. </param>
		// Token: 0x060009D8 RID: 2520 RVA: 0x0002DF8D File Offset: 0x0002C18D
		public ObsoleteAttribute(string message, bool error)
		{
			this._message = message;
			this._error = error;
		}

		/// <summary>Gets the workaround message, including a description of the alternative program elements.</summary>
		/// <returns>The workaround text string.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0002DFA3 File Offset: 0x0002C1A3
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		/// <summary>Gets a Boolean value indicating whether the compiler will treat usage of the obsolete program element as an error.</summary>
		/// <returns>true if the obsolete element usage is considered an error; otherwise, false. The default is false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0002DFAB File Offset: 0x0002C1AB
		public bool IsError
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x04000463 RID: 1123
		private string _message;

		// Token: 0x04000464 RID: 1124
		private bool _error;
	}
}
