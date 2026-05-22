using System;
using Metro;
using UnityEngine;

// Token: 0x02000173 RID: 371
public class FSpriteMesh
{
	// Token: 0x060010E3 RID: 4323 RVA: 0x00061914 File Offset: 0x0005FB14
	public FSpriteMesh(string elementName)
	{
		this.element = Futile.atlasManager.GetElementWithName(elementName);
		global::Metro.Debug.Assert(this.element != null);
		Vector2 vector = new Vector2(0.5f, 0.5f);
		this.mesh = new Mesh();
		Vector3[] array = new Vector3[4];
		float x = this.element.sourceSize.x;
		float y = this.element.sourceSize.y;
		float num = -vector.x * x;
		float num2 = -vector.y * y;
		float width = this.element.sourceRect.width;
		float height = this.element.sourceRect.height;
		float num3 = num + this.element.sourceRect.x;
		float num4 = num2 + (y - this.element.sourceRect.y - this.element.sourceRect.height);
		array[0].Set(num3, num4 + height, 0f);
		array[1].Set(num3 + width, num4 + height, 0f);
		array[2].Set(num3 + width, num4, 0f);
		array[3].Set(num3, num4, 0f);
		Vector2[] array2 = new Vector2[]
		{
			this.element.uvTopLeft,
			this.element.uvTopRight,
			this.element.uvBottomRight,
			this.element.uvBottomLeft
		};
		int[] array3 = new int[] { 0, 1, 2, 0, 2, 3 };
		this.mesh.vertices = array;
		this.mesh.uv = array2;
		this.mesh.triangles = array3;
	}

	// Token: 0x170004CC RID: 1228
	// (get) Token: 0x060010E4 RID: 4324 RVA: 0x00061AF9 File Offset: 0x0005FCF9
	public string Id
	{
		get
		{
			return this.element.name;
		}
	}

	// Token: 0x170004CD RID: 1229
	// (get) Token: 0x060010E5 RID: 4325 RVA: 0x00061B06 File Offset: 0x0005FD06
	public float Width
	{
		get
		{
			return this.element.sourceSize.x;
		}
	}

	// Token: 0x170004CE RID: 1230
	// (get) Token: 0x060010E6 RID: 4326 RVA: 0x00061B18 File Offset: 0x0005FD18
	public float Height
	{
		get
		{
			return this.element.sourceSize.y;
		}
	}

	// Token: 0x170004CF RID: 1231
	// (get) Token: 0x060010E7 RID: 4327 RVA: 0x00061B2A File Offset: 0x0005FD2A
	public Texture Texture
	{
		get
		{
			return this.element.atlas.texture;
		}
	}

	// Token: 0x170004D0 RID: 1232
	// (get) Token: 0x060010E8 RID: 4328 RVA: 0x00061B3C File Offset: 0x0005FD3C
	public Mesh Mesh
	{
		get
		{
			return this.mesh;
		}
	}

	// Token: 0x040009A9 RID: 2473
	private FAtlasElement element;

	// Token: 0x040009AA RID: 2474
	private Mesh mesh;
}
