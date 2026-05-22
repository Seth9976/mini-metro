using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000056 RID: 86
	internal class BoundsPropertyBag : ContainerPropertyBag<Bounds>
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00003AB1 File Offset: 0x00001CB1
		public BoundsPropertyBag()
		{
			base.AddProperty<Vector3>(new BoundsPropertyBag.CenterProperty());
			base.AddProperty<Vector3>(new BoundsPropertyBag.ExtentsProperty());
		}

		// Token: 0x02000057 RID: 87
		private class CenterProperty : Property<Bounds, Vector3>
		{
			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000D5 RID: 213 RVA: 0x00003AD3 File Offset: 0x00001CD3
			public override string Name
			{
				get
				{
					return "center";
				}
			}
		}

		// Token: 0x02000058 RID: 88
		private class ExtentsProperty : Property<Bounds, Vector3>
		{
			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060000D7 RID: 215 RVA: 0x00003AE3 File Offset: 0x00001CE3
			public override string Name
			{
				get
				{
					return "extents";
				}
			}
		}
	}
}
