using System;
using System.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.UIElements.StyleSheets.Syntax;

namespace UnityEngine.UIElements
{
	// Token: 0x020002FF RID: 767
	internal class StyleVariableResolver
	{
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x0005C47D File Offset: 0x0005A67D
		private StyleSheet currentSheet
		{
			get
			{
				return this.m_CurrentContext.sheet;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0005C48A File Offset: 0x0005A68A
		private StyleValueHandle[] currentHandles
		{
			get
			{
				return this.m_CurrentContext.handles;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x0005C497 File Offset: 0x0005A697
		public List<StylePropertyValue> resolvedValues
		{
			get
			{
				return this.m_ResolvedValues;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x0005C49F File Offset: 0x0005A69F
		// (set) Token: 0x0600157C RID: 5500 RVA: 0x0005C4A7 File Offset: 0x0005A6A7
		public StyleVariableContext variableContext { get; set; }

		// Token: 0x0600157D RID: 5501 RVA: 0x0005C4B0 File Offset: 0x0005A6B0
		public void Init(StyleProperty property, StyleSheet sheet, StyleValueHandle[] handles)
		{
			this.m_ResolvedValues.Clear();
			this.m_ContextStack.Clear();
			this.m_Property = property;
			this.PushContext(sheet, handles);
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x0005C4DC File Offset: 0x0005A6DC
		private void PushContext(StyleSheet sheet, StyleValueHandle[] handles)
		{
			this.m_CurrentContext = new StyleVariableResolver.ResolveContext
			{
				sheet = sheet,
				handles = handles
			};
			this.m_ContextStack.Push(this.m_CurrentContext);
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x0005C51B File Offset: 0x0005A71B
		private void PopContext()
		{
			this.m_ContextStack.Pop();
			this.m_CurrentContext = this.m_ContextStack.Peek();
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0005C53C File Offset: 0x0005A73C
		public void AddValue(StyleValueHandle handle)
		{
			this.m_ResolvedValues.Add(new StylePropertyValue
			{
				sheet = this.currentSheet,
				handle = handle
			});
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x0005C574 File Offset: 0x0005A774
		public bool ResolveVarFunction(ref int index)
		{
			this.m_ResolvedVarStack.Clear();
			int num;
			string text;
			StyleVariableResolver.ParseVarFunction(this.currentSheet, this.currentHandles, ref index, out num, out text);
			StyleVariableResolver.Result result = this.ResolveVarFunction(ref index, num, text);
			return result == StyleVariableResolver.Result.Valid;
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0005C5B8 File Offset: 0x0005A7B8
		private StyleVariableResolver.Result ResolveVarFunction(ref int index, int argc, string varName)
		{
			StyleVariableResolver.Result result = this.ResolveVariable(varName);
			bool flag = result == StyleVariableResolver.Result.NotFound && argc > 1;
			if (flag)
			{
				StyleValueHandle[] currentHandles = this.currentHandles;
				int num = index + 1;
				index = num;
				StyleValueHandle styleValueHandle = currentHandles[num];
				Debug.Assert(styleValueHandle.valueType == StyleValueType.CommaSeparator, string.Format("Unexpected value type {0} in var function", styleValueHandle.valueType));
				bool flag2 = styleValueHandle.valueType == StyleValueType.CommaSeparator && index + 1 < this.currentHandles.Length;
				if (flag2)
				{
					index++;
					result = this.ResolveFallback(ref index);
				}
			}
			return result;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x0005C654 File Offset: 0x0005A854
		public bool ValidateResolvedValues()
		{
			bool isCustomProperty = this.m_Property.isCustomProperty;
			bool flag;
			if (isCustomProperty)
			{
				flag = true;
			}
			else
			{
				string text;
				bool flag2 = !StylePropertyCache.TryGetSyntax(this.m_Property.name, out text);
				if (flag2)
				{
					Debug.LogAssertion("Unknown style property " + this.m_Property.name);
					flag = false;
				}
				else
				{
					Expression expression = StyleVariableResolver.s_SyntaxParser.Parse(text);
					flag = this.m_Matcher.Match(expression, this.m_ResolvedValues).success;
				}
			}
			return flag;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x0005C6E0 File Offset: 0x0005A8E0
		private StyleVariableResolver.Result ResolveVariable(string variableName)
		{
			StyleVariable styleVariable;
			bool flag = !this.variableContext.TryFindVariable(variableName, out styleVariable);
			StyleVariableResolver.Result result;
			if (flag)
			{
				result = StyleVariableResolver.Result.NotFound;
			}
			else
			{
				bool flag2 = this.m_ResolvedVarStack.Contains(styleVariable.name);
				if (flag2)
				{
					result = StyleVariableResolver.Result.NotFound;
				}
				else
				{
					this.m_ResolvedVarStack.Push(styleVariable.name);
					StyleVariableResolver.Result result2 = StyleVariableResolver.Result.Valid;
					int num = 0;
					while (num < styleVariable.handles.Length && result2 == StyleVariableResolver.Result.Valid)
					{
						bool flag3 = this.m_ResolvedValues.Count + 1 > 100;
						if (flag3)
						{
							return StyleVariableResolver.Result.Invalid;
						}
						StyleValueHandle styleValueHandle = styleVariable.handles[num];
						bool flag4 = styleValueHandle.IsVarFunction();
						if (flag4)
						{
							this.PushContext(styleVariable.sheet, styleVariable.handles);
							int num2;
							string text;
							StyleVariableResolver.ParseVarFunction(styleVariable.sheet, styleVariable.handles, ref num, out num2, out text);
							result2 = this.ResolveVarFunction(ref num, num2, text);
							this.PopContext();
						}
						else
						{
							this.m_ResolvedValues.Add(new StylePropertyValue
							{
								sheet = styleVariable.sheet,
								handle = styleValueHandle
							});
						}
						num++;
					}
					this.m_ResolvedVarStack.Pop();
					result = result2;
				}
			}
			return result;
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0005C828 File Offset: 0x0005AA28
		private StyleVariableResolver.Result ResolveFallback(ref int index)
		{
			StyleVariableResolver.Result result = StyleVariableResolver.Result.Valid;
			while (index < this.currentHandles.Length && result == StyleVariableResolver.Result.Valid)
			{
				StyleValueHandle styleValueHandle = this.currentHandles[index];
				bool flag = styleValueHandle.IsVarFunction();
				if (flag)
				{
					int num;
					string text;
					StyleVariableResolver.ParseVarFunction(this.currentSheet, this.currentHandles, ref index, out num, out text);
					result = this.ResolveVariable(text);
					bool flag2 = result == StyleVariableResolver.Result.NotFound;
					if (flag2)
					{
						bool flag3 = num > 1;
						if (flag3)
						{
							StyleValueHandle[] currentHandles = this.currentHandles;
							int num2 = index + 1;
							index = num2;
							styleValueHandle = currentHandles[num2];
							Debug.Assert(styleValueHandle.valueType == StyleValueType.CommaSeparator, string.Format("Unexpected value type {0} in var function", styleValueHandle.valueType));
							bool flag4 = styleValueHandle.valueType == StyleValueType.CommaSeparator && index + 1 < this.currentHandles.Length;
							if (flag4)
							{
								index++;
								result = this.ResolveFallback(ref index);
							}
						}
					}
				}
				else
				{
					this.m_ResolvedValues.Add(new StylePropertyValue
					{
						sheet = this.currentSheet,
						handle = styleValueHandle
					});
				}
				index++;
			}
			return result;
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0005C960 File Offset: 0x0005AB60
		private static void ParseVarFunction(StyleSheet sheet, StyleValueHandle[] handles, ref int index, out int argCount, out string variableName)
		{
			int num = index + 1;
			index = num;
			argCount = (int)sheet.ReadFloat(handles[num]);
			num = index + 1;
			index = num;
			variableName = sheet.ReadVariable(handles[num]);
		}

		// Token: 0x04000AC1 RID: 2753
		internal const int kMaxResolves = 100;

		// Token: 0x04000AC2 RID: 2754
		private static StyleSyntaxParser s_SyntaxParser = new StyleSyntaxParser();

		// Token: 0x04000AC3 RID: 2755
		private StylePropertyValueMatcher m_Matcher = new StylePropertyValueMatcher();

		// Token: 0x04000AC4 RID: 2756
		private List<StylePropertyValue> m_ResolvedValues = new List<StylePropertyValue>();

		// Token: 0x04000AC5 RID: 2757
		private Stack<string> m_ResolvedVarStack = new Stack<string>();

		// Token: 0x04000AC6 RID: 2758
		private StyleProperty m_Property;

		// Token: 0x04000AC7 RID: 2759
		private Stack<StyleVariableResolver.ResolveContext> m_ContextStack = new Stack<StyleVariableResolver.ResolveContext>();

		// Token: 0x04000AC8 RID: 2760
		private StyleVariableResolver.ResolveContext m_CurrentContext;

		// Token: 0x02000300 RID: 768
		private enum Result
		{
			// Token: 0x04000ACB RID: 2763
			Valid,
			// Token: 0x04000ACC RID: 2764
			Invalid,
			// Token: 0x04000ACD RID: 2765
			NotFound
		}

		// Token: 0x02000301 RID: 769
		private struct ResolveContext
		{
			// Token: 0x04000ACE RID: 2766
			public StyleSheet sheet;

			// Token: 0x04000ACF RID: 2767
			public StyleValueHandle[] handles;
		}
	}
}
