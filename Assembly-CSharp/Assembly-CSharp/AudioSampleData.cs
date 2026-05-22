using System;
using GAudio;
using UnityEngine;

// Token: 0x020000BA RID: 186
public class AudioSampleData
{
	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060005CD RID: 1485 RVA: 0x00017308 File Offset: 0x00015508
	// (set) Token: 0x060005CE RID: 1486 RVA: 0x00017310 File Offset: 0x00015510
	public string Name { get; private set; }

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060005CF RID: 1487 RVA: 0x00017319 File Offset: 0x00015519
	// (set) Token: 0x060005D0 RID: 1488 RVA: 0x00017321 File Offset: 0x00015521
	public int Offset { get; private set; }

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001732A File Offset: 0x0001552A
	// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00017332 File Offset: 0x00015532
	public int Length { get; private set; }

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001733B File Offset: 0x0001553B
	// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00017343 File Offset: 0x00015543
	public int NativeLength { get; private set; }

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001734C File Offset: 0x0001554C
	// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00017354 File Offset: 0x00015554
	public double LastUseTime { get; private set; }

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001735D File Offset: 0x0001555D
	// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00017365 File Offset: 0x00015565
	public GATData GATData { get; private set; }

	// Token: 0x060005D9 RID: 1497 RVA: 0x00017370 File Offset: 0x00015570
	public AudioSampleData(AudioDataBank bank, string name, int offset, int nativeLength, int resampledLength)
	{
		this.LastUseTime = -1.0;
		this.bank = bank;
		this.Name = name;
		this.Offset = offset;
		this.NativeLength = nativeLength;
		this.Length = resampledLength;
		this.GATData = new GATData(this);
		this.GATData.SampleName = name;
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x060005DA RID: 1498 RVA: 0x000173CF File Offset: 0x000155CF
	public short[] SampleBuffer
	{
		get
		{
			if (this.LastUseTime < 0.0)
			{
				this.data = this.bank.DecompressSample(this);
			}
			this.LastUseTime = AudioSettings.dspTime;
			return this.data;
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x060005DB RID: 1499 RVA: 0x00017405 File Offset: 0x00015605
	public int SampleBufferOffset
	{
		get
		{
			if (!this.bank.IsCompressed)
			{
				return this.Offset / 2;
			}
			return 0;
		}
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x0001741E File Offset: 0x0001561E
	public void ReleaseBuffer()
	{
		this.data = null;
		this.LastUseTime = -1.0;
	}

	// Token: 0x04000331 RID: 817
	private AudioDataBank bank;

	// Token: 0x04000332 RID: 818
	private short[] data;
}
