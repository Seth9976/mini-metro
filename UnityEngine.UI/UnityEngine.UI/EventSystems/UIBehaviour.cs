using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B9 RID: 185
	public abstract class UIBehaviour : MonoBehaviour
	{
		// Token: 0x060006FE RID: 1790 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void Awake()
		{
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnEnable()
		{
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void Start()
		{
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnDisable()
		{
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnDestroy()
		{
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001B27F File Offset: 0x0001947F
		public virtual bool IsActive()
		{
			return base.isActiveAndEnabled;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnBeforeTransformParentChanged()
		{
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnTransformParentChanged()
		{
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnCanvasGroupChanged()
		{
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00002169 File Offset: 0x00000369
		protected virtual void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0001B287 File Offset: 0x00019487
		public bool IsDestroyed()
		{
			return this == null;
		}
	}
}
