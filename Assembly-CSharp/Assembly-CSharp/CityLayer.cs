using System;
using UnityEngine;

// Token: 0x02000100 RID: 256
public class CityLayer
{
	// Token: 0x06000A30 RID: 2608 RVA: 0x0003D84C File Offset: 0x0003BA4C
	public CityLayer()
	{
		for (int i = 0; i < 3; i++)
		{
			this.nodes[i] = new FContainer();
			if (i > 0)
			{
				this.nodes[i - 1].AddChild(this.nodes[i]);
			}
		}
		this.messageLayer = new FDescaleContainer();
		this.layers[13] = this.messageLayer;
		for (int j = 0; j < 17; j++)
		{
			if (this.layers[j] == null)
			{
				this.layers[j] = new FContainer();
			}
			this.nodes[2].AddChild(this.layers[j]);
		}
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x0003D8FF File Offset: 0x0003BAFF
	public void Release()
	{
		this.nodes[0].RemoveFromContainer();
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x06000A32 RID: 2610 RVA: 0x0003D90E File Offset: 0x0003BB0E
	// (set) Token: 0x06000A33 RID: 2611 RVA: 0x0003D918 File Offset: 0x0003BB18
	public bool IsTransformingStage
	{
		get
		{
			return this.isTransformingStage;
		}
		set
		{
			if (this.isTransformingStage == value)
			{
				return;
			}
			this.isTransformingStage = value;
			FContainer fcontainer;
			FContainer fcontainer2;
			if (this.isTransformingStage)
			{
				fcontainer = this.nodes[0];
				fcontainer2 = this.nodes[0].stage;
				fcontainer2.rotation = this.nodes[1].rotation;
				fcontainer2.rotationOrigin = this.nodes[2].GetPosition();
				this.nodes[1].rotation = 0f;
				this.nodes[1].SetPosition(Vector2.zero);
				this.nodes[2].SetPosition(Vector2.zero);
			}
			else
			{
				fcontainer = this.nodes[0].stage;
				fcontainer2 = this.nodes[0];
				this.nodes[1].rotation = fcontainer.rotation;
				this.nodes[1].SetPosition(fcontainer.rotationOrigin);
				this.nodes[2].SetPosition(-fcontainer.rotationOrigin);
				fcontainer.rotationOrigin = Vector2.zero;
			}
			fcontainer2.SetPosition(fcontainer.GetPosition());
			fcontainer2.scale = fcontainer.scale;
			fcontainer.SetPosition(Vector2.zero);
			fcontainer.rotation = 0f;
			fcontainer.scale = 1f;
		}
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x0003DA4C File Offset: 0x0003BC4C
	public void SetPosition(float newX, float newY)
	{
		this.rootTransform.SetPosition(newX, newY);
		this.DirtyHierarchy();
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x0003DA61 File Offset: 0x0003BC61
	public void SetPosition(Vector2 newPosition)
	{
		this.rootTransform.SetPosition(newPosition);
		this.DirtyHierarchy();
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x0003DA75 File Offset: 0x0003BC75
	public Vector2 GetPosition()
	{
		return this.rootTransform.GetPosition();
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x0003DA82 File Offset: 0x0003BC82
	public void SetRotationOrigin(Vector2 rotationOrigin)
	{
		if (this.isTransformingStage)
		{
			this.rootTransform.rotationOrigin = rotationOrigin;
			return;
		}
		this.nodes[1].SetPosition(-rotationOrigin);
		this.nodes[2].SetPosition(rotationOrigin);
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x06000A38 RID: 2616 RVA: 0x0003DABA File Offset: 0x0003BCBA
	// (set) Token: 0x06000A39 RID: 2617 RVA: 0x0003DAC7 File Offset: 0x0003BCC7
	public float scale
	{
		get
		{
			return this.rootTransform.scale;
		}
		set
		{
			this.rootTransform.scale = value;
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0003DAD5 File Offset: 0x0003BCD5
	// (set) Token: 0x06000A3B RID: 2619 RVA: 0x0003DAE2 File Offset: 0x0003BCE2
	public float scaleX
	{
		get
		{
			return this.rootTransform.scaleX;
		}
		set
		{
			this.rootTransform.scaleX = value;
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06000A3C RID: 2620 RVA: 0x0003DAF0 File Offset: 0x0003BCF0
	// (set) Token: 0x06000A3D RID: 2621 RVA: 0x0003DAFD File Offset: 0x0003BCFD
	public float scaleY
	{
		get
		{
			return this.rootTransform.scaleY;
		}
		set
		{
			this.rootTransform.scaleY = value;
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0003DB0B File Offset: 0x0003BD0B
	// (set) Token: 0x06000A3F RID: 2623 RVA: 0x0003DB2E File Offset: 0x0003BD2E
	public float rotation
	{
		get
		{
			if (this.isTransformingStage)
			{
				return this.rootTransform.rotation;
			}
			return this.nodes[1].rotation;
		}
		set
		{
			if (this.isTransformingStage)
			{
				this.rootTransform.rotation = value;
				return;
			}
			this.nodes[1].rotation = value;
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0003DB53 File Offset: 0x0003BD53
	// (set) Token: 0x06000A41 RID: 2625 RVA: 0x0003DB62 File Offset: 0x0003BD62
	public FContainer container
	{
		get
		{
			return this.nodes[0].container;
		}
		set
		{
			if (value == null)
			{
				this.nodes[0].RemoveFromContainer();
				return;
			}
			value.AddChild(this.nodes[0]);
		}
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x0003DB83 File Offset: 0x0003BD83
	public Vector2 GlobalToLocal(Vector2 globalVector)
	{
		if (this.nodes[2].stage == null)
		{
			return globalVector;
		}
		return this.nodes[2].GlobalToLocal(globalVector);
	}

	// Token: 0x06000A43 RID: 2627 RVA: 0x0003DBA4 File Offset: 0x0003BDA4
	public Vector2 LocalToGlobal(Vector2 localVector)
	{
		if (this.nodes[2].stage == null)
		{
			return localVector;
		}
		return this.nodes[2].LocalToGlobal(localVector);
	}

	// Token: 0x06000A44 RID: 2628 RVA: 0x0003DBC5 File Offset: 0x0003BDC5
	public void SetScale(float scale)
	{
		this.scale = scale * Main.Instance.AspectScale;
		this.messageLayer.SetScale(scale);
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0003DBE5 File Offset: 0x0003BDE5
	public float Width
	{
		get
		{
			return this.NativeWidth / this.scaleX;
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0003DBF4 File Offset: 0x0003BDF4
	public float NativeWidth
	{
		get
		{
			float num = Futile.screen.width;
			if (Main.Instance.AspectRatio > Main.DefaultAspectRatio)
			{
				num = Futile.screen.height * Main.DefaultAspectRatio;
			}
			return num;
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06000A47 RID: 2631 RVA: 0x0003DC2F File Offset: 0x0003BE2F
	public float Height
	{
		get
		{
			return this.NativeHeight / this.scaleY;
		}
	}

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0003DC40 File Offset: 0x0003BE40
	public float NativeHeight
	{
		get
		{
			float num = Futile.screen.height;
			if (Main.Instance.AspectRatio < Main.DefaultAspectRatio)
			{
				num = Futile.screen.width / Main.DefaultAspectRatio;
			}
			return num;
		}
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0003DC7B File Offset: 0x0003BE7B
	public float Margin
	{
		get
		{
			return 65f;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0003DC82 File Offset: 0x0003BE82
	public FContainer BackgroundLayer
	{
		get
		{
			return this.layers[0];
		}
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06000A4B RID: 2635 RVA: 0x0003DC8C File Offset: 0x0003BE8C
	public FContainer ObstacleLayer
	{
		get
		{
			return this.layers[1];
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0003DC96 File Offset: 0x0003BE96
	public FContainer LineLayer
	{
		get
		{
			return this.layers[2];
		}
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06000A4D RID: 2637 RVA: 0x0003DCA0 File Offset: 0x0003BEA0
	public FContainer TerminatorLayer
	{
		get
		{
			return this.layers[3];
		}
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0003DCAA File Offset: 0x0003BEAA
	public FContainer TrainLayer
	{
		get
		{
			return this.layers[4];
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06000A4F RID: 2639 RVA: 0x0003DCB4 File Offset: 0x0003BEB4
	public FContainer SuperLineLayer
	{
		get
		{
			return this.layers[5];
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0003DCBE File Offset: 0x0003BEBE
	public FContainer DanglingLineLayer
	{
		get
		{
			return this.layers[6];
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06000A51 RID: 2641 RVA: 0x0003DCC8 File Offset: 0x0003BEC8
	public FContainer LineErrorLayer
	{
		get
		{
			return this.layers[7];
		}
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0003DCD2 File Offset: 0x0003BED2
	public FContainer TimerLayer
	{
		get
		{
			return this.layers[8];
		}
	}

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0003DCDC File Offset: 0x0003BEDC
	public FContainer StationWarningLayer
	{
		get
		{
			return this.layers[9];
		}
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0003DCE7 File Offset: 0x0003BEE7
	public FContainer StationHighlightLayer
	{
		get
		{
			return this.layers[10];
		}
	}

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0003DCF2 File Offset: 0x0003BEF2
	public FContainer StationLayer
	{
		get
		{
			return this.layers[11];
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0003DCFD File Offset: 0x0003BEFD
	public FContainer DynamicStationLayer
	{
		get
		{
			return this.layers[12];
		}
	}

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0003DD08 File Offset: 0x0003BF08
	public FContainer MessageLayer
	{
		get
		{
			return this.layers[13];
		}
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06000A58 RID: 2648 RVA: 0x0003DD13 File Offset: 0x0003BF13
	public FContainer MenuLayer
	{
		get
		{
			return this.layers[14];
		}
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0003DD1E File Offset: 0x0003BF1E
	public FContainer AssetLayer
	{
		get
		{
			return this.layers[15];
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06000A5A RID: 2650 RVA: 0x0003DD29 File Offset: 0x0003BF29
	public FContainer DebugLayer
	{
		get
		{
			return this.layers[16];
		}
	}

	// Token: 0x06000A5B RID: 2651 RVA: 0x0003DD34 File Offset: 0x0003BF34
	private void DirtyHierarchy()
	{
		this.nodes[2].DirtyHierarchy();
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0003DD44 File Offset: 0x0003BF44
	private FContainer rootTransform
	{
		get
		{
			if (!this.isTransformingStage)
			{
				return this.nodes[0];
			}
			FStage stage = this.nodes[0].stage;
			if (stage != null)
			{
				return stage;
			}
			return this.nodes[0];
		}
	}

	// Token: 0x040005CF RID: 1487
	private FDescaleContainer messageLayer;

	// Token: 0x040005D0 RID: 1488
	private FContainer[] layers = new FContainer[17];

	// Token: 0x040005D1 RID: 1489
	private FContainer[] nodes = new FContainer[3];

	// Token: 0x040005D2 RID: 1490
	private bool isTransformingStage;
}
