using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnityEngine.UIElements
{
	// Token: 0x02000086 RID: 134
	[AddComponentMenu("UI Toolkit/Panel Raycaster (UI Toolkit)")]
	public class PanelRaycaster : BaseRaycaster, IRuntimePanelComponent
	{
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x000171C6 File Offset: 0x000153C6
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x000171D0 File Offset: 0x000153D0
		public IPanel panel
		{
			get
			{
				return this.m_Panel;
			}
			set
			{
				BaseRuntimePanel baseRuntimePanel = (BaseRuntimePanel)value;
				if (this.m_Panel != baseRuntimePanel)
				{
					this.UnregisterCallbacks();
					this.m_Panel = baseRuntimePanel;
					this.RegisterCallbacks();
				}
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00017200 File Offset: 0x00015400
		private void RegisterCallbacks()
		{
			if (this.m_Panel != null)
			{
				this.m_Panel.destroyed += this.OnPanelDestroyed;
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00017221 File Offset: 0x00015421
		private void UnregisterCallbacks()
		{
			if (this.m_Panel != null)
			{
				this.m_Panel.destroyed -= this.OnPanelDestroyed;
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00017242 File Offset: 0x00015442
		private void OnPanelDestroyed()
		{
			this.panel = null;
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001724B File Offset: 0x0001544B
		private GameObject selectableGameObject
		{
			get
			{
				BaseRuntimePanel panel = this.m_Panel;
				if (panel == null)
				{
					return null;
				}
				return panel.selectableGameObject;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001725E File Offset: 0x0001545E
		public override int sortOrderPriority
		{
			get
			{
				BaseRuntimePanel panel = this.m_Panel;
				return Mathf.FloorToInt((panel != null) ? panel.sortingPriority : 0f);
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001727B File Offset: 0x0001547B
		public override int renderOrderPriority
		{
			get
			{
				int maxValue = int.MaxValue;
				int s_ResolvedSortingIndexMax = UIElementsRuntimeUtility.s_ResolvedSortingIndexMax;
				BaseRuntimePanel panel = this.m_Panel;
				return maxValue - (s_ResolvedSortingIndexMax - ((panel != null) ? panel.resolvedSortingIndex : 0));
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001729C File Offset: 0x0001549C
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
			if (this.m_Panel == null)
			{
				return;
			}
			int targetDisplay = this.m_Panel.targetDisplay;
			Vector3 relativeMousePositionForRaycast = MultipleDisplayUtilities.GetRelativeMousePositionForRaycast(eventData);
			if ((int)relativeMousePositionForRaycast.z != targetDisplay)
			{
				return;
			}
			Vector3 vector = relativeMousePositionForRaycast;
			Vector2 delta = eventData.delta;
			float num = (float)Screen.height;
			if (targetDisplay > 0 && targetDisplay < Display.displays.Length)
			{
				num = (float)Display.displays[targetDisplay].systemHeight;
			}
			vector.y = num - vector.y;
			delta.y = -delta.y;
			EventSystem eventSystem = UIElementsRuntimeUtility.activeEventSystem as EventSystem;
			if (eventSystem == null || eventSystem.currentInputModule == null)
			{
				return;
			}
			int num2 = eventSystem.currentInputModule.ConvertUIToolkitPointerId(eventData);
			IEventHandler capturingElement = this.m_Panel.GetCapturingElement(num2);
			VisualElement visualElement = capturingElement as VisualElement;
			if (visualElement != null && visualElement.panel != this.m_Panel)
			{
				return;
			}
			IPanel playerPanelWithSoftPointerCapture = PointerDeviceState.GetPlayerPanelWithSoftPointerCapture(num2);
			if (playerPanelWithSoftPointerCapture != null && playerPanelWithSoftPointerCapture != this.m_Panel)
			{
				return;
			}
			if (capturingElement == null && playerPanelWithSoftPointerCapture == null)
			{
				Vector2 vector2;
				Vector2 vector3;
				if (!this.m_Panel.ScreenToPanel(vector, delta, out vector2, out vector3, false))
				{
					return;
				}
				if (this.m_Panel.Pick(vector2) == null)
				{
					return;
				}
			}
			resultAppendList.Add(new RaycastResult
			{
				gameObject = this.selectableGameObject,
				module = this,
				screenPosition = relativeMousePositionForRaycast,
				displayIndex = this.m_Panel.targetDisplay
			});
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0001740B File Offset: 0x0001560B
		public override Camera eventCamera
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400027C RID: 636
		private BaseRuntimePanel m_Panel;
	}
}
