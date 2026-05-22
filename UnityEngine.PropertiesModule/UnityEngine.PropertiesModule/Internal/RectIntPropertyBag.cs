using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000051 RID: 81
	internal class RectIntPropertyBag : ContainerPropertyBag<RectInt>
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00003A6E File Offset: 0x00001C6E
		public RectIntPropertyBag()
		{
			base.AddProperty<int>(new RectIntPropertyBag.XProperty());
			base.AddProperty<int>(new RectIntPropertyBag.YProperty());
			base.AddProperty<int>(new RectIntPropertyBag.WidthProperty());
			base.AddProperty<int>(new RectIntPropertyBag.HeightProperty());
		}

		// Token: 0x02000052 RID: 82
		private class XProperty : Property<RectInt, int>
		{
			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000CC RID: 204 RVA: 0x0000391C File Offset: 0x00001B1C
			public override string Name
			{
				get
				{
					return "x";
				}
			}
		}

		// Token: 0x02000053 RID: 83
		private class YProperty : Property<RectInt, int>
		{
			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060000CE RID: 206 RVA: 0x0000392C File Offset: 0x00001B2C
			public override string Name
			{
				get
				{
					return "y";
				}
			}
		}

		// Token: 0x02000054 RID: 84
		private class WidthProperty : Property<RectInt, int>
		{
			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003A60 File Offset: 0x00001C60
			public override string Name
			{
				get
				{
					return "width";
				}
			}
		}

		// Token: 0x02000055 RID: 85
		private class HeightProperty : Property<RectInt, int>
		{
			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x00003A67 File Offset: 0x00001C67
			public override string Name
			{
				get
				{
					return "height";
				}
			}
		}
	}
}
