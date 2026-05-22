using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013F RID: 319
public class Tween
{
	// Token: 0x06000D7A RID: 3450 RVA: 0x0004FF3D File Offset: 0x0004E13D
	public Tween()
	{
		this.keyframes = new List<TweenKeyframe>();
		this.keyframeTimes = new List<float>();
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x0004FF5B File Offset: 0x0004E15B
	public void AddKeyframe(float time, TweenKeyframe keyframe)
	{
		this.keyframes.Add(keyframe);
		this.keyframeTimes.Add(time + this.Duration);
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x0004FF7C File Offset: 0x0004E17C
	public float TweenFNode(float time, FNode node, Vector2 position)
	{
		if (this.keyframes.Count == 0)
		{
			return 1f;
		}
		TweenKeyframe tweenKeyframe = this.keyframes[this.keyframes.Count - 1];
		TweenKeyframe tweenKeyframe2 = null;
		float num = 0f;
		int i = 0;
		while (i < this.keyframeTimes.Count)
		{
			if (this.keyframeTimes[i] >= time)
			{
				if (i == 0)
				{
					tweenKeyframe = this.keyframes[0];
					break;
				}
				tweenKeyframe = this.keyframes[i - 1];
				tweenKeyframe2 = this.keyframes[i];
				num = (this.keyframeTimes[i] - time) / (this.keyframeTimes[i] - this.keyframeTimes[i - 1]);
				break;
			}
			else
			{
				i++;
			}
		}
		if (tweenKeyframe2 == null)
		{
			node.SetPosition(position + tweenKeyframe.position);
			node.rotation = tweenKeyframe.rotation;
			return tweenKeyframe.scale;
		}
		node.SetPosition(position + (tweenKeyframe.position * num + tweenKeyframe2.position * (1f - num)));
		node.rotation = tweenKeyframe.rotation * num + tweenKeyframe2.rotation * (1f - num);
		return tweenKeyframe.scale * num + tweenKeyframe2.scale * (1f - num);
	}

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x06000D7D RID: 3453 RVA: 0x000500C8 File Offset: 0x0004E2C8
	public float Duration
	{
		get
		{
			if (this.keyframeTimes.Count == 0)
			{
				return 0f;
			}
			return this.keyframeTimes[this.keyframeTimes.Count - 1];
		}
	}

	// Token: 0x04000732 RID: 1842
	private List<TweenKeyframe> keyframes;

	// Token: 0x04000733 RID: 1843
	private List<float> keyframeTimes;
}
