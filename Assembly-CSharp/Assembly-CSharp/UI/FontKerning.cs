using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003AF RID: 943
	public class FontKerning : MonoBehaviour
	{
		// Token: 0x060026DE RID: 9950 RVA: 0x000EE1C0 File Offset: 0x000EC3C0
		public static float GetLetterSpacing(int fontSize)
		{
			float num;
			float num2;
			if (fontSize == 110)
			{
				num = FontKerning.s_instance.H1SdSpacing;
				num2 = FontKerning.s_instance.H1HdSpacing;
			}
			else if (fontSize > 38)
			{
				num = FontKerning.s_instance.H2SdSpacing;
				num2 = FontKerning.s_instance.H2HdSpacing;
			}
			else if (fontSize > 28)
			{
				num = FontKerning.s_instance.H3SdSpacing;
				num2 = FontKerning.s_instance.H3HdSpacing;
			}
			else if (fontSize > 15)
			{
				num = FontKerning.s_instance.BodySdSpacing;
				num2 = FontKerning.s_instance.BodyHdSpacing;
			}
			else
			{
				num = FontKerning.s_instance.SmallBodySdSpacing;
				num2 = FontKerning.s_instance.SmallBodyHdSpacing;
			}
			if (Futile.resourceScale <= 1f && fontSize != 110)
			{
				if (fontSize > 38)
				{
					num = FontKerning.s_instance.H2MicroSpacing;
				}
				else if (fontSize > 28)
				{
					num = FontKerning.s_instance.H3MicroSpacing;
				}
				else if (fontSize > 15)
				{
					num = FontKerning.s_instance.BodyMicroSpacing;
				}
				else
				{
					num = FontKerning.s_instance.SmallBodyMicroSpacing;
				}
			}
			float num3 = Futile.resourceScale - 1f;
			return ((1f - num3) * num + num3 * num2) * ((float)fontSize / 100f);
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x000EE2CC File Offset: 0x000EC4CC
		public static void AdjustKernings(List<FKerningInfo> kernings, float kerningScale, Dictionary<uint, FCharInfo> charactersPresent)
		{
			foreach (CharacterPairKerning characterPairKerning in FontKerning.s_instance.pairAdjustments)
			{
				float num = characterPairKerning.adjustment * kerningScale;
				bool flag = false;
				foreach (FKerningInfo fkerningInfo in kernings)
				{
					if (fkerningInfo.first == (int)characterPairKerning.first && fkerningInfo.second == (int)characterPairKerning.second)
					{
						fkerningInfo.amount += num;
						flag = true;
						break;
					}
				}
				if (!flag && charactersPresent.ContainsKey((uint)characterPairKerning.first) && charactersPresent.ContainsKey((uint)characterPairKerning.second))
				{
					kernings.Add(new FKerningInfo
					{
						first = (int)characterPairKerning.first,
						second = (int)characterPairKerning.second,
						amount = characterPairKerning.adjustment
					});
				}
			}
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x000EE3E4 File Offset: 0x000EC5E4
		private void Awake()
		{
			FontKerning.s_instance = this;
		}

		// Token: 0x04001A64 RID: 6756
		[SerializeField]
		private float H1SdSpacing = -5f;

		// Token: 0x04001A65 RID: 6757
		[SerializeField]
		private float H1HdSpacing = -4f;

		// Token: 0x04001A66 RID: 6758
		[SerializeField]
		private float H2MicroSpacing = -4f;

		// Token: 0x04001A67 RID: 6759
		[SerializeField]
		private float H2SdSpacing = -2f;

		// Token: 0x04001A68 RID: 6760
		[SerializeField]
		private float H2HdSpacing = -2.5f;

		// Token: 0x04001A69 RID: 6761
		[SerializeField]
		private float H3MicroSpacing = -4f;

		// Token: 0x04001A6A RID: 6762
		[SerializeField]
		private float H3SdSpacing = -3f;

		// Token: 0x04001A6B RID: 6763
		[SerializeField]
		private float H3HdSpacing = -3f;

		// Token: 0x04001A6C RID: 6764
		[SerializeField]
		private float BodyMicroSpacing = -4f;

		// Token: 0x04001A6D RID: 6765
		[SerializeField]
		private float BodySdSpacing;

		// Token: 0x04001A6E RID: 6766
		[SerializeField]
		private float BodyHdSpacing;

		// Token: 0x04001A6F RID: 6767
		[SerializeField]
		private float SmallBodyMicroSpacing = -3f;

		// Token: 0x04001A70 RID: 6768
		[SerializeField]
		private float SmallBodySdSpacing;

		// Token: 0x04001A71 RID: 6769
		[SerializeField]
		private float SmallBodyHdSpacing;

		// Token: 0x04001A72 RID: 6770
		[SerializeField]
		private List<CharacterPairKerning> pairAdjustments = new List<CharacterPairKerning>();

		// Token: 0x04001A73 RID: 6771
		private static FontKerning s_instance;
	}
}
