using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001BA RID: 442
	internal class SelectorActiveAxis : ActiveAxis
	{
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x00083B7B File Offset: 0x00081D7B
		public int lastDepth
		{
			get
			{
				if (this.KSpointer != 0)
				{
					return ((KSStruct)this.KSs[this.KSpointer - 1]).depth;
				}
				return -1;
			}
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x00083BA4 File Offset: 0x00081DA4
		public SelectorActiveAxis(Asttree axisTree, ConstraintStruct cs)
			: base(axisTree)
		{
			this.KSs = new ArrayList();
			this.cs = cs;
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x00083BBF File Offset: 0x00081DBF
		public override bool EndElement(string localname, string URN)
		{
			base.EndElement(localname, URN);
			return this.KSpointer > 0 && base.CurrentDepth == this.lastDepth;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00083BE4 File Offset: 0x00081DE4
		public int PushKS(int errline, int errcol)
		{
			KeySequence keySequence = new KeySequence(this.cs.TableDim, errline, errcol);
			KSStruct ksstruct;
			if (this.KSpointer < this.KSs.Count)
			{
				ksstruct = (KSStruct)this.KSs[this.KSpointer];
				ksstruct.ks = keySequence;
				for (int i = 0; i < this.cs.TableDim; i++)
				{
					ksstruct.fields[i].Reactivate(keySequence);
				}
			}
			else
			{
				ksstruct = new KSStruct(keySequence, this.cs.TableDim);
				for (int j = 0; j < this.cs.TableDim; j++)
				{
					ksstruct.fields[j] = new LocatedActiveAxis(this.cs.constraint.Fields[j], keySequence, j);
					this.cs.axisFields.Add(ksstruct.fields[j]);
				}
				this.KSs.Add(ksstruct);
			}
			ksstruct.depth = base.CurrentDepth - 1;
			int kspointer = this.KSpointer;
			this.KSpointer = kspointer + 1;
			return kspointer;
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00083CEC File Offset: 0x00081EEC
		public KeySequence PopKS()
		{
			ArrayList kss = this.KSs;
			int num = this.KSpointer - 1;
			this.KSpointer = num;
			return ((KSStruct)kss[num]).ks;
		}

		// Token: 0x040008E7 RID: 2279
		private ConstraintStruct cs;

		// Token: 0x040008E8 RID: 2280
		private ArrayList KSs;

		// Token: 0x040008E9 RID: 2281
		private int KSpointer;
	}
}
