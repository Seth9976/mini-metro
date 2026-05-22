using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x0200004C RID: 76
	internal class RectPropertyBag : ContainerPropertyBag<Rect>
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00003A1D File Offset: 0x00001C1D
		public RectPropertyBag()
		{
			base.AddProperty<float>(new RectPropertyBag.XProperty());
			base.AddProperty<float>(new RectPropertyBag.YProperty());
			base.AddProperty<float>(new RectPropertyBag.WidthProperty());
			base.AddProperty<float>(new RectPropertyBag.HeightProperty());
		}

		// Token: 0x0200004D RID: 77
		private class XProperty : Property<Rect, float>
		{
			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000391C File Offset: 0x00001B1C
			public override string Name
			{
				get
				{
					return "x";
				}
			}
		}

		// Token: 0x0200004E RID: 78
		private class YProperty : Property<Rect, float>
		{
			// Token: 0x1700003B RID: 59
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000392C File Offset: 0x00001B2C
			public override string Name
			{
				get
				{
					return "y";
				}
			}
		}

		// Token: 0x0200004F RID: 79
		private class WidthProperty : Property<Rect, float>
		{
			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060000C7 RID: 199 RVA: 0x00003A60 File Offset: 0x00001C60
			public override string Name
			{
				get
				{
					return "width";
				}
			}
		}

		// Token: 0x02000050 RID: 80
		private class HeightProperty : Property<Rect, float>
		{
			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000C9 RID: 201 RVA: 0x00003A67 File Offset: 0x00001C67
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
