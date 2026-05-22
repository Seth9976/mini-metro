using System;
using System.Collections;

namespace System.Security.Cryptography
{
	/// <summary>Provides the ability to navigate through an <see cref="T:System.Security.Cryptography.OidCollection" /> object. This class cannot be inherited.</summary>
	// Token: 0x020001F2 RID: 498
	public sealed class OidEnumerator : IEnumerator
	{
		// Token: 0x06000BE0 RID: 3040 RVA: 0x00038CEF File Offset: 0x00036EEF
		internal OidEnumerator(OidCollection oids)
		{
			this._oids = oids;
			this._current = -1;
		}

		/// <summary>Gets the current <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>The current <see cref="T:System.Security.Cryptography.Oid" /> object in the collection.</returns>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00038D05 File Offset: 0x00036F05
		public Oid Current
		{
			get
			{
				return this._oids[this._current];
			}
		}

		/// <summary>Gets the current <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>The current <see cref="T:System.Security.Cryptography.Oid" /> object.</returns>
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x00038D18 File Offset: 0x00036F18
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		/// <summary>Advances to the next <see cref="T:System.Security.Cryptography.Oid" /> object in an <see cref="T:System.Security.Cryptography.OidCollection" /> object.</summary>
		/// <returns>true, if the enumerator was successfully advanced to the next element; false, if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06000BE3 RID: 3043 RVA: 0x00038D20 File Offset: 0x00036F20
		public bool MoveNext()
		{
			if (this._current >= this._oids.Count - 1)
			{
				return false;
			}
			this._current++;
			return true;
		}

		/// <summary>Sets an enumerator to its initial position.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06000BE4 RID: 3044 RVA: 0x00038D48 File Offset: 0x00036F48
		public void Reset()
		{
			this._current = -1;
		}

		// Token: 0x0400089C RID: 2204
		private readonly OidCollection _oids;

		// Token: 0x0400089D RID: 2205
		private int _current;
	}
}
