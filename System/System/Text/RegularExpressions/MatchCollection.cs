using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the set of successful matches found by iteratively applying a regular expression pattern to the input string.</summary>
	// Token: 0x0200017A RID: 378
	[DebuggerTypeProxy(typeof(CollectionDebuggerProxy<Match>))]
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	public class MatchCollection : IList<Match>, ICollection<Match>, IEnumerable<Match>, IEnumerable, IReadOnlyList<Match>, IReadOnlyCollection<Match>, IList, ICollection
	{
		// Token: 0x060007D4 RID: 2004 RVA: 0x0002292C File Offset: 0x00020B2C
		internal MatchCollection(Regex regex, string input, int beginning, int length, int startat)
		{
			if (startat < 0 || startat > input.Length)
			{
				throw new ArgumentOutOfRangeException("startat", "Start index cannot be less than 0 or greater than input length.");
			}
			this._regex = regex;
			this._input = input;
			this._beginning = beginning;
			this._length = length;
			this._startat = startat;
			this._prevlen = -1;
			this._matches = new List<Match>();
			this._done = false;
		}

		/// <summary>Gets a value that indicates whether the collection is read only.</summary>
		/// <returns>true in all cases. </returns>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00003C98 File Offset: 0x00001E98
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the number of matches.</summary>
		/// <returns>The number of matches.</returns>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0002299C File Offset: 0x00020B9C
		public int Count
		{
			get
			{
				this.EnsureInitialized();
				return this._matches.Count;
			}
		}

		/// <summary>Gets an individual member of the collection.</summary>
		/// <returns>The captured substring at position <paramref name="i" /> in the collection.</returns>
		/// <param name="i">Index into the <see cref="T:System.Text.RegularExpressions.Match" /> collection. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="i" /> is less than 0 or greater than or equal to <see cref="P:System.Text.RegularExpressions.MatchCollection.Count" />. </exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x17000192 RID: 402
		public virtual Match this[int i]
		{
			get
			{
				if (i < 0)
				{
					throw new ArgumentOutOfRangeException("i");
				}
				Match match = this.GetMatch(i);
				if (match == null)
				{
					throw new ArgumentOutOfRangeException("i");
				}
				return match;
			}
		}

		/// <summary>Provides an enumerator that iterates through the collection.</summary>
		/// <returns>An object that contains all <see cref="T:System.Text.RegularExpressions.Match" /> objects within the <see cref="T:System.Text.RegularExpressions.MatchCollection" />.</returns>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x060007D8 RID: 2008 RVA: 0x000229D5 File Offset: 0x00020BD5
		public IEnumerator GetEnumerator()
		{
			return new MatchCollection.Enumerator(this);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000229D5 File Offset: 0x00020BD5
		IEnumerator<Match> IEnumerable<Match>.GetEnumerator()
		{
			return new MatchCollection.Enumerator(this);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000229E0 File Offset: 0x00020BE0
		private Match GetMatch(int i)
		{
			if (this._matches.Count > i)
			{
				return this._matches[i];
			}
			if (this._done)
			{
				return null;
			}
			for (;;)
			{
				Match match = this._regex.Run(false, this._prevlen, this._input, this._beginning, this._length, this._startat);
				if (!match.Success)
				{
					break;
				}
				this._matches.Add(match);
				this._prevlen = match.Length;
				this._startat = match._textpos;
				if (this._matches.Count > i)
				{
					return match;
				}
			}
			this._done = true;
			return null;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00022A81 File Offset: 0x00020C81
		private void EnsureInitialized()
		{
			if (!this._done)
			{
				this.GetMatch(int.MaxValue);
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized (thread-safe).</summary>
		/// <returns>false in all cases.</returns>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0000297A File Offset: 0x00000B7A
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection. This property always returns the object itself.</returns>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0001B3AF File Offset: 0x000195AF
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Copies all the elements of the collection to the given array starting at the given index.</summary>
		/// <param name="array">The array the collection is to be copied into. </param>
		/// <param name="arrayIndex">The position in the array where copying is to begin. </param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is a multi-dimensional array.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="arrayIndex" /> is outside the bounds of <paramref name="array" />.-or-<paramref name="arrayIndex" /> plus <see cref="P:System.Text.RegularExpressions.MatchCollection.Count" /> is outside the bounds of <paramref name="array" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x060007DE RID: 2014 RVA: 0x00022A97 File Offset: 0x00020C97
		public void CopyTo(Array array, int arrayIndex)
		{
			this.EnsureInitialized();
			((ICollection)this._matches).CopyTo(array, arrayIndex);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00022AAC File Offset: 0x00020CAC
		public void CopyTo(Match[] array, int arrayIndex)
		{
			this.EnsureInitialized();
			this._matches.CopyTo(array, arrayIndex);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00022AC1 File Offset: 0x00020CC1
		int IList<Match>.IndexOf(Match item)
		{
			this.EnsureInitialized();
			return this._matches.IndexOf(item);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00021F35 File Offset: 0x00020135
		void IList<Match>.Insert(int index, Match item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00021F35 File Offset: 0x00020135
		void IList<Match>.RemoveAt(int index)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x17000195 RID: 405
		Match IList<Match>.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException("Collection is read-only.");
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00021F35 File Offset: 0x00020135
		void ICollection<Match>.Add(Match item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00021F35 File Offset: 0x00020135
		void ICollection<Match>.Clear()
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00022ADE File Offset: 0x00020CDE
		bool ICollection<Match>.Contains(Match item)
		{
			this.EnsureInitialized();
			return this._matches.Contains(item);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00021F35 File Offset: 0x00020135
		bool ICollection<Match>.Remove(Match item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00021F35 File Offset: 0x00020135
		int IList.Add(object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Clear()
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00022AF2 File Offset: 0x00020CF2
		bool IList.Contains(object value)
		{
			return value is Match && ((ICollection<Match>)this).Contains((Match)value);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00022B0A File Offset: 0x00020D0A
		int IList.IndexOf(object value)
		{
			if (!(value is Match))
			{
				return -1;
			}
			return ((IList<Match>)this).IndexOf((Match)value);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x00003C98 File Offset: 0x00001E98
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Remove(object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x17000197 RID: 407
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException("Collection is read-only.");
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal MatchCollection()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040005F0 RID: 1520
		private readonly Regex _regex;

		// Token: 0x040005F1 RID: 1521
		private readonly List<Match> _matches;

		// Token: 0x040005F2 RID: 1522
		private bool _done;

		// Token: 0x040005F3 RID: 1523
		private readonly string _input;

		// Token: 0x040005F4 RID: 1524
		private readonly int _beginning;

		// Token: 0x040005F5 RID: 1525
		private readonly int _length;

		// Token: 0x040005F6 RID: 1526
		private int _startat;

		// Token: 0x040005F7 RID: 1527
		private int _prevlen;

		// Token: 0x0200017B RID: 379
		[Serializable]
		private sealed class Enumerator : IEnumerator<Match>, IDisposable, IEnumerator
		{
			// Token: 0x060007F4 RID: 2036 RVA: 0x00022B22 File Offset: 0x00020D22
			internal Enumerator(MatchCollection collection)
			{
				this._collection = collection;
				this._index = -1;
			}

			// Token: 0x060007F5 RID: 2037 RVA: 0x00022B38 File Offset: 0x00020D38
			public bool MoveNext()
			{
				if (this._index == -2)
				{
					return false;
				}
				this._index++;
				if (this._collection.GetMatch(this._index) == null)
				{
					this._index = -2;
					return false;
				}
				return true;
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00022B72 File Offset: 0x00020D72
			public Match Current
			{
				get
				{
					if (this._index < 0)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return this._collection.GetMatch(this._index);
				}
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00022B99 File Offset: 0x00020D99
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060007F8 RID: 2040 RVA: 0x00022BA1 File Offset: 0x00020DA1
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x060007F9 RID: 2041 RVA: 0x0000306C File Offset: 0x0000126C
			void IDisposable.Dispose()
			{
			}

			// Token: 0x040005F8 RID: 1528
			private readonly MatchCollection _collection;

			// Token: 0x040005F9 RID: 1529
			private int _index;
		}
	}
}
