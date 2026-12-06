// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ExtractedOuterTypeInfo.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;

namespace WodiLib.SourceGenerator.Core.Dtos
{
    /// <summary>
    ///     ネストクラスの外側の型情報。
    /// </summary>
    internal sealed class ExtractedOuterTypeInfo : IEquatable<ExtractedOuterTypeInfo>
    {
        public string Name { get; }
        public string AccessibilityText { get; }
        public bool IsAbstract { get; }
        public bool IsRecord { get; }
        public TypeKindValue TypeKind { get; }

        public ExtractedOuterTypeInfo(
            string name,
            string accessibilityText,
            bool isAbstract,
            bool isRecord,
            TypeKindValue typeKind
        )
        {
            Name = name;
            AccessibilityText = accessibilityText;
            IsAbstract = isAbstract;
            IsRecord = isRecord;
            TypeKind = typeKind;
        }

        public bool Equals(ExtractedOuterTypeInfo? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Name == other.Name
                   && AccessibilityText == other.AccessibilityText
                   && IsAbstract == other.IsAbstract
                   && IsRecord == other.IsRecord
                   && TypeKind == other.TypeKind;
        }

        public override bool Equals(object? obj) => Equals(obj as ExtractedOuterTypeInfo);

        public override int GetHashCode()
        {
            unchecked
            {
                return (Name.GetHashCode() * 31) + TypeKind.GetHashCode();
            }
        }
    }
}
