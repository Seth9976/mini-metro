using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020000AD RID: 173
public class LineArchive
{
	// Token: 0x170000EB RID: 235
	// (get) Token: 0x06000544 RID: 1348 RVA: 0x00015BBF File Offset: 0x00013DBF
	// (set) Token: 0x06000545 RID: 1349 RVA: 0x00015BC7 File Offset: 0x00013DC7
	public int Index { get; set; }

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x06000546 RID: 1350 RVA: 0x00015BD0 File Offset: 0x00013DD0
	// (set) Token: 0x06000547 RID: 1351 RVA: 0x00015BD8 File Offset: 0x00013DD8
	public int LoopingLinkId { get; set; }

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x06000548 RID: 1352 RVA: 0x00015BE1 File Offset: 0x00013DE1
	// (set) Token: 0x06000549 RID: 1353 RVA: 0x00015BE9 File Offset: 0x00013DE9
	public int LoopingLinkStopIndex { get; set; }

	// Token: 0x0600054A RID: 1354 RVA: 0x00015BF2 File Offset: 0x00013DF2
	public LineArchive()
	{
		this.LoopingLinkId = -1;
		this.LoopingLinkStopIndex = -1;
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x00015C1E File Offset: 0x00013E1E
	public void AddLink(LinkArchive link)
	{
		this.links.Add(link);
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x00015C2C File Offset: 0x00013E2C
	public LinkArchive GetLink(int index)
	{
		return this.links[index];
	}

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x0600054D RID: 1357 RVA: 0x00015C3A File Offset: 0x00013E3A
	public int LinkCount
	{
		get
		{
			return this.links.Count;
		}
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x00015C47 File Offset: 0x00013E47
	public void AddTrain(TrainArchive train)
	{
		this.trains.Add(train);
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x00015C55 File Offset: 0x00013E55
	public TrainArchive GetTrain(int index)
	{
		return this.trains[index];
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x06000550 RID: 1360 RVA: 0x00015C63 File Offset: 0x00013E63
	public int TrainCount
	{
		get
		{
			return this.trains.Count;
		}
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x00015C70 File Offset: 0x00013E70
	public override bool Equals(object obj)
	{
		return obj != null && obj is LineArchive && this.Equals(obj as LineArchive);
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x00015C90 File Offset: 0x00013E90
	public bool Equals(LineArchive obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this.Index != obj.Index)
		{
			return false;
		}
		if (this.LoopingLinkId != obj.LoopingLinkId || this.LoopingLinkStopIndex != obj.LoopingLinkStopIndex)
		{
			return false;
		}
		if (this.links.Count != obj.links.Count)
		{
			return false;
		}
		for (int i = 0; i < this.links.Count; i++)
		{
			LinkArchive linkArchive = this.links[i];
			LinkArchive linkArchive2 = null;
			for (int j = 0; j < obj.links.Count; j++)
			{
				linkArchive2 = obj.links[j];
				if (linkArchive.Id == linkArchive2.Id)
				{
					break;
				}
			}
			if (linkArchive2 == null || linkArchive != linkArchive2)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00015D58 File Offset: 0x00013F58
	public override int GetHashCode()
	{
		return this.links.GetHashCode() ^ this.trains.GetHashCode() ^ this.Index.GetHashCode() ^ this.LoopingLinkId.GetHashCode() ^ this.LoopingLinkStopIndex.GetHashCode();
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00015DA9 File Offset: 0x00013FA9
	public static bool operator ==(LineArchive x, LineArchive y)
	{
		if (x == null)
		{
			return y == null;
		}
		return x.Equals(y);
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00015DBA File Offset: 0x00013FBA
	public static bool operator !=(LineArchive x, LineArchive y)
	{
		if (x == null)
		{
			return y != null;
		}
		return !x.Equals(y);
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00015DD0 File Offset: 0x00013FD0
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Index);
		writer.Write(this.LoopingLinkId);
		writer.Write(this.LoopingLinkStopIndex);
		writer.Write(this.links.Count);
		for (int i = 0; i < this.links.Count; i++)
		{
			this.links[i].ToStream(writer);
		}
		writer.Write(this.trains.Count);
		for (int j = 0; j < this.trains.Count; j++)
		{
			this.trains[j].ToStream(writer);
		}
		return true;
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x00015E78 File Offset: 0x00014078
	public static LineArchive FromStream(BinaryReader reader)
	{
		LineArchive lineArchive = new LineArchive();
		lineArchive.Index = reader.ReadInt32();
		lineArchive.LoopingLinkId = reader.ReadInt32();
		lineArchive.LoopingLinkStopIndex = reader.ReadInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			lineArchive.links.Add(LinkArchive.FromStream(reader));
		}
		int num2 = reader.ReadInt32();
		for (int j = 0; j < num2; j++)
		{
			lineArchive.trains.Add(TrainArchive.FromStream(reader));
		}
		return lineArchive;
	}

	// Token: 0x040002EF RID: 751
	private List<LinkArchive> links = new List<LinkArchive>();

	// Token: 0x040002F0 RID: 752
	private List<TrainArchive> trains = new List<TrainArchive>();
}
