using System;

// Token: 0x02000011 RID: 17
public class FTextParams
{
	// Token: 0x06000076 RID: 118 RVA: 0x00004AEA File Offset: 0x00002CEA
	public FTextParams(float lineHeightOffset = 0f, float letterSpacing = 0f)
	{
		this.lineHeightOffset = lineHeightOffset;
		this.letterSpacing = letterSpacing;
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x06000077 RID: 119 RVA: 0x00004B00 File Offset: 0x00002D00
	// (set) Token: 0x06000078 RID: 120 RVA: 0x00004B08 File Offset: 0x00002D08
	public float letterSpacing
	{
		get
		{
			return this._letterSpacing;
		}
		set
		{
			this._letterSpacing = value;
			this.scaledLetterSpacing = value;
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x06000079 RID: 121 RVA: 0x00004B18 File Offset: 0x00002D18
	// (set) Token: 0x0600007A RID: 122 RVA: 0x00004B20 File Offset: 0x00002D20
	public float lineHeightOffset
	{
		get
		{
			return this._lineHeightOffset;
		}
		set
		{
			this._lineHeightOffset = value;
			this.scaledLineHeightOffset = value;
		}
	}

	// Token: 0x04000073 RID: 115
	public float scaledLineHeightOffset;

	// Token: 0x04000074 RID: 116
	public float scaledLetterSpacing;

	// Token: 0x04000075 RID: 117
	private float _lineHeightOffset;

	// Token: 0x04000076 RID: 118
	private float _letterSpacing;
}
