// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : AttributePropertySpec.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;

namespace WodiLib.SourceGenerator.Core.Dtos
{
    /// <summary>
    ///     属性プロパティの抽出。
    /// </summary>
    internal sealed class AttributePropertySpec
    {
        public string PropertyName { get; }
        public Type ClrType { get; }
        public bool IsRecursive { get; }
        public bool IsArray { get; }
        public bool IsNamedTypeSymbol { get; }

        public AttributePropertySpec(
            string propertyName,
            Type clrType,
            bool isRecursive = false,
            bool isArray = false,
            bool isNamedTypeSymbol = false
        )
        {
            PropertyName = propertyName;
            ClrType = clrType;
            IsRecursive = isRecursive;
            IsArray = isArray;
            IsNamedTypeSymbol = isNamedTypeSymbol;
        }

        public static AttributePropertySpec Simple<T>(string name) => new(name, typeof(T));

        public static AttributePropertySpec Recursive<T>(string name) => new(name, typeof(T), isRecursive: true);

        public static AttributePropertySpec Array(string name) => new(name, typeof(string[]), isArray: true);

        public static AttributePropertySpec RecursiveArray(string name)
            => new(name, typeof(string[]), isRecursive: true, isArray: true);

        public static AttributePropertySpec TypeSymbol(string name)
            => new(name, typeof(object), isNamedTypeSymbol: true);

        public static AttributePropertySpec RecursiveTypeSymbol(string name)
            => new(name, typeof(object), isRecursive: true, isNamedTypeSymbol: true);
    }
}
