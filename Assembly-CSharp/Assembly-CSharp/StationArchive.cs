using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000B5 RID: 181
public class StationArchive
{
	// Token: 0x170000FC RID: 252
	// (get) Token: 0x06000586 RID: 1414 RVA: 0x0001678F File Offset: 0x0001498F
	// (set) Token: 0x06000587 RID: 1415 RVA: 0x00016797 File Offset: 0x00014997
	public int Id { get; set; }

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x06000588 RID: 1416 RVA: 0x000167A0 File Offset: 0x000149A0
	// (set) Token: 0x06000589 RID: 1417 RVA: 0x000167A8 File Offset: 0x000149A8
	public StationType OriginalType { get; set; }

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x0600058A RID: 1418 RVA: 0x000167B1 File Offset: 0x000149B1
	// (set) Token: 0x0600058B RID: 1419 RVA: 0x000167B9 File Offset: 0x000149B9
	public StationType ScheduledType { get; set; }

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x0600058C RID: 1420 RVA: 0x000167C2 File Offset: 0x000149C2
	// (set) Token: 0x0600058D RID: 1421 RVA: 0x000167CA File Offset: 0x000149CA
	public float ScheduledTypeChangeTime { get; set; }

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x0600058E RID: 1422 RVA: 0x000167D3 File Offset: 0x000149D3
	// (set) Token: 0x0600058F RID: 1423 RVA: 0x000167DB File Offset: 0x000149DB
	public Vector2 Position { get; set; }

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x06000590 RID: 1424 RVA: 0x000167E4 File Offset: 0x000149E4
	// (set) Token: 0x06000591 RID: 1425 RVA: 0x000167EC File Offset: 0x000149EC
	public int ActiveHour { get; set; }

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x06000592 RID: 1426 RVA: 0x000167F5 File Offset: 0x000149F5
	// (set) Token: 0x06000593 RID: 1427 RVA: 0x000167FD File Offset: 0x000149FD
	public bool IsInterchange { get; set; }

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x06000594 RID: 1428 RVA: 0x00016806 File Offset: 0x00014A06
	// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001680E File Offset: 0x00014A0E
	public List<CardinalDirection> FerryDirections { get; private set; }

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06000596 RID: 1430 RVA: 0x00016817 File Offset: 0x00014A17
	// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001681F File Offset: 0x00014A1F
	public bool IsOvercrowding { get; set; }

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x06000598 RID: 1432 RVA: 0x00016828 File Offset: 0x00014A28
	// (set) Token: 0x06000599 RID: 1433 RVA: 0x00016830 File Offset: 0x00014A30
	public float OvercrowdTimer { get; set; }

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x0600059A RID: 1434 RVA: 0x00016839 File Offset: 0x00014A39
	// (set) Token: 0x0600059B RID: 1435 RVA: 0x00016841 File Offset: 0x00014A41
	public bool PendingDeletion { get; set; }

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x0600059C RID: 1436 RVA: 0x0001684A File Offset: 0x00014A4A
	// (set) Token: 0x0600059D RID: 1437 RVA: 0x00016852 File Offset: 0x00014A52
	public bool ArePeepSpawnsBoosted { get; set; }

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001685B File Offset: 0x00014A5B
	// (set) Token: 0x0600059F RID: 1439 RVA: 0x00016863 File Offset: 0x00014A63
	public bool AreSpawnsSuppressed { get; set; }

	// Token: 0x060005A0 RID: 1440 RVA: 0x0001686C File Offset: 0x00014A6C
	public void AddPeep(PeepArchive peep)
	{
		this.peeps.Add(peep);
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001687A File Offset: 0x00014A7A
	public int PeepCount
	{
		get
		{
			return this.peeps.Count;
		}
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x00016887 File Offset: 0x00014A87
	public PeepArchive GetPeep(int index)
	{
		return this.peeps[index];
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x00016895 File Offset: 0x00014A95
	public void AddFerryDirection(CardinalDirection direction)
	{
		if (this.FerryDirections == null)
		{
			this.FerryDirections = new List<CardinalDirection>();
		}
		this.FerryDirections.Add(direction);
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x000168B8 File Offset: 0x00014AB8
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Id);
		writer.Write((int)this.OriginalType);
		writer.Write((int)this.ScheduledType);
		writer.Write(this.ScheduledTypeChangeTime);
		writer.Write(this.Position.x);
		writer.Write(this.Position.y);
		writer.Write(this.ActiveHour);
		writer.Write(this.IsInterchange);
		writer.Write(this.IsOvercrowding);
		writer.Write(this.OvercrowdTimer);
		writer.Write(this.PendingDeletion);
		writer.Write(this.ArePeepSpawnsBoosted);
		writer.Write(this.AreSpawnsSuppressed);
		if (this.FerryDirections == null)
		{
			writer.Write(0);
		}
		else
		{
			writer.Write(this.FerryDirections.Count);
			for (int i = 0; i < this.FerryDirections.Count; i++)
			{
				writer.Write((int)this.FerryDirections[i]);
			}
		}
		writer.Write(this.peeps.Count);
		for (int j = 0; j < this.peeps.Count; j++)
		{
			this.peeps[j].ToStream(writer);
		}
		return true;
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x000169F0 File Offset: 0x00014BF0
	public static StationArchive FromStream(BinaryReader reader)
	{
		StationArchive stationArchive = new StationArchive();
		stationArchive.Id = reader.ReadInt32();
		stationArchive.OriginalType = (StationType)reader.ReadInt32();
		stationArchive.ScheduledType = (StationType)reader.ReadInt32();
		stationArchive.ScheduledTypeChangeTime = reader.ReadSingle();
		stationArchive.Position = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		stationArchive.ActiveHour = reader.ReadInt32();
		stationArchive.IsInterchange = reader.ReadBoolean();
		stationArchive.IsOvercrowding = reader.ReadBoolean();
		stationArchive.OvercrowdTimer = reader.ReadSingle();
		stationArchive.PendingDeletion = reader.ReadBoolean();
		stationArchive.ArePeepSpawnsBoosted = reader.ReadBoolean();
		stationArchive.AreSpawnsSuppressed = reader.ReadBoolean();
		int num = reader.ReadInt32();
		if (num > 0)
		{
			stationArchive.FerryDirections = new List<CardinalDirection>();
			for (int i = 0; i < num; i++)
			{
				stationArchive.FerryDirections.Add((CardinalDirection)reader.ReadInt32());
			}
		}
		int num2 = reader.ReadInt32();
		for (int j = 0; j < num2; j++)
		{
			stationArchive.peeps.Add(PeepArchive.FromStream(reader));
		}
		return stationArchive;
	}

	// Token: 0x04000308 RID: 776
	private List<PeepArchive> peeps = new List<PeepArchive>();
}
