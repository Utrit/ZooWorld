using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Utils
{
    public static class TypeUtils
    {
        public static IEnumerable<Type> GetImplementingTypes<T>()
        {
            var type = typeof(T);
            return Assembly.GetAssembly(type).GetTypes().Where(x=> type.IsAssignableFrom(x));
        } 
    }
}