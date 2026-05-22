using System;
using UnityEngine;

// Token: 0x02000128 RID: 296
public class Terminator : Link, ITouchable
{
	// Token: 0x06000C71 RID: 3185 RVA: 0x0004A15C File Offset: 0x0004835C
	public Terminator(Line line, int id, float lengthScale = 1f)
		: base(line, line.Type, LinkState.ACTIVE, id, Terminator.GetPartitionId(line))
	{
		this.lengthScale = lengthScale;
		this.handle = new LinkSprite(line.City.CityLayer.TerminatorLayer, base.Line.Theme, Terminator.GetPartitionId(line), line.City.IsPreview ? line.City.Definition.Order : (-1), line.City.Layer);
		this.handle.Color = base.Color;
		line.City.CityLayer.TerminatorLayer.AddChild(this.handle);
		if (this.TerminatorVisible)
		{
			if (base.Line.IsAnimated)
			{
				this.sprite.ScaleIn(0.65f);
				this.handle.ScaleIn(0.65f);
				return;
			}
		}
		else
		{
			this.sprite.isVisible = false;
			this.handle.isVisible = false;
		}
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x0004A26D File Offset: 0x0004846D
	public override void Remove(bool tween = true)
	{
		base.Line.RemoveTerminator(this, tween);
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x0004A27C File Offset: 0x0004847C
	public override void Release(bool tween = true)
	{
		base.Release(tween);
		this.handle.Remove(tween);
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x0004A294 File Offset: 0x00048494
	public void Refresh()
	{
		if (this.TerminatorVisible)
		{
			this.sprite.isVisible = true;
			this.handle.isVisible = true;
			if (base.Line.IsAnimated)
			{
				this.sprite.ScaleIn(0.65f);
				this.handle.ScaleIn(0.65f);
				return;
			}
		}
		else
		{
			this.sprite.isVisible = false;
			this.handle.isVisible = false;
		}
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x0004A308 File Offset: 0x00048508
	public float DistanceToPoint(Vector2 globalPoint)
	{
		float num = -1f;
		for (int i = 0; i < 2; i++)
		{
			if (!this.collisionLines[i].IsNull)
			{
				float distance = Geometry.GetDistance(this.collisionLines[i], globalPoint);
				if (num == -1f || distance < num)
				{
					num = distance;
				}
			}
		}
		num -= Line.LineWidth * 0.5f;
		return Mathf.Max(num, 0f);
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x0004A376 File Offset: 0x00048576
	public override bool Configure()
	{
		return this.suppressConfiguration || LinkBuilder.Instance.ConfigureTerminator(this);
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0004A390 File Offset: 0x00048590
	public override void UpdateColor(float duration = 0.45f)
	{
		base.UpdateColor(duration);
		if (this.colorTween != null)
		{
			Go.removeTween(this.colorTween);
			this.colorTween = null;
		}
		if (duration > 0f)
		{
			this.colorTween = this.handle.TweenToColor(base.Color, duration);
			return;
		}
		this.handle.Color = base.Color;
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x0004A3F1 File Offset: 0x000485F1
	public override void HandleStopConnectionChanged(LinkStop stop)
	{
		LinkBuilder.Instance.ConfigureTerminator(this);
		base.HandleStopConnectionChanged(stop);
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x0004A408 File Offset: 0x00048608
	public void HandleTouchBegan(Game game, Vector2 position)
	{
		if (this.TerminatorVisible)
		{
			if (!game.IsEditModeActive)
			{
				game.LineBuilder.HandleTerminatorTouchBegan(this, base.Line.City.CityLayer.GlobalToLocal(position));
				return;
			}
			game.StationEditor.HandleLinkTouchBegan(this);
		}
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchMoved(Game game, Vector2 position)
	{
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchEnded(Game game, Vector2 position)
	{
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchOver(Game game, Vector2 position)
	{
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleTouchOut(Game game, Vector2 position)
	{
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleSingleTap(Game game)
	{
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleDoubleTap(Game game)
	{
	}

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0004A454 File Offset: 0x00048654
	public bool OnlyTouchOnMove
	{
		get
		{
			return !base.Line.City.Game.IsEditModeActive;
		}
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x0004A46E File Offset: 0x0004866E
	public override void OnMessageShow()
	{
		base.OnMessageShow();
		this.handle.PartitionId = Main.Instance.Scene.TipTargetPartitionId;
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0004A490 File Offset: 0x00048690
	public override void OnMessageHide()
	{
		base.OnMessageHide();
		this.handle.PartitionId = Terminator.GetPartitionId(base.Line);
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x0004A4AE File Offset: 0x000486AE
	public override string ToString()
	{
		return string.Format("[Terminator: Line={0}]", base.Line.Index);
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0004A4CC File Offset: 0x000486CC
	public LinkStop AnchoredStop
	{
		get
		{
			for (int i = 0; i < 2; i++)
			{
				LinkStop stop = base.GetStop(i);
				if (stop.Station != null && stop.ConnectedStop != null)
				{
					return stop;
				}
			}
			return null;
		}
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0004A500 File Offset: 0x00048700
	public FNode Handle
	{
		get
		{
			return this.handle;
		}
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0004A508 File Offset: 0x00048708
	public Vector2 HandleCentre
	{
		get
		{
			if (!this.collisionLines[1].IsNull)
			{
				return this.collisionLines[1].GetPosition(0.5f * this.collisionLines[1].Length);
			}
			if (this.AnchoredStop != null)
			{
				return this.AnchoredStop.Position;
			}
			return Vector2.zero;
		}
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x0004A56C File Offset: 0x0004876C
	protected override void GenerateTracks()
	{
		LinkStop anchoredStop = this.AnchoredStop;
		if (anchoredStop == null || anchoredStop.ConnectedStop == null)
		{
			return;
		}
		Vector2 vector = Direction.ToVector(anchoredStop.Direction);
		this.suppressConfiguration = true;
		anchoredStop.OtherStop.Position = anchoredStop.PlatformPosition + vector * (54f * this.lengthScale - (float)anchoredStop.Platform * Line.LineWidth);
		this.suppressConfiguration = false;
		base.GenerateTracks();
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x0004A5E4 File Offset: 0x000487E4
	protected override void GenerateGeo(bool tunnel)
	{
		base.GenerateGeo(false);
		LinkStop anchoredStop = this.AnchoredStop;
		if (anchoredStop == null)
		{
			return;
		}
		Vector2 vector = Direction.ToVector(Direction.Opposite(anchoredStop.OtherStop.Direction));
		Vector2 position = anchoredStop.OtherStop.Position;
		Vector2 tangent = vector.GetTangent();
		FPath fpath = new FPath(2, false);
		fpath.SetPoint(0, position + tangent * 39.15f * 0.5f);
		fpath.SetPoint(1, position - tangent * 39.15f * 0.5f);
		this.handle.Clear();
		this.handle.AddPath(fpath, true, false, false);
		this.collisionLines[0] = new LineSegment(anchoredStop.Position, anchoredStop.OtherStop.Position);
		this.collisionLines[1] = new LineSegment(fpath.GetPoint(0), fpath.GetPoint(1));
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x0004A6D1 File Offset: 0x000488D1
	private static int GetPartitionId(Line line)
	{
		if (!line.City.IsPreview)
		{
			return Main.Instance.Scene.TerminatorPartitionId;
		}
		return Main.Instance.Scene.PreviewLinePartitionId;
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0004A6FF File Offset: 0x000488FF
	private bool TerminatorVisible
	{
		get
		{
			return !base.Line.IsLooping || (base.Line.City.Game != null && base.Line.City.Game.CanRemoveTracks);
		}
	}

	// Token: 0x040006B2 RID: 1714
	private LinkSprite handle;

	// Token: 0x040006B3 RID: 1715
	private LineSegment[] collisionLines = new LineSegment[2];

	// Token: 0x040006B4 RID: 1716
	private bool suppressConfiguration;

	// Token: 0x040006B5 RID: 1717
	private AbstractGoTween colorTween;

	// Token: 0x040006B6 RID: 1718
	private float lengthScale = 1f;
}
