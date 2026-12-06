// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ExtractedTypeInfo.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Immutable;

namespace WodiLib.SourceGenerator.Core.Dtos
{
    /// <summary>
    ///     型情報をプリミティブ型で保持するためのDTO。
    ///     output フェーズで SemanticModel にアクセスしないようにするための情報を保持する。
    /// </summary>
    internal sealed class ExtractedTypeInfo : IEquatable<ExtractedTypeInfo>
    {
        public string Name { get; }
        public string ClassName { get; }
        public string FullName { get; }
        public string Namespace { get; }
        public string AccessibilityText { get; }
        public bool IsAbstract { get; }
        public bool IsRecord { get; }
        public TypeKindValue TypeKind { get; }
        public bool IsExtended { get; }
        public string? BaseTypeFullName { get; }
        public EquatableArray<string> AllInterfaceFullNames { get; }
        public EquatableArray<ExtractedPropertyInfo> Properties { get; }
        public EquatableArray<ExtractedOuterTypeInfo> OuterTypes { get; }
        public ImmutableDictionary<string, object?> AttributeValues { get; }

        public ExtractedTypeInfo(
            string name,
            string className,
            string fullName,
            string @namespace,
            string accessibilityText,
            bool isAbstract,
            bool isRecord,
            TypeKindValue typeKind,
            bool isExtended,
            string? baseTypeFullName,
            EquatableArray<string> allInterfaceFullNames,
            EquatableArray<ExtractedPropertyInfo> properties,
            EquatableArray<ExtractedOuterTypeInfo> outerTypes,
            ImmutableDictionary<string, object?> attributeValues
        )
        {
            Name = name;
            ClassName = className;
            FullName = fullName;
            Namespace = @namespace;
            AccessibilityText = accessibilityText;
            IsAbstract = isAbstract;
            IsRecord = isRecord;
            TypeKind = typeKind;
            IsExtended = isExtended;
            BaseTypeFullName = baseTypeFullName;
            AllInterfaceFullNames = allInterfaceFullNames;
            Properties = properties;
            OuterTypes = outerTypes;
            AttributeValues = attributeValues;
        }

        public T? GetAttr<T>(string propertyName, T? defaultValue = default)
        {
            if (AttributeValues.TryGetValue(propertyName, out var value) && value is T typed)
                return typed;
            return defaultValue;
        }

        public string[]? GetAttrArray(string propertyName)
        {
            if (AttributeValues.TryGetValue(propertyName, out var value) && value is string[] arr)
                return arr;
            return null;
        }

        public string ClassOrRecordOrStruct
        {
            get
            {
                if (IsRecord) return "record";
                return TypeKind == TypeKindValue.Class
                    ? "class"
                    : "struct";
            }
        }

        public bool Equals(ExtractedTypeInfo? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Name == other.Name
                   && ClassName == other.ClassName
                   && FullName == other.FullName
                   && Namespace == other.Namespace
                   && AccessibilityText == other.AccessibilityText
                   && IsAbstract == other.IsAbstract
                   && IsRecord == other.IsRecord
                   && TypeKind == other.TypeKind
                   && IsExtended == other.IsExtended
                   && BaseTypeFullName == other.BaseTypeFullName
                   && AllInterfaceFullNames.Equals(other.AllInterfaceFullNames)
                   && Properties.Equals(other.Properties)
                   && OuterTypes.Equals(other.OuterTypes)
                   && DictionaryEquals(AttributeValues, other.AttributeValues);
        }

        public override bool Equals(object? obj) => Equals(obj as ExtractedTypeInfo);

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = 17;
                hash = hash * 31 + FullName.GetHashCode();
                hash = hash * 31 + Namespace.GetHashCode();
                return hash;
            }
        }

        private static bool DictionaryEquals(
            ImmutableDictionary<string, object?> a,
            ImmutableDictionary<string, object?> b
        )
        {
            if (a.Count != b.Count) return false;
            foreach (var kvp in a)
            {
                if (!b.TryGetValue(kvp.Key, out var otherValue)) return false;
                if (!Equals(kvp.Value, otherValue)) return false;
            }

            return true;
        }
    }
}
