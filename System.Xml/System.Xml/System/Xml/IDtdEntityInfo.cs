using System;

namespace System.Xml
{
	// Token: 0x0200001F RID: 31
	internal interface IDtdEntityInfo
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600009D RID: 157
		string Name { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600009E RID: 158
		bool IsExternal { get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600009F RID: 159
		bool IsDeclaredInExternal { get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000A0 RID: 160
		bool IsUnparsedEntity { get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000A1 RID: 161
		bool IsParameterEntity { get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A2 RID: 162
		string BaseUriString { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A3 RID: 163
		string DeclaredUriString { get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A4 RID: 164
		string SystemId { get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A5 RID: 165
		string PublicId { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A6 RID: 166
		string Text { get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A7 RID: 167
		int LineNumber { get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A8 RID: 168
		int LinePosition { get; }
	}
}
