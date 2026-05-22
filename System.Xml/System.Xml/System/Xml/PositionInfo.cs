using System;

namespace System.Xml
{
	// Token: 0x020000AF RID: 175
	internal class PositionInfo : IXmlLineInfo
	{
		// Token: 0x06000A6F RID: 2671 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual bool HasLineInfo()
		{
			return false;
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual int LineNumber
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual int LinePosition
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0002DCF0 File Offset: 0x0002BEF0
		public static PositionInfo GetPositionInfo(object o)
		{
			IXmlLineInfo xmlLineInfo = o as IXmlLineInfo;
			if (xmlLineInfo != null)
			{
				return new ReaderPositionInfo(xmlLineInfo);
			}
			return new PositionInfo();
		}
	}
}
