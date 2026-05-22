using System;
using System.Globalization;

namespace System
{
	// Token: 0x020000DD RID: 221
	public abstract class FormattableString : IFormattable
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000762 RID: 1890
		public abstract string Format { get; }

		// Token: 0x06000763 RID: 1891
		public abstract object[] GetArguments();

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000764 RID: 1892
		public abstract int ArgumentCount { get; }

		// Token: 0x06000765 RID: 1893
		public abstract object GetArgument(int index);

		// Token: 0x06000766 RID: 1894
		public abstract string ToString(IFormatProvider formatProvider);

		// Token: 0x06000767 RID: 1895 RVA: 0x0001E7CD File Offset: 0x0001C9CD
		string IFormattable.ToString(string ignored, IFormatProvider formatProvider)
		{
			return this.ToString(formatProvider);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0001E7D6 File Offset: 0x0001C9D6
		public override string ToString()
		{
			return this.ToString(CultureInfo.CurrentCulture);
		}
	}
}
