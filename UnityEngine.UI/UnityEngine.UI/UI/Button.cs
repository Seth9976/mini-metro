using System;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000003 RID: 3
	[AddComponentMenu("UI/Button", 30)]
	public class Button : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000020B7 File Offset: 0x000002B7
		protected Button()
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000020CA File Offset: 0x000002CA
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000020D2 File Offset: 0x000002D2
		public Button.ButtonClickedEvent onClick
		{
			get
			{
				return this.m_OnClick;
			}
			set
			{
				this.m_OnClick = value;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020DB File Offset: 0x000002DB
		private void Press()
		{
			if (!this.IsActive() || !this.IsInteractable())
			{
				return;
			}
			UISystemProfilerApi.AddMarker("Button.onClick", this);
			this.m_OnClick.Invoke();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002104 File Offset: 0x00000304
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			this.Press();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002115 File Offset: 0x00000315
		public virtual void OnSubmit(BaseEventData eventData)
		{
			this.Press();
			if (!this.IsActive() || !this.IsInteractable())
			{
				return;
			}
			this.DoStateTransition(Selectable.SelectionState.Pressed, false);
			base.StartCoroutine(this.OnFinishSubmit());
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002143 File Offset: 0x00000343
		private IEnumerator OnFinishSubmit()
		{
			float fadeTime = base.colors.fadeDuration;
			float elapsedTime = 0f;
			while (elapsedTime < fadeTime)
			{
				elapsedTime += Time.unscaledDeltaTime;
				yield return null;
			}
			this.DoStateTransition(base.currentSelectionState, false);
			yield break;
		}

		// Token: 0x0400000B RID: 11
		[SerializeField]
		[FormerlySerializedAs("onClick")]
		private Button.ButtonClickedEvent m_OnClick = new Button.ButtonClickedEvent();

		// Token: 0x02000004 RID: 4
		[Serializable]
		public class ButtonClickedEvent : UnityEvent
		{
		}
	}
}
