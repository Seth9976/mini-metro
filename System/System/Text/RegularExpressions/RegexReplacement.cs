using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000191 RID: 401
	internal sealed class RegexReplacement
	{
		// Token: 0x06000965 RID: 2405 RVA: 0x0002EF1C File Offset: 0x0002D11C
		public RegexReplacement(string rep, RegexNode concat, Hashtable _caps)
		{
			if (concat.Type() != 25)
			{
				throw new ArgumentException("Replacement pattern error.");
			}
			StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
			List<string> list = new List<string>();
			List<int> list2 = new List<int>();
			int i = 0;
			while (i < concat.ChildCount())
			{
				RegexNode regexNode = concat.Child(i);
				switch (regexNode.Type())
				{
				case 9:
					stringBuilder.Append(regexNode.Ch);
					break;
				case 10:
				case 11:
					goto IL_00E2;
				case 12:
					stringBuilder.Append(regexNode.Str);
					break;
				case 13:
				{
					if (stringBuilder.Length > 0)
					{
						list2.Add(list.Count);
						list.Add(stringBuilder.ToString());
						stringBuilder.Length = 0;
					}
					int num = regexNode.M;
					if (_caps != null && num >= 0)
					{
						num = (int)_caps[num];
					}
					list2.Add(-5 - num);
					break;
				}
				default:
					goto IL_00E2;
				}
				i++;
				continue;
				IL_00E2:
				throw new ArgumentException("Replacement pattern error.");
			}
			if (stringBuilder.Length > 0)
			{
				list2.Add(list.Count);
				list.Add(stringBuilder.ToString());
			}
			StringBuilderCache.Release(stringBuilder);
			this.Pattern = rep;
			this._strings = list;
			this._rules = list2;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002F064 File Offset: 0x0002D264
		public static RegexReplacement GetOrCreate(WeakReference<RegexReplacement> replRef, string replacement, Hashtable caps, int capsize, Hashtable capnames, RegexOptions roptions)
		{
			RegexReplacement regexReplacement;
			if (!replRef.TryGetTarget(out regexReplacement) || !regexReplacement.Pattern.Equals(replacement))
			{
				regexReplacement = RegexParser.ParseReplacement(replacement, caps, capsize, capnames, roptions);
				replRef.SetTarget(regexReplacement);
			}
			return regexReplacement;
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0002F09E File Offset: 0x0002D29E
		public string Pattern { get; }

		// Token: 0x06000968 RID: 2408 RVA: 0x0002F0A8 File Offset: 0x0002D2A8
		private void ReplacementImpl(StringBuilder sb, Match match)
		{
			for (int i = 0; i < this._rules.Count; i++)
			{
				int num = this._rules[i];
				if (num >= 0)
				{
					sb.Append(this._strings[num]);
				}
				else if (num < -4)
				{
					sb.Append(match.GroupToStringImpl(-5 - num));
				}
				else
				{
					switch (-5 - num)
					{
					case -4:
						sb.Append(match.Text);
						break;
					case -3:
						sb.Append(match.LastGroupToStringImpl());
						break;
					case -2:
						sb.Append(match.GetRightSubstring());
						break;
					case -1:
						sb.Append(match.GetLeftSubstring());
						break;
					}
				}
			}
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0002F16C File Offset: 0x0002D36C
		public string Replacement(Match match)
		{
			StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
			this.ReplacementImpl(stringBuilder, match);
			return StringBuilderCache.GetStringAndRelease(stringBuilder);
		}

		// Token: 0x040006F6 RID: 1782
		private const int Specials = 4;

		// Token: 0x040006F7 RID: 1783
		public const int LeftPortion = -1;

		// Token: 0x040006F8 RID: 1784
		public const int RightPortion = -2;

		// Token: 0x040006F9 RID: 1785
		public const int LastGroup = -3;

		// Token: 0x040006FA RID: 1786
		public const int WholeString = -4;

		// Token: 0x040006FB RID: 1787
		private readonly List<string> _strings;

		// Token: 0x040006FC RID: 1788
		private readonly List<int> _rules;
	}
}
