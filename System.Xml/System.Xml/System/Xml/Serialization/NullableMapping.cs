using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200010E RID: 270
	internal class NullableMapping : TypeMapping
	{
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0003E0CC File Offset: 0x0003C2CC
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x0003E0D4 File Offset: 0x0003C2D4
		internal TypeMapping BaseMapping
		{
			get
			{
				return this.baseMapping;
			}
			set
			{
				this.baseMapping = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0003E0DD File Offset: 0x0003C2DD
		internal override string DefaultElementName
		{
			get
			{
				return this.BaseMapping.DefaultElementName;
			}
		}

		// Token: 0x040005E6 RID: 1510
		private TypeMapping baseMapping;
	}
}
