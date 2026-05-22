using System;
using System.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B4 RID: 180
	public abstract class BaseRaycaster : UIBehaviour
	{
		// Token: 0x060006DF RID: 1759
		public abstract void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList);

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006E0 RID: 1760
		public abstract Camera eventCamera { get; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00007E76 File Offset: 0x00006076
		[Obsolete("Please use sortOrderPriority and renderOrderPriority", false)]
		public virtual int priority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0001A9A6 File Offset: 0x00018BA6
		public virtual int sortOrderPriority
		{
			get
			{
				return int.MinValue;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0001A9A6 File Offset: 0x00018BA6
		public virtual int renderOrderPriority
		{
			get
			{
				return int.MinValue;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0001A9B0 File Offset: 0x00018BB0
		public BaseRaycaster rootRaycaster
		{
			get
			{
				if (this.m_RootRaycaster == null)
				{
					BaseRaycaster[] componentsInParent = base.GetComponentsInParent<BaseRaycaster>();
					if (componentsInParent.Length != 0)
					{
						this.m_RootRaycaster = componentsInParent[componentsInParent.Length - 1];
					}
				}
				return this.m_RootRaycaster;
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001A9EC File Offset: 0x00018BEC
		public override string ToString()
		{
			string[] array = new string[8];
			array[0] = "Name: ";
			int num = 1;
			GameObject gameObject = base.gameObject;
			array[num] = ((gameObject != null) ? gameObject.ToString() : null);
			array[2] = "\neventCamera: ";
			int num2 = 3;
			Camera eventCamera = this.eventCamera;
			array[num2] = ((eventCamera != null) ? eventCamera.ToString() : null);
			array[4] = "\nsortOrderPriority: ";
			array[5] = this.sortOrderPriority.ToString();
			array[6] = "\nrenderOrderPriority: ";
			array[7] = this.renderOrderPriority.ToString();
			return string.Concat(array);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001AA70 File Offset: 0x00018C70
		protected override void OnEnable()
		{
			base.OnEnable();
			RaycasterManager.AddRaycaster(this);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001AA7E File Offset: 0x00018C7E
		protected override void OnDisable()
		{
			RaycasterManager.RemoveRaycasters(this);
			base.OnDisable();
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0001AA8C File Offset: 0x00018C8C
		protected override void OnCanvasHierarchyChanged()
		{
			base.OnCanvasHierarchyChanged();
			this.m_RootRaycaster = null;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001AA9B File Offset: 0x00018C9B
		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			this.m_RootRaycaster = null;
		}

		// Token: 0x04000315 RID: 789
		private BaseRaycaster m_RootRaycaster;
	}
}
