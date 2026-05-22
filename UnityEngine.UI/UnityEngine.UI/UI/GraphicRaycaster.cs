using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000019 RID: 25
	[AddComponentMenu("Event/Graphic Raycaster")]
	[RequireComponent(typeof(Canvas))]
	public class GraphicRaycaster : BaseRaycaster
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00004D18 File Offset: 0x00002F18
		public override int sortOrderPriority
		{
			get
			{
				if (this.canvas.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					return this.canvas.sortingOrder;
				}
				return base.sortOrderPriority;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00004D39 File Offset: 0x00002F39
		public override int renderOrderPriority
		{
			get
			{
				if (this.canvas.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					return this.canvas.rootCanvas.renderOrder;
				}
				return base.renderOrderPriority;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00004D5F File Offset: 0x00002F5F
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00004D67 File Offset: 0x00002F67
		public bool ignoreReversedGraphics
		{
			get
			{
				return this.m_IgnoreReversedGraphics;
			}
			set
			{
				this.m_IgnoreReversedGraphics = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00004D70 File Offset: 0x00002F70
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00004D78 File Offset: 0x00002F78
		public GraphicRaycaster.BlockingObjects blockingObjects
		{
			get
			{
				return this.m_BlockingObjects;
			}
			set
			{
				this.m_BlockingObjects = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00004D81 File Offset: 0x00002F81
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00004D89 File Offset: 0x00002F89
		public LayerMask blockingMask
		{
			get
			{
				return this.m_BlockingMask;
			}
			set
			{
				this.m_BlockingMask = value;
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004D92 File Offset: 0x00002F92
		protected GraphicRaycaster()
		{
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00004DB8 File Offset: 0x00002FB8
		private Canvas canvas
		{
			get
			{
				if (this.m_Canvas != null)
				{
					return this.m_Canvas;
				}
				this.m_Canvas = base.GetComponent<Canvas>();
				return this.m_Canvas;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004DE4 File Offset: 0x00002FE4
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
			if (this.canvas == null)
			{
				return;
			}
			IList<Graphic> raycastableGraphicsForCanvas = GraphicRegistry.GetRaycastableGraphicsForCanvas(this.canvas);
			if (raycastableGraphicsForCanvas == null || raycastableGraphicsForCanvas.Count == 0)
			{
				return;
			}
			Camera eventCamera = this.eventCamera;
			int num;
			if (this.canvas.renderMode == RenderMode.ScreenSpaceOverlay || eventCamera == null)
			{
				num = this.canvas.targetDisplay;
			}
			else
			{
				num = eventCamera.targetDisplay;
			}
			Vector3 relativeMousePositionForRaycast = MultipleDisplayUtilities.GetRelativeMousePositionForRaycast(eventData);
			if ((int)relativeMousePositionForRaycast.z != num)
			{
				return;
			}
			Vector2 vector;
			if (eventCamera == null)
			{
				float num2 = (float)Screen.width;
				float num3 = (float)Screen.height;
				if (num > 0 && num < Display.displays.Length)
				{
					num2 = (float)Display.displays[num].systemWidth;
					num3 = (float)Display.displays[num].systemHeight;
				}
				vector = new Vector2(relativeMousePositionForRaycast.x / num2, relativeMousePositionForRaycast.y / num3);
			}
			else
			{
				vector = eventCamera.ScreenToViewportPoint(relativeMousePositionForRaycast);
			}
			if (vector.x < 0f || vector.x > 1f || vector.y < 0f || vector.y > 1f)
			{
				return;
			}
			float num4 = float.MaxValue;
			Ray ray = default(Ray);
			if (eventCamera != null)
			{
				ray = eventCamera.ScreenPointToRay(relativeMousePositionForRaycast);
			}
			if (this.canvas.renderMode != RenderMode.ScreenSpaceOverlay && this.blockingObjects != GraphicRaycaster.BlockingObjects.None)
			{
				float num5 = 100f;
				if (eventCamera != null)
				{
					float z = ray.direction.z;
					num5 = (Mathf.Approximately(0f, z) ? float.PositiveInfinity : Mathf.Abs((eventCamera.farClipPlane - eventCamera.nearClipPlane) / z));
				}
				RaycastHit raycastHit;
				if ((this.blockingObjects == GraphicRaycaster.BlockingObjects.ThreeD || this.blockingObjects == GraphicRaycaster.BlockingObjects.All) && ReflectionMethodsCache.Singleton.raycast3D != null && ReflectionMethodsCache.Singleton.raycast3D(ray, out raycastHit, num5, this.m_BlockingMask))
				{
					num4 = raycastHit.distance;
				}
				if ((this.blockingObjects == GraphicRaycaster.BlockingObjects.TwoD || this.blockingObjects == GraphicRaycaster.BlockingObjects.All) && ReflectionMethodsCache.Singleton.raycast2D != null)
				{
					RaycastHit2D[] array = ReflectionMethodsCache.Singleton.getRayIntersectionAll(ray, num5, this.m_BlockingMask);
					if (array.Length != 0)
					{
						num4 = array[0].distance;
					}
				}
			}
			this.m_RaycastResults.Clear();
			GraphicRaycaster.Raycast(this.canvas, eventCamera, relativeMousePositionForRaycast, raycastableGraphicsForCanvas, this.m_RaycastResults);
			int count = this.m_RaycastResults.Count;
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject = this.m_RaycastResults[i].gameObject;
				bool flag = true;
				if (this.ignoreReversedGraphics)
				{
					if (eventCamera == null)
					{
						Vector3 vector2 = gameObject.transform.rotation * Vector3.forward;
						flag = Vector3.Dot(Vector3.forward, vector2) > 0f;
					}
					else
					{
						Vector3 vector3 = eventCamera.transform.rotation * Vector3.forward * eventCamera.nearClipPlane;
						flag = Vector3.Dot(gameObject.transform.position - eventCamera.transform.position - vector3, gameObject.transform.forward) >= 0f;
					}
				}
				if (flag)
				{
					Transform transform = gameObject.transform;
					Vector3 forward = transform.forward;
					float num6;
					if (eventCamera == null || this.canvas.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						num6 = 0f;
					}
					else
					{
						num6 = Vector3.Dot(forward, transform.position - ray.origin) / Vector3.Dot(forward, ray.direction);
						if (num6 < 0f)
						{
							goto IL_0464;
						}
					}
					if (num6 < num4)
					{
						RaycastResult raycastResult = new RaycastResult
						{
							gameObject = gameObject,
							module = this,
							distance = num6,
							screenPosition = relativeMousePositionForRaycast,
							displayIndex = num,
							index = (float)resultAppendList.Count,
							depth = this.m_RaycastResults[i].depth,
							sortingLayer = this.canvas.sortingLayerID,
							sortingOrder = this.canvas.sortingOrder,
							worldPosition = ray.origin + ray.direction * num6,
							worldNormal = -forward
						};
						resultAppendList.Add(raycastResult);
					}
				}
				IL_0464:;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005264 File Offset: 0x00003464
		public override Camera eventCamera
		{
			get
			{
				Canvas canvas = this.canvas;
				RenderMode renderMode = canvas.renderMode;
				if (renderMode == RenderMode.ScreenSpaceOverlay || (renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null))
				{
					return null;
				}
				return canvas.worldCamera ?? Camera.main;
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000052A8 File Offset: 0x000034A8
		private static void Raycast(Canvas canvas, Camera eventCamera, Vector2 pointerPosition, IList<Graphic> foundGraphics, List<Graphic> results)
		{
			int num = foundGraphics.Count;
			for (int i = 0; i < num; i++)
			{
				Graphic graphic = foundGraphics[i];
				if (graphic.raycastTarget && !graphic.canvasRenderer.cull && graphic.depth != -1 && RectTransformUtility.RectangleContainsScreenPoint(graphic.rectTransform, pointerPosition, eventCamera, graphic.raycastPadding) && (!(eventCamera != null) || eventCamera.WorldToScreenPoint(graphic.rectTransform.position).z <= eventCamera.farClipPlane) && graphic.Raycast(pointerPosition, eventCamera))
				{
					GraphicRaycaster.s_SortedGraphics.Add(graphic);
				}
			}
			GraphicRaycaster.s_SortedGraphics.Sort((Graphic g1, Graphic g2) => g2.depth.CompareTo(g1.depth));
			num = GraphicRaycaster.s_SortedGraphics.Count;
			for (int j = 0; j < num; j++)
			{
				results.Add(GraphicRaycaster.s_SortedGraphics[j]);
			}
			GraphicRaycaster.s_SortedGraphics.Clear();
		}

		// Token: 0x0400006C RID: 108
		protected const int kNoEventMaskSet = -1;

		// Token: 0x0400006D RID: 109
		[FormerlySerializedAs("ignoreReversedGraphics")]
		[SerializeField]
		private bool m_IgnoreReversedGraphics = true;

		// Token: 0x0400006E RID: 110
		[FormerlySerializedAs("blockingObjects")]
		[SerializeField]
		private GraphicRaycaster.BlockingObjects m_BlockingObjects;

		// Token: 0x0400006F RID: 111
		[SerializeField]
		protected LayerMask m_BlockingMask = -1;

		// Token: 0x04000070 RID: 112
		private Canvas m_Canvas;

		// Token: 0x04000071 RID: 113
		[NonSerialized]
		private List<Graphic> m_RaycastResults = new List<Graphic>();

		// Token: 0x04000072 RID: 114
		[NonSerialized]
		private static readonly List<Graphic> s_SortedGraphics = new List<Graphic>();

		// Token: 0x0200001A RID: 26
		public enum BlockingObjects
		{
			// Token: 0x04000074 RID: 116
			None,
			// Token: 0x04000075 RID: 117
			TwoD,
			// Token: 0x04000076 RID: 118
			ThreeD,
			// Token: 0x04000077 RID: 119
			All
		}
	}
}
