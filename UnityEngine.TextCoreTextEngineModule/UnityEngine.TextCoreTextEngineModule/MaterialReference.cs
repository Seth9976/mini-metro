using System;
using System.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000011 RID: 17
	internal struct MaterialReference
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00006698 File Offset: 0x00004898
		public MaterialReference(int index, FontAsset fontAsset, SpriteAsset spriteAsset, Material material, float padding)
		{
			this.index = index;
			this.fontAsset = fontAsset;
			this.spriteAsset = spriteAsset;
			this.material = material;
			this.isDefaultMaterial = material.GetInstanceID() == fontAsset.material.GetInstanceID();
			this.isFallbackMaterial = false;
			this.fallbackMaterial = null;
			this.padding = padding;
			this.referenceCount = 0;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000066FC File Offset: 0x000048FC
		public static int AddMaterialReference(Material material, FontAsset fontAsset, ref MaterialReference[] materialReferences, Dictionary<int, int> materialReferenceIndexLookup)
		{
			int instanceID = material.GetInstanceID();
			int count;
			bool flag = materialReferenceIndexLookup.TryGetValue(instanceID, out count);
			int num;
			if (flag)
			{
				num = count;
			}
			else
			{
				count = materialReferenceIndexLookup.Count;
				materialReferenceIndexLookup[instanceID] = count;
				bool flag2 = count >= materialReferences.Length;
				if (flag2)
				{
					Array.Resize<MaterialReference>(ref materialReferences, Mathf.NextPowerOfTwo(count + 1));
				}
				materialReferences[count].index = count;
				materialReferences[count].fontAsset = fontAsset;
				materialReferences[count].spriteAsset = null;
				materialReferences[count].material = material;
				materialReferences[count].isDefaultMaterial = instanceID == fontAsset.material.GetInstanceID();
				materialReferences[count].referenceCount = 0;
				num = count;
			}
			return num;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000067BC File Offset: 0x000049BC
		public static int AddMaterialReference(Material material, SpriteAsset spriteAsset, ref MaterialReference[] materialReferences, Dictionary<int, int> materialReferenceIndexLookup)
		{
			int instanceID = material.GetInstanceID();
			int count;
			bool flag = materialReferenceIndexLookup.TryGetValue(instanceID, out count);
			int num;
			if (flag)
			{
				num = count;
			}
			else
			{
				count = materialReferenceIndexLookup.Count;
				materialReferenceIndexLookup[instanceID] = count;
				bool flag2 = count >= materialReferences.Length;
				if (flag2)
				{
					Array.Resize<MaterialReference>(ref materialReferences, Mathf.NextPowerOfTwo(count + 1));
				}
				materialReferences[count].index = count;
				materialReferences[count].fontAsset = materialReferences[0].fontAsset;
				materialReferences[count].spriteAsset = spriteAsset;
				materialReferences[count].material = material;
				materialReferences[count].isDefaultMaterial = true;
				materialReferences[count].referenceCount = 0;
				num = count;
			}
			return num;
		}

		// Token: 0x04000092 RID: 146
		public int index;

		// Token: 0x04000093 RID: 147
		public FontAsset fontAsset;

		// Token: 0x04000094 RID: 148
		public SpriteAsset spriteAsset;

		// Token: 0x04000095 RID: 149
		public Material material;

		// Token: 0x04000096 RID: 150
		public bool isDefaultMaterial;

		// Token: 0x04000097 RID: 151
		public bool isFallbackMaterial;

		// Token: 0x04000098 RID: 152
		public Material fallbackMaterial;

		// Token: 0x04000099 RID: 153
		public float padding;

		// Token: 0x0400009A RID: 154
		public int referenceCount;
	}
}
