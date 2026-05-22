using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A0 RID: 160
	[DisallowMultipleComponent]
	[AddComponentMenu("Event/Event System")]
	public class EventSystem : UIBehaviour
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00017AFB File Offset: 0x00015CFB
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00017B18 File Offset: 0x00015D18
		public static EventSystem current
		{
			get
			{
				if (EventSystem.m_EventSystems.Count <= 0)
				{
					return null;
				}
				return EventSystem.m_EventSystems[0];
			}
			set
			{
				int num = EventSystem.m_EventSystems.IndexOf(value);
				if (num > 0)
				{
					EventSystem.m_EventSystems.RemoveAt(num);
					EventSystem.m_EventSystems.Insert(0, value);
					return;
				}
				if (num < 0)
				{
					Debug.LogError("Failed setting EventSystem.current to unknown EventSystem " + ((value != null) ? value.ToString() : null));
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00017B6D File Offset: 0x00015D6D
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00017B75 File Offset: 0x00015D75
		public bool sendNavigationEvents
		{
			get
			{
				return this.m_sendNavigationEvents;
			}
			set
			{
				this.m_sendNavigationEvents = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00017B7E File Offset: 0x00015D7E
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00017B86 File Offset: 0x00015D86
		public int pixelDragThreshold
		{
			get
			{
				return this.m_DragThreshold;
			}
			set
			{
				this.m_DragThreshold = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00017B8F File Offset: 0x00015D8F
		public BaseInputModule currentInputModule
		{
			get
			{
				return this.m_CurrentInputModule;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00017B97 File Offset: 0x00015D97
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00017B9F File Offset: 0x00015D9F
		public GameObject firstSelectedGameObject
		{
			get
			{
				return this.m_FirstSelected;
			}
			set
			{
				this.m_FirstSelected = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00017BA8 File Offset: 0x00015DA8
		public GameObject currentSelectedGameObject
		{
			get
			{
				return this.m_CurrentSelected;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0001740B File Offset: 0x0001560B
		[Obsolete("lastSelectedGameObject is no longer supported")]
		public GameObject lastSelectedGameObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00017BB0 File Offset: 0x00015DB0
		public bool isFocused
		{
			get
			{
				return this.m_HasFocus;
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00017BB8 File Offset: 0x00015DB8
		protected EventSystem()
		{
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00017BE4 File Offset: 0x00015DE4
		public void UpdateModules()
		{
			base.GetComponents<BaseInputModule>(this.m_SystemInputModules);
			for (int i = this.m_SystemInputModules.Count - 1; i >= 0; i--)
			{
				if (!this.m_SystemInputModules[i] || !this.m_SystemInputModules[i].IsActive())
				{
					this.m_SystemInputModules.RemoveAt(i);
				}
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00017C47 File Offset: 0x00015E47
		public bool alreadySelecting
		{
			get
			{
				return this.m_SelectionGuard;
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00017C50 File Offset: 0x00015E50
		public void SetSelectedGameObject(GameObject selected, BaseEventData pointer)
		{
			if (this.m_SelectionGuard)
			{
				Debug.LogError("Attempting to select " + ((selected != null) ? selected.ToString() : null) + "while already selecting an object.");
				return;
			}
			this.m_SelectionGuard = true;
			if (selected == this.m_CurrentSelected)
			{
				this.m_SelectionGuard = false;
				return;
			}
			ExecuteEvents.Execute<IDeselectHandler>(this.m_CurrentSelected, pointer, ExecuteEvents.deselectHandler);
			this.m_CurrentSelected = selected;
			ExecuteEvents.Execute<ISelectHandler>(this.m_CurrentSelected, pointer, ExecuteEvents.selectHandler);
			this.m_SelectionGuard = false;
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00017CD6 File Offset: 0x00015ED6
		private BaseEventData baseEventDataCache
		{
			get
			{
				if (this.m_DummyData == null)
				{
					this.m_DummyData = new BaseEventData(this);
				}
				return this.m_DummyData;
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00017CF2 File Offset: 0x00015EF2
		public void SetSelectedGameObject(GameObject selected)
		{
			this.SetSelectedGameObject(selected, this.baseEventDataCache);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00017D04 File Offset: 0x00015F04
		private static int RaycastComparer(RaycastResult lhs, RaycastResult rhs)
		{
			if (lhs.module != rhs.module)
			{
				Camera eventCamera = lhs.module.eventCamera;
				Camera eventCamera2 = rhs.module.eventCamera;
				if (eventCamera != null && eventCamera2 != null && eventCamera.depth != eventCamera2.depth)
				{
					if (eventCamera.depth < eventCamera2.depth)
					{
						return 1;
					}
					if (eventCamera.depth == eventCamera2.depth)
					{
						return 0;
					}
					return -1;
				}
				else
				{
					if (lhs.module.sortOrderPriority != rhs.module.sortOrderPriority)
					{
						return rhs.module.sortOrderPriority.CompareTo(lhs.module.sortOrderPriority);
					}
					if (lhs.module.renderOrderPriority != rhs.module.renderOrderPriority)
					{
						return rhs.module.renderOrderPriority.CompareTo(lhs.module.renderOrderPriority);
					}
				}
			}
			if (lhs.sortingLayer != rhs.sortingLayer)
			{
				int layerValueFromID = SortingLayer.GetLayerValueFromID(rhs.sortingLayer);
				int layerValueFromID2 = SortingLayer.GetLayerValueFromID(lhs.sortingLayer);
				return layerValueFromID.CompareTo(layerValueFromID2);
			}
			if (lhs.sortingOrder != rhs.sortingOrder)
			{
				return rhs.sortingOrder.CompareTo(lhs.sortingOrder);
			}
			if (lhs.depth != rhs.depth && lhs.module.rootRaycaster == rhs.module.rootRaycaster)
			{
				return rhs.depth.CompareTo(lhs.depth);
			}
			if (lhs.distance != rhs.distance)
			{
				return lhs.distance.CompareTo(rhs.distance);
			}
			if (lhs.sortingGroupID != SortingGroup.invalidSortingGroupID && rhs.sortingGroupID != SortingGroup.invalidSortingGroupID)
			{
				if (lhs.sortingGroupID != rhs.sortingGroupID)
				{
					return lhs.sortingGroupID.CompareTo(rhs.sortingGroupID);
				}
				if (lhs.sortingGroupOrder != rhs.sortingGroupOrder)
				{
					return rhs.sortingGroupOrder.CompareTo(lhs.sortingGroupOrder);
				}
			}
			return lhs.index.CompareTo(rhs.index);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00017F10 File Offset: 0x00016110
		public void RaycastAll(PointerEventData eventData, List<RaycastResult> raycastResults)
		{
			raycastResults.Clear();
			List<BaseRaycaster> raycasters = RaycasterManager.GetRaycasters();
			int count = raycasters.Count;
			for (int i = 0; i < count; i++)
			{
				BaseRaycaster baseRaycaster = raycasters[i];
				if (!(baseRaycaster == null) && baseRaycaster.IsActive())
				{
					baseRaycaster.Raycast(eventData, raycastResults);
				}
			}
			raycastResults.Sort(EventSystem.s_RaycastComparer);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00017F68 File Offset: 0x00016168
		public bool IsPointerOverGameObject()
		{
			return this.IsPointerOverGameObject(-1);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00017F71 File Offset: 0x00016171
		public bool IsPointerOverGameObject(int pointerId)
		{
			return this.m_CurrentInputModule != null && this.m_CurrentInputModule.IsPointerOverGameObject(pointerId);
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x00017F8F File Offset: 0x0001618F
		private bool isUIToolkitActiveEventSystem
		{
			get
			{
				return EventSystem.s_UIToolkitOverride.activeEventSystem == this || EventSystem.s_UIToolkitOverride.activeEventSystem == null;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00017FB5 File Offset: 0x000161B5
		private bool sendUIToolkitEvents
		{
			get
			{
				return EventSystem.s_UIToolkitOverride.sendEvents && this.isUIToolkitActiveEventSystem;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00017FCB File Offset: 0x000161CB
		private bool createUIToolkitPanelGameObjectsOnStart
		{
			get
			{
				return EventSystem.s_UIToolkitOverride.createPanelGameObjectsOnStart && this.isUIToolkitActiveEventSystem;
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00017FE4 File Offset: 0x000161E4
		public static void SetUITookitEventSystemOverride(EventSystem activeEventSystem, bool sendEvents = true, bool createPanelGameObjectsOnStart = true)
		{
			UIElementsRuntimeUtility.UnregisterEventSystem(UIElementsRuntimeUtility.activeEventSystem);
			EventSystem.s_UIToolkitOverride = new EventSystem.UIToolkitOverrideConfig
			{
				activeEventSystem = activeEventSystem,
				sendEvents = sendEvents,
				createPanelGameObjectsOnStart = createPanelGameObjectsOnStart
			};
			if (sendEvents && ((activeEventSystem != null) ? activeEventSystem : EventSystem.current).isActiveAndEnabled)
			{
				UIElementsRuntimeUtility.RegisterEventSystem(activeEventSystem);
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00018044 File Offset: 0x00016244
		private void StartTrackingUIToolkitPanels()
		{
			if (this.createUIToolkitPanelGameObjectsOnStart)
			{
				foreach (Panel panel in UIElementsRuntimeUtility.GetSortedPlayerPanels())
				{
					BaseRuntimePanel baseRuntimePanel = (BaseRuntimePanel)panel;
					this.CreateUIToolkitPanelGameObject(baseRuntimePanel);
				}
				UIElementsRuntimeUtility.onCreatePanel += this.CreateUIToolkitPanelGameObject;
				this.m_IsTrackingUIToolkitPanels = true;
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000180BC File Offset: 0x000162BC
		private void StopTrackingUIToolkitPanels()
		{
			if (this.m_IsTrackingUIToolkitPanels)
			{
				UIElementsRuntimeUtility.onCreatePanel -= this.CreateUIToolkitPanelGameObject;
				this.m_IsTrackingUIToolkitPanels = false;
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000180E0 File Offset: 0x000162E0
		private void CreateUIToolkitPanelGameObject(BaseRuntimePanel panel)
		{
			if (panel.selectableGameObject == null)
			{
				GameObject go = new GameObject(panel.name, new Type[]
				{
					typeof(PanelEventHandler),
					typeof(PanelRaycaster)
				});
				go.transform.SetParent(base.transform);
				panel.selectableGameObject = go;
				panel.destroyed += delegate
				{
					Object.DestroyImmediate(go);
				};
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00018166 File Offset: 0x00016366
		protected override void Start()
		{
			base.Start();
			this.m_Started = true;
			this.StartTrackingUIToolkitPanels();
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001817B File Offset: 0x0001637B
		protected override void OnEnable()
		{
			base.OnEnable();
			EventSystem.m_EventSystems.Add(this);
			if (this.m_Started && !this.m_IsTrackingUIToolkitPanels)
			{
				this.StartTrackingUIToolkitPanels();
			}
			if (this.sendUIToolkitEvents)
			{
				UIElementsRuntimeUtility.RegisterEventSystem(this);
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000181B2 File Offset: 0x000163B2
		protected override void OnDisable()
		{
			this.StopTrackingUIToolkitPanels();
			UIElementsRuntimeUtility.UnregisterEventSystem(this);
			if (this.m_CurrentInputModule != null)
			{
				this.m_CurrentInputModule.DeactivateModule();
				this.m_CurrentInputModule = null;
			}
			EventSystem.m_EventSystems.Remove(this);
			base.OnDisable();
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x000181F4 File Offset: 0x000163F4
		private void TickModules()
		{
			int count = this.m_SystemInputModules.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.m_SystemInputModules[i] != null)
				{
					this.m_SystemInputModules[i].UpdateModule();
				}
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001823E File Offset: 0x0001643E
		protected virtual void OnApplicationFocus(bool hasFocus)
		{
			this.m_HasFocus = hasFocus;
			if (!this.m_HasFocus)
			{
				this.TickModules();
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00018258 File Offset: 0x00016458
		protected virtual void Update()
		{
			if (EventSystem.current != this)
			{
				return;
			}
			this.TickModules();
			bool flag = false;
			int count = this.m_SystemInputModules.Count;
			int i = 0;
			while (i < count)
			{
				BaseInputModule baseInputModule = this.m_SystemInputModules[i];
				if (baseInputModule.IsModuleSupported() && baseInputModule.ShouldActivateModule())
				{
					if (this.m_CurrentInputModule != baseInputModule)
					{
						this.ChangeEventModule(baseInputModule);
						flag = true;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			if (this.m_CurrentInputModule == null)
			{
				for (int j = 0; j < count; j++)
				{
					BaseInputModule baseInputModule2 = this.m_SystemInputModules[j];
					if (baseInputModule2.IsModuleSupported())
					{
						this.ChangeEventModule(baseInputModule2);
						flag = true;
						break;
					}
				}
			}
			if (!flag && this.m_CurrentInputModule != null)
			{
				this.m_CurrentInputModule.Process();
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00018327 File Offset: 0x00016527
		private void ChangeEventModule(BaseInputModule module)
		{
			if (this.m_CurrentInputModule == module)
			{
				return;
			}
			if (this.m_CurrentInputModule != null)
			{
				this.m_CurrentInputModule.DeactivateModule();
			}
			if (module != null)
			{
				module.ActivateModule();
			}
			this.m_CurrentInputModule = module;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00018368 File Offset: 0x00016568
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "<b>Selected:</b>";
			GameObject currentSelectedGameObject = this.currentSelectedGameObject;
			stringBuilder.AppendLine(text + ((currentSelectedGameObject != null) ? currentSelectedGameObject.ToString() : null));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine((this.m_CurrentInputModule != null) ? this.m_CurrentInputModule.ToString() : "No module");
			return stringBuilder.ToString();
		}

		// Token: 0x040002AC RID: 684
		private List<BaseInputModule> m_SystemInputModules = new List<BaseInputModule>();

		// Token: 0x040002AD RID: 685
		private BaseInputModule m_CurrentInputModule;

		// Token: 0x040002AE RID: 686
		private static List<EventSystem> m_EventSystems = new List<EventSystem>();

		// Token: 0x040002AF RID: 687
		[SerializeField]
		[FormerlySerializedAs("m_Selected")]
		private GameObject m_FirstSelected;

		// Token: 0x040002B0 RID: 688
		[SerializeField]
		private bool m_sendNavigationEvents = true;

		// Token: 0x040002B1 RID: 689
		[SerializeField]
		private int m_DragThreshold = 10;

		// Token: 0x040002B2 RID: 690
		private GameObject m_CurrentSelected;

		// Token: 0x040002B3 RID: 691
		private bool m_HasFocus = true;

		// Token: 0x040002B4 RID: 692
		private bool m_SelectionGuard;

		// Token: 0x040002B5 RID: 693
		private BaseEventData m_DummyData;

		// Token: 0x040002B6 RID: 694
		private static readonly Comparison<RaycastResult> s_RaycastComparer = new Comparison<RaycastResult>(EventSystem.RaycastComparer);

		// Token: 0x040002B7 RID: 695
		private static EventSystem.UIToolkitOverrideConfig s_UIToolkitOverride = new EventSystem.UIToolkitOverrideConfig
		{
			activeEventSystem = null,
			sendEvents = true,
			createPanelGameObjectsOnStart = true
		};

		// Token: 0x040002B8 RID: 696
		private bool m_Started;

		// Token: 0x040002B9 RID: 697
		private bool m_IsTrackingUIToolkitPanels;

		// Token: 0x020000A1 RID: 161
		private struct UIToolkitOverrideConfig
		{
			// Token: 0x040002BA RID: 698
			public EventSystem activeEventSystem;

			// Token: 0x040002BB RID: 699
			public bool sendEvents;

			// Token: 0x040002BC RID: 700
			public bool createPanelGameObjectsOnStart;
		}
	}
}
