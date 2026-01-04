using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Helpers
{
    public static class EnumValueConverterFactory
    {
        public static ValueConverter Create(Type enumType)
        {
            if (!enumType.IsEnum)
                throw new ArgumentException("Type must be an enum.", nameof(enumType));

            // Create delegates dynamically
            var converterType = typeof(ValueConverter<,>).MakeGenericType(enumType, typeof(string));

            var toString = Delegate.CreateDelegate(
                typeof(Func<,>).MakeGenericType(enumType, typeof(string)),
                typeof(EnumValueConverterFactory).GetMethod(nameof(EnumToString), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            );

            var fromString = Delegate.CreateDelegate(
                typeof(Func<,>).MakeGenericType(typeof(string), enumType),
                typeof(EnumValueConverterFactory).GetMethod(nameof(StringToEnum), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            );

            return (ValueConverter)Activator.CreateInstance(converterType, toString, fromString)!;
        }

        private static string EnumToString<TEnum>(TEnum value) where TEnum : struct, Enum
            => value.ToString();

        private static TEnum StringToEnum<TEnum>(string value) where TEnum : struct, Enum
            => (TEnum)Enum.Parse(typeof(TEnum), value);
    }
}

//Usage:

//var enumType = typeof(OrderStatus);
//var converter = EnumValueConverterFactory.Create(enumType);