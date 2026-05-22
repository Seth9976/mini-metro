using System;
using Metro;

// Token: 0x0200019C RID: 412
public class Asset
{
	// Token: 0x06001213 RID: 4627 RVA: 0x00068241 File Offset: 0x00066441
	public Asset(AssetType type)
	{
		this.type = type;
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x00068250 File Offset: 0x00066450
	public Asset(AssetType type, Railcar railcar)
	{
		this.type = type;
		this.railcar = railcar;
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00068266 File Offset: 0x00066466
	public Asset(AssetType type, Station station)
	{
		this.type = type;
		this.station = station;
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x0006827C File Offset: 0x0006647C
	public Asset(AssetType type, Line line)
	{
		this.type = type;
		this.line = line;
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x00068292 File Offset: 0x00066492
	public static bool IsPassive(AssetType type)
	{
		return type == AssetType.Crossing || type == AssetType.Bridge || type == AssetType.Line;
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x000682A3 File Offset: 0x000664A3
	public static bool IsLocomotive(AssetType type)
	{
		return type == AssetType.Locomotive || type == AssetType.Shinkansen || type == AssetType.Tram;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x000682B3 File Offset: 0x000664B3
	public static bool IsRectangularLocomotive(AssetType type)
	{
		return type == AssetType.Locomotive || type == AssetType.Tram;
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x000682C0 File Offset: 0x000664C0
	public bool Apply(TrackPosition? trackPosition = null, LineDirection direction = LineDirection.FORWARDS, Railcar existingAsset = null)
	{
		if (this.line != null)
		{
			return this.line.ApplyAsset(this.type, trackPosition, direction, existingAsset, true, false, true);
		}
		if (this.station != null)
		{
			Debug.Assert(existingAsset == null);
			return this.station.ApplyAsset(this.type, false);
		}
		return false;
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x00004B87 File Offset: 0x00002D87
	public void Release()
	{
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x00068312 File Offset: 0x00066512
	public bool CanBeAppliedToStation(Station station)
	{
		return this.type == AssetType.Interchange && station.CanBeConnected && station != null && !station.IsInterchange;
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x00068338 File Offset: 0x00066538
	public bool CanBeAppliedToLine(Line line)
	{
		if (this.type != AssetType.Locomotive && this.type != AssetType.Shinkansen && this.type != AssetType.Tram && this.type != AssetType.Carriage)
		{
			return false;
		}
		if (line.City.Definition.IsUgc)
		{
			if (!line.City.Definition.AllowedTrains[line.Index].Contains(this.type))
			{
				return false;
			}
			if (this.type == AssetType.Crossing || this.type == AssetType.Interchange)
			{
				if (line.City.Definition.CanEditLines != null && !line.City.Definition.CanEditLines[line.Index])
				{
					return false;
				}
			}
			else if (line.City.Definition.CanEditTrains != null && !line.City.Definition.CanEditTrains[line.Index])
			{
				return false;
			}
		}
		if (line == null || line.IsMothballed)
		{
			return false;
		}
		if (this.type == AssetType.Locomotive || this.type == AssetType.Shinkansen || this.type == AssetType.Tram)
		{
			if (this.Railcar != null && this.Railcar.Train != null && this.Railcar.Train.Line == line)
			{
				return true;
			}
			if (line.ActiveTrainCount >= line.MaxLocomotivesPerLine())
			{
				return false;
			}
			if (this.Railcar != null && line.CarriageCount + this.Railcar.Train.RailcarCount - 1 > 64)
			{
				return false;
			}
		}
		return this.type != AssetType.Carriage || line.CarriageCount < 64;
	}

	// Token: 0x17000523 RID: 1315
	// (get) Token: 0x0600121E RID: 4638 RVA: 0x000684BD File Offset: 0x000666BD
	public AssetType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x17000524 RID: 1316
	// (get) Token: 0x0600121F RID: 4639 RVA: 0x000684C5 File Offset: 0x000666C5
	// (set) Token: 0x06001220 RID: 4640 RVA: 0x000684CD File Offset: 0x000666CD
	public Railcar Railcar
	{
		get
		{
			return this.railcar;
		}
		set
		{
			if (this.railcar != value)
			{
				this.railcar = value;
			}
		}
	}

	// Token: 0x17000525 RID: 1317
	// (get) Token: 0x06001221 RID: 4641 RVA: 0x000684DF File Offset: 0x000666DF
	// (set) Token: 0x06001222 RID: 4642 RVA: 0x000684E7 File Offset: 0x000666E7
	public Line Line
	{
		get
		{
			return this.line;
		}
		set
		{
			if (this.line != value)
			{
				this.line = value;
			}
		}
	}

	// Token: 0x17000526 RID: 1318
	// (get) Token: 0x06001223 RID: 4643 RVA: 0x000684F9 File Offset: 0x000666F9
	// (set) Token: 0x06001224 RID: 4644 RVA: 0x00068501 File Offset: 0x00066701
	public Station Station
	{
		get
		{
			return this.station;
		}
		set
		{
			if (this.station != value)
			{
				this.station = value;
			}
		}
	}

	// Token: 0x17000527 RID: 1319
	// (get) Token: 0x06001225 RID: 4645 RVA: 0x00068514 File Offset: 0x00066714
	public int TouchableType
	{
		get
		{
			int num = 0;
			if (this.type == AssetType.Interchange)
			{
				num |= 1;
			}
			if (this.type == AssetType.Locomotive || this.type == AssetType.Shinkansen || this.type == AssetType.Tram || this.type == AssetType.Carriage)
			{
				num |= 2;
			}
			if (this.type == AssetType.None)
			{
				return 15;
			}
			return num;
		}
	}

	// Token: 0x04000A83 RID: 2691
	private AssetType type;

	// Token: 0x04000A84 RID: 2692
	private Railcar railcar;

	// Token: 0x04000A85 RID: 2693
	private Station station;

	// Token: 0x04000A86 RID: 2694
	private Line line;
}
