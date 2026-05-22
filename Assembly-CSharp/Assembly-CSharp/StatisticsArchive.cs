using System;
using System.IO;

// Token: 0x020000B6 RID: 182
public class StatisticsArchive
{
	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060005A6 RID: 1446 RVA: 0x00016AFA File Offset: 0x00014CFA
	// (set) Token: 0x060005A7 RID: 1447 RVA: 0x00016B02 File Offset: 0x00014D02
	public float[] Statistics { get; set; }

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00016B0B File Offset: 0x00014D0B
	// (set) Token: 0x060005A9 RID: 1449 RVA: 0x00016B13 File Offset: 0x00014D13
	public int Start { get; set; }

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x060005AA RID: 1450 RVA: 0x00016B1C File Offset: 0x00014D1C
	// (set) Token: 0x060005AB RID: 1451 RVA: 0x00016B24 File Offset: 0x00014D24
	public int Length { get; set; }

	// Token: 0x060005AD RID: 1453 RVA: 0x00016B30 File Offset: 0x00014D30
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Statistics.Length);
		for (int i = 0; i < this.Statistics.Length; i++)
		{
			writer.Write(this.Statistics[i]);
		}
		writer.Write(this.Start);
		writer.Write(this.Length);
		return true;
	}

	// Token: 0x060005AE RID: 1454 RVA: 0x00016B88 File Offset: 0x00014D88
	public static StatisticsArchive FromStream(BinaryReader reader)
	{
		StatisticsArchive statisticsArchive = new StatisticsArchive();
		int num = reader.ReadInt32();
		statisticsArchive.Statistics = new float[num];
		for (int i = 0; i < num; i++)
		{
			statisticsArchive.Statistics[i] = reader.ReadSingle();
		}
		statisticsArchive.Start = reader.ReadInt32();
		statisticsArchive.Length = reader.ReadInt32();
		return statisticsArchive;
	}
}
