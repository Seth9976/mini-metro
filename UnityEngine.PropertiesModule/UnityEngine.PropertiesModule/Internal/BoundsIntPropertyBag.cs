using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000059 RID: 89
	internal class BoundsIntPropertyBag : ContainerPropertyBag<BoundsInt>
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00003AEA File Offset: 0x00001CEA
		public BoundsIntPropertyBag()
		{
			base.AddProperty<Vector3Int>(new BoundsIntPropertyBag.PositionProperty());
			base.AddProperty<Vector3Int>(new BoundsIntPropertyBag.SizeProperty());
		}

		// Token: 0x0200005A RID: 90
		private class PositionProperty : Property<BoundsInt, Vector3Int>
		{
			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060000DA RID: 218 RVA: 0x00003B0C File Offset: 0x00001D0C
			public override string Name
			{
				get
				{
					return "position";
				}
			}
		}

		// Token: 0x0200005B RID: 91
		private class SizeProperty : Property<BoundsInt, Vector3Int>
		{
			// Token: 0x17000045 RID: 69
			// (get) Token: 0x060000DC RID: 220 RVA: 0x00003B1C File Offset: 0x00001D1C
			public override string Name
			{
				get
				{
					return "size";
				}
			}
		}
	}
}
