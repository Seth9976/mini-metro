using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x0200032D RID: 813
public class AnchoredArrow : FContainer
{
	// Token: 0x170008A2 RID: 2210
	// (get) Token: 0x06002246 RID: 8774 RVA: 0x000DAE7F File Offset: 0x000D907F
	// (set) Token: 0x06002247 RID: 8775 RVA: 0x000DAE87 File Offset: 0x000D9087
	public float LineLengthPercentage
	{
		get
		{
			return this.lineLengthPercentage;
		}
		set
		{
			if (Mathf.Abs(this.lineLengthPercentage - value) < 0.05f)
			{
				return;
			}
			this.lineLengthPercentage = value;
			this.BuildArrowGeometry();
		}
	}

	// Token: 0x170008A3 RID: 2211
	// (get) Token: 0x06002248 RID: 8776 RVA: 0x000DAEAB File Offset: 0x000D90AB
	// (set) Token: 0x06002249 RID: 8777 RVA: 0x000DAEB3 File Offset: 0x000D90B3
	public float CircleLengthPercentage
	{
		get
		{
			return this.circleLengthPercentage;
		}
		set
		{
			if (Mathf.Abs(this.circleLengthPercentage - value) < 0.05f)
			{
				return;
			}
			this.circleLengthPercentage = value;
			this.BuildArrowGeometry();
		}
	}

	// Token: 0x170008A4 RID: 2212
	// (get) Token: 0x0600224A RID: 8778 RVA: 0x000DAED7 File Offset: 0x000D90D7
	// (set) Token: 0x0600224B RID: 8779 RVA: 0x000DAEDF File Offset: 0x000D90DF
	public float ArrowheadLengthPercentage
	{
		get
		{
			return this.arrowheadLengthPercentage;
		}
		set
		{
			if (Mathf.Abs(this.arrowheadLengthPercentage - value) < 0.05f)
			{
				return;
			}
			this.arrowheadLengthPercentage = value;
			this.BuildArrowGeometry();
		}
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x000DAF04 File Offset: 0x000D9104
	public AnchoredArrow(Theme theme, int layer)
	{
		this.layer = layer;
		this.theme = theme;
		this.HandleThemeChanged(theme);
		base.SetPosition(Vector2.zero);
	}

	// Token: 0x0600224D RID: 8781 RVA: 0x0004C405 File Offset: 0x0004A605
	public void Release()
	{
		base.RemoveFromContainer();
	}

	// Token: 0x0600224E RID: 8782 RVA: 0x000DAFFD File Offset: 0x000D91FD
	public void Enable()
	{
		this.enabled = true;
	}

	// Token: 0x0600224F RID: 8783 RVA: 0x000DB008 File Offset: 0x000D9208
	public void Show(Vector2 start, Vector2 end)
	{
		if (!this.enabled)
		{
			return;
		}
		this.start = start;
		this.end = end;
		base.alpha = 255;
		this.LineLengthPercentage = 0f;
		this.CircleLengthPercentage = 0f;
		this.ArrowheadLengthPercentage = 0f;
		GoTweenConfig goTweenConfig = this.CircleLengthGoTweenConfig(1f);
		GoTween goTween = new GoTween(this, 0.325f, goTweenConfig, null);
		GoTweenConfig goTweenConfig2 = this.LineLengthGoTweenConfig(0.85f);
		goTweenConfig2.setDelay(0.325f);
		GoTween goTween2 = new GoTween(this, 0.325f, goTweenConfig2, null);
		GoTweenConfig goTweenConfig3 = this.ArrowheadLengthGoTweenConfig(1f);
		goTweenConfig3.setDelay(0.65f);
		AbstractGoTween abstractGoTween = new GoTween(this, 0.325f, goTweenConfig3, null);
		Go.addTween(goTween);
		Go.addTween(goTween2);
		Go.addTween(abstractGoTween);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.AnchoredArrow, null, 0.5f, 1f, null, 1.3f));
	}

	// Token: 0x06002250 RID: 8784 RVA: 0x000DB104 File Offset: 0x000D9304
	public void Hide(float duration = 0.45f, bool disable = false)
	{
		if (disable)
		{
			this.enabled = false;
		}
		Go.killAllTweensWithTarget(this);
		if (duration <= 0f)
		{
			base.alpha = 0;
			return;
		}
		Go.addTween(new GoTween(this, duration, new GoTweenConfig().intProp("alpha", 0, false), null));
	}

	// Token: 0x06002251 RID: 8785 RVA: 0x000DB144 File Offset: 0x000D9344
	public void HandleThemeChanged(Theme theme)
	{
		this.theme = theme;
		bool flag = ((theme == null) ? Profile.Instance.IsNightModeOn : theme.IsDark);
		if (this.arrowGeo != null)
		{
			this.arrowGeo.color = (flag ? global::UI.Constants.GREEN_ARROW : global::UI.Constants.GREEN_ARROW);
		}
	}

	// Token: 0x06002252 RID: 8786 RVA: 0x000DB198 File Offset: 0x000D9398
	private void BuildArrowGeometry()
	{
		FGeo fgeo = this.CreateArrowGeometry(this.start, this.end, 2.5f, 2f, 20, 0.5f, this.lineLengthPercentage, this.circleLengthPercentage, this.arrowheadLengthPercentage);
		if (this.arrowGeo != null)
		{
			this.arrowGeo.RemoveFromContainer();
		}
		this.arrowGeo = new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, this.layer, null, -1, null);
		this.HandleThemeChanged(this.theme);
		this.AddChild(this.arrowGeo);
	}

	// Token: 0x06002253 RID: 8787 RVA: 0x000DB22C File Offset: 0x000D942C
	private FGeo CreateArrowGeometry(Vector2 start, Vector2 end, float width, float circleRadius, int resolution, float bendRatio, float lineStopDistance, float circleStopDistance, float arrowheadStopDistance)
	{
		Vector2 vector = end - start;
		Vector2 vector2 = Geometry.Bisector(vector.normalized);
		Vector2 vector3 = vector * 0.5f + start;
		Spline spline = new Spline(Spline.Type.Casteljau, false);
		spline.AddControlPoint(start);
		spline.AddControlPoint(vector3 + vector2 * vector.magnitude * bendRatio);
		spline.AddControlPoint(end);
		spline.SetControlPoint(0, spline.GetPointAt(0.05f));
		FGeo fgeo = this.CreateGeoForSpline(spline, width, resolution, lineStopDistance);
		Vector2 pointAt = spline.GetPointAt(lineStopDistance);
		Vector2 pointAt2 = spline.GetPointAt(Mathf.Max(lineStopDistance - 0.01f, 0f));
		Vector2 normalized = (pointAt - pointAt2).normalized;
		Vector2 vector4 = pointAt + normalized;
		Vector2 vector5 = Geometry.Bisector(normalized);
		float num = width * 2f;
		Vector2 vector6 = vector4 - normalized * num - vector5 * (num * 2f);
		Vector2 vector7 = vector4 + normalized * num;
		Vector2 vector8 = vector4 - normalized * (num * 1.2f) + vector5 * (num * 2.4f);
		spline = new Spline(Spline.Type.CatmullRom, false);
		spline.AddControlPoint(Geometry.Bisector((vector6 - vector7).normalized) * num + vector6);
		spline.AddControlPoint(vector7 + normalized * (num * 2f));
		spline.AddControlPoint(Geometry.Bisector(-(vector8 - vector7).normalized) * num + vector8);
		fgeo.AddGeo(this.CreateGeoForSpline(spline, width, 10, arrowheadStopDistance));
		spline = new Spline(Spline.Type.CatmullRom, false);
		foreach (Vector2 vector9 in this.CIRCLE_SPLINE)
		{
			spline.AddControlPoint(vector9 * circleRadius + start);
		}
		fgeo.AddGeo(this.CreateGeoForSpline(spline, width / 2f, resolution, circleStopDistance));
		return fgeo;
	}

	// Token: 0x06002254 RID: 8788 RVA: 0x000DB470 File Offset: 0x000D9670
	private FGeo CreateGeoForSpline(Spline spline, float width, int resolution, float stopDistance)
	{
		if (stopDistance <= 0f)
		{
			FPath fpath = new FPath(false);
			fpath.AddCircle(Vector2.zero, 0f, 0.5f);
			return fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
		}
		List<Vector2> list = new List<Vector2>(resolution);
		List<Vector2> list2 = new List<Vector2>(resolution);
		float num = 1f / (float)resolution;
		Vector2 vector = spline.GetPointAt(1f);
		for (int i = 0; i < resolution; i++)
		{
			bool flag = i == resolution - 1;
			float num2 = num * (float)i;
			if (num2 >= stopDistance)
			{
				if (num2 - stopDistance >= num && num2 != 0f)
				{
					break;
				}
				num2 = stopDistance;
				flag = true;
			}
			vector = spline.GetPointAt(num2);
			Vector2 vector2 = Geometry.Bisector((spline.GetPointAt(num2 + num) - vector).normalized);
			float num3 = (flag ? (width * 0.5f) : width);
			list.Add(vector + vector2 * num3);
			list2.Add(vector - vector2 * num3);
		}
		FPath fpath2 = new FPath(false);
		fpath2.AddPoints(list);
		fpath2.AddPoints(list2);
		FPath fpath3 = new FPath(true);
		list.Reverse();
		fpath3.AddPoints(list);
		fpath3.AddPoints(list2);
		FGeo fgeo = fpath2.Fill(FFillType.HalfColumn, null, false);
		fgeo.AddAlphaFringe(fpath3, false);
		return fgeo;
	}

	// Token: 0x06002255 RID: 8789 RVA: 0x000DB5CC File Offset: 0x000D97CC
	private GoTweenConfig CircleLengthGoTweenConfig(float value)
	{
		Go.killAllTweensWithTarget(this);
		GoEaseType goEaseType = GoEaseType.SineInOut;
		GoTweenConfig goTweenConfig = new GoTweenConfig();
		goTweenConfig.floatProp("CircleLengthPercentage", value, false);
		goTweenConfig.setEaseType(goEaseType);
		return goTweenConfig;
	}

	// Token: 0x06002256 RID: 8790 RVA: 0x000DB5FC File Offset: 0x000D97FC
	private GoTweenConfig ArrowheadLengthGoTweenConfig(float value)
	{
		Go.killAllTweensWithTarget(this);
		GoEaseType goEaseType = GoEaseType.SineInOut;
		GoTweenConfig goTweenConfig = new GoTweenConfig();
		goTweenConfig.floatProp("ArrowheadLengthPercentage", value, false);
		goTweenConfig.setEaseType(goEaseType);
		return goTweenConfig;
	}

	// Token: 0x06002257 RID: 8791 RVA: 0x000DB62C File Offset: 0x000D982C
	private GoTweenConfig LineLengthGoTweenConfig(float value)
	{
		Go.killAllTweensWithTarget(this);
		GoEaseType goEaseType = GoEaseType.SineInOut;
		GoTweenConfig goTweenConfig = new GoTweenConfig();
		goTweenConfig.floatProp("LineLengthPercentage", value, false);
		goTweenConfig.setEaseType(goEaseType);
		return goTweenConfig;
	}

	// Token: 0x0400173E RID: 5950
	private const float DEFAULT_WIDTH = 2.5f;

	// Token: 0x0400173F RID: 5951
	private const float DEFAULT_CIRCLE_RADIUS = 2f;

	// Token: 0x04001740 RID: 5952
	private const int DEFAULT_RESOLUTION = 20;

	// Token: 0x04001741 RID: 5953
	private const float DEFAULT_BEND_RATIO = 0.5f;

	// Token: 0x04001742 RID: 5954
	private const float LINE_START_PERCENTAGE = 0.05f;

	// Token: 0x04001743 RID: 5955
	private const float LINE_END_PERCENTAGE = 0.85f;

	// Token: 0x04001744 RID: 5956
	private const float PERCENTAGE_CHANGE_TOLERANCE = 0.05f;

	// Token: 0x04001745 RID: 5957
	private bool enabled = true;

	// Token: 0x04001746 RID: 5958
	private List<Vector2> CIRCLE_SPLINE = new List<Vector2>
	{
		new Vector2(4.5f, 6.38f),
		new Vector2(-2.5f, 8f),
		new Vector2(-7.5f, 0.8f),
		new Vector2(-1.2f, -8.08f),
		new Vector2(6.2f, -6.82f),
		new Vector2(6.97f, 0.7f),
		new Vector2(5.5f, 2.57f)
	};

	// Token: 0x04001747 RID: 5959
	private FGeoSprite arrowGeo;

	// Token: 0x04001748 RID: 5960
	private Vector2 start;

	// Token: 0x04001749 RID: 5961
	private Vector2 end;

	// Token: 0x0400174A RID: 5962
	private Theme theme;

	// Token: 0x0400174B RID: 5963
	private int layer;

	// Token: 0x0400174C RID: 5964
	private float lineLengthPercentage = 1f;

	// Token: 0x0400174D RID: 5965
	private float circleLengthPercentage = 1f;

	// Token: 0x0400174E RID: 5966
	private float arrowheadLengthPercentage = 1f;
}
