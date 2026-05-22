using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020000AF RID: 175
public class MovieArchive
{
	// Token: 0x06000566 RID: 1382 RVA: 0x000160A4 File Offset: 0x000142A4
	public void AddFrame(FrameArchive frame)
	{
		this.frames.Add(frame);
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x000160B2 File Offset: 0x000142B2
	public FrameArchive GetFrame(int index)
	{
		return this.frames[index];
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06000568 RID: 1384 RVA: 0x000160C0 File Offset: 0x000142C0
	public int FrameCount
	{
		get
		{
			return this.frames.Count;
		}
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x000160D0 File Offset: 0x000142D0
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.FrameCount);
		for (int i = 0; i < this.frames.Count; i++)
		{
			this.frames[i].ToStream(writer);
		}
		return true;
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x00016114 File Offset: 0x00014314
	public static MovieArchive FromStream(BinaryReader reader)
	{
		MovieArchive movieArchive = new MovieArchive();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			movieArchive.frames.Add(FrameArchive.FromStream(reader));
		}
		return movieArchive;
	}

	// Token: 0x040002F7 RID: 759
	private List<FrameArchive> frames = new List<FrameArchive>();
}
