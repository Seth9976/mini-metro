using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200029E RID: 670
	public struct Scale : IEquatable<Scale>
	{
		// Token: 0x06001345 RID: 4933 RVA: 0x00055B04 File Offset: 0x00053D04
		public Scale(Vector3 scale)
		{
			bool flag = !Mathf.Approximately(1f, scale.z);
			if (flag)
			{
				Debug.LogWarning("Assigning Z scale different than 1.0f, this is not yet supported. Forcing the value to 1.0f.");
				scale.z = 1f;
			}
			this.m_Scale = scale;
			this.m_IsNone = false;
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x00055B50 File Offset: 0x00053D50
		internal static Scale Initial()
		{
			return new Scale(Vector3.one);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00055B6C File Offset: 0x00053D6C
		public static Scale None()
		{
			Scale scale = Scale.Initial();
			scale.m_IsNone = true;
			return scale;
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x00055B8D File Offset: 0x00053D8D
		public Vector3 value
		{
			get
			{
				return this.m_Scale;
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00055B98 File Offset: 0x00053D98
		public static bool operator ==(Scale lhs, Scale rhs)
		{
			return lhs.m_Scale == rhs.m_Scale;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00055BBC File Offset: 0x00053DBC
		public static bool operator !=(Scale lhs, Scale rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00055BD8 File Offset: 0x00053DD8
		public bool Equals(Scale other)
		{
			return other == this;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00055BF8 File Offset: 0x00053DF8
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is Scale)
			{
				Scale scale = (Scale)obj;
				flag = this.Equals(scale);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00055C24 File Offset: 0x00053E24
		public override int GetHashCode()
		{
			return this.m_Scale.GetHashCode() * 793;
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00055C50 File Offset: 0x00053E50
		public override string ToString()
		{
			return this.m_Scale.ToString();
		}

		// Token: 0x04000991 RID: 2449
		private Vector3 m_Scale;

		// Token: 0x04000992 RID: 2450
		private bool m_IsNone;
	}
}
