// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : NamedTypeSymbolExtension.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Linq;
using Microsoft.CodeAnalysis;
using WodiLib.SourceGenerator.Core.Dtos;

namespace WodiLib.SourceGenerator.Core.Extensions
{
    /// <summary>
    ///     <see cref="INamedTypeSymbol"/> 拡張クラス
    /// </summary>
    internal static class NamedTypeSymbolExtension
    {
        /// <summary>
        ///     自身が <paramref name="targetFullName"/> と同じ名前を持つクラスであるかを判定する。
        /// </summary>
        /// <param name="symbol">判定対象</param>
        /// <param name="targetFullName">継承判定クラス名（フル）</param>
        /// <returns>同じクラスの場合<see langword="true"/></returns>
        public static bool IsSame(this INamedTypeSymbol symbol, string targetFullName)
        {
            return symbol.FullName().Equals(targetFullName);
        }

        /// <summary>
        ///     自身が <paramref name="targetFullName"/> と同じ名前を持つクラスか、またはそれを継承したクラスであるかを判定する。
        /// </summary>
        /// <param name="symbol">判定対象</param>
        /// <param name="targetFullName">継承判定クラス名（フル）</param>
        /// <returns>同じクラス、または継承している場合<see langword="true"/></returns>
        public static bool IsSameOrExtended(this INamedTypeSymbol symbol, string targetFullName)
        {
            if (symbol.IsSame(targetFullName))
            {
                return true;
            }

            return IsExtended(symbol, targetFullName);
        }

        /// <summary>
        ///     自身が何らかのクラス（object以外）を継承したクラスであるかを判定する。
        /// </summary>
        /// <param name="symbol">判定対象</param>
        /// <returns>継承している場合<see langword="true"/></returns>
        public static bool IsExtended(this INamedTypeSymbol symbol)
        {
            var baseType = symbol.BaseType;
            return baseType is not null
                   && baseType.SpecialType != SpecialType.System_Object
                   && baseType.SpecialType != SpecialType.System_ValueType;
        }

        /// <summary>
        ///     自身が <paramref name="targetFullName"/> を継承したクラスであるかを判定する。
        /// </summary>
        /// <param name="symbol">判定対象</param>
        /// <param name="targetFullName">継承判定クラス名（フル）</param>
        /// <returns>継承している場合<see langword="true"/></returns>
        public static bool IsExtended(this INamedTypeSymbol symbol, string targetFullName)
        {
            var baseType = symbol.BaseType;
            if (baseType is null) return false;

            var fullName = baseType.FullName();
            if (fullName.Equals(targetFullName))
            {
                return true;
            }

            return IsExtended(baseType, targetFullName);
        }

        /// <summary>
        ///     クラス名を取得する。
        /// </summary>
        /// <param name="symbol">対象</param>
        /// <returns>名称</returns>
        public static string ClassName(this INamedTypeSymbol symbol)
        {
            var generic = "";
            if (symbol.Arity > 0)
            {
                generic =
                    $"<{string.Join(", ", symbol.TypeArguments.Select(arg => arg.ToString()))}>";
            }

            return $"{symbol.Name}{generic}";
        }

        /// <summary>
        ///     名前空間名を含む全名称を取得する。
        /// </summary>
        /// <param name="symbol">対象</param>
        /// <returns>名称</returns>
        public static string FullName(this INamedTypeSymbol symbol)
        {
            return symbol.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);
        }

        /// <summary>
        ///     親クラスを起点として、親クラスに遡りながら、指定した名前のプロパティが定義されているか判定する。
        /// </summary>
        /// <param name="symbol"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public static bool IsParentImplementsPropertyRecursive(this INamedTypeSymbol symbol, string propertyName)
        {
            var current = symbol.BaseType;
            while (current is not null)
            {
                var attr = current.GetMembers(propertyName).OfType<IPropertySymbol>().Any();
                if (attr)
                {
                    return true;
                }

                current = current.BaseType;
            }

            return false;
        }

        /// <summary>
        ///     親クラスを起点として、親クラスに遡りながら、指定した名前のプロパティが定義されているか判定する。
        ///     プロパティが定義されていなくても、
        ///     自動生成対象となった属性クラスの基底クラスまたはその派生クラスが親クラスに属性として付与されている場合、
        ///     定義されているとみなす。
        /// </summary>
        /// <param name="symbol"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="attributeData"></param>
        /// <returns></returns>
        public static bool IsParentImplementsPropertyRecursive(
            this INamedTypeSymbol symbol,
            PropertyInfo propertyInfo,
            AttributeData attributeData
        )
        {
            // 基底クラスに付与された属性の指定を探す
            var rootAttributeClass = attributeData.AttributeClass!;
            for (var current = rootAttributeClass; current is not null; current = current.BaseType)
            {
                if (current.Name == "Attribute")
                {
                    break;
                }

                rootAttributeClass = current;
            }

            for (var current = symbol.BaseType; current is not null; current = current.BaseType)
            {
                // 基底クラスの実装を探す
                var attr = current.GetMembers(propertyInfo.Name).OfType<IPropertySymbol>().Any();
                if (attr)
                {
                    return true;
                }

                // 基底クラスに付与された属性でプロパティが指定されているか探す
                var attrData = current.GetAttributes()
                    .FirstOrDefault(a => a.AttributeClass?.IsDerivedFrom(rootAttributeClass) ?? false);
                var propData = attrData?.GetPropertyData<object?>(propertyInfo.Name);
                if (propData != null && propData.ToString() != propertyInfo.DefaultValue?.ToString())
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        ///     指定したクラスから継承されているか判定する。
        /// </summary>
        /// <param name="derived"></param>
        /// <param name="baseType"></param>
        /// <returns></returns>
        public static bool IsDerivedFrom(this INamedTypeSymbol derived, INamedTypeSymbol? baseType)
        {
            for (var current = derived; current != null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current, baseType))
                    return true;
            }

            return false;
        }

        /// <summary>
        ///     Enum 型から、指定された値に対応するメンバー名を取得する
        /// </summary>
        /// <param name="enumType">Enum 型</param>
        /// <param name="value">Enum の値</param>
        /// <returns>メンバー名（見つからない場合は null）</returns>
        public static string? GetEnumMemberName(this INamedTypeSymbol? enumType, object? value)
        {
            return enumType?.GetMembers()
                .OfType<IFieldSymbol>()
                .Where(f => f.IsConst && f.ConstantValue?.Equals(value) == true)
                .Select(f => f.Name)
                .FirstOrDefault();
        }
    }
}
