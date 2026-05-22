using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000192 RID: 402
	public abstract class CallbackEventHandler : IEventHandler
	{
		// Token: 0x06000A81 RID: 2689 RVA: 0x0002F1CC File Offset: 0x0002D3CC
		public void RegisterCallback<TEventType>(EventCallback<TEventType> callback, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
		{
			bool flag = this.m_CallbackRegistry == null;
			if (flag)
			{
				this.m_CallbackRegistry = new EventCallbackRegistry();
			}
			this.m_CallbackRegistry.RegisterCallback<TEventType>(callback, useTrickleDown, InvokePolicy.Default);
			this.AddEventCategories<TEventType>();
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0002F20C File Offset: 0x0002D40C
		private void AddEventCategories<TEventType>() where TEventType : EventBase<TEventType>, new()
		{
			VisualElement visualElement = this as VisualElement;
			bool flag = visualElement != null;
			if (flag)
			{
				visualElement.eventCallbackCategories |= 1 << (int)EventBase<TEventType>.EventCategory;
			}
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0002F244 File Offset: 0x0002D444
		public void RegisterCallback<TEventType, TUserArgsType>(EventCallback<TEventType, TUserArgsType> callback, TUserArgsType userArgs, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
		{
			bool flag = this.m_CallbackRegistry == null;
			if (flag)
			{
				this.m_CallbackRegistry = new EventCallbackRegistry();
			}
			this.m_CallbackRegistry.RegisterCallback<TEventType, TUserArgsType>(callback, userArgs, useTrickleDown, InvokePolicy.Default);
			this.AddEventCategories<TEventType>();
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0002F284 File Offset: 0x0002D484
		internal void RegisterCallback<TEventType>(EventCallback<TEventType> callback, InvokePolicy invokePolicy, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
		{
			bool flag = this.m_CallbackRegistry == null;
			if (flag)
			{
				this.m_CallbackRegistry = new EventCallbackRegistry();
			}
			this.m_CallbackRegistry.RegisterCallback<TEventType>(callback, useTrickleDown, invokePolicy);
			this.AddEventCategories<TEventType>();
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0002F2C4 File Offset: 0x0002D4C4
		public void UnregisterCallback<TEventType>(EventCallback<TEventType> callback, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
		{
			bool flag = this.m_CallbackRegistry != null;
			if (flag)
			{
				this.m_CallbackRegistry.UnregisterCallback<TEventType>(callback, useTrickleDown);
			}
		}

		// Token: 0x06000A86 RID: 2694
		public abstract void SendEvent(EventBase e);

		// Token: 0x06000A87 RID: 2695
		internal abstract void SendEvent(EventBase e, DispatchMode dispatchMode);

		// Token: 0x06000A88 RID: 2696 RVA: 0x0002F2EF File Offset: 0x0002D4EF
		internal void HandleEventAtTargetPhase(EventBase evt)
		{
			evt.currentTarget = evt.target;
			evt.propagationPhase = PropagationPhase.AtTarget;
			this.HandleEventAtCurrentTargetAndPhase(evt);
			evt.propagationPhase = PropagationPhase.DefaultActionAtTarget;
			this.HandleEventAtCurrentTargetAndPhase(evt);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0002F31F File Offset: 0x0002D51F
		internal void HandleEventAtTargetAndDefaultPhase(EventBase evt)
		{
			this.HandleEventAtTargetPhase(evt);
			evt.propagationPhase = PropagationPhase.DefaultAction;
			this.HandleEventAtCurrentTargetAndPhase(evt);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0002F33A File Offset: 0x0002D53A
		internal void HandleEventAtCurrentTargetAndPhase(EventBase evt)
		{
			this.HandleEvent(evt);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0002F345 File Offset: 0x0002D545
		void IEventHandler.HandleEvent(EventBase evt)
		{
			this.HandleEventAtCurrentTargetAndPhase(evt);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0002F350 File Offset: 0x0002D550
		[Obsolete("The virtual method CallbackEventHandler.HandleEvent is deprecated and will be removed in a future release. Please override ExecuteDefaultAction instead.")]
		public virtual void HandleEvent(EventBase evt)
		{
			bool flag = evt == null;
			if (!flag)
			{
				switch (evt.propagationPhase)
				{
				case PropagationPhase.TrickleDown:
				case PropagationPhase.BubbleUp:
				{
					bool flag2 = !evt.isPropagationStopped;
					if (flag2)
					{
						EventCallbackRegistry callbackRegistry = this.m_CallbackRegistry;
						if (callbackRegistry != null)
						{
							callbackRegistry.InvokeCallbacks(evt, evt.propagationPhase);
						}
					}
					bool flag3 = this.isIMGUIContainer && !evt.isPropagationStopped;
					if (flag3)
					{
						((IMGUIContainer)this).ProcessEvent(evt);
					}
					break;
				}
				case PropagationPhase.AtTarget:
				{
					bool flag4 = !evt.isPropagationStopped;
					if (flag4)
					{
						EventCallbackRegistry callbackRegistry2 = this.m_CallbackRegistry;
						if (callbackRegistry2 != null)
						{
							callbackRegistry2.InvokeCallbacks(evt, PropagationPhase.TrickleDown);
						}
					}
					bool flag5 = !evt.isPropagationStopped;
					if (flag5)
					{
						EventCallbackRegistry callbackRegistry3 = this.m_CallbackRegistry;
						if (callbackRegistry3 != null)
						{
							callbackRegistry3.InvokeCallbacks(evt, PropagationPhase.BubbleUp);
						}
					}
					bool flag6 = this.isIMGUIContainer && !evt.isPropagationStopped;
					if (flag6)
					{
						((IMGUIContainer)this).ProcessEvent(evt);
					}
					break;
				}
				case PropagationPhase.DefaultAction:
				{
					bool flag7 = !evt.isDefaultPrevented;
					if (flag7)
					{
						using (new EventDebuggerLogExecuteDefaultAction(evt))
						{
							bool flag8;
							if (evt.skipDisabledElements)
							{
								VisualElement visualElement = this as VisualElement;
								if (visualElement != null)
								{
									flag8 = !visualElement.enabledInHierarchy;
									goto IL_01AC;
								}
							}
							flag8 = false;
							IL_01AC:
							bool flag9 = flag8;
							if (flag9)
							{
								this.ExecuteDefaultActionDisabled(evt);
							}
							else
							{
								this.ExecuteDefaultAction(evt);
							}
						}
					}
					break;
				}
				case PropagationPhase.DefaultActionAtTarget:
				{
					bool flag10 = !evt.isDefaultPrevented;
					if (flag10)
					{
						using (new EventDebuggerLogExecuteDefaultAction(evt))
						{
							bool flag11;
							if (evt.skipDisabledElements)
							{
								VisualElement visualElement2 = this as VisualElement;
								if (visualElement2 != null)
								{
									flag11 = !visualElement2.enabledInHierarchy;
									goto IL_0144;
								}
							}
							flag11 = false;
							IL_0144:
							bool flag12 = flag11;
							if (flag12)
							{
								this.ExecuteDefaultActionDisabledAtTarget(evt);
							}
							else
							{
								this.ExecuteDefaultActionAtTarget(evt);
							}
						}
					}
					break;
				}
				}
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0002F554 File Offset: 0x0002D754
		public bool HasTrickleDownHandlers()
		{
			return this.m_CallbackRegistry != null && this.m_CallbackRegistry.HasTrickleDownHandlers();
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0002F57C File Offset: 0x0002D77C
		public bool HasBubbleUpHandlers()
		{
			return this.m_CallbackRegistry != null && this.m_CallbackRegistry.HasBubbleHandlers();
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00002F4A File Offset: 0x0000114A
		[EventInterest(EventInterestOptions.Inherit)]
		protected virtual void ExecuteDefaultActionAtTarget(EventBase evt)
		{
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00002F4A File Offset: 0x0000114A
		[EventInterest(EventInterestOptions.Inherit)]
		protected virtual void ExecuteDefaultAction(EventBase evt)
		{
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00002F4A File Offset: 0x0000114A
		[EventInterest(EventInterestOptions.Inherit)]
		internal virtual void ExecuteDefaultActionDisabledAtTarget(EventBase evt)
		{
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00002F4A File Offset: 0x0000114A
		[EventInterest(EventInterestOptions.Inherit)]
		internal virtual void ExecuteDefaultActionDisabled(EventBase evt)
		{
		}

		// Token: 0x040005CA RID: 1482
		internal bool isIMGUIContainer = false;

		// Token: 0x040005CB RID: 1483
		private EventCallbackRegistry m_CallbackRegistry;

		// Token: 0x040005CC RID: 1484
		internal const string ExecuteDefaultActionName = "ExecuteDefaultAction";

		// Token: 0x040005CD RID: 1485
		internal const string ExecuteDefaultActionAtTargetName = "ExecuteDefaultActionAtTarget";
	}
}
