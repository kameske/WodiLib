// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ExtractedPropertyInfo.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;

namespace WodiLib.SourceGenerator.Core.Dtos
{
    /// <summary>
    ///     プロパティ情報をプリミティブ型で保持するためのDTO。
    /// </summary>
    internal sealed class ExtractedPropertyInfo : IEquatable<ExtractedPropertyInfo>
    {
        public string Name { get; }
        public string TypeFullName { get; }
        public string AccessibilityText { get; }
        public bool IsStatic { get; }
        public bool IsInitOnly { get; }
        public bool IsTypeKindClass { get; }

        public ExtractedPropertyInfo(
            string name,
            string typeFullName,
            string accessibilityText,
            bool isStatic,
            bool isInitOnly,
            bool isTypeKindClass
        )
        {
            Name = name;
            TypeFullName = typeFullName;
            AccessibilityText = accessibilityText;
            IsStatic = isStatic;
            IsInitOnly = isInitOnly;
            IsTypeKindClass = isTypeKindClass;
        }

        public bool Equals(ExtractedPropertyInfo? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Name == other.Name
                   && TypeFullName == other.TypeFullName
                   && AccessibilityText == other.AccessibilityText
                   && IsStatic == other.IsStatic
                   && IsInitOnly == other.IsInitOnly
                   && IsTypeKindClass == other.IsTypeKindClass;
        }

        public override bool Equals(object? obj) => Equals(obj as ExtractedPropertyInfo);

        public override int GetHashCode()
        {
            unchecked
            {
                return (Name.GetHashCode() * 31) + TypeFullName.GetHashCode();
            }
        }
    }
}
