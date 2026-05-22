using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020000B7 RID: 183
public class TrainArchive
{
	// Token: 0x1700010D RID: 269
	// (get) Token: 0x060005AF RID: 1455 RVA: 0x00016BE1 File Offset: 0x00014DE1
	// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00016BE9 File Offset: 0x00014DE9
	public int Id { get; set; }

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00016BF2 File Offset: 0x00014DF2
	// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00016BFA File Offset: 0x00014DFA
	public int LinkId { get; set; }

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00016C03 File Offset: 0x00014E03
	// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00016C0B File Offset: 0x00014E0B
	public LineDirection LinkDirection { get; set; }

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00016C14 File Offset: 0x00014E14
	// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00016C1C File Offset: 0x00014E1C
	public float LinkDistance { get; set; }

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00016C25 File Offset: 0x00014E25
	// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00016C2D File Offset: 0x00014E2D
	public float Speed { get; set; }

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00016C36 File Offset: 0x00014E36
	// (set) Token: 0x060005BA RID: 1466 RVA: 0x00016C3E File Offset: 0x00014E3E
	public AssetType AssetType { get; set; }

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060005BB RID: 1467 RVA: 0x00016C47 File Offset: 0x00014E47
	// (set) Token: 0x060005BC RID: 1468 RVA: 0x00016C4F File Offset: 0x00014E4F
	public bool PendingDeletion { get; set; }

	// Token: 0x060005BE RID: 1470 RVA: 0x00016C6B File Offset: 0x00014E6B
	public void AddRailcar(RailcarArchive railcar)
	{
		this.railcars.Add(railcar);
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00016C79 File Offset: 0x00014E79
	public RailcarArchive GetRailcar(int index)
	{
		return this.railcars[index];
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00016C87 File Offset: 0x00014E87
	public int RailcarCount
	{
		get
		{
			return this.railcars.Count;
		}
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x00016C94 File Offset: 0x00014E94
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Id);
		writer.Write(this.LinkId);
		writer.Write((int)this.LinkDirection);
		writer.Write(this.LinkDistance);
		writer.Write(this.Speed);
		writer.Write(this.PendingDeletion);
		writer.Write((int)this.AssetType);
		writer.Write(this.railcars.Count);
		for (int i = 0; i < this.railcars.Count; i++)
		{
			this.railcars[i].ToStream(writer);
		}
		return true;
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x00016D30 File Offset: 0x00014F30
	public static TrainArchive FromStream(BinaryReader reader)
	{
		TrainArchive trainArchive = new TrainArchive();
		trainArchive.Id = reader.ReadInt32();
		trainArchive.LinkId = reader.ReadInt32();
		trainArchive.LinkDirection = (LineDirection)reader.ReadInt32();
		trainArchive.LinkDistance = reader.ReadSingle();
		trainArchive.Speed = reader.ReadSingle();
		trainArchive.PendingDeletion = reader.ReadBoolean();
		trainArchive.AssetType = (AssetType)reader.ReadInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			trainArchive.railcars.Add(RailcarArchive.FromStream(reader));
		}
		return trainArchive;
	}

	// Token: 0x04000320 RID: 800
	private List<RailcarArchive> railcars = new List<RailcarArchive>();
}
