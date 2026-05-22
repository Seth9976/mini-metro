using System;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020001BE RID: 446
	internal class KeySequence
	{
		// Token: 0x0600171E RID: 5918 RVA: 0x0008408B File Offset: 0x0008228B
		internal KeySequence(int dim, int line, int col)
		{
			this.dim = dim;
			this.ks = new TypedObject[dim];
			this.posline = line;
			this.poscol = col;
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x000840BB File Offset: 0x000822BB
		public int PosLine
		{
			get
			{
				return this.posline;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x000840C3 File Offset: 0x000822C3
		public int PosCol
		{
			get
			{
				return this.poscol;
			}
		}

		// Token: 0x17000595 RID: 1429
		public object this[int index]
		{
			get
			{
				return this.ks[index];
			}
			set
			{
				this.ks[index] = (TypedObject)value;
			}
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x000840E8 File Offset: 0x000822E8
		internal bool IsQualified()
		{
			for (int i = 0; i < this.ks.Length; i++)
			{
				if (this.ks[i] == null || this.ks[i].Value == null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00084124 File Offset: 0x00082324
		public override int GetHashCode()
		{
			if (this.hashcode != -1)
			{
				return this.hashcode;
			}
			this.hashcode = 0;
			for (int i = 0; i < this.ks.Length; i++)
			{
				this.ks[i].SetDecimal();
				if (this.ks[i].IsDecimal)
				{
					for (int j = 0; j < this.ks[i].Dim; j++)
					{
						this.hashcode += this.ks[i].Dvalue[j].GetHashCode();
					}
				}
				else
				{
					Array array = this.ks[i].Value as Array;
					if (array != null)
					{
						XmlAtomicValue[] array2 = array as XmlAtomicValue[];
						if (array2 != null)
						{
							for (int k = 0; k < array2.Length; k++)
							{
								this.hashcode += ((XmlAtomicValue)array2.GetValue(k)).TypedValue.GetHashCode();
							}
						}
						else
						{
							for (int l = 0; l < ((Array)this.ks[i].Value).Length; l++)
							{
								this.hashcode += ((Array)this.ks[i].Value).GetValue(l).GetHashCode();
							}
						}
					}
					else
					{
						this.hashcode += this.ks[i].Value.GetHashCode();
					}
				}
			}
			return this.hashcode;
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00084294 File Offset: 0x00082494
		public override bool Equals(object other)
		{
			KeySequence keySequence = (KeySequence)other;
			for (int i = 0; i < this.ks.Length; i++)
			{
				if (!this.ks[i].Equals(keySequence.ks[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x000842D8 File Offset: 0x000824D8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.ks[0].ToString());
			for (int i = 1; i < this.ks.Length; i++)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(this.ks[i].ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040008F5 RID: 2293
		private TypedObject[] ks;

		// Token: 0x040008F6 RID: 2294
		private int dim;

		// Token: 0x040008F7 RID: 2295
		private int hashcode = -1;

		// Token: 0x040008F8 RID: 2296
		private int posline;

		// Token: 0x040008F9 RID: 2297
		private int poscol;
	}
}
