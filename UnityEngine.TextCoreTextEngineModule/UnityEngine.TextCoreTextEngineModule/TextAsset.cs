using System;
using UnityEngine.Serialization;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000019 RID: 25
	[ExcludeFromObjectFactory]
	[Serializable]
	public abstract class TextAsset : ScriptableObject
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00007BE8 File Offset: 0x00005DE8
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00007C00 File Offset: 0x00005E00
		public string version
		{
			get
			{
				return this.m_Version;
			}
			internal set
			{
				this.m_Version = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00007C0C File Offset: 0x00005E0C
		public int instanceID
		{
			get
			{
				bool flag = this.m_InstanceID == 0;
				if (flag)
				{
					this.m_InstanceID = base.GetInstanceID();
				}
				return this.m_InstanceID;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00007C40 File Offset: 0x00005E40
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00007C76 File Offset: 0x00005E76
		public int hashCode
		{
			get
			{
				bool flag = this.m_HashCode == 0;
				if (flag)
				{
					this.m_HashCode = TextUtilities.GetHashCodeCaseInSensitive(base.name);
				}
				return this.m_HashCode;
			}
			set
			{
				this.m_HashCode = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00007C7F File Offset: 0x00005E7F
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00007C87 File Offset: 0x00005E87
		public Material material
		{
			get
			{
				return this.m_Material;
			}
			set
			{
				this.m_Material = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00007C90 File Offset: 0x00005E90
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00007CE1 File Offset: 0x00005EE1
		public int materialHashCode
		{
			get
			{
				bool flag = this.m_MaterialHashCode == 0;
				if (flag)
				{
					bool flag2 = this.m_Material == null;
					if (flag2)
					{
						return 0;
					}
					this.m_MaterialHashCode = TextUtilities.GetHashCodeCaseInSensitive(this.m_Material.name);
				}
				return this.m_MaterialHashCode;
			}
			set
			{
				this.m_MaterialHashCode = value;
			}
		}

		// Token: 0x040000C0 RID: 192
		[SerializeField]
		internal string m_Version;

		// Token: 0x040000C1 RID: 193
		internal int m_InstanceID;

		// Token: 0x040000C2 RID: 194
		internal int m_HashCode;

		// Token: 0x040000C3 RID: 195
		[SerializeField]
		[FormerlySerializedAs("material")]
		internal Material m_Material;

		// Token: 0x040000C4 RID: 196
		internal int m_MaterialHashCode;
	}
}
