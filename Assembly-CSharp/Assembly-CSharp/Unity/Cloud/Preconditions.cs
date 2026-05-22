using System;

namespace Unity.Cloud
{
	// Token: 0x0200034A RID: 842
	public static class Preconditions
	{
		// Token: 0x06002311 RID: 8977 RVA: 0x000DE5E8 File Offset: 0x000DC7E8
		public static void ArgumentIsLessThanOrEqualToLength(object value, int length, string argumentName)
		{
			string text = value as string;
			if (text != null && text.Length > length)
			{
				throw new ArgumentException(argumentName);
			}
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x000DE610 File Offset: 0x000DC810
		public static void ArgumentNotNullOrWhitespace(object value, string argumentName)
		{
			if (value == null)
			{
				throw new ArgumentNullException(argumentName);
			}
			string text = value as string;
			if (text != null && text.Trim() == string.Empty)
			{
				throw new ArgumentNullException(argumentName);
			}
		}
	}
}
