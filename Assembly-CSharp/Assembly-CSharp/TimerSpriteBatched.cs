using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x02000329 RID: 809
public class TimerSpriteBatched : FContainer
{
	// Token: 0x06002216 RID: 8726 RVA: 0x000D9EA0 File Offset: 0x000D80A0
	public TimerSpriteBatched(Station station)
	{
		this.partitionId = Main.Instance.Scene.TimerPartitionId;
		this.layer = 0;
		base.SetPosition(station.Position);
		this.radius = 45f;
		station.City.CityLayer.TimerLayer.AddChild(this);
		Shader shader = Shader.Find("StationTimer");
		this.fshader = FShader.CreateShader("StationTimer", shader);
		float num = 2f;
		float num2 = 1f;
		FPath fpath = new FPath(true);
		fpath.AddCircle(Vector2.zero, num2, num);
		FGeo fgeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, false);
		fgeo.Build();
		this.timerSprite = new FInstancedGeoSprite(fgeo, this.partitionId, this.layer, FInstancedGeoShader.Timer);
		this.timerSprite.color = global::UI.Constants.BLACK;
		this.timerSprite.alpha = this.GetAlpha();
		this.timerSprite.scale = this.radius;
		this.timerSprite.rotation = 90f;
		this.AddChild(this.timerSprite);
		this.indices = new List<int>();
		this.indices.InsertRange(0, this.timerSprite.Geo.Mesh.triangles);
		Vector3[] vertices = this.timerSprite.Geo.Mesh.vertices;
		List<Vector4> list = new List<Vector4>(vertices.Length);
		List<Vector2> list2 = new List<Vector2>(vertices.Length);
		this.totalSegments = 0;
		Vector3 vector = vertices[0];
		list.Add(new Vector4(vertices[0].x, vertices[0].y, 0f, (float)this.totalSegments));
		list2.Add(new Vector2(0.5f, 0.5f));
		for (int i = 0; i < vertices.Length - 1; i++)
		{
			float num3 = (float)Mathf.CeilToInt((float)global::Constants.CIRCLE_RESOLUTION * num);
			float num4 = (float)i / num3;
			float num5 = -Mathf.Cos(6.2831855f * num4) * 0.5f + 0.5f;
			float num6 = Mathf.Sin(6.2831855f * num4) * 0.5f + 0.5f;
			list2.Add(new Vector2(num5, num6));
			list.Add(new Vector4(vector.x, vector.y, 1f, (float)this.totalSegments));
			this.totalSegments++;
			vector = vertices[i + 1];
		}
		this.timerSpriteTexture = Resources.Load("timer") as Texture2D;
		this.timerSprite.Geo.Mesh.triangles = new int[0];
		this.timerSprite.Geo.Mesh.SetUVs(0, list2);
		this.timerSprite.Geo.Mesh.SetUVs(1, list);
		this.timerSprite.Geo.Mesh.UploadMeshData(false);
		this.alphaParam = Shader.PropertyToID("_Alpha");
		this.segmentParam = Shader.PropertyToID("_CurrentSegment");
		this.radiusParam = Shader.PropertyToID("_OuterRadius");
	}

	// Token: 0x06002217 RID: 8727 RVA: 0x000DA1DC File Offset: 0x000D83DC
	public TimerSpriteBatched(Vector2 position, float radius)
	{
		this.partitionId = Main.Instance.Scene.MenuGeoPartitionId;
		this.layer = 1;
		base.SetPosition(position + new Vector2(0f, 80f));
		this.radius = radius;
	}

	// Token: 0x06002218 RID: 8728 RVA: 0x0004C405 File Offset: 0x0004A605
	public void Release()
	{
		base.RemoveFromContainer();
	}

	// Token: 0x06002219 RID: 8729 RVA: 0x000DA238 File Offset: 0x000D8438
	public void ForceCompletion(float completion)
	{
		this.completion = completion;
		this.centreSpriteAlpha = 1f;
		this.timerDirection = TimerSpriteBatched.Direction.INCREASING;
		if (this.centreSpriteTween != null)
		{
			this.centreSpriteTween.destroy();
			this.centreSpriteTween = null;
		}
		this.UpdateGeo();
	}

	// Token: 0x17000891 RID: 2193
	// (get) Token: 0x0600221A RID: 8730 RVA: 0x000DA273 File Offset: 0x000D8473
	// (set) Token: 0x0600221B RID: 8731 RVA: 0x000DA27C File Offset: 0x000D847C
	public float Completion
	{
		get
		{
			return this.completion;
		}
		set
		{
			if (this.completion == value)
			{
				return;
			}
			if (this.completion == 0f)
			{
				this.centreSpriteAlpha = 1f;
				this.timerDirection = TimerSpriteBatched.Direction.INCREASING;
				if (this.centreSpriteTween != null)
				{
					this.centreSpriteTween.destroy();
					this.centreSpriteTween = null;
				}
			}
			else if (value < this.completion && this.timerDirection == TimerSpriteBatched.Direction.INCREASING)
			{
				this.timerDirection = TimerSpriteBatched.Direction.DECREASING;
				this.FadeCentreSprite(0f);
			}
			else if (value > this.completion && this.timerDirection == TimerSpriteBatched.Direction.DECREASING)
			{
				this.timerDirection = TimerSpriteBatched.Direction.INCREASING;
				this.FadeCentreSprite(1f);
			}
			this.completion = value;
			this.UpdateGeo();
		}
	}

	// Token: 0x0600221C RID: 8732 RVA: 0x000DA324 File Offset: 0x000D8524
	private void UpdateGeo()
	{
		if (this.timerSprite == null || !this.timerSprite.HasGeoLayer)
		{
			return;
		}
		int numFacets = this.timerSprite.Geo.numFacets;
		float num = this.completion * (float)this.totalSegments;
		Material sharedMaterial = this.timerSprite.Renderer.sharedMaterial;
		float num2 = 0.8f;
		if (this.centreSpriteAlpha <= 0.5f)
		{
			num2 = 0.8f - Mathf.Lerp(0f, 0.05f, (0.5f - this.centreSpriteAlpha) / 0.5f);
		}
		sharedMaterial.SetFloat(this.segmentParam, num);
		sharedMaterial.SetFloat(this.radiusParam, num2);
		sharedMaterial.mainTexture = this.timerSpriteTexture;
		this.timerSprite.Renderer.sharedMaterial.SetVector(this.alphaParam, new Vector4((float)this.GetAlpha() * this.centreSpriteAlpha / 255f, (float)this.GetAlpha() / 255f, 0f, 0f));
		int num3 = Math.Min((int)num + 1, this.totalSegments) * 3;
		int[] array = new int[num3];
		this.indices.CopyTo(0, array, 0, num3);
		this.timerSprite.Geo.Mesh.triangles = array;
		if (this.completion >= 1f)
		{
			this.timerSprite.color = global::UI.Constants.BLACK;
		}
	}

	// Token: 0x0600221D RID: 8733 RVA: 0x000DA484 File Offset: 0x000D8684
	private FGeoSprite CreateCentreGeometry()
	{
		if (this.centreSpriteAlpha <= 0f)
		{
			return null;
		}
		bool flag = this.centreSpriteAlpha < 1f;
		FGeoSprite timerCentre = GeoFactory.Instance.GetTimerCentre(flag ? (this.radius * 0.8f) : this.radius, !flag, this.completion, this.partitionId, this.layer);
		timerCentre.color = global::UI.Constants.BLACK;
		timerCentre.alpha = (int)((float)this.GetAlpha() * this.centreSpriteAlpha);
		this.AddChild(timerCentre);
		return timerCentre;
	}

	// Token: 0x0600221E RID: 8734 RVA: 0x000DA514 File Offset: 0x000D8714
	private FGeoSprite CreateFringeGeometry()
	{
		if (this.centreSpriteAlpha >= 1f)
		{
			return null;
		}
		FGeoSprite timerFringe = GeoFactory.Instance.GetTimerFringe(this.radius * 1.55f, this.radius * 0.75f, this.GetAlpha(), (int)((float)this.GetAlpha() * this.centreSpriteAlpha), this.completion, this.partitionId, this.layer);
		timerFringe.color = global::UI.Constants.BLACK;
		this.AddChild(timerFringe);
		return timerFringe;
	}

	// Token: 0x0600221F RID: 8735 RVA: 0x000DA594 File Offset: 0x000D8794
	private FGeoSprite CreateRingGeometry()
	{
		if (this.centreSpriteAlpha >= 1f)
		{
			return null;
		}
		FGeoSprite timerRing = GeoFactory.Instance.GetTimerRing(this.radius, this.radius * 0.2f, this.completion, this.partitionId, this.layer, null);
		timerRing.color = global::UI.Constants.BLACK;
		timerRing.alpha = this.GetAlpha();
		this.AddChild(timerRing);
		return timerRing;
	}

	// Token: 0x06002220 RID: 8736 RVA: 0x000DA604 File Offset: 0x000D8804
	private int GetAlpha()
	{
		if (this.completion < 0.5f)
		{
			return (int)(255f * (0.3f + 0.2f * (this.completion * 2f)));
		}
		if (this.completion < 0.75f)
		{
			return (int)(255f * (0.5f + 0.2f * ((this.completion - 0.5f) * 4f)));
		}
		return (int)(255f * (0.7f + 0.2f * ((this.completion - 0.75f) * 4f)));
	}

	// Token: 0x06002221 RID: 8737 RVA: 0x000DA698 File Offset: 0x000D8898
	private void FadeCentreSprite(float targetAlpha)
	{
		if (this.centreSpriteTween != null)
		{
			this.centreSpriteTween.destroy();
		}
		float num = 1.33f * Mathf.Abs(targetAlpha - this.CentreSpriteAlpha);
		if (num > 0f)
		{
			this.centreSpriteTween = Go.to(this, num, new GoTweenConfig().floatProp("CentreSpriteAlpha", targetAlpha, false).setEaseType(GoEaseType.Linear));
		}
	}

	// Token: 0x17000892 RID: 2194
	// (get) Token: 0x06002222 RID: 8738 RVA: 0x000DA6F8 File Offset: 0x000D88F8
	// (set) Token: 0x06002223 RID: 8739 RVA: 0x000DA700 File Offset: 0x000D8900
	public float CentreSpriteAlpha
	{
		get
		{
			return this.centreSpriteAlpha;
		}
		set
		{
			this.centreSpriteAlpha = value;
			if (this.timerSprite != null)
			{
				this.timerSprite.alpha = 255;
			}
		}
	}

	// Token: 0x06002224 RID: 8740 RVA: 0x000DA721 File Offset: 0x000D8921
	public void HandleThemeChanged()
	{
		if (this.timerSprite != null)
		{
			this.timerSprite.color = global::UI.Constants.BLACK;
		}
	}

	// Token: 0x06002225 RID: 8741 RVA: 0x000DA740 File Offset: 0x000D8940
	public override void HandleAddedToStage()
	{
		base.HandleAddedToStage();
		this.UpdateGeo();
	}

	// Token: 0x0400170D RID: 5901
	private int partitionId;

	// Token: 0x0400170E RID: 5902
	private int layer;

	// Token: 0x0400170F RID: 5903
	private float radius;

	// Token: 0x04001710 RID: 5904
	private float completion;

	// Token: 0x04001711 RID: 5905
	private TimerSpriteBatched.Direction timerDirection;

	// Token: 0x04001712 RID: 5906
	private int totalSegments;

	// Token: 0x04001713 RID: 5907
	private FShader fshader;

	// Token: 0x04001714 RID: 5908
	private List<int> indices;

	// Token: 0x04001715 RID: 5909
	private FInstancedGeoSprite timerSprite;

	// Token: 0x04001716 RID: 5910
	private AbstractGoTween centreSpriteTween;

	// Token: 0x04001717 RID: 5911
	private float centreSpriteAlpha = 1f;

	// Token: 0x04001718 RID: 5912
	private const float SPRITE_FADE_TIME = 1.33f;

	// Token: 0x04001719 RID: 5913
	private const float CENTRE_DIAMETER = 0.8f;

	// Token: 0x0400171A RID: 5914
	private const float FRINGE_WIDTH = 0.75f;

	// Token: 0x0400171B RID: 5915
	private const float RING_WIDTH = 0.2f;

	// Token: 0x0400171C RID: 5916
	private Texture2D timerSpriteTexture;

	// Token: 0x0400171D RID: 5917
	private int segmentParam;

	// Token: 0x0400171E RID: 5918
	private int radiusParam;

	// Token: 0x0400171F RID: 5919
	private int alphaParam;

	// Token: 0x0200032A RID: 810
	private enum Direction
	{
		// Token: 0x04001721 RID: 5921
		INCREASING,
		// Token: 0x04001722 RID: 5922
		DECREASING
	}
}
