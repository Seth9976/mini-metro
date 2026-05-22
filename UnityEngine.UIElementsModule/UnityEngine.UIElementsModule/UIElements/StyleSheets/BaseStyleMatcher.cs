using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine.UIElements.StyleSheets.Syntax;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000415 RID: 1045
	internal abstract class BaseStyleMatcher
	{
		// Token: 0x06001BB6 RID: 7094
		protected abstract bool MatchKeyword(string keyword);

		// Token: 0x06001BB7 RID: 7095
		protected abstract bool MatchNumber();

		// Token: 0x06001BB8 RID: 7096
		protected abstract bool MatchInteger();

		// Token: 0x06001BB9 RID: 7097
		protected abstract bool MatchLength();

		// Token: 0x06001BBA RID: 7098
		protected abstract bool MatchPercentage();

		// Token: 0x06001BBB RID: 7099
		protected abstract bool MatchColor();

		// Token: 0x06001BBC RID: 7100
		protected abstract bool MatchResource();

		// Token: 0x06001BBD RID: 7101
		protected abstract bool MatchUrl();

		// Token: 0x06001BBE RID: 7102
		protected abstract bool MatchTime();

		// Token: 0x06001BBF RID: 7103
		protected abstract bool MatchAngle();

		// Token: 0x06001BC0 RID: 7104
		protected abstract bool MatchCustomIdent();

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001BC1 RID: 7105
		public abstract int valueCount { get; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001BC2 RID: 7106
		public abstract bool isCurrentVariable { get; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001BC3 RID: 7107
		public abstract bool isCurrentComma { get; }

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x000832EF File Offset: 0x000814EF
		public bool hasCurrent
		{
			get
			{
				return this.m_CurrentContext.valueIndex < this.valueCount;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x00083304 File Offset: 0x00081504
		// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x00083311 File Offset: 0x00081511
		public int currentIndex
		{
			get
			{
				return this.m_CurrentContext.valueIndex;
			}
			set
			{
				this.m_CurrentContext.valueIndex = value;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x0008331F File Offset: 0x0008151F
		// (set) Token: 0x06001BC8 RID: 7112 RVA: 0x0008332C File Offset: 0x0008152C
		public int matchedVariableCount
		{
			get
			{
				return this.m_CurrentContext.matchedVariableCount;
			}
			set
			{
				this.m_CurrentContext.matchedVariableCount = value;
			}
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x0008333A File Offset: 0x0008153A
		protected void Initialize()
		{
			this.m_CurrentContext = default(BaseStyleMatcher.MatchContext);
			this.m_ContextStack.Clear();
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x00083358 File Offset: 0x00081558
		public void MoveNext()
		{
			bool flag = this.currentIndex + 1 <= this.valueCount;
			if (flag)
			{
				int currentIndex = this.currentIndex;
				this.currentIndex = currentIndex + 1;
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00083390 File Offset: 0x00081590
		public void SaveContext()
		{
			this.m_ContextStack.Push(this.m_CurrentContext);
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000833A5 File Offset: 0x000815A5
		public void RestoreContext()
		{
			this.m_CurrentContext = this.m_ContextStack.Pop();
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x000833B9 File Offset: 0x000815B9
		public void DropContext()
		{
			this.m_ContextStack.Pop();
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000833C8 File Offset: 0x000815C8
		protected bool Match(Expression exp)
		{
			bool flag = exp.multiplier.type == ExpressionMultiplierType.None;
			bool flag2;
			if (flag)
			{
				flag2 = this.MatchExpression(exp);
			}
			else
			{
				Debug.Assert(exp.multiplier.type != ExpressionMultiplierType.GroupAtLeastOne, "'!' multiplier in syntax expression is not supported");
				flag2 = this.MatchExpressionWithMultiplier(exp);
			}
			return flag2;
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x00083424 File Offset: 0x00081624
		private bool MatchExpression(Expression exp)
		{
			bool flag = false;
			bool flag2 = exp.type == ExpressionType.Combinator;
			if (flag2)
			{
				flag = this.MatchCombinator(exp);
			}
			else
			{
				bool isCurrentVariable = this.isCurrentVariable;
				if (isCurrentVariable)
				{
					flag = true;
					int matchedVariableCount = this.matchedVariableCount;
					this.matchedVariableCount = matchedVariableCount + 1;
				}
				else
				{
					bool flag3 = exp.type == ExpressionType.Data;
					if (flag3)
					{
						flag = this.MatchDataType(exp);
					}
					else
					{
						bool flag4 = exp.type == ExpressionType.Keyword;
						if (flag4)
						{
							flag = this.MatchKeyword(exp.keyword);
						}
					}
				}
				bool flag5 = flag;
				if (flag5)
				{
					this.MoveNext();
				}
			}
			bool flag6 = !flag && !this.hasCurrent && this.matchedVariableCount > 0;
			if (flag6)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x000834E0 File Offset: 0x000816E0
		private bool MatchExpressionWithMultiplier(Expression exp)
		{
			bool flag = exp.multiplier.type == ExpressionMultiplierType.OneOrMoreComma;
			bool flag2 = true;
			int min = exp.multiplier.min;
			int max = exp.multiplier.max;
			int num = 0;
			int num2 = 0;
			while (flag2 && this.hasCurrent && num2 < max)
			{
				flag2 = this.MatchExpression(exp);
				bool flag3 = flag2;
				if (flag3)
				{
					num++;
					bool flag4 = flag;
					if (flag4)
					{
						bool flag5 = !this.isCurrentComma;
						if (flag5)
						{
							break;
						}
						this.MoveNext();
					}
				}
				num2++;
			}
			flag2 = num >= min && num <= max;
			bool flag6 = !flag2 && num <= max && this.matchedVariableCount > 0;
			if (flag6)
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x000835AC File Offset: 0x000817AC
		private bool MatchGroup(Expression exp)
		{
			Debug.Assert(exp.subExpressions.Length == 1, "Group has invalid number of sub expressions");
			Expression expression = exp.subExpressions[0];
			return this.Match(expression);
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x000835E4 File Offset: 0x000817E4
		private bool MatchCombinator(Expression exp)
		{
			this.SaveContext();
			bool flag = false;
			switch (exp.combinator)
			{
			case ExpressionCombinator.Or:
				flag = this.MatchOr(exp);
				break;
			case ExpressionCombinator.OrOr:
				flag = this.MatchOrOr(exp);
				break;
			case ExpressionCombinator.AndAnd:
				flag = this.MatchAndAnd(exp);
				break;
			case ExpressionCombinator.Juxtaposition:
				flag = this.MatchJuxtaposition(exp);
				break;
			case ExpressionCombinator.Group:
				flag = this.MatchGroup(exp);
				break;
			}
			bool flag2 = flag;
			if (flag2)
			{
				this.DropContext();
			}
			else
			{
				this.RestoreContext();
			}
			return flag;
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x00083674 File Offset: 0x00081874
		private bool MatchOr(Expression exp)
		{
			BaseStyleMatcher.MatchContext matchContext = default(BaseStyleMatcher.MatchContext);
			int num = 0;
			for (int i = 0; i < exp.subExpressions.Length; i++)
			{
				this.SaveContext();
				int currentIndex = this.currentIndex;
				bool flag = this.Match(exp.subExpressions[i]);
				int num2 = this.currentIndex - currentIndex;
				bool flag2 = flag && num2 > num;
				if (flag2)
				{
					num = num2;
					matchContext = this.m_CurrentContext;
				}
				this.RestoreContext();
			}
			bool flag3 = num > 0;
			bool flag4;
			if (flag3)
			{
				this.m_CurrentContext = matchContext;
				flag4 = true;
			}
			else
			{
				flag4 = false;
			}
			return flag4;
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x00083714 File Offset: 0x00081914
		private bool MatchOrOr(Expression exp)
		{
			int num = this.MatchMany(exp);
			return num > 0;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x00083734 File Offset: 0x00081934
		private bool MatchAndAnd(Expression exp)
		{
			int num = this.MatchMany(exp);
			int num2 = exp.subExpressions.Length;
			return num == num2;
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x0008375C File Offset: 0x0008195C
		private unsafe int MatchMany(Expression exp)
		{
			BaseStyleMatcher.MatchContext matchContext = default(BaseStyleMatcher.MatchContext);
			int num = 0;
			int num2 = -1;
			int num3 = exp.subExpressions.Length;
			int* ptr;
			checked
			{
				ptr = stackalloc int[unchecked((UIntPtr)num3) * 4];
			}
			do
			{
				this.SaveContext();
				num2++;
				for (int i = 0; i < num3; i++)
				{
					int num4 = ((num2 > 0) ? ((num2 + i) % num3) : i);
					ptr[i] = num4;
				}
				int num5 = this.MatchManyByOrder(exp, ptr);
				bool flag = num5 > num;
				if (flag)
				{
					num = num5;
					matchContext = this.m_CurrentContext;
				}
				this.RestoreContext();
			}
			while (num < num3 && num2 < num3);
			bool flag2 = num > 0;
			if (flag2)
			{
				this.m_CurrentContext = matchContext;
			}
			return num;
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x0008381C File Offset: 0x00081A1C
		private unsafe int MatchManyByOrder(Expression exp, int* matchOrder)
		{
			int num = exp.subExpressions.Length;
			int* ptr;
			int num2;
			int num3;
			int num4;
			checked
			{
				ptr = stackalloc int[unchecked((UIntPtr)num) * 4];
				num2 = 0;
				num3 = 0;
				num4 = 0;
			}
			while (num4 < num && num2 + num3 < num)
			{
				int num5 = matchOrder[num4];
				bool flag = false;
				for (int i = 0; i < num2; i++)
				{
					bool flag2 = ptr[i] == num5;
					if (flag2)
					{
						flag = true;
						break;
					}
				}
				bool flag3 = false;
				bool flag4 = !flag;
				if (flag4)
				{
					flag3 = this.Match(exp.subExpressions[num5]);
				}
				bool flag5 = flag3;
				if (flag5)
				{
					bool flag6 = num3 == this.matchedVariableCount;
					if (flag6)
					{
						ptr[num2] = num5;
						num2++;
					}
					else
					{
						num3 = this.matchedVariableCount;
					}
					num4 = 0;
				}
				else
				{
					num4++;
				}
			}
			return num2 + num3;
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x00083908 File Offset: 0x00081B08
		private bool MatchJuxtaposition(Expression exp)
		{
			bool flag = true;
			int num = 0;
			while (flag && num < exp.subExpressions.Length)
			{
				flag = this.Match(exp.subExpressions[num]);
				num++;
			}
			return flag;
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x0008394C File Offset: 0x00081B4C
		private bool MatchDataType(Expression exp)
		{
			bool flag = false;
			bool hasCurrent = this.hasCurrent;
			if (hasCurrent)
			{
				switch (exp.dataType)
				{
				case DataType.Number:
					flag = this.MatchNumber();
					break;
				case DataType.Integer:
					flag = this.MatchInteger();
					break;
				case DataType.Length:
					flag = this.MatchLength();
					break;
				case DataType.Percentage:
					flag = this.MatchPercentage();
					break;
				case DataType.Color:
					flag = this.MatchColor();
					break;
				case DataType.Resource:
					flag = this.MatchResource();
					break;
				case DataType.Url:
					flag = this.MatchUrl();
					break;
				case DataType.Time:
					flag = this.MatchTime();
					break;
				case DataType.Angle:
					flag = this.MatchAngle();
					break;
				case DataType.CustomIdent:
					flag = this.MatchCustomIdent();
					break;
				}
			}
			return flag;
		}

		// Token: 0x04000FC3 RID: 4035
		protected static readonly Regex s_CustomIdentRegex = new Regex("^-?[_a-z][_a-z0-9-]*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04000FC4 RID: 4036
		private Stack<BaseStyleMatcher.MatchContext> m_ContextStack = new Stack<BaseStyleMatcher.MatchContext>();

		// Token: 0x04000FC5 RID: 4037
		private BaseStyleMatcher.MatchContext m_CurrentContext;

		// Token: 0x02000416 RID: 1046
		private struct MatchContext
		{
			// Token: 0x04000FC6 RID: 4038
			public int valueIndex;

			// Token: 0x04000FC7 RID: 4039
			public int matchedVariableCount;
		}
	}
}
