using System;
using UI;
using UnityEngine;

// Token: 0x02000335 RID: 821
public class RadialOption : FContainer
{
	// Token: 0x170008B5 RID: 2229
	// (get) Token: 0x06002299 RID: 8857 RVA: 0x000DCC91 File Offset: 0x000DAE91
	public Button Button
	{
		get
		{
			return this.contents;
		}
	}

	// Token: 0x170008B6 RID: 2230
	// (get) Token: 0x0600229A RID: 8858 RVA: 0x000DCC99 File Offset: 0x000DAE99
	// (set) Token: 0x0600229B RID: 8859 RVA: 0x000DCCA1 File Offset: 0x000DAEA1
	public Vector2 Position
	{
		get
		{
			return this.assignedPosition;
		}
		set
		{
			this.assignedPosition = value;
			base.x = value.x;
			base.y = value.y;
		}
	}

	// Token: 0x0600229C RID: 8860 RVA: 0x000DCCC2 File Offset: 0x000DAEC2
	public RadialOption(Button contents, float scale)
	{
		this.contents = contents;
		this.AddChild(contents);
		base.alpha = 0;
		this.desiredScale = scale;
		this.contents.IsLocked = true;
	}

	// Token: 0x0600229D RID: 8861 RVA: 0x000DCCF4 File Offset: 0x000DAEF4
	public void Show(float delay = 0f)
	{
		if (!this.contents.IsLocked)
		{
			return;
		}
		base.x = this.assignedPosition.x;
		base.y = this.assignedPosition.y;
		Go.killAllTweensWithTarget(this);
		base.alpha = 255;
		base.scale = 0f;
		Go.to(this, 0.7f, new GoTweenConfig().floatProp("scale", this.desiredScale, false).setEaseType(GoEaseType.ElasticOut).setDelay(delay));
		this.contents.IsLocked = false;
	}

	// Token: 0x0600229E RID: 8862 RVA: 0x000DCD88 File Offset: 0x000DAF88
	public void Hide(float delay = 0f)
	{
		if (this.contents.IsLocked)
		{
			return;
		}
		Go.killAllTweensWithTarget(this);
		this.contents.IsLocked = true;
		Go.to(this, 0.35f, new GoTweenConfig().floatProp("scale", 0f, false).setEaseType(GoEaseType.BackIn).setDelay(delay)).setOnCompleteHandler(delegate(AbstractGoTween c)
		{
			base.alpha = 0;
		});
		Go.to(this, 0.35f, new GoTweenConfig().floatProp("x", 0f, false).setEaseType(GoEaseType.BackIn).setDelay(delay));
		Go.to(this, 0.35f, new GoTweenConfig().floatProp("y", 0f, false).setEaseType(GoEaseType.BackIn).setDelay(delay));
	}

	// Token: 0x040017A0 RID: 6048
	private const float OPTION_TWEEN_IN_DURATION = 0.7f;

	// Token: 0x040017A1 RID: 6049
	public const float OPTION_TWEEN_OUT_DURATION = 0.35f;

	// Token: 0x040017A2 RID: 6050
	public const float OPTION_DEFAULT_SCALE = 50f;

	// Token: 0x040017A3 RID: 6051
	private float desiredScale;

	// Token: 0x040017A4 RID: 6052
	private Button contents;

	// Token: 0x040017A5 RID: 6053
	private Vector2 assignedPosition;
}
