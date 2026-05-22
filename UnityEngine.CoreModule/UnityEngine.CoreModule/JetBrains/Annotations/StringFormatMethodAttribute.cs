using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000066 RID: 102
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Delegate)]
	public sealed class StringFormatMethodAttribute : Attribute
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x0000355D File Offset: 0x0000175D
		public StringFormatMethodAttribute([NotNull] string formatParameterName)
		{
			this.<FormatParameterName>k__BackingField = formatParameterName;
		}
	}
}
