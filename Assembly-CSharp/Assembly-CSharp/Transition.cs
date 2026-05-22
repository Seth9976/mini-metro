using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200032C RID: 812
public class Transition
{
	// Token: 0x17000894 RID: 2196
	// (get) Token: 0x0600222B RID: 8747 RVA: 0x000DA80B File Offset: 0x000D8A0B
	// (set) Token: 0x0600222C RID: 8748 RVA: 0x000DA813 File Offset: 0x000D8A13
	public float RotationStart { get; set; }

	// Token: 0x17000895 RID: 2197
	// (get) Token: 0x0600222D RID: 8749 RVA: 0x000DA81C File Offset: 0x000D8A1C
	// (set) Token: 0x0600222E RID: 8750 RVA: 0x000DA824 File Offset: 0x000D8A24
	public float RotationEnd { get; set; }

	// Token: 0x17000896 RID: 2198
	// (get) Token: 0x0600222F RID: 8751 RVA: 0x000DA82D File Offset: 0x000D8A2D
	// (set) Token: 0x06002230 RID: 8752 RVA: 0x000DA835 File Offset: 0x000D8A35
	public float ScaleStart { get; set; }

	// Token: 0x17000897 RID: 2199
	// (get) Token: 0x06002231 RID: 8753 RVA: 0x000DA83E File Offset: 0x000D8A3E
	// (set) Token: 0x06002232 RID: 8754 RVA: 0x000DA846 File Offset: 0x000D8A46
	public float ScaleEnd { get; set; }

	// Token: 0x17000898 RID: 2200
	// (get) Token: 0x06002233 RID: 8755 RVA: 0x000DA84F File Offset: 0x000D8A4F
	// (set) Token: 0x06002234 RID: 8756 RVA: 0x000DA857 File Offset: 0x000D8A57
	public bool SyncScale { get; set; }

	// Token: 0x06002235 RID: 8757 RVA: 0x000DA860 File Offset: 0x000D8A60
	public Transition(FPath curve, bool reverse, Vector2 start, Vector2 end, float fadeOffset = 0f, float fadeDuration = 0f, float duration = -1f, float rotationDurationScale = 0.66f, bool quarticScale = false)
	{
		Spline spline = new Spline(Spline.Type.Casteljau, false);
		global::Metro.Debug.Assert(curve.count >= 4);
		for (int i = 0; i < curve.count; i++)
		{
			spline.AddControlPoint(curve.GetPoint((!reverse) ? i : (curve.count - 1 - i)));
		}
		Vector2 vector = start - spline.GetControlPoint(0);
		spline.SetControlPoint(0, start);
		spline.SetControlPoint(1, spline.GetControlPoint(1) + vector);
		vector = end - spline.GetControlPoint(spline.ControlPointCount - 1);
		spline.SetControlPoint(spline.ControlPointCount - 1, end);
		spline.SetControlPoint(spline.ControlPointCount - 2, spline.GetControlPoint(spline.ControlPointCount - 2) + vector);
		Vector2 vector2 = Vector2.zero;
		for (int j = 0; j < Transition.CurveResolution; j++)
		{
			float num = (float)j / (float)(Transition.CurveResolution - 1);
			Vector2 pointAt = spline.GetPointAt(num);
			if (j > 0)
			{
				LineSegment lineSegment = new LineSegment(vector2, pointAt);
				this.curve.Add(lineSegment);
				this.curveLength += lineSegment.Length;
			}
			vector2 = pointAt;
		}
		this.position = start;
		this.RotationStart = 0f;
		this.RotationEnd = 0f;
		this.rotation = this.RotationStart;
		this.ScaleStart = 1f;
		this.ScaleEnd = 1f;
		this.scale = this.ScaleStart;
		this.fadeDuration = fadeDuration;
		if (this.fadeDuration > 0f)
		{
			this.fadeOffset = fadeOffset;
			this.fade = (reverse ? 1f : 0f);
		}
		else
		{
			this.fade = 1f;
		}
		this.delay = 0.25f;
		this.duration = ((duration > 0f) ? duration : Mathf.Min(Transition.MaxDurationTime, this.curveLength / 900f));
		this.rotationDuration = this.duration * rotationDurationScale;
		this.scaleDuration = this.duration * 0.66f;
		this.time = 0f;
		this.reverse = reverse;
		this.quarticScale = quarticScale;
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x000DAA94 File Offset: 0x000D8C94
	public void Update(TimeInterval time)
	{
		if (this.delay > 0f)
		{
			this.delay -= time.UnsyncedDelta;
			if (this.delay >= 0f)
			{
				this.rotation = this.RotationStart;
				this.scale = this.ScaleStart;
				return;
			}
			this.time = -this.delay;
			this.delay = 0f;
		}
		else
		{
			this.time += time.UnsyncedDelta;
		}
		if (this.time >= this.duration)
		{
			this.position = this.curve[this.curve.Count - 1].End;
			this.rotation = this.RotationEnd;
			this.scale = this.ScaleEnd;
			return;
		}
		float num = this.time / this.duration;
		num = Mathf.Sin(num * 3.1415927f * 0.5f);
		num = Mathf.Pow(num, 1.2f);
		float num2 = GoEaseSinusoidal.EaseInOut(num, 0f, 1f, 1f);
		float num3 = this.curveLength * num2;
		for (int i = 0; i < this.curve.Count; i++)
		{
			if (num3 <= this.curve[i].Length)
			{
				this.position = this.curve[i].GetPosition(num3);
				break;
			}
			num3 -= this.curve[i].Length;
		}
		float num4 = num;
		if (num4 >= 1f)
		{
			this.rotation = this.RotationEnd;
		}
		else
		{
			num4 = GoEaseSinusoidal.EaseInOut(num4, 0f, 1f, 1f);
			this.rotation = this.RotationStart + (this.RotationEnd - this.RotationStart) * num4;
		}
		float num5 = (this.SyncScale ? num : ((this.time - (this.duration - this.scaleDuration) * 0.25f) / this.scaleDuration));
		if (num5 <= 0f)
		{
			this.scale = this.ScaleStart;
		}
		else if (num5 >= 1f)
		{
			this.scale = this.ScaleEnd;
		}
		else
		{
			if (this.quarticScale)
			{
				num5 = GoEaseQuartic.EaseIn(num5, 0f, 1f, 1f);
			}
			else
			{
				num5 = GoEaseSinusoidal.EaseInOut(num5, 0f, 1f, 1f);
			}
			this.scale = this.ScaleStart + (this.ScaleEnd - this.ScaleStart) * num5;
		}
		if (this.fadeDuration > 0f)
		{
			float num6 = (this.time / this.duration - this.fadeOffset) / this.fadeDuration;
			num6 = Math.Min(1f, Math.Max(0f, num6));
			this.fade = GoEaseSinusoidal.EaseIn(num6, 0f, 1f, 1f);
			if (this.reverse)
			{
				this.fade = 1f - this.fade;
			}
		}
	}

	// Token: 0x06002237 RID: 8759 RVA: 0x000DAD90 File Offset: 0x000D8F90
	public void Skip()
	{
		this.delay = 0f;
		this.time = this.duration;
		this.position = this.curve[this.curve.Count - 1].End;
		this.rotation = this.RotationEnd;
		this.scale = this.ScaleEnd;
	}

	// Token: 0x17000899 RID: 2201
	// (get) Token: 0x06002238 RID: 8760 RVA: 0x000DADF2 File Offset: 0x000D8FF2
	// (set) Token: 0x06002239 RID: 8761 RVA: 0x000DADFA File Offset: 0x000D8FFA
	public float Delay
	{
		get
		{
			return this.delay;
		}
		set
		{
			this.delay = value;
		}
	}

	// Token: 0x1700089A RID: 2202
	// (get) Token: 0x0600223A RID: 8762 RVA: 0x000DAE03 File Offset: 0x000D9003
	// (set) Token: 0x0600223B RID: 8763 RVA: 0x000DAE0B File Offset: 0x000D900B
	public float Duration
	{
		get
		{
			return this.duration;
		}
		set
		{
			this.duration = value;
		}
	}

	// Token: 0x1700089B RID: 2203
	// (get) Token: 0x0600223C RID: 8764 RVA: 0x000DAE14 File Offset: 0x000D9014
	// (set) Token: 0x0600223D RID: 8765 RVA: 0x000DAE1C File Offset: 0x000D901C
	public float ScaleDuration
	{
		get
		{
			return this.scaleDuration;
		}
		set
		{
			this.scaleDuration = value;
		}
	}

	// Token: 0x1700089C RID: 2204
	// (get) Token: 0x0600223E RID: 8766 RVA: 0x000DAE25 File Offset: 0x000D9025
	// (set) Token: 0x0600223F RID: 8767 RVA: 0x000DAE2D File Offset: 0x000D902D
	public float RotationDuration
	{
		get
		{
			return this.rotationDuration;
		}
		set
		{
			this.rotationDuration = value;
		}
	}

	// Token: 0x1700089D RID: 2205
	// (get) Token: 0x06002240 RID: 8768 RVA: 0x000DAE36 File Offset: 0x000D9036
	public Vector2 Position
	{
		get
		{
			return this.position;
		}
	}

	// Token: 0x1700089E RID: 2206
	// (get) Token: 0x06002241 RID: 8769 RVA: 0x000DAE3E File Offset: 0x000D903E
	public float Rotation
	{
		get
		{
			return this.rotation;
		}
	}

	// Token: 0x1700089F RID: 2207
	// (get) Token: 0x06002242 RID: 8770 RVA: 0x000DAE46 File Offset: 0x000D9046
	public float Scale
	{
		get
		{
			return this.scale;
		}
	}

	// Token: 0x170008A0 RID: 2208
	// (get) Token: 0x06002243 RID: 8771 RVA: 0x000DAE4E File Offset: 0x000D904E
	public float Fade
	{
		get
		{
			return this.fade;
		}
	}

	// Token: 0x170008A1 RID: 2209
	// (get) Token: 0x06002244 RID: 8772 RVA: 0x000DAE56 File Offset: 0x000D9056
	public bool IsComplete
	{
		get
		{
			return this.time >= this.duration;
		}
	}

	// Token: 0x04001728 RID: 5928
	private List<LineSegment> curve = new List<LineSegment>();

	// Token: 0x04001729 RID: 5929
	private float curveLength;

	// Token: 0x0400172A RID: 5930
	private static float MaxDurationTime = 2.6f;

	// Token: 0x0400172B RID: 5931
	private static int CurveResolution = 128;

	// Token: 0x04001731 RID: 5937
	private Vector2 position;

	// Token: 0x04001732 RID: 5938
	private float rotation;

	// Token: 0x04001733 RID: 5939
	private float scale;

	// Token: 0x04001734 RID: 5940
	private float fade;

	// Token: 0x04001735 RID: 5941
	private float delay;

	// Token: 0x04001736 RID: 5942
	private float duration;

	// Token: 0x04001737 RID: 5943
	private float rotationDuration;

	// Token: 0x04001738 RID: 5944
	private float scaleDuration;

	// Token: 0x04001739 RID: 5945
	private float fadeDuration;

	// Token: 0x0400173A RID: 5946
	private float fadeOffset;

	// Token: 0x0400173B RID: 5947
	private float time;

	// Token: 0x0400173C RID: 5948
	private bool reverse;

	// Token: 0x0400173D RID: 5949
	private bool quarticScale;
}
