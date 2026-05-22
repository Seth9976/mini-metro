using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020000AA RID: 170
public class FrameArchive
{
	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000152F3 File Offset: 0x000134F3
	// (set) Token: 0x060004FA RID: 1274 RVA: 0x000152FB File Offset: 0x000134FB
	public float Time { get; set; }

	// Token: 0x060004FB RID: 1275 RVA: 0x00015304 File Offset: 0x00013504
	public void AddLine(LineArchive line)
	{
		this.lines.Add(line);
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x00015312 File Offset: 0x00013512
	public LineArchive GetLine(int index)
	{
		return this.lines[index];
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x060004FD RID: 1277 RVA: 0x00015320 File Offset: 0x00013520
	public int LineCount
	{
		get
		{
			return this.lines.Count;
		}
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x00015330 File Offset: 0x00013530
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Time);
		writer.Write(this.LineCount);
		for (int i = 0; i < this.lines.Count; i++)
		{
			this.lines[i].ToStream(writer);
		}
		return true;
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x00015380 File Offset: 0x00013580
	public static FrameArchive FromStream(BinaryReader reader)
	{
		FrameArchive frameArchive = new FrameArchive();
		frameArchive.Time = reader.ReadSingle();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			frameArchive.lines.Add(LineArchive.FromStream(reader));
		}
		return frameArchive;
	}

	// Token: 0x040002C8 RID: 712
	private List<LineArchive> lines = new List<LineArchive>();
}
