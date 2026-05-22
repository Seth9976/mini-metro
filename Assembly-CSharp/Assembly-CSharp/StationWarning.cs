using System;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class StationWarning
{
	// Token: 0x06000F5D RID: 3933 RVA: 0x00058878 File Offset: 0x00056A78
	public StationWarning(Station station)
	{
		this.disc0 = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.StationWarningPartitionId, 0, FInstancedGeoShader.Standard);
		this.disc0.SetPosition(station.Position);
		this.disc0.scale = this.disc0Radius;
		this.disc0.color = (station.City.Theme.IsDark ? Color.white : Color.black);
		this.disc1 = new FInstancedGeoSprite(GeoFactory.Instance.UnitRing, Main.Instance.Scene.StationWarningPartitionId, 0, FInstancedGeoShader.Standard);
		this.disc1.SetPosition(station.Position);
		this.disc1.scale = this.disc1Radius;
		this.disc1.color = (station.City.Theme.IsDark ? Color.white : Color.black);
		this.disc2 = new FInstancedGeoSprite(GeoFactory.Instance.UnitRing, Main.Instance.Scene.StationWarningPartitionId, 0, FInstancedGeoShader.Standard);
		this.disc2.SetPosition(station.Position);
		this.disc2.scale = this.disc2Radius;
		this.disc2.color = (station.City.Theme.IsDark ? Color.white : Color.black);
		this.layer = station.City.CityLayer.StationWarningLayer;
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x00058A1C File Offset: 0x00056C1C
	public void Release()
	{
		if (this.tween0 != null)
		{
			this.tween0.destroy();
		}
		if (this.tween1 != null)
		{
			this.tween1.destroy();
		}
		this.disc0.RemoveFromContainer();
		this.disc1.RemoveFromContainer();
		this.disc2.RemoveFromContainer();
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x00058A70 File Offset: 0x00056C70
	public bool ReservePulse()
	{
		if (this.pulseCount > 0)
		{
			this.pulseCount--;
			return this.pulseCount <= 0;
		}
		return false;
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x00058A98 File Offset: 0x00056C98
	public void Pulse()
	{
		if (this.pulseCount <= 0)
		{
			this.pulseCount = 0;
			this.pulseAnim1 = new GoTweenConfig().floatProp("Disc1Radius", this.distanceScale, false).intProp("Disc1Alpha", 0, false).setEaseType(GoEaseType.QuadOut);
			this.pulseAnim2 = new GoTweenConfig().floatProp("Disc2Radius", this.distanceScale, false).intProp("Disc2Alpha", 0, false).setEaseType(GoEaseType.QuadOut);
			this.DoPulse(0f);
		}
	}

	// Token: 0x1700044C RID: 1100
	// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00058B1C File Offset: 0x00056D1C
	public bool CanPulse
	{
		get
		{
			return this.pulseCount > 0;
		}
	}

	// Token: 0x1700044D RID: 1101
	// (get) Token: 0x06000F62 RID: 3938 RVA: 0x00058B27 File Offset: 0x00056D27
	// (set) Token: 0x06000F63 RID: 3939 RVA: 0x00058B30 File Offset: 0x00056D30
	public bool IsActive
	{
		get
		{
			return this.isActive;
		}
		set
		{
			if (this.isActive == value)
			{
				return;
			}
			this.isActive = value;
			if (this.isActive)
			{
				this.pulseCount = 1;
				return;
			}
			if (this.tween0 != null && this.Disc0Radius == 0f && this.StationScale == 1f)
			{
				this.tween0.destroy();
				this.tween0 = null;
			}
			if (this.tween1 != null && this.Disc1Radius == 0f && this.StationScale == 1f)
			{
				this.tween1.destroy();
				this.tween1 = null;
			}
			this.pulseCount = 0;
		}
	}

	// Token: 0x1700044E RID: 1102
	// (get) Token: 0x06000F64 RID: 3940 RVA: 0x00058BCD File Offset: 0x00056DCD
	// (set) Token: 0x06000F65 RID: 3941 RVA: 0x00058BD5 File Offset: 0x00056DD5
	public float StationScale
	{
		get
		{
			return this.stationScale;
		}
		set
		{
			this.stationScale = value;
		}
	}

	// Token: 0x1700044F RID: 1103
	// (get) Token: 0x06000F66 RID: 3942 RVA: 0x00058BDE File Offset: 0x00056DDE
	// (set) Token: 0x06000F67 RID: 3943 RVA: 0x00058BE6 File Offset: 0x00056DE6
	public float Disc0Radius
	{
		get
		{
			return this.disc0Radius;
		}
		set
		{
			this.disc0Radius = value;
			this.disc0.scale = this.disc0Radius;
		}
	}

	// Token: 0x17000450 RID: 1104
	// (get) Token: 0x06000F68 RID: 3944 RVA: 0x00058C00 File Offset: 0x00056E00
	// (set) Token: 0x06000F69 RID: 3945 RVA: 0x00058C08 File Offset: 0x00056E08
	public float Disc1Radius
	{
		get
		{
			return this.disc1Radius;
		}
		set
		{
			this.disc1Radius = value;
			this.disc1.scale = this.disc1Radius;
		}
	}

	// Token: 0x17000451 RID: 1105
	// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00058C22 File Offset: 0x00056E22
	// (set) Token: 0x06000F6B RID: 3947 RVA: 0x00058C2A File Offset: 0x00056E2A
	public float Disc2Radius
	{
		get
		{
			return this.disc2Radius;
		}
		set
		{
			this.disc2Radius = value;
			this.disc2.scale = this.disc2Radius;
		}
	}

	// Token: 0x17000452 RID: 1106
	// (get) Token: 0x06000F6C RID: 3948 RVA: 0x00058C44 File Offset: 0x00056E44
	// (set) Token: 0x06000F6D RID: 3949 RVA: 0x00058C51 File Offset: 0x00056E51
	public int Disc0Alpha
	{
		get
		{
			return this.disc0.alpha;
		}
		set
		{
			this.disc0.alpha = value;
		}
	}

	// Token: 0x17000453 RID: 1107
	// (get) Token: 0x06000F6E RID: 3950 RVA: 0x00058C5F File Offset: 0x00056E5F
	// (set) Token: 0x06000F6F RID: 3951 RVA: 0x00058C6C File Offset: 0x00056E6C
	public int Disc1Alpha
	{
		get
		{
			return this.disc1.alpha;
		}
		set
		{
			this.disc1.alpha = value;
		}
	}

	// Token: 0x17000454 RID: 1108
	// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00058C7A File Offset: 0x00056E7A
	// (set) Token: 0x06000F71 RID: 3953 RVA: 0x00058C87 File Offset: 0x00056E87
	public int Disc2Alpha
	{
		get
		{
			return this.disc2.alpha;
		}
		set
		{
			this.disc2.alpha = value;
		}
	}

	// Token: 0x17000455 RID: 1109
	// (get) Token: 0x06000F72 RID: 3954 RVA: 0x00058C95 File Offset: 0x00056E95
	// (set) Token: 0x06000F73 RID: 3955 RVA: 0x00058C9D File Offset: 0x00056E9D
	public bool IsOffScreen
	{
		get
		{
			return this.isOffScreen;
		}
		set
		{
			this.isOffScreen = value;
		}
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x00058CA6 File Offset: 0x00056EA6
	public float GetDistanceScale()
	{
		return this.distanceScale;
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x00058CAE File Offset: 0x00056EAE
	public void SetDistanceScale(float dist)
	{
		this.distanceScale = dist;
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x00058CB8 File Offset: 0x00056EB8
	public void HandleThemeChanged(Theme theme)
	{
		this.disc0.color = (theme.IsDark ? Color.white : Color.black);
		this.disc1.color = (theme.IsDark ? Color.white : Color.black);
		this.disc2.color = (theme.IsDark ? Color.white : Color.black);
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x00058D34 File Offset: 0x00056F34
	private void DoPulse(float delay = 0f)
	{
		if (this.tween0 != null)
		{
			this.tween0.destroy();
			this.tween0 = null;
		}
		if (this.tween1 != null)
		{
			this.tween1.destroy();
			this.tween1 = null;
		}
		if (!this.isActive)
		{
			this.disc0.isVisible = false;
			this.disc1.isVisible = false;
			return;
		}
		this.disc0.isVisible = true;
		this.disc1.isVisible = true;
		this.disc2.isVisible = true;
		this.Disc0Radius = 0f;
		this.Disc1Radius = 0f;
		this.Disc2Radius = 0f;
		this.Disc0Alpha = 25;
		this.Disc1Alpha = 25;
		this.Disc2Alpha = 25;
		this.StationScale = 1f;
		if (this.disc0.container != this.layer)
		{
			this.layer.AddChild(this.disc0);
		}
		if (this.disc1.container != this.layer)
		{
			this.layer.AddChild(this.disc1);
		}
		if (this.disc2.container != this.layer)
		{
			this.layer.AddChild(this.disc2);
		}
		if (!this.isOffScreen)
		{
			this.tween0 = new GoTweenFlow();
			this.tween0.insert(delay + 0f, new GoTween(this, 0.5f, StationWarning.jumpAnim, null));
			this.tween0.insert(delay + 0.5f, new GoTween(this, 0.1f, StationWarning.land0Anim, null));
			this.tween0.insert(delay + 0.6f, new GoTween(this, 1.4f, StationWarning.pulseAnim, null));
			this.tween0.insert(delay + 0.6f, new GoTween(this, 0.07f, StationWarning.land1Anim, null));
			this.tween0.insert(delay + 0.67f, new GoTween(this, 0.07f, StationWarning.land0Anim, null));
			this.tween0.insert(delay + 0.74f, new GoTween(this, 0.03f, StationWarning.land2Anim, null));
			this.tween0.insert(delay + 0.77f, new GoTween(this, 0.03f, StationWarning.land0Anim, null));
			this.tween0.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnPulseEnd));
			this.tween0.play();
			return;
		}
		this.tween1 = new GoTweenFlow();
		this.tween1.insert(delay + 0.6f, new GoTween(this, 1.4f, this.pulseAnim1, null));
		this.tween1.insert(delay + 0.9f, new GoTween(this, 1.4f, this.pulseAnim2, null));
		this.tween1.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnPulseEnd));
		this.tween1.play();
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x00059019 File Offset: 0x00057219
	private void OnPulseEnd(AbstractGoTween tween)
	{
		this.tween0 = null;
		this.tween1 = null;
		this.pulseCount = 2;
		this.disc0.RemoveFromContainer();
		this.disc1.RemoveFromContainer();
		this.disc2.RemoveFromContainer();
	}

	// Token: 0x04000841 RID: 2113
	private FContainer layer;

	// Token: 0x04000842 RID: 2114
	private bool isActive;

	// Token: 0x04000843 RID: 2115
	private FInstancedGeoSprite disc0;

	// Token: 0x04000844 RID: 2116
	private FInstancedGeoSprite disc1;

	// Token: 0x04000845 RID: 2117
	private FInstancedGeoSprite disc2;

	// Token: 0x04000846 RID: 2118
	private float disc0Radius;

	// Token: 0x04000847 RID: 2119
	private float disc1Radius;

	// Token: 0x04000848 RID: 2120
	private float disc2Radius;

	// Token: 0x04000849 RID: 2121
	private float stationScale = 1f;

	// Token: 0x0400084A RID: 2122
	private GoTweenFlow tween0;

	// Token: 0x0400084B RID: 2123
	private GoTweenFlow tween1;

	// Token: 0x0400084C RID: 2124
	private int pulseCount;

	// Token: 0x0400084D RID: 2125
	private bool isOffScreen;

	// Token: 0x0400084E RID: 2126
	private float distanceScale = 6f;

	// Token: 0x0400084F RID: 2127
	private static GoTweenConfig jumpAnim = new GoTweenConfig().floatProp("StationScale", 1.25f, false).setEaseType(GoEaseType.QuadOut);

	// Token: 0x04000850 RID: 2128
	private static GoTweenConfig land0Anim = new GoTweenConfig().floatProp("StationScale", 1f, false).setEaseType(GoEaseType.Linear);

	// Token: 0x04000851 RID: 2129
	private static GoTweenConfig land1Anim = new GoTweenConfig().floatProp("StationScale", 1.1f, false).setEaseType(GoEaseType.Linear);

	// Token: 0x04000852 RID: 2130
	private static GoTweenConfig land2Anim = new GoTweenConfig().floatProp("StationScale", 1.05f, false).setEaseType(GoEaseType.Linear);

	// Token: 0x04000853 RID: 2131
	private static GoTweenConfig pulseAnim = new GoTweenConfig().floatProp("Disc0Radius", 216f, false).intProp("Disc0Alpha", 0, false).setEaseType(GoEaseType.QuadOut);

	// Token: 0x04000854 RID: 2132
	private GoTweenConfig pulseAnim1;

	// Token: 0x04000855 RID: 2133
	private GoTweenConfig pulseAnim2;
}
