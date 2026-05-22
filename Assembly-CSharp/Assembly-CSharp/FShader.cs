using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class FShader
{
	// Token: 0x06000105 RID: 261 RVA: 0x00006C57 File Offset: 0x00004E57
	private FShader()
	{
		throw new NotSupportedException("Use FShader.CreateShader() instead");
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00006C69 File Offset: 0x00004E69
	protected FShader(string name, Shader shader, int index)
	{
		this.index = index;
		this.name = name;
		this.shader = shader;
		if (shader == null)
		{
			throw new FutileException("Couldn't find Futile shader '" + name + "'");
		}
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00006CA8 File Offset: 0x00004EA8
	public static void Init()
	{
		FShader.Basic = FShader.CreateShader("Basic", Shader.Find("Futile/Basic"));
		FShader.Textured = FShader.CreateShader("Textured", Shader.Find("Futile/Textured"));
		FShader.Additive = FShader.CreateShader("Additive", Shader.Find("Futile/Additive"));
		FShader.AdditiveColor = FShader.CreateShader("AdditiveColor", Shader.Find("Futile/AdditiveColor"));
		FShader.Solid = FShader.CreateShader("Solid", Shader.Find("Futile/Solid"));
		FShader.SolidColored = FShader.CreateShader("SolidColored", Shader.Find("Futile/SolidColored"));
		FShader.Mask = FShader.CreateShader("Mask", Shader.Find("Futile/Mask"));
		FShader.AlphaMask = FShader.CreateShader("AlphaMask", Shader.Find("Futile/AlphaMask"));
		FShader.Canvas = FShader.CreateShader("Canvas", Shader.Find("Futile/Canvas"));
		FShader.InstancedSprite = FShader.CreateShader("InstancedSprite", Shader.Find("Futile/InstancedSprite"));
		FShader.AlphaFringe = new AlphaFringeShader("AlphaFringe", "Futile/AlphaFringe", FShader._nextShaderIndex++);
		FShader._shaders.Add(FShader.AlphaFringe);
		FShader.AlphaFringeMasked = new AlphaFringeShader("AlphaFringeMasked", "Futile/AlphaFringeMasked", FShader._nextShaderIndex++);
		FShader._shaders.Add(FShader.AlphaFringeMasked);
		FShader.Multiplicative = new MultiplicativeShader("Multiplicative", "Futile/Multiplicative", FShader._nextShaderIndex++);
		FShader._shaders.Add(FShader.Multiplicative);
		FShader.defaultShader = FShader.Basic;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00006E4C File Offset: 0x0000504C
	public static FShader CreateShader(string shaderShortName, Shader shader)
	{
		for (int i = 0; i < FShader._shaders.Count; i++)
		{
			if (FShader._shaders[i].name == shaderShortName)
			{
				return FShader._shaders[i];
			}
		}
		FShader fshader = new FShader(shaderShortName, shader, FShader._nextShaderIndex++);
		FShader._shaders.Add(fshader);
		return fshader;
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Update(FFacetRenderLayer renderLayer)
	{
	}

	// Token: 0x040000B6 RID: 182
	public static FShader defaultShader;

	// Token: 0x040000B7 RID: 183
	public static FShader Basic;

	// Token: 0x040000B8 RID: 184
	public static FShader Textured;

	// Token: 0x040000B9 RID: 185
	public static FShader Additive;

	// Token: 0x040000BA RID: 186
	public static FShader AdditiveColor;

	// Token: 0x040000BB RID: 187
	public static MultiplicativeShader Multiplicative;

	// Token: 0x040000BC RID: 188
	public static FShader Solid;

	// Token: 0x040000BD RID: 189
	public static FShader SolidColored;

	// Token: 0x040000BE RID: 190
	public static FShader AlphaFringe;

	// Token: 0x040000BF RID: 191
	public static FShader AlphaFringeMasked;

	// Token: 0x040000C0 RID: 192
	public static FShader Mask;

	// Token: 0x040000C1 RID: 193
	public static FShader AlphaMask;

	// Token: 0x040000C2 RID: 194
	public static FShader Canvas;

	// Token: 0x040000C3 RID: 195
	public static FShader InstancedSprite;

	// Token: 0x040000C4 RID: 196
	private static int _nextShaderIndex = 0;

	// Token: 0x040000C5 RID: 197
	private static List<FShader> _shaders = new List<FShader>();

	// Token: 0x040000C6 RID: 198
	public int index;

	// Token: 0x040000C7 RID: 199
	public string name;

	// Token: 0x040000C8 RID: 200
	public Shader shader;
}
