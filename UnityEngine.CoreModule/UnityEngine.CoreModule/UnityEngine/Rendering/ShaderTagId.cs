using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000275 RID: 629
	public struct ShaderTagId : IEquatable<ShaderTagId>
	{
		// Token: 0x0600092F RID: 2351 RVA: 0x000155DA File Offset: 0x000137DA
		public ShaderTagId(string name)
		{
			this.m_Id = Shader.TagToID(name);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x000155EC File Offset: 0x000137EC
		public override bool Equals(object obj)
		{
			return obj is ShaderTagId && this.Equals((ShaderTagId)obj);
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00015618 File Offset: 0x00013818
		public bool Equals(ShaderTagId other)
		{
			return this.m_Id == other.m_Id;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00015638 File Offset: 0x00013838
		public override int GetHashCode()
		{
			int num = 2079669542;
			return num * -1521134295 + this.m_Id.GetHashCode();
		}

		// Token: 0x0400070D RID: 1805
		private int m_Id;
	}
}
