using System;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x02000431 RID: 1073
	public sealed class ValueAnimation<T> : IValueAnimationUpdate
	{
		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x00085FCC File Offset: 0x000841CC
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x00085FE4 File Offset: 0x000841E4
		public int durationMs
		{
			get
			{
				return this.m_DurationMs;
			}
			set
			{
				bool flag = value < 1;
				if (flag)
				{
					value = 1;
				}
				this.m_DurationMs = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x00086006 File Offset: 0x00084206
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x0008600E File Offset: 0x0008420E
		public Func<float, float> easingCurve { get; set; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001C81 RID: 7297 RVA: 0x00086017 File Offset: 0x00084217
		// (set) Token: 0x06001C82 RID: 7298 RVA: 0x0008601F File Offset: 0x0008421F
		public bool isRunning { get; private set; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x00086028 File Offset: 0x00084228
		// (set) Token: 0x06001C84 RID: 7300 RVA: 0x00086030 File Offset: 0x00084230
		public Action onAnimationCompleted { get; set; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x00086039 File Offset: 0x00084239
		// (set) Token: 0x06001C86 RID: 7302 RVA: 0x00086041 File Offset: 0x00084241
		public bool autoRecycle { get; set; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x0008604A File Offset: 0x0008424A
		// (set) Token: 0x06001C88 RID: 7304 RVA: 0x00086052 File Offset: 0x00084252
		private bool recycled { get; set; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x0008605B File Offset: 0x0008425B
		// (set) Token: 0x06001C8A RID: 7306 RVA: 0x00086063 File Offset: 0x00084263
		private VisualElement owner { get; set; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001C8B RID: 7307 RVA: 0x0008606C File Offset: 0x0008426C
		// (set) Token: 0x06001C8C RID: 7308 RVA: 0x00086074 File Offset: 0x00084274
		public Action<VisualElement, T> valueUpdated { get; set; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001C8D RID: 7309 RVA: 0x0008607D File Offset: 0x0008427D
		// (set) Token: 0x06001C8E RID: 7310 RVA: 0x00086085 File Offset: 0x00084285
		public Func<VisualElement, T> initialValue { get; set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001C8F RID: 7311 RVA: 0x0008608E File Offset: 0x0008428E
		// (set) Token: 0x06001C90 RID: 7312 RVA: 0x00086096 File Offset: 0x00084296
		public Func<T, T, float, T> interpolator { get; set; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x000860A0 File Offset: 0x000842A0
		// (set) Token: 0x06001C92 RID: 7314 RVA: 0x000860EE File Offset: 0x000842EE
		public T from
		{
			get
			{
				bool flag = !this.fromValueSet;
				if (flag)
				{
					bool flag2 = this.initialValue != null;
					if (flag2)
					{
						this.from = this.initialValue(this.owner);
					}
				}
				return this._from;
			}
			set
			{
				this.fromValueSet = true;
				this._from = value;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001C93 RID: 7315 RVA: 0x000860FF File Offset: 0x000842FF
		// (set) Token: 0x06001C94 RID: 7316 RVA: 0x00086107 File Offset: 0x00084307
		public T to { get; set; }

		// Token: 0x06001C95 RID: 7317 RVA: 0x00086110 File Offset: 0x00084310
		public ValueAnimation()
		{
			this.SetDefaultValues();
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x00086128 File Offset: 0x00084328
		public void Start()
		{
			this.CheckNotRecycled();
			bool flag = this.owner != null;
			if (flag)
			{
				this.m_StartTimeMs = Panel.TimeSinceStartupMs();
				this.Register();
				this.isRunning = true;
			}
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00086168 File Offset: 0x00084368
		public void Stop()
		{
			this.CheckNotRecycled();
			bool isRunning = this.isRunning;
			if (isRunning)
			{
				this.Unregister();
				this.isRunning = false;
				Action onAnimationCompleted = this.onAnimationCompleted;
				if (onAnimationCompleted != null)
				{
					onAnimationCompleted();
				}
				bool autoRecycle = this.autoRecycle;
				if (autoRecycle)
				{
					bool flag = !this.recycled;
					if (flag)
					{
						this.Recycle();
					}
				}
			}
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x000861CC File Offset: 0x000843CC
		public void Recycle()
		{
			this.CheckNotRecycled();
			bool isRunning = this.isRunning;
			if (isRunning)
			{
				bool flag = !this.autoRecycle;
				if (!flag)
				{
					this.Stop();
					return;
				}
				this.Stop();
			}
			this.SetDefaultValues();
			this.recycled = true;
			ValueAnimation<T>.sObjectPool.Release(this);
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x0008622C File Offset: 0x0008442C
		void IValueAnimationUpdate.Tick(long currentTimeMs)
		{
			this.CheckNotRecycled();
			long num = currentTimeMs - this.m_StartTimeMs;
			float num2 = (float)num / (float)this.durationMs;
			bool flag = false;
			bool flag2 = num2 >= 1f;
			if (flag2)
			{
				num2 = 1f;
				flag = true;
			}
			Func<float, float> easingCurve = this.easingCurve;
			num2 = ((easingCurve != null) ? easingCurve(num2) : num2);
			bool flag3 = this.interpolator != null;
			if (flag3)
			{
				T t = this.interpolator(this.from, this.to, num2);
				Action<VisualElement, T> valueUpdated = this.valueUpdated;
				if (valueUpdated != null)
				{
					valueUpdated(this.owner, t);
				}
			}
			bool flag4 = flag;
			if (flag4)
			{
				this.Stop();
			}
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x000862DC File Offset: 0x000844DC
		private void SetDefaultValues()
		{
			this.m_DurationMs = 400;
			this.autoRecycle = true;
			this.owner = null;
			this.m_StartTimeMs = 0L;
			this.onAnimationCompleted = null;
			this.valueUpdated = null;
			this.initialValue = null;
			this.interpolator = null;
			this.to = default(T);
			this.from = default(T);
			this.fromValueSet = false;
			this.easingCurve = new Func<float, float>(Easing.OutQuad);
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00086368 File Offset: 0x00084568
		private void Unregister()
		{
			bool flag = this.owner != null;
			if (flag)
			{
				this.owner.UnregisterAnimation(this);
			}
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x00086394 File Offset: 0x00084594
		private void Register()
		{
			bool flag = this.owner != null;
			if (flag)
			{
				this.owner.RegisterAnimation(this);
			}
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x000863C0 File Offset: 0x000845C0
		internal void SetOwner(VisualElement e)
		{
			bool isRunning = this.isRunning;
			if (isRunning)
			{
				this.Unregister();
			}
			this.owner = e;
			bool isRunning2 = this.isRunning;
			if (isRunning2)
			{
				this.Register();
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x000863FC File Offset: 0x000845FC
		private void CheckNotRecycled()
		{
			bool recycled = this.recycled;
			if (recycled)
			{
				throw new InvalidOperationException("Animation object has been recycled. Use KeepAlive() to keep a reference to an animation after it has been stopped.");
			}
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x00086420 File Offset: 0x00084620
		public static ValueAnimation<T> Create(VisualElement e, Func<T, T, float, T> interpolator)
		{
			ValueAnimation<T> valueAnimation = ValueAnimation<T>.sObjectPool.Get();
			valueAnimation.recycled = false;
			valueAnimation.SetOwner(e);
			valueAnimation.interpolator = interpolator;
			return valueAnimation;
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x00086458 File Offset: 0x00084658
		public ValueAnimation<T> KeepAlive()
		{
			this.autoRecycle = false;
			return this;
		}

		// Token: 0x04001020 RID: 4128
		private long m_StartTimeMs;

		// Token: 0x04001021 RID: 4129
		private int m_DurationMs;

		// Token: 0x04001027 RID: 4135
		private static ObjectPool<ValueAnimation<T>> sObjectPool = new ObjectPool<ValueAnimation<T>>(() => new ValueAnimation<T>(), 100);

		// Token: 0x0400102C RID: 4140
		private T _from;

		// Token: 0x0400102D RID: 4141
		private bool fromValueSet = false;
	}
}
