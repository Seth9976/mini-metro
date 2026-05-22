using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000048 RID: 72
	internal class Vector3IntPropertyBag : ContainerPropertyBag<Vector3Int>
	{
		// Token: 0x060000BB RID: 187 RVA: 0x000039E6 File Offset: 0x00001BE6
		public Vector3IntPropertyBag()
		{
			base.AddProperty<int>(new Vector3IntPropertyBag.XProperty());
			base.AddProperty<int>(new Vector3IntPropertyBag.YProperty());
			base.AddProperty<int>(new Vector3IntPropertyBag.ZProperty());
		}

		// Token: 0x02000049 RID: 73
		private class XProperty : Property<Vector3Int, int>
		{
			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060000BC RID: 188 RVA: 0x0000391C File Offset: 0x00001B1C
			public override string Name
			{
				get
				{
					return "x";
				}
			}
		}

		// Token: 0x0200004A RID: 74
		private class YProperty : Property<Vector3Int, int>
		{
			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060000BE RID: 190 RVA: 0x0000392C File Offset: 0x00001B2C
			public override string Name
			{
				get
				{
					return "y";
				}
			}
		}

		// Token: 0x0200004B RID: 75
		private class ZProperty : Property<Vector3Int, int>
		{
			// Token: 0x17000039 RID: 57
			// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000396A File Offset: 0x00001B6A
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
