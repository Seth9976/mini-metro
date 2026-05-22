using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Serialization.Configuration;

namespace System.Xml.Serialization
{
	// Token: 0x020000ED RID: 237
	internal class CodeGenerator
	{
		// Token: 0x06000C98 RID: 3224 RVA: 0x00038AB1 File Offset: 0x00036CB1
		internal static bool IsValidLanguageIndependentIdentifier(string ident)
		{
			return CodeGenerator.IsValidLanguageIndependentIdentifier(ident);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00038AB9 File Offset: 0x00036CB9
		internal static void ValidateIdentifiers(CodeObject e)
		{
			CodeGenerator.ValidateIdentifiers(e);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00038AC1 File Offset: 0x00036CC1
		internal CodeGenerator(TypeBuilder typeBuilder)
		{
			this.typeBuilder = typeBuilder;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00038AF4 File Offset: 0x00036CF4
		internal static bool IsNullableGenericType(Type type)
		{
			return type.Name == "Nullable`1";
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00003060 File Offset: 0x00001260
		internal static void AssertHasInterface(Type type, Type iType)
		{
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00038B08 File Offset: 0x00036D08
		internal void BeginMethod(Type returnType, string methodName, Type[] argTypes, string[] argNames, MethodAttributes methodAttributes)
		{
			this.methodBuilder = this.typeBuilder.DefineMethod(methodName, methodAttributes, returnType, argTypes);
			this.ilGen = this.methodBuilder.GetILGenerator();
			this.InitILGeneration(argTypes, argNames, (this.methodBuilder.Attributes & MethodAttributes.Static) == MethodAttributes.Static);
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00038B57 File Offset: 0x00036D57
		internal void BeginMethod(Type returnType, MethodBuilderInfo methodBuilderInfo, Type[] argTypes, string[] argNames, MethodAttributes methodAttributes)
		{
			this.methodBuilder = methodBuilderInfo.MethodBuilder;
			this.ilGen = this.methodBuilder.GetILGenerator();
			this.InitILGeneration(argTypes, argNames, (this.methodBuilder.Attributes & MethodAttributes.Static) == MethodAttributes.Static);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00038B94 File Offset: 0x00036D94
		private void InitILGeneration(Type[] argTypes, string[] argNames, bool isStatic)
		{
			this.methodEndLabel = this.ilGen.DefineLabel();
			this.retLabel = this.ilGen.DefineLabel();
			this.blockStack = new Stack();
			this.whileStack = new Stack();
			this.currentScope = new LocalScope();
			this.freeLocals = new Dictionary<Tuple<Type, string>, Queue<LocalBuilder>>();
			this.argList = new Dictionary<string, ArgBuilder>();
			if (!isStatic)
			{
				this.argList.Add("this", new ArgBuilder("this", 0, this.typeBuilder.BaseType));
			}
			for (int i = 0; i < argTypes.Length; i++)
			{
				ArgBuilder argBuilder = new ArgBuilder(argNames[i], this.argList.Count, argTypes[i]);
				this.argList.Add(argBuilder.Name, argBuilder);
				this.methodBuilder.DefineParameter(argBuilder.Index, ParameterAttributes.None, argBuilder.Name);
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00038C74 File Offset: 0x00036E74
		internal MethodBuilder EndMethod()
		{
			this.MarkLabel(this.methodEndLabel);
			this.Ret();
			MethodBuilder methodBuilder = this.methodBuilder;
			this.methodBuilder = null;
			this.ilGen = null;
			this.freeLocals = null;
			this.blockStack = null;
			this.whileStack = null;
			this.argList = null;
			this.currentScope = null;
			this.retLocal = null;
			return methodBuilder;
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x00038CD1 File Offset: 0x00036ED1
		internal MethodBuilder MethodBuilder
		{
			get
			{
				return this.methodBuilder;
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00038CD9 File Offset: 0x00036ED9
		internal static Exception NotSupported(string msg)
		{
			return new NotSupportedException(msg);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00038CE1 File Offset: 0x00036EE1
		internal ArgBuilder GetArg(string name)
		{
			return this.argList[name];
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00038CEF File Offset: 0x00036EEF
		internal LocalBuilder GetLocal(string name)
		{
			return this.currentScope[name];
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00038CFD File Offset: 0x00036EFD
		internal LocalBuilder ReturnLocal
		{
			get
			{
				if (this.retLocal == null)
				{
					this.retLocal = this.DeclareLocal(this.methodBuilder.ReturnType, "_ret");
				}
				return this.retLocal;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00038D29 File Offset: 0x00036F29
		internal Label ReturnLabel
		{
			get
			{
				return this.retLabel;
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00038D34 File Offset: 0x00036F34
		internal LocalBuilder GetTempLocal(Type type)
		{
			LocalBuilder localBuilder;
			if (!this.TmpLocals.TryGetValue(type, out localBuilder))
			{
				localBuilder = this.DeclareLocal(type, "_tmp" + this.TmpLocals.Count.ToString());
				this.TmpLocals.Add(type, localBuilder);
			}
			return localBuilder;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00038D84 File Offset: 0x00036F84
		internal Type GetVariableType(object var)
		{
			if (var is ArgBuilder)
			{
				return ((ArgBuilder)var).ArgType;
			}
			if (var is LocalBuilder)
			{
				return ((LocalBuilder)var).LocalType;
			}
			return var.GetType();
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00038DB4 File Offset: 0x00036FB4
		internal object GetVariable(string name)
		{
			object obj;
			if (this.TryGetVariable(name, out obj))
			{
				return obj;
			}
			return null;
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00038DD0 File Offset: 0x00036FD0
		internal bool TryGetVariable(string name, out object variable)
		{
			LocalBuilder localBuilder;
			if (this.currentScope != null && this.currentScope.TryGetValue(name, out localBuilder))
			{
				variable = localBuilder;
				return true;
			}
			ArgBuilder argBuilder;
			if (this.argList != null && this.argList.TryGetValue(name, out argBuilder))
			{
				variable = argBuilder;
				return true;
			}
			int num;
			if (int.TryParse(name, out num))
			{
				variable = num;
				return true;
			}
			variable = null;
			return false;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00038E30 File Offset: 0x00037030
		internal void EnterScope()
		{
			LocalScope localScope = new LocalScope(this.currentScope);
			this.currentScope = localScope;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00038E50 File Offset: 0x00037050
		internal void ExitScope()
		{
			this.currentScope.AddToFreeLocals(this.freeLocals);
			this.currentScope = this.currentScope.parent;
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00038E74 File Offset: 0x00037074
		private bool TryDequeueLocal(Type type, string name, out LocalBuilder local)
		{
			Tuple<Type, string> tuple = new Tuple<Type, string>(type, name);
			Queue<LocalBuilder> queue;
			if (this.freeLocals.TryGetValue(tuple, out queue))
			{
				local = queue.Dequeue();
				if (queue.Count == 0)
				{
					this.freeLocals.Remove(tuple);
				}
				return true;
			}
			local = null;
			return false;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00038EBC File Offset: 0x000370BC
		internal LocalBuilder DeclareLocal(Type type, string name)
		{
			LocalBuilder localBuilder;
			if (!this.TryDequeueLocal(type, name, out localBuilder))
			{
				localBuilder = this.ilGen.DeclareLocal(type, false);
				if (DiagnosticsSwitches.KeepTempFiles.Enabled)
				{
					localBuilder.SetLocalSymInfo(name);
				}
			}
			this.currentScope[name] = localBuilder;
			return localBuilder;
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00038F04 File Offset: 0x00037104
		internal LocalBuilder DeclareOrGetLocal(Type type, string name)
		{
			LocalBuilder localBuilder;
			if (!this.currentScope.TryGetValue(name, out localBuilder))
			{
				localBuilder = this.DeclareLocal(type, name);
			}
			return localBuilder;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00038F2C File Offset: 0x0003712C
		internal object For(LocalBuilder local, object start, object end)
		{
			ForState forState = new ForState(local, this.DefineLabel(), this.DefineLabel(), end);
			if (forState.Index != null)
			{
				this.Load(start);
				this.Stloc(forState.Index);
				this.Br(forState.TestLabel);
			}
			this.MarkLabel(forState.BeginLabel);
			this.blockStack.Push(forState);
			return forState;
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00038F90 File Offset: 0x00037190
		internal void EndFor()
		{
			ForState forState = this.blockStack.Pop() as ForState;
			if (forState.Index != null)
			{
				this.Ldloc(forState.Index);
				this.Ldc(1);
				this.Add();
				this.Stloc(forState.Index);
				this.MarkLabel(forState.TestLabel);
				this.Ldloc(forState.Index);
				this.Load(forState.End);
				if (this.GetVariableType(forState.End).IsArray)
				{
					this.Ldlen();
				}
				else
				{
					MethodInfo method = typeof(ICollection).GetMethod("get_Count", CodeGenerator.InstanceBindingFlags, null, CodeGenerator.EmptyTypeArray, null);
					this.Call(method);
				}
				this.Blt(forState.BeginLabel);
				return;
			}
			this.Br(forState.BeginLabel);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0003905E File Offset: 0x0003725E
		internal void If()
		{
			this.InternalIf(false);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00039067 File Offset: 0x00037267
		internal void IfNot()
		{
			this.InternalIf(true);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00039070 File Offset: 0x00037270
		private OpCode GetBranchCode(Cmp cmp)
		{
			return CodeGenerator.BranchCodes[(int)cmp];
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00039080 File Offset: 0x00037280
		internal void If(Cmp cmpOp)
		{
			IfState ifState = new IfState();
			ifState.EndIf = this.DefineLabel();
			ifState.ElseBegin = this.DefineLabel();
			this.ilGen.Emit(this.GetBranchCode(cmpOp), ifState.ElseBegin);
			this.blockStack.Push(ifState);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x000390CF File Offset: 0x000372CF
		internal void If(object value1, Cmp cmpOp, object value2)
		{
			this.Load(value1);
			this.Load(value2);
			this.If(cmpOp);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x000390E8 File Offset: 0x000372E8
		internal void Else()
		{
			IfState ifState = this.PopIfState();
			this.Br(ifState.EndIf);
			this.MarkLabel(ifState.ElseBegin);
			ifState.ElseBegin = ifState.EndIf;
			this.blockStack.Push(ifState);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0003912C File Offset: 0x0003732C
		internal void EndIf()
		{
			IfState ifState = this.PopIfState();
			if (!ifState.ElseBegin.Equals(ifState.EndIf))
			{
				this.MarkLabel(ifState.ElseBegin);
			}
			this.MarkLabel(ifState.EndIf);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0003916E File Offset: 0x0003736E
		internal void BeginExceptionBlock()
		{
			this.leaveLabels.Push(this.DefineLabel());
			this.ilGen.BeginExceptionBlock();
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00039192 File Offset: 0x00037392
		internal void BeginCatchBlock(Type exception)
		{
			this.ilGen.BeginCatchBlock(exception);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000391A0 File Offset: 0x000373A0
		internal void EndExceptionBlock()
		{
			this.ilGen.EndExceptionBlock();
			this.ilGen.MarkLabel((Label)this.leaveLabels.Pop());
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000391C8 File Offset: 0x000373C8
		internal void Leave()
		{
			this.ilGen.Emit(OpCodes.Leave, (Label)this.leaveLabels.Peek());
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x000391EA File Offset: 0x000373EA
		internal void Call(MethodInfo methodInfo)
		{
			if (methodInfo.IsVirtual && !methodInfo.DeclaringType.IsValueType)
			{
				this.ilGen.Emit(OpCodes.Callvirt, methodInfo);
				return;
			}
			this.ilGen.Emit(OpCodes.Call, methodInfo);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00039224 File Offset: 0x00037424
		internal void Call(ConstructorInfo ctor)
		{
			this.ilGen.Emit(OpCodes.Call, ctor);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00039237 File Offset: 0x00037437
		internal void New(ConstructorInfo constructorInfo)
		{
			this.ilGen.Emit(OpCodes.Newobj, constructorInfo);
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0003924A File Offset: 0x0003744A
		internal void InitObj(Type valueType)
		{
			this.ilGen.Emit(OpCodes.Initobj, valueType);
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0003925D File Offset: 0x0003745D
		internal void NewArray(Type elementType, object len)
		{
			this.Load(len);
			this.ilGen.Emit(OpCodes.Newarr, elementType);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00039278 File Offset: 0x00037478
		internal void LoadArrayElement(object obj, object arrayIndex)
		{
			Type elementType = this.GetVariableType(obj).GetElementType();
			this.Load(obj);
			this.Load(arrayIndex);
			if (CodeGenerator.IsStruct(elementType))
			{
				this.Ldelema(elementType);
				this.Ldobj(elementType);
				return;
			}
			this.Ldelem(elementType);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x000392C0 File Offset: 0x000374C0
		internal void StoreArrayElement(object obj, object arrayIndex, object value)
		{
			Type variableType = this.GetVariableType(obj);
			if (variableType == typeof(Array))
			{
				this.Load(obj);
				this.Call(typeof(Array).GetMethod("SetValue", new Type[]
				{
					typeof(object),
					typeof(int)
				}));
				return;
			}
			Type elementType = variableType.GetElementType();
			this.Load(obj);
			this.Load(arrayIndex);
			if (CodeGenerator.IsStruct(elementType))
			{
				this.Ldelema(elementType);
			}
			this.Load(value);
			this.ConvertValue(this.GetVariableType(value), elementType);
			if (CodeGenerator.IsStruct(elementType))
			{
				this.Stobj(elementType);
				return;
			}
			this.Stelem(elementType);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00039379 File Offset: 0x00037579
		private static bool IsStruct(Type objType)
		{
			return objType.IsValueType && !objType.IsPrimitive;
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0003938E File Offset: 0x0003758E
		internal Type LoadMember(object obj, MemberInfo memberInfo)
		{
			if (this.GetVariableType(obj).IsValueType)
			{
				this.LoadAddress(obj);
			}
			else
			{
				this.Load(obj);
			}
			return this.LoadMember(memberInfo);
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x000393B8 File Offset: 0x000375B8
		private static MethodInfo GetPropertyMethodFromBaseType(PropertyInfo propertyInfo, bool isGetter)
		{
			Type type = propertyInfo.DeclaringType.BaseType;
			string name = propertyInfo.Name;
			MethodInfo methodInfo = null;
			while (type != null)
			{
				PropertyInfo property = type.GetProperty(name);
				if (property != null)
				{
					if (isGetter)
					{
						methodInfo = property.GetGetMethod(true);
					}
					else
					{
						methodInfo = property.GetSetMethod(true);
					}
					if (methodInfo != null)
					{
						break;
					}
				}
				type = type.BaseType;
			}
			return methodInfo;
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0003941C File Offset: 0x0003761C
		internal Type LoadMember(MemberInfo memberInfo)
		{
			Type type;
			if (memberInfo.MemberType == MemberTypes.Field)
			{
				FieldInfo fieldInfo = (FieldInfo)memberInfo;
				type = fieldInfo.FieldType;
				if (fieldInfo.IsStatic)
				{
					this.ilGen.Emit(OpCodes.Ldsfld, fieldInfo);
				}
				else
				{
					this.ilGen.Emit(OpCodes.Ldfld, fieldInfo);
				}
			}
			else
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				type = propertyInfo.PropertyType;
				if (propertyInfo != null)
				{
					MethodInfo methodInfo = propertyInfo.GetGetMethod(true);
					if (methodInfo == null)
					{
						methodInfo = CodeGenerator.GetPropertyMethodFromBaseType(propertyInfo, true);
					}
					this.Call(methodInfo);
				}
			}
			return type;
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x000394A8 File Offset: 0x000376A8
		internal Type LoadMemberAddress(MemberInfo memberInfo)
		{
			Type type;
			if (memberInfo.MemberType == MemberTypes.Field)
			{
				FieldInfo fieldInfo = (FieldInfo)memberInfo;
				type = fieldInfo.FieldType;
				if (fieldInfo.IsStatic)
				{
					this.ilGen.Emit(OpCodes.Ldsflda, fieldInfo);
				}
				else
				{
					this.ilGen.Emit(OpCodes.Ldflda, fieldInfo);
				}
			}
			else
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				type = propertyInfo.PropertyType;
				if (propertyInfo != null)
				{
					MethodInfo methodInfo = propertyInfo.GetGetMethod(true);
					if (methodInfo == null)
					{
						methodInfo = CodeGenerator.GetPropertyMethodFromBaseType(propertyInfo, true);
					}
					this.Call(methodInfo);
					LocalBuilder tempLocal = this.GetTempLocal(type);
					this.Stloc(tempLocal);
					this.Ldloca(tempLocal);
				}
			}
			return type;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00039550 File Offset: 0x00037750
		internal void StoreMember(MemberInfo memberInfo)
		{
			if (memberInfo.MemberType != MemberTypes.Field)
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				if (propertyInfo != null)
				{
					MethodInfo methodInfo = propertyInfo.GetSetMethod(true);
					if (methodInfo == null)
					{
						methodInfo = CodeGenerator.GetPropertyMethodFromBaseType(propertyInfo, false);
					}
					this.Call(methodInfo);
				}
				return;
			}
			FieldInfo fieldInfo = (FieldInfo)memberInfo;
			if (fieldInfo.IsStatic)
			{
				this.ilGen.Emit(OpCodes.Stsfld, fieldInfo);
				return;
			}
			this.ilGen.Emit(OpCodes.Stfld, fieldInfo);
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x000395CC File Offset: 0x000377CC
		internal void Load(object obj)
		{
			if (obj == null)
			{
				this.ilGen.Emit(OpCodes.Ldnull);
				return;
			}
			if (obj is ArgBuilder)
			{
				this.Ldarg((ArgBuilder)obj);
				return;
			}
			if (obj is LocalBuilder)
			{
				this.Ldloc((LocalBuilder)obj);
				return;
			}
			this.Ldc(obj);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0003961E File Offset: 0x0003781E
		internal void LoadAddress(object obj)
		{
			if (obj is ArgBuilder)
			{
				this.LdargAddress((ArgBuilder)obj);
				return;
			}
			if (obj is LocalBuilder)
			{
				this.LdlocAddress((LocalBuilder)obj);
				return;
			}
			this.Load(obj);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00039651 File Offset: 0x00037851
		internal void ConvertAddress(Type source, Type target)
		{
			this.InternalConvert(source, target, true);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0003965C File Offset: 0x0003785C
		internal void ConvertValue(Type source, Type target)
		{
			this.InternalConvert(source, target, false);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00039667 File Offset: 0x00037867
		internal void Castclass(Type target)
		{
			this.ilGen.Emit(OpCodes.Castclass, target);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0003967A File Offset: 0x0003787A
		internal void Box(Type type)
		{
			this.ilGen.Emit(OpCodes.Box, type);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003968D File Offset: 0x0003788D
		internal void Unbox(Type type)
		{
			this.ilGen.Emit(OpCodes.Unbox, type);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000396A0 File Offset: 0x000378A0
		private OpCode GetLdindOpCode(TypeCode typeCode)
		{
			return CodeGenerator.LdindOpCodes[(int)typeCode];
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000396B0 File Offset: 0x000378B0
		internal void Ldobj(Type type)
		{
			OpCode ldindOpCode = this.GetLdindOpCode(Type.GetTypeCode(type));
			if (!ldindOpCode.Equals(OpCodes.Nop))
			{
				this.ilGen.Emit(ldindOpCode);
				return;
			}
			this.ilGen.Emit(OpCodes.Ldobj, type);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x000396F6 File Offset: 0x000378F6
		internal void Stobj(Type type)
		{
			this.ilGen.Emit(OpCodes.Stobj, type);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00039709 File Offset: 0x00037909
		internal void Ceq()
		{
			this.ilGen.Emit(OpCodes.Ceq);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003971B File Offset: 0x0003791B
		internal void Clt()
		{
			this.ilGen.Emit(OpCodes.Clt);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0003972D File Offset: 0x0003792D
		internal void Cne()
		{
			this.Ceq();
			this.Ldc(0);
			this.Ceq();
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00039742 File Offset: 0x00037942
		internal void Ble(Label label)
		{
			this.ilGen.Emit(OpCodes.Ble, label);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00039755 File Offset: 0x00037955
		internal void Throw()
		{
			this.ilGen.Emit(OpCodes.Throw);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00039767 File Offset: 0x00037967
		internal void Ldtoken(Type t)
		{
			this.ilGen.Emit(OpCodes.Ldtoken, t);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0003977C File Offset: 0x0003797C
		internal void Ldc(object o)
		{
			Type type = o.GetType();
			if (o is Type)
			{
				this.Ldtoken((Type)o);
				this.Call(typeof(Type).GetMethod("GetTypeFromHandle", BindingFlags.Static | BindingFlags.Public, null, new Type[] { typeof(RuntimeTypeHandle) }, null));
				return;
			}
			if (type.IsEnum)
			{
				this.Ldc(((IConvertible)o).ToType(Enum.GetUnderlyingType(type), null));
				return;
			}
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.Boolean:
				this.Ldc((bool)o);
				return;
			case TypeCode.Char:
				throw new NotSupportedException("Char is not a valid schema primitive and should be treated as int in DataContract");
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
				this.Ldc(((IConvertible)o).ToInt32(CultureInfo.InvariantCulture));
				return;
			case TypeCode.Int32:
				this.Ldc((int)o);
				return;
			case TypeCode.UInt32:
				this.Ldc((int)((uint)o));
				return;
			case TypeCode.Int64:
				this.Ldc((long)o);
				return;
			case TypeCode.UInt64:
				this.Ldc((long)((ulong)o));
				return;
			case TypeCode.Single:
				this.Ldc((float)o);
				return;
			case TypeCode.Double:
				this.Ldc((double)o);
				return;
			case TypeCode.Decimal:
			{
				ConstructorInfo constructor = typeof(decimal).GetConstructor(CodeGenerator.InstanceBindingFlags, null, new Type[]
				{
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(bool),
					typeof(byte)
				}, null);
				int[] bits = decimal.GetBits((decimal)o);
				this.Ldc(bits[0]);
				this.Ldc(bits[1]);
				this.Ldc(bits[2]);
				this.Ldc(((long)bits[3] & (long)((ulong)int.MinValue)) == (long)((ulong)int.MinValue));
				this.Ldc((int)((byte)((bits[3] >> 16) & 255)));
				this.New(constructor);
				return;
			}
			case TypeCode.DateTime:
			{
				ConstructorInfo constructor2 = typeof(DateTime).GetConstructor(CodeGenerator.InstanceBindingFlags, null, new Type[] { typeof(long) }, null);
				this.Ldc(((DateTime)o).Ticks);
				this.New(constructor2);
				return;
			}
			case TypeCode.String:
				this.Ldstr((string)o);
				return;
			}
			if (type == typeof(TimeSpan) && LocalAppContextSwitches.EnableTimeSpanSerialization)
			{
				ConstructorInfo constructor3 = typeof(TimeSpan).GetConstructor(CodeGenerator.InstanceBindingFlags, null, new Type[] { typeof(long) }, null);
				this.Ldc(((TimeSpan)o).Ticks);
				this.New(constructor3);
				return;
			}
			throw new NotSupportedException("UnknownConstantType");
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00039A4D File Offset: 0x00037C4D
		internal void Ldc(bool boolVar)
		{
			if (boolVar)
			{
				this.ilGen.Emit(OpCodes.Ldc_I4_1);
				return;
			}
			this.ilGen.Emit(OpCodes.Ldc_I4_0);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00039A74 File Offset: 0x00037C74
		internal void Ldc(int intVar)
		{
			switch (intVar)
			{
			case -1:
				this.ilGen.Emit(OpCodes.Ldc_I4_M1);
				return;
			case 0:
				this.ilGen.Emit(OpCodes.Ldc_I4_0);
				return;
			case 1:
				this.ilGen.Emit(OpCodes.Ldc_I4_1);
				return;
			case 2:
				this.ilGen.Emit(OpCodes.Ldc_I4_2);
				return;
			case 3:
				this.ilGen.Emit(OpCodes.Ldc_I4_3);
				return;
			case 4:
				this.ilGen.Emit(OpCodes.Ldc_I4_4);
				return;
			case 5:
				this.ilGen.Emit(OpCodes.Ldc_I4_5);
				return;
			case 6:
				this.ilGen.Emit(OpCodes.Ldc_I4_6);
				return;
			case 7:
				this.ilGen.Emit(OpCodes.Ldc_I4_7);
				return;
			case 8:
				this.ilGen.Emit(OpCodes.Ldc_I4_8);
				return;
			default:
				this.ilGen.Emit(OpCodes.Ldc_I4, intVar);
				return;
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00039B71 File Offset: 0x00037D71
		internal void Ldc(long l)
		{
			this.ilGen.Emit(OpCodes.Ldc_I8, l);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00039B84 File Offset: 0x00037D84
		internal void Ldc(float f)
		{
			this.ilGen.Emit(OpCodes.Ldc_R4, f);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00039B97 File Offset: 0x00037D97
		internal void Ldc(double d)
		{
			this.ilGen.Emit(OpCodes.Ldc_R8, d);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00039BAA File Offset: 0x00037DAA
		internal void Ldstr(string strVar)
		{
			if (strVar == null)
			{
				this.ilGen.Emit(OpCodes.Ldnull);
				return;
			}
			this.ilGen.Emit(OpCodes.Ldstr, strVar);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00039BD1 File Offset: 0x00037DD1
		internal void LdlocAddress(LocalBuilder localBuilder)
		{
			if (localBuilder.LocalType.IsValueType)
			{
				this.Ldloca(localBuilder);
				return;
			}
			this.Ldloc(localBuilder);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00039BEF File Offset: 0x00037DEF
		internal void Ldloc(LocalBuilder localBuilder)
		{
			this.ilGen.Emit(OpCodes.Ldloc, localBuilder);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00039C04 File Offset: 0x00037E04
		internal void Ldloc(string name)
		{
			LocalBuilder localBuilder = this.currentScope[name];
			this.Ldloc(localBuilder);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00039C28 File Offset: 0x00037E28
		internal void Stloc(Type type, string name)
		{
			LocalBuilder localBuilder = null;
			if (!this.currentScope.TryGetValue(name, out localBuilder))
			{
				localBuilder = this.DeclareLocal(type, name);
			}
			this.Stloc(localBuilder);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00039C57 File Offset: 0x00037E57
		internal void Stloc(LocalBuilder local)
		{
			this.ilGen.Emit(OpCodes.Stloc, local);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00039C6C File Offset: 0x00037E6C
		internal void Ldloc(Type type, string name)
		{
			LocalBuilder localBuilder = this.currentScope[name];
			this.Ldloc(localBuilder);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00039C8D File Offset: 0x00037E8D
		internal void Ldloca(LocalBuilder localBuilder)
		{
			this.ilGen.Emit(OpCodes.Ldloca, localBuilder);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00039CA0 File Offset: 0x00037EA0
		internal void LdargAddress(ArgBuilder argBuilder)
		{
			if (argBuilder.ArgType.IsValueType)
			{
				this.Ldarga(argBuilder);
				return;
			}
			this.Ldarg(argBuilder);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00039CBE File Offset: 0x00037EBE
		internal void Ldarg(string arg)
		{
			this.Ldarg(this.GetArg(arg));
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00039CCD File Offset: 0x00037ECD
		internal void Ldarg(ArgBuilder arg)
		{
			this.Ldarg(arg.Index);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00039CDC File Offset: 0x00037EDC
		internal void Ldarg(int slot)
		{
			switch (slot)
			{
			case 0:
				this.ilGen.Emit(OpCodes.Ldarg_0);
				return;
			case 1:
				this.ilGen.Emit(OpCodes.Ldarg_1);
				return;
			case 2:
				this.ilGen.Emit(OpCodes.Ldarg_2);
				return;
			case 3:
				this.ilGen.Emit(OpCodes.Ldarg_3);
				return;
			default:
				if (slot <= 255)
				{
					this.ilGen.Emit(OpCodes.Ldarg_S, slot);
					return;
				}
				this.ilGen.Emit(OpCodes.Ldarg, slot);
				return;
			}
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00039D70 File Offset: 0x00037F70
		internal void Ldarga(ArgBuilder argBuilder)
		{
			this.Ldarga(argBuilder.Index);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00039D7E File Offset: 0x00037F7E
		internal void Ldarga(int slot)
		{
			if (slot <= 255)
			{
				this.ilGen.Emit(OpCodes.Ldarga_S, slot);
				return;
			}
			this.ilGen.Emit(OpCodes.Ldarga, slot);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00039DAB File Offset: 0x00037FAB
		internal void Ldlen()
		{
			this.ilGen.Emit(OpCodes.Ldlen);
			this.ilGen.Emit(OpCodes.Conv_I4);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00039DCD File Offset: 0x00037FCD
		private OpCode GetLdelemOpCode(TypeCode typeCode)
		{
			return CodeGenerator.LdelemOpCodes[(int)typeCode];
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00039DDC File Offset: 0x00037FDC
		internal void Ldelem(Type arrayElementType)
		{
			if (arrayElementType.IsEnum)
			{
				this.Ldelem(Enum.GetUnderlyingType(arrayElementType));
				return;
			}
			OpCode ldelemOpCode = this.GetLdelemOpCode(Type.GetTypeCode(arrayElementType));
			if (ldelemOpCode.Equals(OpCodes.Nop))
			{
				throw new InvalidOperationException("ArrayTypeIsNotSupported");
			}
			this.ilGen.Emit(ldelemOpCode);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00039E30 File Offset: 0x00038030
		internal void Ldelema(Type arrayElementType)
		{
			OpCode ldelema = OpCodes.Ldelema;
			this.ilGen.Emit(ldelema, arrayElementType);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00039E50 File Offset: 0x00038050
		private OpCode GetStelemOpCode(TypeCode typeCode)
		{
			return CodeGenerator.StelemOpCodes[(int)typeCode];
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00039E60 File Offset: 0x00038060
		internal void Stelem(Type arrayElementType)
		{
			if (arrayElementType.IsEnum)
			{
				this.Stelem(Enum.GetUnderlyingType(arrayElementType));
				return;
			}
			OpCode stelemOpCode = this.GetStelemOpCode(Type.GetTypeCode(arrayElementType));
			if (stelemOpCode.Equals(OpCodes.Nop))
			{
				throw new InvalidOperationException("ArrayTypeIsNotSupported");
			}
			this.ilGen.Emit(stelemOpCode);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00039EB4 File Offset: 0x000380B4
		internal Label DefineLabel()
		{
			return this.ilGen.DefineLabel();
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00039EC1 File Offset: 0x000380C1
		internal void MarkLabel(Label label)
		{
			this.ilGen.MarkLabel(label);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00039ECF File Offset: 0x000380CF
		internal void Nop()
		{
			this.ilGen.Emit(OpCodes.Nop);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00039EE1 File Offset: 0x000380E1
		internal void Add()
		{
			this.ilGen.Emit(OpCodes.Add);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00039EF3 File Offset: 0x000380F3
		internal void Ret()
		{
			this.ilGen.Emit(OpCodes.Ret);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00039F05 File Offset: 0x00038105
		internal void Br(Label label)
		{
			this.ilGen.Emit(OpCodes.Br, label);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00039F18 File Offset: 0x00038118
		internal void Br_S(Label label)
		{
			this.ilGen.Emit(OpCodes.Br_S, label);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00039F2B File Offset: 0x0003812B
		internal void Blt(Label label)
		{
			this.ilGen.Emit(OpCodes.Blt, label);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00039F3E File Offset: 0x0003813E
		internal void Brfalse(Label label)
		{
			this.ilGen.Emit(OpCodes.Brfalse, label);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00039F51 File Offset: 0x00038151
		internal void Brtrue(Label label)
		{
			this.ilGen.Emit(OpCodes.Brtrue, label);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00039F64 File Offset: 0x00038164
		internal void Pop()
		{
			this.ilGen.Emit(OpCodes.Pop);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00039F76 File Offset: 0x00038176
		internal void Dup()
		{
			this.ilGen.Emit(OpCodes.Dup);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00039F88 File Offset: 0x00038188
		internal void Ldftn(MethodInfo methodInfo)
		{
			this.ilGen.Emit(OpCodes.Ldftn, methodInfo);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00039F9C File Offset: 0x0003819C
		private void InternalIf(bool negate)
		{
			IfState ifState = new IfState();
			ifState.EndIf = this.DefineLabel();
			ifState.ElseBegin = this.DefineLabel();
			if (negate)
			{
				this.Brtrue(ifState.ElseBegin);
			}
			else
			{
				this.Brfalse(ifState.ElseBegin);
			}
			this.blockStack.Push(ifState);
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00039FF0 File Offset: 0x000381F0
		private OpCode GetConvOpCode(TypeCode typeCode)
		{
			return CodeGenerator.ConvOpCodes[(int)typeCode];
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0003A000 File Offset: 0x00038200
		private void InternalConvert(Type source, Type target, bool isAddress)
		{
			if (target == source)
			{
				return;
			}
			if (target.IsValueType)
			{
				if (source.IsValueType)
				{
					OpCode convOpCode = this.GetConvOpCode(Type.GetTypeCode(target));
					if (convOpCode.Equals(OpCodes.Nop))
					{
						throw new CodeGeneratorConversionException(source, target, isAddress, "NoConversionPossibleTo");
					}
					this.ilGen.Emit(convOpCode);
					return;
				}
				else
				{
					if (!source.IsAssignableFrom(target))
					{
						throw new CodeGeneratorConversionException(source, target, isAddress, "IsNotAssignableFrom");
					}
					this.Unbox(target);
					if (!isAddress)
					{
						this.Ldobj(target);
						return;
					}
				}
			}
			else if (target.IsAssignableFrom(source))
			{
				if (source.IsValueType)
				{
					if (isAddress)
					{
						this.Ldobj(source);
					}
					this.Box(source);
					return;
				}
			}
			else
			{
				if (source.IsAssignableFrom(target))
				{
					this.Castclass(target);
					return;
				}
				if (target.IsInterface || source.IsInterface)
				{
					this.Castclass(target);
					return;
				}
				throw new CodeGeneratorConversionException(source, target, isAddress, "IsNotAssignableFrom");
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0003A0E0 File Offset: 0x000382E0
		private IfState PopIfState()
		{
			return this.blockStack.Pop() as IfState;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0003A0F4 File Offset: 0x000382F4
		internal static AssemblyBuilder CreateAssemblyBuilder(AppDomain appDomain, string name)
		{
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = name;
			assemblyName.Version = new Version(1, 0, 0, 0);
			if (DiagnosticsSwitches.KeepTempFiles.Enabled)
			{
				return appDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.RunAndSave, CodeGenerator.TempFilesLocation);
			}
			return appDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0003A140 File Offset: 0x00038340
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x0003A194 File Offset: 0x00038394
		internal static string TempFilesLocation
		{
			get
			{
				if (CodeGenerator.tempFilesLocation == null)
				{
					object section = ConfigurationManager.GetSection(ConfigurationStrings.XmlSerializerSectionPath);
					string text = null;
					if (section != null)
					{
						XmlSerializerSection xmlSerializerSection = section as XmlSerializerSection;
						if (xmlSerializerSection != null)
						{
							text = xmlSerializerSection.TempFilesLocation;
						}
					}
					if (text != null)
					{
						CodeGenerator.tempFilesLocation = text.Trim();
					}
					else
					{
						CodeGenerator.tempFilesLocation = Path.GetTempPath();
					}
				}
				return CodeGenerator.tempFilesLocation;
			}
			set
			{
				CodeGenerator.tempFilesLocation = value;
			}
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0003A19C File Offset: 0x0003839C
		internal static ModuleBuilder CreateModuleBuilder(AssemblyBuilder assemblyBuilder, string name)
		{
			if (DiagnosticsSwitches.KeepTempFiles.Enabled)
			{
				return assemblyBuilder.DefineDynamicModule(name, name + ".dll", true);
			}
			return assemblyBuilder.DefineDynamicModule(name);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0003A1C5 File Offset: 0x000383C5
		internal static TypeBuilder CreateTypeBuilder(ModuleBuilder moduleBuilder, string name, TypeAttributes attributes, Type parent, Type[] interfaces)
		{
			return moduleBuilder.DefineType("Microsoft.Xml.Serialization.GeneratedAssembly." + name, attributes, parent, interfaces);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0003A1DC File Offset: 0x000383DC
		internal void InitElseIf()
		{
			this.elseIfState = (IfState)this.blockStack.Pop();
			this.initElseIfStack = this.blockStack.Count;
			this.Br(this.elseIfState.EndIf);
			this.MarkLabel(this.elseIfState.ElseBegin);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0003A232 File Offset: 0x00038432
		internal void InitIf()
		{
			this.initIfStack = this.blockStack.Count;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0003A248 File Offset: 0x00038448
		internal void AndIf(Cmp cmpOp)
		{
			if (this.initIfStack == this.blockStack.Count)
			{
				this.initIfStack = -1;
				this.If(cmpOp);
				return;
			}
			if (this.initElseIfStack == this.blockStack.Count)
			{
				this.initElseIfStack = -1;
				this.elseIfState.ElseBegin = this.DefineLabel();
				this.ilGen.Emit(this.GetBranchCode(cmpOp), this.elseIfState.ElseBegin);
				this.blockStack.Push(this.elseIfState);
				return;
			}
			IfState ifState = (IfState)this.blockStack.Peek();
			this.ilGen.Emit(this.GetBranchCode(cmpOp), ifState.ElseBegin);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0003A2FC File Offset: 0x000384FC
		internal void AndIf()
		{
			if (this.initIfStack == this.blockStack.Count)
			{
				this.initIfStack = -1;
				this.If();
				return;
			}
			if (this.initElseIfStack == this.blockStack.Count)
			{
				this.initElseIfStack = -1;
				this.elseIfState.ElseBegin = this.DefineLabel();
				this.Brfalse(this.elseIfState.ElseBegin);
				this.blockStack.Push(this.elseIfState);
				return;
			}
			IfState ifState = (IfState)this.blockStack.Peek();
			this.Brfalse(ifState.ElseBegin);
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0003A395 File Offset: 0x00038595
		internal void IsInst(Type type)
		{
			this.ilGen.Emit(OpCodes.Isinst, type);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003A3A8 File Offset: 0x000385A8
		internal void Beq(Label label)
		{
			this.ilGen.Emit(OpCodes.Beq, label);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0003A3BB File Offset: 0x000385BB
		internal void Bne(Label label)
		{
			this.ilGen.Emit(OpCodes.Bne_Un, label);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0003A3CE File Offset: 0x000385CE
		internal void GotoMethodEnd()
		{
			this.Br(this.methodEndLabel);
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0003A3DC File Offset: 0x000385DC
		internal void WhileBegin()
		{
			CodeGenerator.WhileState whileState = new CodeGenerator.WhileState(this);
			this.Br(whileState.CondLabel);
			this.MarkLabel(whileState.StartLabel);
			this.whileStack.Push(whileState);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0003A414 File Offset: 0x00038614
		internal void WhileEnd()
		{
			CodeGenerator.WhileState whileState = (CodeGenerator.WhileState)this.whileStack.Pop();
			this.MarkLabel(whileState.EndLabel);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0003A440 File Offset: 0x00038640
		internal void WhileBreak()
		{
			CodeGenerator.WhileState whileState = (CodeGenerator.WhileState)this.whileStack.Peek();
			this.Br(whileState.EndLabel);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0003A46C File Offset: 0x0003866C
		internal void WhileContinue()
		{
			CodeGenerator.WhileState whileState = (CodeGenerator.WhileState)this.whileStack.Peek();
			this.Br(whileState.CondLabel);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0003A498 File Offset: 0x00038698
		internal void WhileBeginCondition()
		{
			CodeGenerator.WhileState whileState = (CodeGenerator.WhileState)this.whileStack.Peek();
			this.Nop();
			this.MarkLabel(whileState.CondLabel);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0003A4C8 File Offset: 0x000386C8
		internal void WhileEndCondition()
		{
			CodeGenerator.WhileState whileState = (CodeGenerator.WhileState)this.whileStack.Peek();
			this.Brtrue(whileState.StartLabel);
		}

		// Token: 0x04000565 RID: 1381
		internal static BindingFlags InstancePublicBindingFlags = BindingFlags.Instance | BindingFlags.Public;

		// Token: 0x04000566 RID: 1382
		internal static BindingFlags InstanceBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x04000567 RID: 1383
		internal static BindingFlags StaticBindingFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x04000568 RID: 1384
		internal static MethodAttributes PublicMethodAttributes = MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.HideBySig;

		// Token: 0x04000569 RID: 1385
		internal static MethodAttributes PublicOverrideMethodAttributes = MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig;

		// Token: 0x0400056A RID: 1386
		internal static MethodAttributes ProtectedOverrideMethodAttributes = MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig;

		// Token: 0x0400056B RID: 1387
		internal static MethodAttributes PrivateMethodAttributes = MethodAttributes.Private | MethodAttributes.HideBySig;

		// Token: 0x0400056C RID: 1388
		internal static Type[] EmptyTypeArray = new Type[0];

		// Token: 0x0400056D RID: 1389
		internal static string[] EmptyStringArray = new string[0];

		// Token: 0x0400056E RID: 1390
		private TypeBuilder typeBuilder;

		// Token: 0x0400056F RID: 1391
		private MethodBuilder methodBuilder;

		// Token: 0x04000570 RID: 1392
		private ILGenerator ilGen;

		// Token: 0x04000571 RID: 1393
		private Dictionary<string, ArgBuilder> argList;

		// Token: 0x04000572 RID: 1394
		private LocalScope currentScope;

		// Token: 0x04000573 RID: 1395
		private Dictionary<Tuple<Type, string>, Queue<LocalBuilder>> freeLocals;

		// Token: 0x04000574 RID: 1396
		private Stack blockStack;

		// Token: 0x04000575 RID: 1397
		private Label methodEndLabel;

		// Token: 0x04000576 RID: 1398
		internal LocalBuilder retLocal;

		// Token: 0x04000577 RID: 1399
		internal Label retLabel;

		// Token: 0x04000578 RID: 1400
		private Dictionary<Type, LocalBuilder> TmpLocals = new Dictionary<Type, LocalBuilder>();

		// Token: 0x04000579 RID: 1401
		private static OpCode[] BranchCodes = new OpCode[]
		{
			OpCodes.Bge,
			OpCodes.Bne_Un,
			OpCodes.Bgt,
			OpCodes.Ble,
			OpCodes.Beq,
			OpCodes.Blt
		};

		// Token: 0x0400057A RID: 1402
		private Stack leaveLabels = new Stack();

		// Token: 0x0400057B RID: 1403
		private static OpCode[] LdindOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Ldind_I1,
			OpCodes.Ldind_I2,
			OpCodes.Ldind_I1,
			OpCodes.Ldind_U1,
			OpCodes.Ldind_I2,
			OpCodes.Ldind_U2,
			OpCodes.Ldind_I4,
			OpCodes.Ldind_U4,
			OpCodes.Ldind_I8,
			OpCodes.Ldind_I8,
			OpCodes.Ldind_R4,
			OpCodes.Ldind_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Ldind_Ref
		};

		// Token: 0x0400057C RID: 1404
		private static OpCode[] LdelemOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Ldelem_Ref,
			OpCodes.Ldelem_Ref,
			OpCodes.Ldelem_I1,
			OpCodes.Ldelem_I2,
			OpCodes.Ldelem_I1,
			OpCodes.Ldelem_U1,
			OpCodes.Ldelem_I2,
			OpCodes.Ldelem_U2,
			OpCodes.Ldelem_I4,
			OpCodes.Ldelem_U4,
			OpCodes.Ldelem_I8,
			OpCodes.Ldelem_I8,
			OpCodes.Ldelem_R4,
			OpCodes.Ldelem_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Ldelem_Ref
		};

		// Token: 0x0400057D RID: 1405
		private static OpCode[] StelemOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Stelem_Ref,
			OpCodes.Stelem_Ref,
			OpCodes.Stelem_I1,
			OpCodes.Stelem_I2,
			OpCodes.Stelem_I1,
			OpCodes.Stelem_I1,
			OpCodes.Stelem_I2,
			OpCodes.Stelem_I2,
			OpCodes.Stelem_I4,
			OpCodes.Stelem_I4,
			OpCodes.Stelem_I8,
			OpCodes.Stelem_I8,
			OpCodes.Stelem_R4,
			OpCodes.Stelem_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Stelem_Ref
		};

		// Token: 0x0400057E RID: 1406
		private static OpCode[] ConvOpCodes = new OpCode[]
		{
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Conv_I1,
			OpCodes.Conv_I2,
			OpCodes.Conv_I1,
			OpCodes.Conv_U1,
			OpCodes.Conv_I2,
			OpCodes.Conv_U2,
			OpCodes.Conv_I4,
			OpCodes.Conv_U4,
			OpCodes.Conv_I8,
			OpCodes.Conv_U8,
			OpCodes.Conv_R4,
			OpCodes.Conv_R8,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop,
			OpCodes.Nop
		};

		// Token: 0x0400057F RID: 1407
		private static string tempFilesLocation = null;

		// Token: 0x04000580 RID: 1408
		private int initElseIfStack = -1;

		// Token: 0x04000581 RID: 1409
		private IfState elseIfState;

		// Token: 0x04000582 RID: 1410
		private int initIfStack = -1;

		// Token: 0x04000583 RID: 1411
		private Stack whileStack;

		// Token: 0x020000EE RID: 238
		internal class WhileState
		{
			// Token: 0x06000D19 RID: 3353 RVA: 0x0003A995 File Offset: 0x00038B95
			public WhileState(CodeGenerator ilg)
			{
				this.StartLabel = ilg.DefineLabel();
				this.CondLabel = ilg.DefineLabel();
				this.EndLabel = ilg.DefineLabel();
			}

			// Token: 0x04000584 RID: 1412
			public Label StartLabel;

			// Token: 0x04000585 RID: 1413
			public Label CondLabel;

			// Token: 0x04000586 RID: 1414
			public Label EndLabel;
		}
	}
}
