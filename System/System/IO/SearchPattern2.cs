using System;

namespace System.IO
{
	// Token: 0x020003C1 RID: 961
	internal class SearchPattern2
	{
		// Token: 0x06001880 RID: 6272 RVA: 0x00063355 File Offset: 0x00061555
		public SearchPattern2(string pattern)
			: this(pattern, false)
		{
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0006335F File Offset: 0x0006155F
		public SearchPattern2(string pattern, bool ignore)
		{
			this.ignore = ignore;
			this.pattern = pattern;
			this.Compile(pattern);
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0006337C File Offset: 0x0006157C
		public bool IsMatch(string text, bool ignorecase)
		{
			if (!this.hasWildcard && string.Compare(this.pattern, text, ignorecase) == 0)
			{
				return true;
			}
			string fileName = Path.GetFileName(text);
			if (!this.hasWildcard)
			{
				return string.Compare(this.pattern, fileName, ignorecase) == 0;
			}
			return this.Match(this.ops, fileName, 0);
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x000633D3 File Offset: 0x000615D3
		public bool IsMatch(string text)
		{
			return this.IsMatch(text, this.ignore);
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x000633E2 File Offset: 0x000615E2
		public bool HasWildcard
		{
			get
			{
				return this.hasWildcard;
			}
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x000633EC File Offset: 0x000615EC
		private void Compile(string pattern)
		{
			if (pattern == null || pattern.IndexOfAny(SearchPattern2.InvalidChars) >= 0)
			{
				throw new ArgumentException("Invalid search pattern: '" + pattern + "'");
			}
			if (pattern == "*")
			{
				this.ops = new SearchPattern2.Op(SearchPattern2.OpCode.True);
				this.hasWildcard = true;
				return;
			}
			this.ops = null;
			int i = 0;
			SearchPattern2.Op op = null;
			while (i < pattern.Length)
			{
				char c = pattern[i];
				SearchPattern2.Op op2;
				if (c != '*')
				{
					if (c == '?')
					{
						op2 = new SearchPattern2.Op(SearchPattern2.OpCode.AnyChar);
						i++;
						this.hasWildcard = true;
					}
					else
					{
						op2 = new SearchPattern2.Op(SearchPattern2.OpCode.ExactString);
						int num = pattern.IndexOfAny(SearchPattern2.WildcardChars, i);
						if (num < 0)
						{
							num = pattern.Length;
						}
						op2.Argument = pattern.Substring(i, num - i);
						if (this.ignore)
						{
							op2.Argument = op2.Argument.ToLower();
						}
						i = num;
					}
				}
				else
				{
					op2 = new SearchPattern2.Op(SearchPattern2.OpCode.AnyString);
					i++;
					this.hasWildcard = true;
				}
				if (op == null)
				{
					this.ops = op2;
				}
				else
				{
					op.Next = op2;
				}
				op = op2;
			}
			if (op == null)
			{
				this.ops = new SearchPattern2.Op(SearchPattern2.OpCode.End);
				return;
			}
			op.Next = new SearchPattern2.Op(SearchPattern2.OpCode.End);
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x00063518 File Offset: 0x00061718
		private bool Match(SearchPattern2.Op op, string text, int ptr)
		{
			while (op != null)
			{
				switch (op.Code)
				{
				case SearchPattern2.OpCode.ExactString:
				{
					int length = op.Argument.Length;
					if (ptr + length > text.Length)
					{
						return false;
					}
					string text2 = text.Substring(ptr, length);
					if (this.ignore)
					{
						text2 = text2.ToLower();
					}
					if (text2 != op.Argument)
					{
						return false;
					}
					ptr += length;
					break;
				}
				case SearchPattern2.OpCode.AnyChar:
					if (++ptr > text.Length)
					{
						return false;
					}
					break;
				case SearchPattern2.OpCode.AnyString:
					while (ptr <= text.Length)
					{
						if (this.Match(op.Next, text, ptr))
						{
							return true;
						}
						ptr++;
					}
					return false;
				case SearchPattern2.OpCode.End:
					return ptr == text.Length;
				case SearchPattern2.OpCode.True:
					return true;
				}
				op = op.Next;
			}
			return true;
		}

		// Token: 0x04000E15 RID: 3605
		private SearchPattern2.Op ops;

		// Token: 0x04000E16 RID: 3606
		private bool ignore;

		// Token: 0x04000E17 RID: 3607
		private bool hasWildcard;

		// Token: 0x04000E18 RID: 3608
		private string pattern;

		// Token: 0x04000E19 RID: 3609
		internal static readonly char[] WildcardChars = new char[] { '*', '?' };

		// Token: 0x04000E1A RID: 3610
		internal static readonly char[] InvalidChars = new char[]
		{
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar
		};

		// Token: 0x020003C2 RID: 962
		private class Op
		{
			// Token: 0x06001888 RID: 6280 RVA: 0x0006361A File Offset: 0x0006181A
			public Op(SearchPattern2.OpCode code)
			{
				this.Code = code;
				this.Argument = null;
				this.Next = null;
			}

			// Token: 0x04000E1B RID: 3611
			public SearchPattern2.OpCode Code;

			// Token: 0x04000E1C RID: 3612
			public string Argument;

			// Token: 0x04000E1D RID: 3613
			public SearchPattern2.Op Next;
		}

		// Token: 0x020003C3 RID: 963
		private enum OpCode
		{
			// Token: 0x04000E1F RID: 3615
			ExactString,
			// Token: 0x04000E20 RID: 3616
			AnyChar,
			// Token: 0x04000E21 RID: 3617
			AnyString,
			// Token: 0x04000E22 RID: 3618
			End,
			// Token: 0x04000E23 RID: 3619
			True
		}
	}
}
