using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A7 RID: 167
	public static class ExecuteEvents
	{
		// Token: 0x06000635 RID: 1589 RVA: 0x00018589 File Offset: 0x00016789
		public static T ValidateEventData<T>(BaseEventData data) where T : class
		{
			if (!(data is T))
			{
				throw new ArgumentException(string.Format("Invalid type: {0} passed to event expecting {1}", data.GetType(), typeof(T)));
			}
			return data as T;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000185C8 File Offset: 0x000167C8
		private static void Execute(IPointerMoveHandler handler, BaseEventData eventData)
		{
			handler.OnPointerMove(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000185D6 File Offset: 0x000167D6
		private static void Execute(IPointerEnterHandler handler, BaseEventData eventData)
		{
			handler.OnPointerEnter(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000185E4 File Offset: 0x000167E4
		private static void Execute(IPointerExitHandler handler, BaseEventData eventData)
		{
			handler.OnPointerExit(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000185F2 File Offset: 0x000167F2
		private static void Execute(IPointerDownHandler handler, BaseEventData eventData)
		{
			handler.OnPointerDown(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00018600 File Offset: 0x00016800
		private static void Execute(IPointerUpHandler handler, BaseEventData eventData)
		{
			handler.OnPointerUp(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001860E File Offset: 0x0001680E
		private static void Execute(IPointerClickHandler handler, BaseEventData eventData)
		{
			handler.OnPointerClick(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001861C File Offset: 0x0001681C
		private static void Execute(IInitializePotentialDragHandler handler, BaseEventData eventData)
		{
			handler.OnInitializePotentialDrag(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001862A File Offset: 0x0001682A
		private static void Execute(IBeginDragHandler handler, BaseEventData eventData)
		{
			handler.OnBeginDrag(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00018638 File Offset: 0x00016838
		private static void Execute(IDragHandler handler, BaseEventData eventData)
		{
			handler.OnDrag(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00018646 File Offset: 0x00016846
		private static void Execute(IEndDragHandler handler, BaseEventData eventData)
		{
			handler.OnEndDrag(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00018654 File Offset: 0x00016854
		private static void Execute(IDropHandler handler, BaseEventData eventData)
		{
			handler.OnDrop(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00018662 File Offset: 0x00016862
		private static void Execute(IScrollHandler handler, BaseEventData eventData)
		{
			handler.OnScroll(ExecuteEvents.ValidateEventData<PointerEventData>(eventData));
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00018670 File Offset: 0x00016870
		private static void Execute(IUpdateSelectedHandler handler, BaseEventData eventData)
		{
			handler.OnUpdateSelected(eventData);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00018679 File Offset: 0x00016879
		private static void Execute(ISelectHandler handler, BaseEventData eventData)
		{
			handler.OnSelect(eventData);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00018682 File Offset: 0x00016882
		private static void Execute(IDeselectHandler handler, BaseEventData eventData)
		{
			handler.OnDeselect(eventData);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001868B File Offset: 0x0001688B
		private static void Execute(IMoveHandler handler, BaseEventData eventData)
		{
			handler.OnMove(ExecuteEvents.ValidateEventData<AxisEventData>(eventData));
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00018699 File Offset: 0x00016899
		private static void Execute(ISubmitHandler handler, BaseEventData eventData)
		{
			handler.OnSubmit(eventData);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000186A2 File Offset: 0x000168A2
		private static void Execute(ICancelHandler handler, BaseEventData eventData)
		{
			handler.OnCancel(eventData);
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x000186AB File Offset: 0x000168AB
		public static ExecuteEvents.EventFunction<IPointerMoveHandler> pointerMoveHandler
		{
			get
			{
				return ExecuteEvents.s_PointerMoveHandler;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x000186B2 File Offset: 0x000168B2
		public static ExecuteEvents.EventFunction<IPointerEnterHandler> pointerEnterHandler
		{
			get
			{
				return ExecuteEvents.s_PointerEnterHandler;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x000186B9 File Offset: 0x000168B9
		public static ExecuteEvents.EventFunction<IPointerExitHandler> pointerExitHandler
		{
			get
			{
				return ExecuteEvents.s_PointerExitHandler;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x000186C0 File Offset: 0x000168C0
		public static ExecuteEvents.EventFunction<IPointerDownHandler> pointerDownHandler
		{
			get
			{
				return ExecuteEvents.s_PointerDownHandler;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x000186C7 File Offset: 0x000168C7
		public static ExecuteEvents.EventFunction<IPointerUpHandler> pointerUpHandler
		{
			get
			{
				return ExecuteEvents.s_PointerUpHandler;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x000186CE File Offset: 0x000168CE
		public static ExecuteEvents.EventFunction<IPointerClickHandler> pointerClickHandler
		{
			get
			{
				return ExecuteEvents.s_PointerClickHandler;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x000186D5 File Offset: 0x000168D5
		public static ExecuteEvents.EventFunction<IInitializePotentialDragHandler> initializePotentialDrag
		{
			get
			{
				return ExecuteEvents.s_InitializePotentialDragHandler;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x000186DC File Offset: 0x000168DC
		public static ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler
		{
			get
			{
				return ExecuteEvents.s_BeginDragHandler;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x000186E3 File Offset: 0x000168E3
		public static ExecuteEvents.EventFunction<IDragHandler> dragHandler
		{
			get
			{
				return ExecuteEvents.s_DragHandler;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x000186EA File Offset: 0x000168EA
		public static ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler
		{
			get
			{
				return ExecuteEvents.s_EndDragHandler;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x000186F1 File Offset: 0x000168F1
		public static ExecuteEvents.EventFunction<IDropHandler> dropHandler
		{
			get
			{
				return ExecuteEvents.s_DropHandler;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x000186F8 File Offset: 0x000168F8
		public static ExecuteEvents.EventFunction<IScrollHandler> scrollHandler
		{
			get
			{
				return ExecuteEvents.s_ScrollHandler;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x000186FF File Offset: 0x000168FF
		public static ExecuteEvents.EventFunction<IUpdateSelectedHandler> updateSelectedHandler
		{
			get
			{
				return ExecuteEvents.s_UpdateSelectedHandler;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00018706 File Offset: 0x00016906
		public static ExecuteEvents.EventFunction<ISelectHandler> selectHandler
		{
			get
			{
				return ExecuteEvents.s_SelectHandler;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001870D File Offset: 0x0001690D
		public static ExecuteEvents.EventFunction<IDeselectHandler> deselectHandler
		{
			get
			{
				return ExecuteEvents.s_DeselectHandler;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00018714 File Offset: 0x00016914
		public static ExecuteEvents.EventFunction<IMoveHandler> moveHandler
		{
			get
			{
				return ExecuteEvents.s_MoveHandler;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001871B File Offset: 0x0001691B
		public static ExecuteEvents.EventFunction<ISubmitHandler> submitHandler
		{
			get
			{
				return ExecuteEvents.s_SubmitHandler;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00018722 File Offset: 0x00016922
		public static ExecuteEvents.EventFunction<ICancelHandler> cancelHandler
		{
			get
			{
				return ExecuteEvents.s_CancelHandler;
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001872C File Offset: 0x0001692C
		private static void GetEventChain(GameObject root, IList<Transform> eventChain)
		{
			eventChain.Clear();
			if (root == null)
			{
				return;
			}
			Transform transform = root.transform;
			while (transform != null)
			{
				eventChain.Add(transform);
				transform = transform.parent;
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001876C File Offset: 0x0001696C
		public static bool Execute<T>(GameObject target, BaseEventData eventData, ExecuteEvents.EventFunction<T> functor) where T : IEventSystemHandler
		{
			List<IEventSystemHandler> list = CollectionPool<List<IEventSystemHandler>, IEventSystemHandler>.Get();
			ExecuteEvents.GetEventList<T>(target, list);
			int count = list.Count;
			int i = 0;
			while (i < count)
			{
				T t;
				try
				{
					t = (T)((object)list[i]);
				}
				catch (Exception ex)
				{
					IEventSystemHandler eventSystemHandler = list[i];
					Debug.LogException(new Exception(string.Format("Type {0} expected {1} received.", typeof(T).Name, eventSystemHandler.GetType().Name), ex));
					goto IL_0078;
				}
				goto IL_0066;
				IL_0078:
				i++;
				continue;
				IL_0066:
				try
				{
					functor(t, eventData);
				}
				catch (Exception ex2)
				{
					Debug.LogException(ex2);
				}
				goto IL_0078;
			}
			int count2 = list.Count;
			CollectionPool<List<IEventSystemHandler>, IEventSystemHandler>.Release(list);
			return count2 > 0;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00018824 File Offset: 0x00016A24
		public static GameObject ExecuteHierarchy<T>(GameObject root, BaseEventData eventData, ExecuteEvents.EventFunction<T> callbackFunction) where T : IEventSystemHandler
		{
			ExecuteEvents.GetEventChain(root, ExecuteEvents.s_InternalTransformList);
			int count = ExecuteEvents.s_InternalTransformList.Count;
			for (int i = 0; i < count; i++)
			{
				Transform transform = ExecuteEvents.s_InternalTransformList[i];
				if (ExecuteEvents.Execute<T>(transform.gameObject, eventData, callbackFunction))
				{
					return transform.gameObject;
				}
			}
			return null;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00018878 File Offset: 0x00016A78
		private static bool ShouldSendToComponent<T>(Component component) where T : IEventSystemHandler
		{
			if (!(component is T))
			{
				return false;
			}
			Behaviour behaviour = component as Behaviour;
			return !(behaviour != null) || behaviour.isActiveAndEnabled;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x000188AC File Offset: 0x00016AAC
		private static void GetEventList<T>(GameObject go, IList<IEventSystemHandler> results) where T : IEventSystemHandler
		{
			if (results == null)
			{
				throw new ArgumentException("Results array is null", "results");
			}
			if (go == null || !go.activeInHierarchy)
			{
				return;
			}
			List<Component> list = CollectionPool<List<Component>, Component>.Get();
			go.GetComponents<Component>(list);
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				if (ExecuteEvents.ShouldSendToComponent<T>(list[i]))
				{
					results.Add(list[i] as IEventSystemHandler);
				}
			}
			CollectionPool<List<Component>, Component>.Release(list);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00018924 File Offset: 0x00016B24
		public static bool CanHandleEvent<T>(GameObject go) where T : IEventSystemHandler
		{
			List<IEventSystemHandler> list = CollectionPool<List<IEventSystemHandler>, IEventSystemHandler>.Get();
			ExecuteEvents.GetEventList<T>(go, list);
			int count = list.Count;
			CollectionPool<List<IEventSystemHandler>, IEventSystemHandler>.Release(list);
			return count != 0;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00018950 File Offset: 0x00016B50
		public static GameObject GetEventHandler<T>(GameObject root) where T : IEventSystemHandler
		{
			if (root == null)
			{
				return null;
			}
			Transform transform = root.transform;
			while (transform != null)
			{
				if (ExecuteEvents.CanHandleEvent<T>(transform.gameObject))
				{
					return transform.gameObject;
				}
				transform = transform.parent;
			}
			return null;
		}

		// Token: 0x040002D3 RID: 723
		private static readonly ExecuteEvents.EventFunction<IPointerMoveHandler> s_PointerMoveHandler = new ExecuteEvents.EventFunction<IPointerMoveHandler>(ExecuteEvents.Execute);

		// Token: 0x040002D4 RID: 724
		private static readonly ExecuteEvents.EventFunction<IPointerEnterHandler> s_PointerEnterHandler = new ExecuteEvents.EventFunction<IPointerEnterHandler>(ExecuteEvents.Execute);

		// Token: 0x040002D5 RID: 725
		private static readonly ExecuteEvents.EventFunction<IPointerExitHandler> s_PointerExitHandler = new ExecuteEvents.EventFunction<IPointerExitHandler>(ExecuteEvents.Execute);

		// Token: 0x040002D6 RID: 726
		private static readonly ExecuteEvents.EventFunction<IPointerDownHandler> s_PointerDownHandler = new ExecuteEvents.EventFunction<IPointerDownHandler>(ExecuteEvents.Execute);

		// Token: 0x040002D7 RID: 727
		private static readonly ExecuteEvents.EventFunction<IPointerUpHandler> s_PointerUpHandler = new ExecuteEvents.EventFunction<IPointerUpHandler>(ExecuteEvents.Execute);

		// Token: 0x040002D8 RID: 728
		private static readonly ExecuteEvents.EventFunction<IPointerClickHandler> s_PointerClickHandler = new ExecuteEvents.EventFunction<IPointerClickHandler>(ExecuteEvents.Execute);

		// Token: 0x040002D9 RID: 729
		private static readonly ExecuteEvents.EventFunction<IInitializePotentialDragHandler> s_InitializePotentialDragHandler = new ExecuteEvents.EventFunction<IInitializePotentialDragHandler>(ExecuteEvents.Execute);

		// Token: 0x040002DA RID: 730
		private static readonly ExecuteEvents.EventFunction<IBeginDragHandler> s_BeginDragHandler = new ExecuteEvents.EventFunction<IBeginDragHandler>(ExecuteEvents.Execute);

		// Token: 0x040002DB RID: 731
		private static readonly ExecuteEvents.EventFunction<IDragHandler> s_DragHandler = new ExecuteEvents.EventFunction<IDragHandler>(ExecuteEvents.Execute);

		// Token: 0x040002DC RID: 732
		private static readonly ExecuteEvents.EventFunction<IEndDragHandler> s_EndDragHandler = new ExecuteEvents.EventFunction<IEndDragHandler>(ExecuteEvents.Execute);

		// Token: 0x040002DD RID: 733
		private static readonly ExecuteEvents.EventFunction<IDropHandler> s_DropHandler = new ExecuteEvents.EventFunction<IDropHandler>(ExecuteEvents.Execute);

		// Token: 0x040002DE RID: 734
		private static readonly ExecuteEvents.EventFunction<IScrollHandler> s_ScrollHandler = new ExecuteEvents.EventFunction<IScrollHandler>(ExecuteEvents.Execute);

		// Token: 0x040002DF RID: 735
		private static readonly ExecuteEvents.EventFunction<IUpdateSelectedHandler> s_UpdateSelectedHandler = new ExecuteEvents.EventFunction<IUpdateSelectedHandler>(ExecuteEvents.Execute);

		// Token: 0x040002E0 RID: 736
		private static readonly ExecuteEvents.EventFunction<ISelectHandler> s_SelectHandler = new ExecuteEvents.EventFunction<ISelectHandler>(ExecuteEvents.Execute);

		// Token: 0x040002E1 RID: 737
		private static readonly ExecuteEvents.EventFunction<IDeselectHandler> s_DeselectHandler = new ExecuteEvents.EventFunction<IDeselectHandler>(ExecuteEvents.Execute);

		// Token: 0x040002E2 RID: 738
		private static readonly ExecuteEvents.EventFunction<IMoveHandler> s_MoveHandler = new ExecuteEvents.EventFunction<IMoveHandler>(ExecuteEvents.Execute);

		// Token: 0x040002E3 RID: 739
		private static readonly ExecuteEvents.EventFunction<ISubmitHandler> s_SubmitHandler = new ExecuteEvents.EventFunction<ISubmitHandler>(ExecuteEvents.Execute);

		// Token: 0x040002E4 RID: 740
		private static readonly ExecuteEvents.EventFunction<ICancelHandler> s_CancelHandler = new ExecuteEvents.EventFunction<ICancelHandler>(ExecuteEvents.Execute);

		// Token: 0x040002E5 RID: 741
		private static readonly List<Transform> s_InternalTransformList = new List<Transform>(30);

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x06000663 RID: 1635
		public delegate void EventFunction<T1>(T1 handler, BaseEventData eventData);
	}
}
