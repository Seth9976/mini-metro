using System;
using Unity;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single regular expression match.</summary>
	// Token: 0x02000178 RID: 376
	[Serializable]
	public class Match : Group
	{
		// Token: 0x060007C2 RID: 1986 RVA: 0x00022480 File Offset: 0x00020680
		internal Match(Regex regex, int capcount, string text, int begpos, int len, int startpos)
			: base(text, new int[2], 0, "0")
		{
			this._regex = regex;
			this._matchcount = new int[capcount];
			this._matches = new int[capcount][];
			this._matches[0] = this._caps;
			this._textbeg = begpos;
			this._textend = begpos + len;
			this._textstart = startpos;
			this._balancing = false;
		}

		/// <summary>Gets the empty group. All failed matches return this empty match.</summary>
		/// <returns>An empty match.</returns>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x000224EF File Offset: 0x000206EF
		public static Match Empty { get; } = new Match(null, 1, string.Empty, 0, 0, 0);

		// Token: 0x060007C4 RID: 1988 RVA: 0x000224F8 File Offset: 0x000206F8
		internal virtual void Reset(Regex regex, string text, int textbeg, int textend, int textstart)
		{
			this._regex = regex;
			base.Text = text;
			this._textbeg = textbeg;
			this._textend = textend;
			this._textstart = textstart;
			for (int i = 0; i < this._matchcount.Length; i++)
			{
				this._matchcount[i] = 0;
			}
			this._balancing = false;
		}

		/// <summary>Gets a collection of groups matched by the regular expression.</summary>
		/// <returns>The character groups matched by the pattern.</returns>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0002254D File Offset: 0x0002074D
		public virtual GroupCollection Groups
		{
			get
			{
				if (this._groupcoll == null)
				{
					this._groupcoll = new GroupCollection(this, null);
				}
				return this._groupcoll;
			}
		}

		/// <summary>Returns the expansion of the specified replacement pattern. </summary>
		/// <returns>The expanded version of the <paramref name="replacement" /> parameter.</returns>
		/// <param name="replacement">The replacement pattern to use. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="replacement" /> is null.</exception>
		/// <exception cref="T:System.NotSupportedException">Expansion is not allowed for this pattern.</exception>
		// Token: 0x060007C6 RID: 1990 RVA: 0x0002256C File Offset: 0x0002076C
		public virtual string Result(string replacement)
		{
			if (replacement == null)
			{
				throw new ArgumentNullException("replacement");
			}
			if (this._regex == null)
			{
				throw new NotSupportedException("Result cannot be called on a failed Match.");
			}
			return RegexReplacement.GetOrCreate(this._regex._replref, replacement, this._regex.caps, this._regex.capsize, this._regex.capnames, this._regex.roptions).Replacement(this);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000225E0 File Offset: 0x000207E0
		internal virtual ReadOnlySpan<char> GroupToStringImpl(int groupnum)
		{
			int num = this._matchcount[groupnum];
			if (num == 0)
			{
				return string.Empty;
			}
			int[] array = this._matches[groupnum];
			return base.Text.AsSpan(array[(num - 1) * 2], array[num * 2 - 1]);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00022626 File Offset: 0x00020826
		internal ReadOnlySpan<char> LastGroupToStringImpl()
		{
			return this.GroupToStringImpl(this._matchcount.Length - 1);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00022638 File Offset: 0x00020838
		internal virtual void AddMatch(int cap, int start, int len)
		{
			if (this._matches[cap] == null)
			{
				this._matches[cap] = new int[2];
			}
			int num = this._matchcount[cap];
			if (num * 2 + 2 > this._matches[cap].Length)
			{
				int[] array = this._matches[cap];
				int[] array2 = new int[num * 8];
				for (int i = 0; i < num * 2; i++)
				{
					array2[i] = array[i];
				}
				this._matches[cap] = array2;
			}
			this._matches[cap][num * 2] = start;
			this._matches[cap][num * 2 + 1] = len;
			this._matchcount[cap] = num + 1;
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000226D0 File Offset: 0x000208D0
		internal virtual void BalanceMatch(int cap)
		{
			this._balancing = true;
			int num = this._matchcount[cap] * 2 - 2;
			if (this._matches[cap][num] < 0)
			{
				num = -3 - this._matches[cap][num];
			}
			num -= 2;
			if (num >= 0 && this._matches[cap][num] < 0)
			{
				this.AddMatch(cap, this._matches[cap][num], this._matches[cap][num + 1]);
				return;
			}
			this.AddMatch(cap, -3 - num, -4 - num);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0002274E File Offset: 0x0002094E
		internal virtual void RemoveMatch(int cap)
		{
			this._matchcount[cap]--;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00022761 File Offset: 0x00020961
		internal virtual bool IsMatched(int cap)
		{
			return cap < this._matchcount.Length && this._matchcount[cap] > 0 && this._matches[cap][this._matchcount[cap] * 2 - 1] != -2;
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00022798 File Offset: 0x00020998
		internal virtual int MatchIndex(int cap)
		{
			int num = this._matches[cap][this._matchcount[cap] * 2 - 2];
			if (num >= 0)
			{
				return num;
			}
			return this._matches[cap][-3 - num];
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x000227D0 File Offset: 0x000209D0
		internal virtual int MatchLength(int cap)
		{
			int num = this._matches[cap][this._matchcount[cap] * 2 - 1];
			if (num >= 0)
			{
				return num;
			}
			return this._matches[cap][-3 - num];
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00022808 File Offset: 0x00020A08
		internal virtual void Tidy(int textpos)
		{
			int[] array = this._matches[0];
			base.Index = array[0];
			base.Length = array[1];
			this._textpos = textpos;
			this._capcount = this._matchcount[0];
			if (this._balancing)
			{
				for (int i = 0; i < this._matchcount.Length; i++)
				{
					int num = this._matchcount[i] * 2;
					int[] array2 = this._matches[i];
					int j = 0;
					while (j < num && array2[j] >= 0)
					{
						j++;
					}
					int num2 = j;
					while (j < num)
					{
						if (array2[j] < 0)
						{
							num2--;
						}
						else
						{
							if (j != num2)
							{
								array2[num2] = array2[j];
							}
							num2++;
						}
						j++;
					}
					this._matchcount[i] = num2 / 2;
				}
				this._balancing = false;
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal Match()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040005E5 RID: 1509
		internal GroupCollection _groupcoll;

		// Token: 0x040005E6 RID: 1510
		internal Regex _regex;

		// Token: 0x040005E7 RID: 1511
		internal int _textbeg;

		// Token: 0x040005E8 RID: 1512
		internal int _textpos;

		// Token: 0x040005E9 RID: 1513
		internal int _textend;

		// Token: 0x040005EA RID: 1514
		internal int _textstart;

		// Token: 0x040005EB RID: 1515
		internal int[][] _matches;

		// Token: 0x040005EC RID: 1516
		internal int[] _matchcount;

		// Token: 0x040005ED RID: 1517
		internal bool _balancing;
	}
}
