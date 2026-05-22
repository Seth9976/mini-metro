using System;
using UnityEngine;

// Token: 0x02000055 RID: 85
public static class RXEase
{
	// Token: 0x060002DC RID: 732 RVA: 0x0000E914 File Offset: 0x0000CB14
	public static float QuadOut(float input)
	{
		return -input * (input - 2f);
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0000E920 File Offset: 0x0000CB20
	public static float QuadIn(float input)
	{
		return input * input;
	}

	// Token: 0x060002DE RID: 734 RVA: 0x0000E925 File Offset: 0x0000CB25
	public static float QuadInOut(float input)
	{
		if (input < 0.5f)
		{
			return 2f * input * input;
		}
		input = (input - 0.5f) * 2f;
		return 0.5f - 0.5f * input * (input - 2f);
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0000E95D File Offset: 0x0000CB5D
	public static float ExpoOut(float input)
	{
		return -Mathf.Pow(2f, -10f * input) + 1f;
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0000E977 File Offset: 0x0000CB77
	public static float ExpoIn(float input)
	{
		return Mathf.Pow(2f, 10f * (input - 1f));
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0000E990 File Offset: 0x0000CB90
	public static float ExpoInOut(float input)
	{
		if (input < 0.5f)
		{
			return Mathf.Pow(2f, 10f * (input * 2f - 1f)) * 0.5f;
		}
		return 0.5f + (-Mathf.Pow(2f, -20f * (input - 0.5f)) + 1f) * 0.5f;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x0000E9F3 File Offset: 0x0000CBF3
	public static float BackOut(float input)
	{
		return RXEase.BackOut(input, 1.7f);
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x0000EA00 File Offset: 0x0000CC00
	public static float BackOut(float input, float backAmount)
	{
		input -= 1f;
		return input * input * ((backAmount + 1f) * input + backAmount) + 1f;
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x0000EA20 File Offset: 0x0000CC20
	public static float BackIn(float input)
	{
		return RXEase.BackIn(input, 1.7f);
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0000EA2D File Offset: 0x0000CC2D
	public static float BackIn(float input, float backAmount)
	{
		return input * input * ((backAmount + 1f) * input - backAmount);
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x0000EA3E File Offset: 0x0000CC3E
	public static float BackInOut(float input)
	{
		return RXEase.BackInOut(input, 1.7f);
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x0000EA4B File Offset: 0x0000CC4B
	public static float BackInOut(float input, float backAmount)
	{
		if (input < 0.5f)
		{
			return RXEase.BackIn(input * 2f, backAmount) * 0.5f;
		}
		return 0.5f + RXEase.BackOut((input - 0.5f) * 2f, backAmount) * 0.5f;
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x0000EA88 File Offset: 0x0000CC88
	public static float SinInOut(float input)
	{
		return -0.5f * (Mathf.Cos(3.1415927f * input) - 1f);
	}
}
