using System;

// Token: 0x0200007C RID: 124
public abstract class AbstractTweenProperty
{
	// Token: 0x17000091 RID: 145
	// (get) Token: 0x060003D3 RID: 979 RVA: 0x00011230 File Offset: 0x0000F430
	public bool isInitialized
	{
		get
		{
			return this._isInitialized;
		}
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x00011238 File Offset: 0x0000F438
	public AbstractTweenProperty(bool isRelative = false)
	{
		this._isRelative = isRelative;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x00011247 File Offset: 0x0000F447
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x00011250 File Offset: 0x0000F450
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this is IGenericProperty && obj is IGenericProperty)
		{
			return ((IGenericProperty)this).propertyName == ((IGenericProperty)obj).propertyName;
		}
		return obj.GetType() == base.GetType() || base.Equals(obj);
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x000112AA File Offset: 0x0000F4AA
	public virtual void init(GoTween owner)
	{
		this._isInitialized = true;
		this._ownerTween = owner;
		if (this._easeFunction == null)
		{
			this.setEaseType(owner.easeType);
		}
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x000112CE File Offset: 0x0000F4CE
	public AbstractTweenProperty clone()
	{
		AbstractTweenProperty abstractTweenProperty = base.MemberwiseClone() as AbstractTweenProperty;
		abstractTweenProperty._ownerTween = null;
		abstractTweenProperty._isInitialized = false;
		abstractTweenProperty._easeFunction = null;
		return abstractTweenProperty;
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x000112F0 File Offset: 0x0000F4F0
	public void setEaseType(GoEaseType easeType)
	{
		this._easeFunction = GoTweenUtils.easeFunctionForType(easeType);
	}

	// Token: 0x060003DA RID: 986 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool validateTarget(object target)
	{
		return true;
	}

	// Token: 0x060003DB RID: 987
	public abstract void tick(float totalElapsedTime);

	// Token: 0x060003DC RID: 988
	public abstract void prepareForUse();

	// Token: 0x04000230 RID: 560
	protected bool _isInitialized;

	// Token: 0x04000231 RID: 561
	protected bool _isRelative;

	// Token: 0x04000232 RID: 562
	protected GoTween _ownerTween;

	// Token: 0x04000233 RID: 563
	protected Func<float, float, float, float, float> _easeFunction;
}
