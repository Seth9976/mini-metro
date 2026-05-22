using System;

namespace System.Xml.Serialization
{
	// Token: 0x020000F5 RID: 245
	internal class CodeGeneratorConversionException : Exception
	{
		// Token: 0x06000D2F RID: 3375 RVA: 0x0003ABA6 File Offset: 0x00038DA6
		public CodeGeneratorConversionException(Type sourceType, Type targetType, bool isAddress, string reason)
		{
			this.sourceType = sourceType;
			this.targetType = targetType;
			this.isAddress = isAddress;
			this.reason = reason;
		}

		// Token: 0x0400059B RID: 1435
		private Type sourceType;

		// Token: 0x0400059C RID: 1436
		private Type targetType;

		// Token: 0x0400059D RID: 1437
		private bool isAddress;

		// Token: 0x0400059E RID: 1438
		private string reason;
	}
}
