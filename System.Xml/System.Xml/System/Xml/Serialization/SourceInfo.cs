using System;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;

namespace System.Xml.Serialization
{
	// Token: 0x0200013D RID: 317
	internal class SourceInfo
	{
		// Token: 0x06000FD5 RID: 4053 RVA: 0x00047FA3 File Offset: 0x000461A3
		public SourceInfo(string source, string arg, MemberInfo memberInfo, Type type, CodeGenerator ilg)
		{
			this.Source = source;
			this.Arg = arg ?? source;
			this.MemberInfo = memberInfo;
			this.Type = type;
			this.ILG = ilg;
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00047FD8 File Offset: 0x000461D8
		public SourceInfo CastTo(TypeDesc td)
		{
			return new SourceInfo(string.Concat(new string[] { "((", td.CSharpName, ")", this.Source, ")" }), this.Arg, this.MemberInfo, td.Type, this.ILG);
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00048037 File Offset: 0x00046237
		public void LoadAddress(Type elementType)
		{
			this.InternalLoad(elementType, true);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x00048041 File Offset: 0x00046241
		public void Load(Type elementType)
		{
			this.InternalLoad(elementType, false);
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0004804C File Offset: 0x0004624C
		private void InternalLoad(Type elementType, bool asAddress = false)
		{
			Match match = SourceInfo.regex.Match(this.Arg);
			if (match.Success)
			{
				object variable = this.ILG.GetVariable(match.Groups["a"].Value);
				Type variableType = this.ILG.GetVariableType(variable);
				object variable2 = this.ILG.GetVariable(match.Groups["ia"].Value);
				if (variableType.IsArray)
				{
					this.ILG.Load(variable);
					this.ILG.Load(variable2);
					Type elementType2 = variableType.GetElementType();
					if (CodeGenerator.IsNullableGenericType(elementType2))
					{
						this.ILG.Ldelema(elementType2);
						this.ConvertNullableValue(elementType2, elementType);
						return;
					}
					if (elementType2.IsValueType)
					{
						this.ILG.Ldelema(elementType2);
						if (!asAddress)
						{
							this.ILG.Ldobj(elementType2);
						}
					}
					else
					{
						this.ILG.Ldelem(elementType2);
					}
					if (elementType != null)
					{
						this.ILG.ConvertValue(elementType2, elementType);
						return;
					}
				}
				else
				{
					this.ILG.Load(variable);
					this.ILG.Load(variable2);
					MethodInfo methodInfo = variableType.GetMethod("get_Item", CodeGenerator.InstanceBindingFlags, null, new Type[] { typeof(int) }, null);
					if (methodInfo == null && typeof(IList).IsAssignableFrom(variableType))
					{
						methodInfo = SourceInfo.iListGetItemMethod.Value;
					}
					this.ILG.Call(methodInfo);
					Type returnType = methodInfo.ReturnType;
					if (CodeGenerator.IsNullableGenericType(returnType))
					{
						LocalBuilder tempLocal = this.ILG.GetTempLocal(returnType);
						this.ILG.Stloc(tempLocal);
						this.ILG.Ldloca(tempLocal);
						this.ConvertNullableValue(returnType, elementType);
						return;
					}
					if (elementType != null && !returnType.IsAssignableFrom(elementType) && !elementType.IsAssignableFrom(returnType))
					{
						throw new CodeGeneratorConversionException(returnType, elementType, asAddress, "IsNotAssignableFrom");
					}
					this.Convert(returnType, elementType, asAddress);
					return;
				}
			}
			else
			{
				if (this.Source == "null")
				{
					this.ILG.Load(null);
					return;
				}
				Type type;
				if (this.Arg.StartsWith("o.@", StringComparison.Ordinal) || this.MemberInfo != null)
				{
					object obj = this.ILG.GetVariable(this.Arg.StartsWith("o.@", StringComparison.Ordinal) ? "o" : this.Arg);
					type = this.ILG.GetVariableType(obj);
					if (type.IsValueType)
					{
						this.ILG.LoadAddress(obj);
					}
					else
					{
						this.ILG.Load(obj);
					}
				}
				else
				{
					object obj = this.ILG.GetVariable(this.Arg);
					type = this.ILG.GetVariableType(obj);
					if (CodeGenerator.IsNullableGenericType(type) && type.GetGenericArguments()[0] == elementType)
					{
						this.ILG.LoadAddress(obj);
						this.ConvertNullableValue(type, elementType);
					}
					else if (asAddress)
					{
						this.ILG.LoadAddress(obj);
					}
					else
					{
						this.ILG.Load(obj);
					}
				}
				if (this.MemberInfo != null)
				{
					Type type2 = ((this.MemberInfo is FieldInfo) ? ((FieldInfo)this.MemberInfo).FieldType : ((PropertyInfo)this.MemberInfo).PropertyType);
					if (CodeGenerator.IsNullableGenericType(type2))
					{
						this.ILG.LoadMemberAddress(this.MemberInfo);
						this.ConvertNullableValue(type2, elementType);
						return;
					}
					this.ILG.LoadMember(this.MemberInfo);
					this.Convert(type2, elementType, asAddress);
					return;
				}
				else
				{
					match = SourceInfo.regex2.Match(this.Source);
					if (match.Success)
					{
						if (asAddress)
						{
							this.ILG.ConvertAddress(type, this.Type);
						}
						else
						{
							this.ILG.ConvertValue(type, this.Type);
						}
						type = this.Type;
					}
					this.Convert(type, elementType, asAddress);
				}
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0004843F File Offset: 0x0004663F
		private void Convert(Type sourceType, Type targetType, bool asAddress)
		{
			if (targetType != null)
			{
				if (asAddress)
				{
					this.ILG.ConvertAddress(sourceType, targetType);
					return;
				}
				this.ILG.ConvertValue(sourceType, targetType);
			}
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00048468 File Offset: 0x00046668
		private void ConvertNullableValue(Type nullableType, Type targetType)
		{
			if (targetType != nullableType)
			{
				MethodInfo method = nullableType.GetMethod("get_Value", CodeGenerator.InstanceBindingFlags, null, CodeGenerator.EmptyTypeArray, null);
				this.ILG.Call(method);
				if (targetType != null)
				{
					this.ILG.ConvertValue(method.ReturnType, targetType);
				}
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x000484BD File Offset: 0x000466BD
		public static implicit operator string(SourceInfo source)
		{
			return source.Source;
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x000484C5 File Offset: 0x000466C5
		public static bool operator !=(SourceInfo a, SourceInfo b)
		{
			if (a != null)
			{
				return !a.Equals(b);
			}
			return b != null;
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x000484D9 File Offset: 0x000466D9
		public static bool operator ==(SourceInfo a, SourceInfo b)
		{
			if (a != null)
			{
				return a.Equals(b);
			}
			return b == null;
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x000484EC File Offset: 0x000466EC
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return this.Source == null;
			}
			SourceInfo sourceInfo = obj as SourceInfo;
			return sourceInfo != null && this.Source == sourceInfo.Source;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00048529 File Offset: 0x00046729
		public override int GetHashCode()
		{
			if (this.Source != null)
			{
				return this.Source.GetHashCode();
			}
			return 0;
		}

		// Token: 0x04000682 RID: 1666
		private static Regex regex = new Regex("([(][(](?<t>[^)]+)[)])?(?<a>[^[]+)[[](?<ia>.+)[]][)]?");

		// Token: 0x04000683 RID: 1667
		private static Regex regex2 = new Regex("[(][(](?<cast>[^)]+)[)](?<arg>[^)]+)[)]");

		// Token: 0x04000684 RID: 1668
		private static readonly Lazy<MethodInfo> iListGetItemMethod = new Lazy<MethodInfo>(() => typeof(IList).GetMethod("get_Item", CodeGenerator.InstanceBindingFlags, null, new Type[] { typeof(int) }, null));

		// Token: 0x04000685 RID: 1669
		public string Source;

		// Token: 0x04000686 RID: 1670
		public readonly string Arg;

		// Token: 0x04000687 RID: 1671
		public readonly MemberInfo MemberInfo;

		// Token: 0x04000688 RID: 1672
		public readonly Type Type;

		// Token: 0x04000689 RID: 1673
		public readonly CodeGenerator ILG;
	}
}
