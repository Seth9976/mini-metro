using System;

namespace System.Diagnostics.SymbolStore
{
	/// <summary>The <see cref="T:System.Diagnostics.SymbolStore.SymbolToken" /> structure is an object representation of a token that represents symbolic information.</summary>
	// Token: 0x020006E4 RID: 1764
	public readonly struct SymbolToken
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.SymbolStore.SymbolToken" /> structure when given a value.</summary>
		/// <param name="val">The value to be used for the token. </param>
		// Token: 0x060038DE RID: 14558 RVA: 0x000DCFD4 File Offset: 0x000DB1D4
		public SymbolToken(int val)
		{
			this._token = val;
		}

		/// <summary>Generates the hash code for the current token.</summary>
		/// <returns>The hash code for the current token.</returns>
		// Token: 0x060038DF RID: 14559 RVA: 0x000DCFDD File Offset: 0x000DB1DD
		public override int GetHashCode()
		{
			return this._token;
		}

		/// <summary>Determines whether <paramref name="obj" /> is an instance of <see cref="T:System.Diagnostics.SymbolStore.SymbolToken" /> and is equal to this instance.</summary>
		/// <returns>true if <paramref name="obj" /> is an instance of <see cref="T:System.Diagnostics.SymbolStore.SymbolToken" /> and is equal to this instance; otherwise, false.</returns>
		/// <param name="obj">The object to check. </param>
		// Token: 0x060038E0 RID: 14560 RVA: 0x000DCFE5 File Offset: 0x000DB1E5
		public override bool Equals(object obj)
		{
			return obj is SymbolToken && this.Equals((SymbolToken)obj);
		}

		/// <summary>Determines whether <paramref name="obj" /> is equal to this instance.</summary>
		/// <returns>true if <paramref name="obj" /> is equal to this instance; otherwise, false.</returns>
		/// <param name="obj">The <see cref="T:System.Diagnostics.SymbolStore.SymbolToken" /> to check.</param>
		// Token: 0x060038E1 RID: 14561 RVA: 0x000DCFFD File Offset: 0x000DB1FD
		public bool Equals(SymbolToken obj)
		{
			return obj._token == this._token;
		}

		// Token: 0x04001F3F RID: 7999
		private readonly int _token;
	}
}
