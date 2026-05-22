using System;

namespace System.Globalization
{
	// Token: 0x020006C3 RID: 1731
	internal interface ISimpleCollator
	{
		// Token: 0x060037E7 RID: 14311
		SortKey GetSortKey(string source, CompareOptions options);

		// Token: 0x060037E8 RID: 14312
		int Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options);

		// Token: 0x060037E9 RID: 14313
		bool IsPrefix(string src, string target, CompareOptions opt);

		// Token: 0x060037EA RID: 14314
		bool IsSuffix(string src, string target, CompareOptions opt);

		// Token: 0x060037EB RID: 14315
		int IndexOf(string s, string target, int start, int length, CompareOptions opt);

		// Token: 0x060037EC RID: 14316
		int LastIndexOf(string s, string target, int start, int length, CompareOptions opt);
	}
}
