using System;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000021 RID: 33
	internal interface IDtdParserAdapter
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000AB RID: 171
		XmlNameTable NameTable { get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AC RID: 172
		IXmlNamespaceResolver NamespaceResolver { get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AD RID: 173
		Uri BaseUri { get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000AE RID: 174
		char[] ParsingBuffer { get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000AF RID: 175
		int ParsingBufferLength { get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B0 RID: 176
		// (set) Token: 0x060000B1 RID: 177
		int CurrentPosition { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B2 RID: 178
		int LineNo { get; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B3 RID: 179
		int LineStartPosition { get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B4 RID: 180
		bool IsEof { get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B5 RID: 181
		int EntityStackLength { get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B6 RID: 182
		bool IsEntityEolNormalized { get; }

		// Token: 0x060000B7 RID: 183
		int ReadData();

		// Token: 0x060000B8 RID: 184
		void OnNewLine(int pos);

		// Token: 0x060000B9 RID: 185
		int ParseNumericCharRef(StringBuilder internalSubsetBuilder);

		// Token: 0x060000BA RID: 186
		int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder);

		// Token: 0x060000BB RID: 187
		void ParsePI(StringBuilder sb);

		// Token: 0x060000BC RID: 188
		void ParseComment(StringBuilder sb);

		// Token: 0x060000BD RID: 189
		bool PushEntity(IDtdEntityInfo entity, out int entityId);

		// Token: 0x060000BE RID: 190
		bool PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId);

		// Token: 0x060000BF RID: 191
		bool PushExternalSubset(string systemId, string publicId);

		// Token: 0x060000C0 RID: 192
		void PushInternalDtd(string baseUri, string internalDtd);

		// Token: 0x060000C1 RID: 193
		void OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo);

		// Token: 0x060000C2 RID: 194
		void OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo);

		// Token: 0x060000C3 RID: 195
		void Throw(Exception e);
	}
}
