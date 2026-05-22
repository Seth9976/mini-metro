using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B8 RID: 184
	public struct RaycastResult
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0001B0D7 File Offset: 0x000192D7
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0001B0DF File Offset: 0x000192DF
		public GameObject gameObject
		{
			get
			{
				return this.m_GameObject;
			}
			set
			{
				this.m_GameObject = value;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0001B0E8 File Offset: 0x000192E8
		public bool isValid
		{
			get
			{
				return this.module != null && this.gameObject != null;
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001B108 File Offset: 0x00019308
		public override string ToString()
		{
			if (!this.isValid)
			{
				return "";
			}
			string[] array = new string[24];
			array[0] = "Name: ";
			int num = 1;
			GameObject gameObject = this.gameObject;
			array[num] = ((gameObject != null) ? gameObject.ToString() : null);
			array[2] = "\nmodule: ";
			int num2 = 3;
			BaseRaycaster baseRaycaster = this.module;
			array[num2] = ((baseRaycaster != null) ? baseRaycaster.ToString() : null);
			array[4] = "\ndistance: ";
			array[5] = this.distance.ToString();
			array[6] = "\nindex: ";
			array[7] = this.index.ToString();
			array[8] = "\ndepth: ";
			array[9] = this.depth.ToString();
			array[10] = "\nworldNormal: ";
			int num3 = 11;
			Vector3 vector = this.worldNormal;
			array[num3] = vector.ToString();
			array[12] = "\nworldPosition: ";
			int num4 = 13;
			vector = this.worldPosition;
			array[num4] = vector.ToString();
			array[14] = "\nscreenPosition: ";
			int num5 = 15;
			Vector2 vector2 = this.screenPosition;
			array[num5] = vector2.ToString();
			array[16] = "\nmodule.sortOrderPriority: ";
			array[17] = this.module.sortOrderPriority.ToString();
			array[18] = "\nmodule.renderOrderPriority: ";
			array[19] = this.module.renderOrderPriority.ToString();
			array[20] = "\nsortingLayer: ";
			array[21] = this.sortingLayer.ToString();
			array[22] = "\nsortingOrder: ";
			array[23] = this.sortingOrder.ToString();
			return string.Concat(array);
		}

		// Token: 0x0400031E RID: 798
		private GameObject m_GameObject;

		// Token: 0x0400031F RID: 799
		public BaseRaycaster module;

		// Token: 0x04000320 RID: 800
		public float distance;

		// Token: 0x04000321 RID: 801
		public float index;

		// Token: 0x04000322 RID: 802
		public int depth;

		// Token: 0x04000323 RID: 803
		public int sortingGroupID;

		// Token: 0x04000324 RID: 804
		public int sortingGroupOrder;

		// Token: 0x04000325 RID: 805
		public int sortingLayer;

		// Token: 0x04000326 RID: 806
		public int sortingOrder;

		// Token: 0x04000327 RID: 807
		public Vector3 worldPosition;

		// Token: 0x04000328 RID: 808
		public Vector3 worldNormal;

		// Token: 0x04000329 RID: 809
		public Vector2 screenPosition;

		// Token: 0x0400032A RID: 810
		public int displayIndex;
	}
}
