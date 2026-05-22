using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x02000203 RID: 515
	[EventCategory(EventCategory.StyleTransition)]
	public abstract class TransitionEventBase<T> : EventBase<T> where T : TransitionEventBase<T>, new()
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00034768 File Offset: 0x00032968
		public StylePropertyNameCollection stylePropertyNames { get; }

		// Token: 0x17000299 RID: 665
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x00034770 File Offset: 0x00032970
		protected double elapsedTime
		{
			[CompilerGenerated]
			set
			{
				this.<elapsedTime>k__BackingField = value;
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00034779 File Offset: 0x00032979
		protected TransitionEventBase()
		{
			this.stylePropertyNames = new StylePropertyNameCollection(new List<StylePropertyName>());
			this.LocalInit();
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0003479A File Offset: 0x0003299A
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x000347AB File Offset: 0x000329AB
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles;
			base.propagateToIMGUI = false;
			this.stylePropertyNames.propertiesList.Clear();
			this.elapsedTime = 0.0;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x000347E0 File Offset: 0x000329E0
		public static T GetPooled(StylePropertyName stylePropertyName, double elapsedTime)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.stylePropertyNames.propertiesList.Add(stylePropertyName);
			pooled.elapsedTime = elapsedTime;
			return pooled;
		}
	}
}
