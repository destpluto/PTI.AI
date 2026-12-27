using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CustomExtensions
{
    // Extension methods must be defined in a static class.
    public static class StringExtension
    {
        // This is the extension method. 
        // The first parameter takes the "this" modifier
        // and specifies the type for which the method is defined.
        public static int WordCount(this String str)
        {
            return str.Split(new char[] { ' ', '.', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
    public static class InheritHelper
    {
        public static void FillProperties<T, Tbase>(this T target, Tbase baseInstance)
            where T : Tbase
        {
            Type t = typeof(T);
            Type tb = typeof(Tbase);
            PropertyInfo[] properties = tb.GetProperties();
            foreach (PropertyInfo pi in properties)
            {
                // Skip unreadable and writeprotected ones
                if (!pi.CanRead || !pi.CanWrite) continue;
                // Read value
                object value = pi.GetValue(baseInstance, null);
                // Get Property of target class
                PropertyInfo pi_target = t.GetProperty(pi.Name);
                // Write value to target
                pi_target.SetValue(target, value, null);
            }
        }
    }

    public static class ObjectExtensions
    {
        public static void SetProperties(this object newClassIntance, object mainClassInstance)
        {
            var bindingFlags = BindingFlags.Public | BindingFlags.Instance;
            var mainClassType = mainClassInstance.GetType();

            MemberInfo[] members = mainClassType.GetFields(bindingFlags).Cast<MemberInfo>()
                .Concat(mainClassType.GetProperties(bindingFlags)).ToArray();

            foreach (var memberInfo in members)
            {
                if (memberInfo.MemberType == MemberTypes.Property)
                {
                    var propertyInfo = memberInfo as PropertyInfo;
                    object value = propertyInfo.GetValue(mainClassInstance, null);

                    if (null != value)
                        propertyInfo.SetValue(newClassIntance, value, null);
                }
                else
                {
                    var fieldInfo = memberInfo as FieldInfo;
                    object value = fieldInfo.GetValue(mainClassInstance);

                    if (null != value)
                        fieldInfo.SetValue(newClassIntance, value);
                }
            }
        }
    }
}