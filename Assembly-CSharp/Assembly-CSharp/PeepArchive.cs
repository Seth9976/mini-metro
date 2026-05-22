using System;
using System.IO;

// Token: 0x020000B3 RID: 179
public class PeepArchive
{
	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06000572 RID: 1394 RVA: 0x000165C7 File Offset: 0x000147C7
	// (set) Token: 0x06000573 RID: 1395 RVA: 0x000165CF File Offset: 0x000147CF
	public int Id { get; set; }

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000574 RID: 1396 RVA: 0x000165D8 File Offset: 0x000147D8
	// (set) Token: 0x06000575 RID: 1397 RVA: 0x000165E0 File Offset: 0x000147E0
	public StationType Type { get; set; }

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000576 RID: 1398 RVA: 0x000165E9 File Offset: 0x000147E9
	// (set) Token: 0x06000577 RID: 1399 RVA: 0x000165F1 File Offset: 0x000147F1
	public int Index { get; set; }

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06000578 RID: 1400 RVA: 0x000165FA File Offset: 0x000147FA
	// (set) Token: 0x06000579 RID: 1401 RVA: 0x00016602 File Offset: 0x00014802
	public float StationAbandonTime { get; set; }

	// Token: 0x0600057A RID: 1402 RVA: 0x0001660B File Offset: 0x0001480B
	public PeepArchive(int id, StationType type, int index, float stationAbandonTime)
	{
		this.Id = id;
		this.Type = type;
		this.Index = index;
		this.StationAbandonTime = stationAbandonTime;
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x00016630 File Offset: 0x00014830
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Id);
		writer.Write((int)this.Type);
		writer.Write(this.Index);
		writer.Write(this.StationAbandonTime);
		return true;
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x00016664 File Offset: 0x00014864
	public static PeepArchive FromStream(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		StationType stationType = (StationType)reader.ReadInt32();
		int num2 = reader.ReadInt32();
		float num3 = reader.ReadSingle();
		return new PeepArchive(num, stationType, num2, num3);
	}
}
