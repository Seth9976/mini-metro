using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000068 RID: 104
	[AddComponentMenu("UI/Toggle", 30)]
	[RequireComponent(typeof(RectTransform))]
	public class Toggle : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0001496A File Offset: 0x00012B6A
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x00014972 File Offset: 0x00012B72
		public ToggleGroup group
		{
			get
			{
				return this.m_Group;
			}
			set
			{
				this.SetToggleGroup(value, true);
				this.PlayEffect(true);
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00014983 File Offset: 0x00012B83
		protected Toggle()
		{
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001499D File Offset: 0x00012B9D
		protected override void OnDestroy()
		{
			if (this.m_Group != null)
			{
				this.m_Group.EnsureValidState();
			}
			base.OnDestroy();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000149BE File Offset: 0x00012BBE
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetToggleGroup(this.m_Group, false);
			this.PlayEffect(true);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000149DA File Offset: 0x00012BDA
		protected override void OnDisable()
		{
			this.SetToggleGroup(null, false);
			base.OnDisable();
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000149EC File Offset: 0x00012BEC
		protected override void OnDidApplyAnimationProperties()
		{
			if (this.graphic != null)
			{
				bool flag = !Mathf.Approximately(this.graphic.canvasRenderer.GetColor().a, 0f);
				if (this.m_IsOn != flag)
				{
					this.m_IsOn = flag;
					this.Set(!flag, true);
				}
			}
			base.OnDidApplyAnimationProperties();
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00014A4C File Offset: 0x00012C4C
		private void SetToggleGroup(ToggleGroup newGroup, bool setMemberValue)
		{
			if (this.m_Group != null)
			{
				this.m_Group.UnregisterToggle(this);
			}
			if (setMemberValue)
			{
				this.m_Group = newGroup;
			}
			if (newGroup != null && this.IsActive())
			{
				newGroup.RegisterToggle(this);
			}
			if (newGroup != null && this.isOn && this.IsActive())
			{
				newGroup.NotifyToggleOn(this, true);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00014AB6 File Offset: 0x00012CB6
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00014ABE File Offset: 0x00012CBE
		public bool isOn
		{
			get
			{
				return this.m_IsOn;
			}
			set
			{
				this.Set(value, true);
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00014AC8 File Offset: 0x00012CC8
		public void SetIsOnWithoutNotify(bool value)
		{
			this.Set(value, false);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00014AD4 File Offset: 0x00012CD4
		private void Set(bool value, bool sendCallback = true)
		{
			if (this.m_IsOn == value)
			{
				return;
			}
			this.m_IsOn = value;
			if (this.m_Group != null && this.m_Group.isActiveAndEnabled && this.IsActive() && (this.m_IsOn || (!this.m_Group.AnyTogglesOn() && !this.m_Group.allowSwitchOff)))
			{
				this.m_IsOn = true;
				this.m_Group.NotifyToggleOn(this, sendCallback);
			}
			this.PlayEffect(this.toggleTransition == Toggle.ToggleTransition.None);
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Toggle.value", this);
				this.onValueChanged.Invoke(this.m_IsOn);
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00014B79 File Offset: 0x00012D79
		private void PlayEffect(bool instant)
		{
			if (this.graphic == null)
			{
				return;
			}
			this.graphic.CrossFadeAlpha(this.m_IsOn ? 1f : 0f, instant ? 0f : 0.1f, true);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00014BB9 File Offset: 0x00012DB9
		protected override void Start()
		{
			this.PlayEffect(true);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00014BC2 File Offset: 0x00012DC2
		private void InternalToggle()
		{
			if (!this.IsActive() || !this.IsInteractable())
			{
				return;
			}
			this.isOn = !this.isOn;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00014BE4 File Offset: 0x00012DE4
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			this.InternalToggle();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00014BF5 File Offset: 0x00012DF5
		public virtual void OnSubmit(BaseEventData eventData)
		{
			this.InternalToggle();
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00004D10 File Offset: 0x00002F10
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04000221 RID: 545
		public Toggle.ToggleTransition toggleTransition = Toggle.ToggleTransition.Fade;

		// Token: 0x04000222 RID: 546
		public Graphic graphic;

		// Token: 0x04000223 RID: 547
		[SerializeField]
		private ToggleGroup m_Group;

		// Token: 0x04000224 RID: 548
		public Toggle.ToggleEvent onValueChanged = new Toggle.ToggleEvent();

		// Token: 0x04000225 RID: 549
		[SerializeField]
		[Tooltip("Is the toggle currently on or off?")]
		private bool m_IsOn;

		// Token: 0x02000069 RID: 105
		public enum ToggleTransition
		{
			// Token: 0x04000227 RID: 551
			None,
			// Token: 0x04000228 RID: 552
			Fade
		}

		// Token: 0x0200006A RID: 106
		[Serializable]
		public class ToggleEvent : UnityEvent<bool>
		{
		}
	}
}
