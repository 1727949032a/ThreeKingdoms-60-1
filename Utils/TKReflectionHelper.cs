using System;
using System.Linq;
using System.Reflection;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x02000013 RID: 19
	public static class TKReflectionHelper
	{
		// Token: 0x06000072 RID: 114 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		public static TField GetPrivateFieldValue<TInstance, TField>(object instance, string fieldName)
		{
			bool flag = instance == null;
			if (flag)
			{
				throw new ArgumentNullException("instance", "Instance cannot be null.");
			}
			Type typeFromHandle = typeof(TInstance);
			FieldInfo field = typeFromHandle.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag2 = field == null;
			if (flag2)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Field '",
					fieldName,
					"' not found in type '",
					typeFromHandle.FullName,
					"'."
				}), "fieldName");
			}
			return (TField)((object)field.GetValue(instance));
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000BA58 File Offset: 0x00009C58
		public static void SetPrivateFieldValue<TInstance, TField>(TInstance instance, string fieldName, TField value)
		{
			Type typeFromHandle = typeof(TInstance);
			FieldInfo field = typeFromHandle.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag = field == null;
			if (flag)
			{
				throw new ArgumentException(string.Format("Field '{0}' not found on type '{1}'", field, typeFromHandle.FullName));
			}
			field.SetValue(instance, value);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000BAB4 File Offset: 0x00009CB4
		public static T GetStaticFieldValue<T>(Type type, string fieldName)
		{
			FieldInfo field = type.GetField(fieldName, BindingFlags.Static | BindingFlags.NonPublic);
			bool flag = field != null && field.FieldType == typeof(T);
			if (flag)
			{
				return (T)((object)field.GetValue(null));
			}
			throw new ArgumentException("Field not found or not a static field of the specified type.");
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000BB10 File Offset: 0x00009D10
		public static TProperty GetStaticPropertyValue<TClass, TProperty>(string propertyName)
		{
			Type typeFromHandle = typeof(TClass);
			PropertyInfo property = typeFromHandle.GetProperty(propertyName, BindingFlags.Static | BindingFlags.NonPublic);
			bool flag = property == null;
			if (flag)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Property '",
					propertyName,
					"' not found in type '",
					typeFromHandle.FullName,
					"'."
				}), "propertyName");
			}
			return (TProperty)((object)property.GetValue(null));
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000BB8C File Offset: 0x00009D8C
		public static void SetStaticPropertyValue<TProperty>(Type type, string propertyName, TProperty value)
		{
			PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			bool flag = property == null;
			if (flag)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Property '",
					propertyName,
					"' not found in type '",
					type.FullName,
					"' or is not static."
				}));
			}
			MethodInfo setMethod = property.SetMethod;
			bool flag2 = setMethod == null || !setMethod.IsStatic;
			if (flag2)
			{
				throw new ArgumentException("Property '" + propertyName + "' is either read-only or does not have a static setter.");
			}
			bool flag3 = !property.PropertyType.IsAssignableFrom(typeof(TProperty));
			if (flag3)
			{
				throw new ArgumentException(string.Format("Property '{0}' is of type '{1}', but value is of type '{2}'.", propertyName, property.PropertyType, typeof(TProperty)));
			}
			property.SetValue(null, value);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000BC6C File Offset: 0x00009E6C
		public static void SetStaticFieldValue<TField>(Type type, string fieldName, TField value)
		{
			FieldInfo field = type.GetField(fieldName, BindingFlags.Static | BindingFlags.NonPublic);
			bool flag = field == null;
			if (flag)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Field '",
					fieldName,
					"' not found in type '",
					type.FullName,
					"' or is not static."
				}));
			}
			bool flag2 = !field.FieldType.IsAssignableFrom(typeof(TField));
			if (flag2)
			{
				throw new ArgumentException(string.Format("Field '{0}' is of type '{1}', but value is of type '{2}'.", fieldName, field.FieldType, typeof(TField)));
			}
			field.SetValue(null, value);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000BD14 File Offset: 0x00009F14
		public static TProperty GetPrivatePropertyValue<TInstance, TProperty>(TInstance instance, string propertyName)
		{
			bool flag = instance == null;
			if (flag)
			{
				throw new ArgumentNullException("instance", "Instance cannot be null.");
			}
			Type typeFromHandle = typeof(TInstance);
			PropertyInfo property = typeFromHandle.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag2 = property == null;
			if (flag2)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Property '",
					propertyName,
					"' not found in type '",
					typeFromHandle.FullName,
					"'."
				}), "propertyName");
			}
			return (TProperty)((object)property.GetValue(instance));
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		public static void SetPrivatePropertyValue<TInstance, TProperty>(TInstance instance, string propertyName, TProperty value)
		{
			bool flag = instance == null;
			if (flag)
			{
				throw new ArgumentNullException("instance", "Instance cannot be null.");
			}
			Type typeFromHandle = typeof(TInstance);
			PropertyInfo property = typeFromHandle.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			bool flag2 = property == null;
			if (flag2)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Property '",
					propertyName,
					"' not found in type '",
					typeFromHandle.FullName,
					"'."
				}), "propertyName");
			}
			property.SetValue(instance, value);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000BE50 File Offset: 0x0000A050
		public static object CreateInstance(Type type, params object[] constructorArgs)
		{
			Type[] array = (from a in constructorArgs
			select a.GetType()).ToArray<Type>();
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, array, null);
			bool flag = constructor == null;
			if (flag)
			{
				throw new ArgumentException("Constructor not found for type 'type' with argument types [" + string.Join(", ", (from t in array
				select "t").ToArray<string>()) + "]");
			}
			return constructor.Invoke(constructorArgs);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000BEF8 File Offset: 0x0000A0F8
		public static object InvokeNonPublicMethod<TInstance>(TInstance instance, string methodName, params object[] methodArgs)
		{
			bool flag = instance == null;
			if (flag)
			{
				throw new ArgumentNullException("instance", "Instance cannot be null.");
			}
			Type typeFromHandle = typeof(TInstance);
			MethodInfo method = typeFromHandle.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
			bool flag2 = method == null;
			if (flag2)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Method '",
					methodName,
					"' not found in type '",
					typeFromHandle.FullName,
					"'."
				}), "methodName");
			}
			return method.Invoke(instance, methodArgs);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000BF94 File Offset: 0x0000A194
		public static object InvokeNonPublicStaticMethod(Type type, string methodName, params object[] methodArgs)
		{
			bool flag = type == null;
			if (flag)
			{
				throw new ArgumentNullException("type", "Type cannot be null.");
			}
			MethodInfo method = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic);
			bool flag2 = method == null;
			if (flag2)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Method '",
					methodName,
					"' not found in type '",
					type.FullName,
					"'."
				}), "methodName");
			}
			return method.Invoke(null, methodArgs);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000C01C File Offset: 0x0000A21C
		public static object InvokeInternalMethod<TInstance>(TInstance instance, string methodName, params object[] methodArgs)
		{
			bool flag = instance == null;
			if (flag)
			{
				throw new ArgumentNullException("instance", "Instance cannot be null.");
			}
			Type typeFromHandle = typeof(TInstance);
			MethodInfo method = typeFromHandle.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			bool flag2 = method == null;
			if (flag2)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Method '",
					methodName,
					"' not found in type '",
					typeFromHandle.FullName,
					"'."
				}), "methodName");
			}
			return method.Invoke(instance, methodArgs);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public static object InvokeInternalStaticMethod(Type type, string methodName, params object[] methodArgs)
		{
			bool flag = type == null;
			if (flag)
			{
				throw new ArgumentNullException("type", "Type cannot be null.");
			}
			MethodInfo method = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			bool flag2 = method == null;
			if (flag2)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Method '",
					methodName,
					"' not found in type '",
					type.FullName,
					"'."
				}), "methodName");
			}
			return method.Invoke(null, methodArgs);
		}
	}
}
