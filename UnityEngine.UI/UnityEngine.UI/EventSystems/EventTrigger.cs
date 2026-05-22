using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A3 RID: 163
	[AddComponentMenu("Event/Event Trigger")]
	public class EventTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IScrollHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, IMoveHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00018433 File Offset: 0x00016633
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x0001843B File Offset: 0x0001663B
		[Obsolete("Please use triggers instead (UnityUpgradable) -> triggers", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<EventTrigger.Entry> delegates
		{
			get
			{
				return this.triggers;
			}
			set
			{
				this.triggers = value;
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00003CDA File Offset: 0x00001EDA
		protected EventTrigger()
		{
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00018444 File Offset: 0x00016644
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0001845F File Offset: 0x0001665F
		public List<EventTrigger.Entry> triggers
		{
			get
			{
				if (this.m_Delegates == null)
				{
					this.m_Delegates = new List<EventTrigger.Entry>();
				}
				return this.m_Delegates;
			}
			set
			{
				this.m_Delegates = value;
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00018468 File Offset: 0x00016668
		private void Execute(EventTriggerType id, BaseEventData eventData)
		{
			for (int i = 0; i < this.triggers.Count; i++)
			{
				EventTrigger.Entry entry = this.triggers[i];
				if (entry.eventID == id && entry.callback != null)
				{
					entry.callback.Invoke(eventData);
				}
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000184B5 File Offset: 0x000166B5
		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerEnter, eventData);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000184BF File Offset: 0x000166BF
		public virtual void OnPointerExit(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerExit, eventData);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x000184C9 File Offset: 0x000166C9
		public virtual void OnDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Drag, eventData);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000184D3 File Offset: 0x000166D3
		public virtual void OnDrop(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Drop, eventData);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x000184DD File Offset: 0x000166DD
		public virtual void OnPointerDown(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerDown, eventData);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000184E7 File Offset: 0x000166E7
		public virtual void OnPointerUp(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerUp, eventData);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x000184F1 File Offset: 0x000166F1
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerClick, eventData);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000184FB File Offset: 0x000166FB
		public virtual void OnSelect(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Select, eventData);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00018506 File Offset: 0x00016706
		public virtual void OnDeselect(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Deselect, eventData);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00018511 File Offset: 0x00016711
		public virtual void OnScroll(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Scroll, eventData);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001851B File Offset: 0x0001671B
		public virtual void OnMove(AxisEventData eventData)
		{
			this.Execute(EventTriggerType.Move, eventData);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00018526 File Offset: 0x00016726
		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.UpdateSelected, eventData);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00018530 File Offset: 0x00016730
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.InitializePotentialDrag, eventData);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001853B File Offset: 0x0001673B
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.BeginDrag, eventData);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00018546 File Offset: 0x00016746
		public virtual void OnEndDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.EndDrag, eventData);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00018551 File Offset: 0x00016751
		public virtual void OnSubmit(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Submit, eventData);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001855C File Offset: 0x0001675C
		public virtual void OnCancel(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Cancel, eventData);
		}

		// Token: 0x040002BE RID: 702
		[FormerlySerializedAs("delegates")]
		[SerializeField]
		private List<EventTrigger.Entry> m_Delegates;

		// Token: 0x020000A4 RID: 164
		[Serializable]
		public class TriggerEvent : UnityEvent<BaseEventData>
		{
		}

		// Token: 0x020000A5 RID: 165
		[Serializable]
		public class Entry
		{
			// Token: 0x040002BF RID: 703
			public EventTriggerType eventID = EventTriggerType.PointerClick;

			// Token: 0x040002C0 RID: 704
			public EventTrigger.TriggerEvent callback = new EventTrigger.TriggerEvent();
		}
	}
}
