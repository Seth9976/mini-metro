using System;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000051 RID: 81
	[AddComponentMenu("UI/Raw Image", 12)]
	[RequireComponent(typeof(CanvasRenderer))]
	public class RawImage : MaskableGraphic
	{
		// Token: 0x06000342 RID: 834 RVA: 0x0000F434 File Offset: 0x0000D634
		protected RawImage()
		{
			base.useLegacyMeshGeneration = false;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000F464 File Offset: 0x0000D664
		public override Texture mainTexture
		{
			get
			{
				if (!(this.m_Texture == null))
				{
					return this.m_Texture;
				}
				if (this.material != null && this.material.mainTexture != null)
				{
					return this.material.mainTexture;
				}
				return Graphic.s_WhiteTexture;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000F4B8 File Offset: 0x0000D6B8
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0000F4C0 File Offset: 0x0000D6C0
		public Texture texture
		{
			get
			{
				return this.m_Texture;
			}
			set
			{
				if (this.m_Texture == value)
				{
					return;
				}
				this.m_Texture = value;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000F4EC File Offset: 0x0000D6EC
		public Rect uvRect
		{
			get
			{
				return this.m_UVRect;
			}
			set
			{
				if (this.m_UVRect == value)
				{
					return;
				}
				this.m_UVRect = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000F50C File Offset: 0x0000D70C
		public override void SetNativeSize()
		{
			Texture mainTexture = this.mainTexture;
			if (mainTexture != null)
			{
				int num = Mathf.RoundToInt((float)mainTexture.width * this.uvRect.width);
				int num2 = Mathf.RoundToInt((float)mainTexture.height * this.uvRect.height);
				base.rectTransform.anchorMax = base.rectTransform.anchorMin;
				base.rectTransform.sizeDelta = new Vector2((float)num, (float)num2);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000F58C File Offset: 0x0000D78C
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			Texture mainTexture = this.mainTexture;
			vh.Clear();
			if (mainTexture != null)
			{
				Rect pixelAdjustedRect = base.GetPixelAdjustedRect();
				Vector4 vector = new Vector4(pixelAdjustedRect.x, pixelAdjustedRect.y, pixelAdjustedRect.x + pixelAdjustedRect.width, pixelAdjustedRect.y + pixelAdjustedRect.height);
				float num = (float)mainTexture.width * mainTexture.texelSize.x;
				float num2 = (float)mainTexture.height * mainTexture.texelSize.y;
				Color color = this.color;
				vh.AddVert(new Vector3(vector.x, vector.y), color, new Vector2(this.m_UVRect.xMin * num, this.m_UVRect.yMin * num2));
				vh.AddVert(new Vector3(vector.x, vector.w), color, new Vector2(this.m_UVRect.xMin * num, this.m_UVRect.yMax * num2));
				vh.AddVert(new Vector3(vector.z, vector.w), color, new Vector2(this.m_UVRect.xMax * num, this.m_UVRect.yMax * num2));
				vh.AddVert(new Vector3(vector.z, vector.y), color, new Vector2(this.m_UVRect.xMax * num, this.m_UVRect.yMin * num2));
				vh.AddTriangle(0, 1, 2);
				vh.AddTriangle(2, 3, 0);
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000829E File Offset: 0x0000649E
		protected override void OnDidApplyAnimationProperties()
		{
			this.SetMaterialDirty();
			this.SetVerticesDirty();
			base.SetRaycastDirty();
		}

		// Token: 0x04000184 RID: 388
		[SerializeField]
		[FormerlySerializedAs("m_Tex")]
		private Texture m_Texture;

		// Token: 0x04000185 RID: 389
		[SerializeField]
		private Rect m_UVRect = new Rect(0f, 0f, 1f, 1f);
	}
}
