using System;

namespace System.Linq
{
	// Token: 0x02000009 RID: 9
	internal static class Error
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000041B0 File Offset: 0x000023B0
		internal static Exception ArgumentNull(string s)
		{
			return new ArgumentNullException(s);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000041B8 File Offset: 0x000023B8
		internal static Exception ArgumentOutOfRange(string s)
		{
			return new ArgumentOutOfRangeException(s);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000041C0 File Offset: 0x000023C0
		internal static Exception MoreThanOneMatch()
		{
			return new InvalidOperationException("Sequence contains more than one matching element");
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000041CC File Offset: 0x000023CC
		internal static Exception NoElements()
		{
			return new InvalidOperationException("Sequence contains no elements");
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000041D8 File Offset: 0x000023D8
		internal static Exception NoMatch()
		{
			return new InvalidOperationException("Sequence contains no matching element");
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000041E4 File Offset: 0x000023E4
		internal static Exception NotSupported()
		{
			return new NotSupportedException();
		}
	}
}
