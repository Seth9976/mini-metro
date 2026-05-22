using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000040 RID: 64
	internal class Vector4PropertyBag : ContainerPropertyBag<Vector4>
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00003971 File Offset: 0x00001B71
		public Vector4PropertyBag()
		{
			base.AddProperty<float>(new Vector4PropertyBag.XProperty());
			base.AddProperty<float>(new Vector4PropertyBag.YProperty());
			base.AddProperty<float>(new Vector4PropertyBag.ZProperty());
			base.AddProperty<float>(new Vector4PropertyBag.WProperty());
		}

		// Token: 0x02000041 RID: 65
		private class XProperty : Property<Vector4, float>
		{
			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000AE RID: 174 RVA: 0x0000391C File Offset: 0x00001B1C
			public override string Name
			{
				get
				{
					return "x";
				}
			}
		}

		// Token: 0x02000042 RID: 66
		private class YProperty : Property<Vector4, float>
		{
			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000392C File Offset: 0x00001B2C
			public override string Name
			{
				get
				{
					return "y";
				}
			}
		}

		// Token: 0x02000043 RID: 67
		private class ZProperty : Property<Vector4, float>
		{
			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000B2 RID: 178 RVA: 0x0000396A File Offset: 0x00001B6A
			public override string Name
			{
				get
				{
					return "z";
				}
			}
		}

		// Token: 0x02000044 RID: 68
		private class WProperty : Property<Vector4, float>
		{
			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000B4 RID: 180 RVA: 0x000039B4 File Offset: 0x00001BB4
			public override string Name
			{
				get
				{
					return "w";
				}
			}
		}
	}
}
