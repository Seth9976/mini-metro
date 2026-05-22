using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x02000336 RID: 822
public class RadialPanel : Element
{
	// Token: 0x170008B7 RID: 2231
	// (get) Token: 0x060022A0 RID: 8864 RVA: 0x000DCE58 File Offset: 0x000DB058
	// (set) Token: 0x060022A1 RID: 8865 RVA: 0x000DCE60 File Offset: 0x000DB060
	public bool IsHiding { get; private set; }

	// Token: 0x170008B8 RID: 2232
	// (get) Token: 0x060022A2 RID: 8866 RVA: 0x000DCE69 File Offset: 0x000DB069
	// (set) Token: 0x060022A3 RID: 8867 RVA: 0x000DCE71 File Offset: 0x000DB071
	public bool IsOpen { get; private set; }

	// Token: 0x170008B9 RID: 2233
	// (get) Token: 0x060022A4 RID: 8868 RVA: 0x000DCE7A File Offset: 0x000DB07A
	// (set) Token: 0x060022A5 RID: 8869 RVA: 0x000DCE82 File Offset: 0x000DB082
	public float Radius { get; private set; }

	// Token: 0x170008BA RID: 2234
	// (get) Token: 0x060022A6 RID: 8870 RVA: 0x000DCE8B File Offset: 0x000DB08B
	// (set) Token: 0x060022A7 RID: 8871 RVA: 0x000DCE94 File Offset: 0x000DB094
	public float BackgroundLength
	{
		get
		{
			return this.backgroundLength;
		}
		set
		{
			float num = value;
			if (num > 6.2831855f)
			{
				num = 6.2831855f;
			}
			else if (num < 0f)
			{
				num = 0f;
			}
			if (Mathf.Abs(num - this.backgroundLength) < 0.0001f)
			{
				return;
			}
			this.backgroundLength = num;
			if (this.backgroundLength <= 0f)
			{
				base.alpha = 0;
			}
			else
			{
				base.alpha = 255;
			}
			this.BuildBackground();
		}
	}

	// Token: 0x170008BB RID: 2235
	// (get) Token: 0x060022A8 RID: 8872 RVA: 0x000DCF04 File Offset: 0x000DB104
	public int Count
	{
		get
		{
			return this.options.Count;
		}
	}

	// Token: 0x170008BC RID: 2236
	public Button this[int index]
	{
		get
		{
			return this.options[index].Button;
		}
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x000DCF24 File Offset: 0x000DB124
	public RadialPanel(float radius = 150f, float contentRadius = 35f, CircadianColor bgColor = null)
	{
		this.backgroundColor = bgColor ?? global::UI.Constants.WHITE;
		this.options = new List<RadialOption>();
		this.Radius = radius;
		this.contentRadius = contentRadius;
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x000DCF58 File Offset: 0x000DB158
	public void Show(float delay = 0f)
	{
		if (this.IsOpen)
		{
			return;
		}
		this.IsOpen = true;
		Go.killAllTweensWithTarget(this);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.RadialMenuIn, null, 0.5f, 1f, null, -1f));
		float num = (float)this.options.Count;
		int num2 = 0;
		while ((float)num2 < num)
		{
			this.options[num2].Show((float)num2 / num * 0.3f + delay);
			num2++;
		}
		this.BackgroundLength = 0f;
		Go.to(this, 0.3f, new GoTweenConfig().floatProp("BackgroundLength", 6.2831855f, false).setDelay(delay));
	}

	// Token: 0x060022AC RID: 8876 RVA: 0x000DD018 File Offset: 0x000DB218
	public void Hide()
	{
		if (!this.IsOpen || this.IsHiding)
		{
			return;
		}
		Go.killAllTweensWithTarget(this);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.RadialMenuOut, null, 0.5f, 1f, null, -1f));
		this.IsHiding = true;
		float num = (float)this.options.Count;
		int num2 = 0;
		while ((float)num2 < num)
		{
			this.options[num2].Hide(0f);
			num2++;
		}
		if (this.background != null)
		{
			Go.to(this.background, 0.35f, new GoTweenConfig().floatProp("scale", 0f, false).setEaseType(GoEaseType.BackIn)).setOnCompleteHandler(delegate(AbstractGoTween c)
			{
				this.background.alpha = 0;
				this.background.RemoveFromContainer();
				this.IsOpen = false;
				this.IsHiding = false;
			});
			return;
		}
		this.IsOpen = false;
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x000DD0F4 File Offset: 0x000DB2F4
	public void AddOption(Button contents, float scale = 50f)
	{
		contents.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		RadialOption radialOption = new RadialOption(contents, scale);
		this.AddChild(radialOption);
		this.options.Add(radialOption);
		this.UpdatePositions();
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x000DD130 File Offset: 0x000DB330
	private void BuildBackground()
	{
		FGeo fgeo = this.CreateCircleGeometry(this.Radius + this.contentRadius, this.Radius - this.contentRadius, this.BackgroundLength, 1.8849558f);
		if (this.background != null)
		{
			this.background.RemoveFromContainer();
		}
		this.background = new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
		this.background.color = this.backgroundColor;
		this.AddChild(this.background);
	}

	// Token: 0x060022AF RID: 8879 RVA: 0x000DD1C0 File Offset: 0x000DB3C0
	private FGeo CreateCircleGeometry(float outerRadius, float innerRadius, float length, float startDegree = 1.8849558f)
	{
		List<Vector2> list = FPath.GenerateArc(Vector2.zero, outerRadius, startDegree, -length, false, 2f);
		List<Vector2> list2 = FPath.GenerateArc(Vector2.zero, innerRadius, startDegree, -length, false, 2f);
		FPath fpath = new FPath(false);
		fpath.AddPoints(list2);
		fpath.AddPoints(list);
		FGeo fgeo = fpath.Fill(FFillType.HalfColumn, null, false);
		list2.Reverse();
		fpath = new FPath(true);
		fpath.AddPoints(list);
		if (length >= 6.2831855f)
		{
			fgeo.AddAlphaFringe(fpath, false);
			fpath = new FPath(true);
		}
		fpath.AddPoints(list2);
		fgeo.AddAlphaFringe(fpath, false);
		return fgeo;
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x000DD25C File Offset: 0x000DB45C
	private void UpdatePositions()
	{
		int count = this.options.Count;
		for (int i = 0; i < count; i++)
		{
			float num = (float)i / (float)count;
			this.options[i].Position = new Vector2(0f - Mathf.Cos(1.5707964f + num * 3.1415927f * 2f) * this.Radius, Mathf.Sin(1.5707964f + num * 3.1415927f * 2f) * this.Radius);
		}
	}

	// Token: 0x040017A6 RID: 6054
	private const float TWEEN_IN_DURATION = 0.3f;

	// Token: 0x040017A7 RID: 6055
	private CircadianColor backgroundColor;

	// Token: 0x040017A8 RID: 6056
	private List<RadialOption> options;

	// Token: 0x040017A9 RID: 6057
	private FGeoSprite background;

	// Token: 0x040017AD RID: 6061
	private float contentRadius;

	// Token: 0x040017AE RID: 6062
	private float backgroundLength;
}
