using System;
using System.Collections.Generic;
using UnityEngine.UI;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B6 RID: 182
	[AddComponentMenu("Event/Physics Raycaster")]
	[RequireComponent(typeof(Camera))]
	public class PhysicsRaycaster : BaseRaycaster
	{
		// Token: 0x060006ED RID: 1773 RVA: 0x0001AD71 File Offset: 0x00018F71
		protected PhysicsRaycaster()
		{
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0001AD85 File Offset: 0x00018F85
		public override Camera eventCamera
		{
			get
			{
				if (this.m_EventCamera == null)
				{
					this.m_EventCamera = base.GetComponent<Camera>();
				}
				if (this.m_EventCamera == null)
				{
					return Camera.main;
				}
				return this.m_EventCamera;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0001ADBB File Offset: 0x00018FBB
		public virtual int depth
		{
			get
			{
				if (!(this.eventCamera != null))
				{
					return 16777215;
				}
				return (int)this.eventCamera.depth;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0001ADDD File Offset: 0x00018FDD
		public int finalEventMask
		{
			get
			{
				if (!(this.eventCamera != null))
				{
					return -1;
				}
				return this.eventCamera.cullingMask & this.m_EventMask;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0001AE06 File Offset: 0x00019006
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0001AE0E File Offset: 0x0001900E
		public LayerMask eventMask
		{
			get
			{
				return this.m_EventMask;
			}
			set
			{
				this.m_EventMask = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0001AE17 File Offset: 0x00019017
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x0001AE1F File Offset: 0x0001901F
		public int maxRayIntersections
		{
			get
			{
				return this.m_MaxRayIntersections;
			}
			set
			{
				this.m_MaxRayIntersections = value;
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001AE28 File Offset: 0x00019028
		protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane)
		{
			if (this.eventCamera == null)
			{
				return false;
			}
			Vector3 vector = MultipleDisplayUtilities.RelativeMouseAtScaled(eventData.position, eventData.displayIndex);
			if (vector != Vector3.zero)
			{
				eventDisplayIndex = (int)vector.z;
				if (eventDisplayIndex != this.eventCamera.targetDisplay)
				{
					return false;
				}
			}
			else
			{
				vector = eventData.position;
			}
			if (!this.eventCamera.pixelRect.Contains(vector))
			{
				return false;
			}
			ray = this.eventCamera.ScreenPointToRay(vector);
			float z = ray.direction.z;
			distanceToClipPlane = (Mathf.Approximately(0f, z) ? float.PositiveInfinity : Mathf.Abs((this.eventCamera.farClipPlane - this.eventCamera.nearClipPlane) / z));
			return true;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001AEF8 File Offset: 0x000190F8
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
			Ray ray = default(Ray);
			int num = 0;
			float num2 = 0f;
			if (!this.ComputeRayAndDistance(eventData, ref ray, ref num, ref num2))
			{
				return;
			}
			int num3;
			if (this.m_MaxRayIntersections == 0)
			{
				if (ReflectionMethodsCache.Singleton.raycast3DAll == null)
				{
					return;
				}
				this.m_Hits = ReflectionMethodsCache.Singleton.raycast3DAll(ray, num2, this.finalEventMask);
				num3 = this.m_Hits.Length;
			}
			else
			{
				if (ReflectionMethodsCache.Singleton.getRaycastNonAlloc == null)
				{
					return;
				}
				if (this.m_LastMaxRayIntersections != this.m_MaxRayIntersections)
				{
					this.m_Hits = new RaycastHit[this.m_MaxRayIntersections];
					this.m_LastMaxRayIntersections = this.m_MaxRayIntersections;
				}
				num3 = ReflectionMethodsCache.Singleton.getRaycastNonAlloc(ray, this.m_Hits, num2, this.finalEventMask);
			}
			if (num3 != 0)
			{
				if (num3 > 1)
				{
					Array.Sort<RaycastHit>(this.m_Hits, 0, num3, PhysicsRaycaster.RaycastHitComparer.instance);
				}
				int i = 0;
				int num4 = num3;
				while (i < num4)
				{
					RaycastResult raycastResult = new RaycastResult
					{
						gameObject = this.m_Hits[i].collider.gameObject,
						module = this,
						distance = this.m_Hits[i].distance,
						worldPosition = this.m_Hits[i].point,
						worldNormal = this.m_Hits[i].normal,
						screenPosition = eventData.position,
						displayIndex = num,
						index = (float)resultAppendList.Count,
						sortingLayer = 0,
						sortingOrder = 0
					};
					resultAppendList.Add(raycastResult);
					i++;
				}
			}
		}

		// Token: 0x04000317 RID: 791
		protected const int kNoEventMaskSet = -1;

		// Token: 0x04000318 RID: 792
		protected Camera m_EventCamera;

		// Token: 0x04000319 RID: 793
		[SerializeField]
		protected LayerMask m_EventMask = -1;

		// Token: 0x0400031A RID: 794
		[SerializeField]
		protected int m_MaxRayIntersections;

		// Token: 0x0400031B RID: 795
		protected int m_LastMaxRayIntersections;

		// Token: 0x0400031C RID: 796
		private RaycastHit[] m_Hits;

		// Token: 0x020000B7 RID: 183
		private class RaycastHitComparer : IComparer<RaycastHit>
		{
			// Token: 0x060006F7 RID: 1783 RVA: 0x0001B0A8 File Offset: 0x000192A8
			public int Compare(RaycastHit x, RaycastHit y)
			{
				return x.distance.CompareTo(y.distance);
			}

			// Token: 0x0400031D RID: 797
			public static PhysicsRaycaster.RaycastHitComparer instance = new PhysicsRaycaster.RaycastHitComparer();
		}
	}
}
