using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x0200003C RID: 60
	internal class Vector3PropertyBag : ContainerPropertyBag<Vector3>
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00003933 File Offset: 0x00001B33
		public Vector3PropertyBag()
		{
			base.AddProperty<float>(new Vector3PropertyBag.XProperty());
			base.AddProperty<float>(new Vector3PropertyBag.YProperty());
			base.AddProperty<float>(new Vector3PropertyBag.ZProperty());
		}

		// Token: 0x0200003D RID: 61
		private class XProperty : Property<Vector3, float>
		{
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000391C File Offset: 0x00001B1C
			public override string Name
			{
				get
				{
					return "x";
				}
			}
		}

		// Token: 0x0200003E RID: 62
		private class YProperty : Property<Vector3, float>
		{
			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000392C File Offset: 0x00001B2C
			public override string Name
			{
				get
				{
					return "y";
				}
			}
		}

		// Token: 0x0200003F RID: 63
		private class ZProperty : Property<Vector3, float>
		{
			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000AB RID: 171 RVA: 0x0000396A File Offset: 0x00001B6A
			public override string Name
			{
				get
				{
					return "z";
				}
			}
		}
	}
}
