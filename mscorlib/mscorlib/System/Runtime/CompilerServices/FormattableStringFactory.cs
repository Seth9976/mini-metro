using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000584 RID: 1412
	public static class FormattableStringFactory
	{
		// Token: 0x06002B5C RID: 11100 RVA: 0x000AA3F7 File Offset: 0x000A85F7
		public static FormattableString Create(string format, params object[] arguments)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			return new FormattableStringFactory.ConcreteFormattableString(format, arguments);
		}

		// Token: 0x02000585 RID: 1413
		private sealed class ConcreteFormattableString : FormattableString
		{
			// Token: 0x06002B5D RID: 11101 RVA: 0x000AA41C File Offset: 0x000A861C
			internal ConcreteFormattableString(string format, object[] arguments)
			{
				this._format = format;
				this._arguments = arguments;
			}

			// Token: 0x170005B7 RID: 1463
			// (get) Token: 0x06002B5E RID: 11102 RVA: 0x000AA432 File Offset: 0x000A8632
			public override string Format
			{
				get
				{
					return this._format;
				}
			}

			// Token: 0x06002B5F RID: 11103 RVA: 0x000AA43A File Offset: 0x000A863A
			public override object[] GetArguments()
			{
				return this._arguments;
			}

			// Token: 0x170005B8 RID: 1464
			// (get) Token: 0x06002B60 RID: 11104 RVA: 0x000AA442 File Offset: 0x000A8642
			public override int ArgumentCount
			{
				get
				{
					return this._arguments.Length;
				}
			}

			// Token: 0x06002B61 RID: 11105 RVA: 0x000AA44C File Offset: 0x000A864C
			public override object GetArgument(int index)
			{
				return this._arguments[index];
			}

			// Token: 0x06002B62 RID: 11106 RVA: 0x000AA456 File Offset: 0x000A8656
			public override string ToString(IFormatProvider formatProvider)
			{
				return string.Format(formatProvider, this._format, this._arguments);
			}

			// Token: 0x040016A7 RID: 5799
			private readonly string _format;

			// Token: 0x040016A8 RID: 5800
			private readonly object[] _arguments;
		}
	}
}
