using System;

namespace System.Xml.Schema
{
	// Token: 0x02000233 RID: 563
	internal abstract class SchemaBuilder
	{
		// Token: 0x06001A37 RID: 6711
		internal abstract bool ProcessElement(string prefix, string name, string ns);

		// Token: 0x06001A38 RID: 6712
		internal abstract void ProcessAttribute(string prefix, string name, string ns, string value);

		// Token: 0x06001A39 RID: 6713
		internal abstract bool IsContentParsed();

		// Token: 0x06001A3A RID: 6714
		internal abstract void ProcessMarkup(XmlNode[] markup);

		// Token: 0x06001A3B RID: 6715
		internal abstract void ProcessCData(string value);

		// Token: 0x06001A3C RID: 6716
		internal abstract void StartChildren();

		// Token: 0x06001A3D RID: 6717
		internal abstract void EndChildren();
	}
}
