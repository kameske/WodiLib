// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : TypeInfoExtractor.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using WodiLib.SourceGenerator.Core.Dtos;
using WodiLib.SourceGenerator.Core.Extensions;
using WodiLib.SourceGenerator.Core.SourceBuilder;

namespace WodiLib.SourceGenerator.Core.Extraction
{
    /// <summary>
    ///     データ抽出処理。
    ///     <see cref="ExtractedTypeInfo"/> を生成するための処理を定義する。
    /// </summary>
    internal static class TypeInfoExtractor
    {
        /// <summary>
        ///     <see cref="ExtractedTypeInfo"/> インスタンスを生成する。
        /// </summary>
        /// <param name="semanticModel">セマンティックモデル</param>
        /// <param name="typeDecl">型宣言構文ノード</param>
        /// <param name="typeSymbol">型シンボル</param>
        /// <param name="selfAttributeData">対象属性のデータ</param>
        /// <param name="targetAttributeInfo">ソース生成対象属性の情報</param>
        /// <returns>ソース生成対象型の情報を保持した <see cref="ExtractedTypeInfo"/> インスタンス</returns>
        public static ExtractedTypeInfo Extract(
            SemanticModel semanticModel,
            BaseTypeDeclarationSyntax typeDecl,
            INamedTypeSymbol typeSymbol,
            AttributeData selfAttributeData,
            IMainSourceAddable targetAttributeInfo
        )
        {
            var attributeValues = ExtractAttributeValues(
                selfAttributeData,
                typeSymbol,
                targetAttributeInfo
            );

            return new ExtractedTypeInfo(
                name: typeSymbol.Name,
                className: typeSymbol.ClassName(),
                fullName: typeSymbol.FullName(),
                @namespace: typeSymbol.Namespace(),
                accessibilityText: AccessibilityConverter.ConvertSourceText(typeSymbol.DeclaredAccessibility),
                isAbstract: typeSymbol.IsAbstract,
                isRecord: typeSymbol.IsRecord,
                typeKind: ConvertTypeKind(typeSymbol.TypeKind),
                isExtended: typeSymbol.IsExtended(),
                baseTypeFullName: ExtractBaseTypeFullName(typeSymbol),
                allInterfaceFullNames: ExtractAllInterfaces(typeSymbol),
                properties: ExtractProperties(typeSymbol),
                outerTypes: ExtractOuterTypes(typeDecl, semanticModel),
                attributeValues: attributeValues
            );
        }

        private static ImmutableDictionary<string, object?> ExtractAttributeValues(
            AttributeData selfAttributeData,
            INamedTypeSymbol typeSymbol,
            IMainSourceAddable targetAttributeInfo
        )
        {
            var builder = ImmutableDictionary.CreateBuilder<string, object?>();

            foreach (var spec in targetAttributeInfo.AttributePropertySpecs)
            {
                object? value;
                if (spec.IsArray)
                {
                    value = spec.IsRecursive
                        ? selfAttributeData.GetArrayPropertyDataRecursive(spec.PropertyName)
                        : selfAttributeData.GetArrayPropertyData(spec.PropertyName);
                }
                else if (spec.IsNamedTypeSymbol)
                {
                    var symbol = spec.IsRecursive
                        ? selfAttributeData.GetPropertyDataRecursive<INamedTypeSymbol>(spec.PropertyName)
                        : selfAttributeData.GetPropertyData<INamedTypeSymbol>(spec.PropertyName);
                    value = symbol?.FullName();
                }
                else if (spec.ClrType == typeof(string))
                {
                    value = spec.IsRecursive
                        ? selfAttributeData.GetPropertyDataRecursive<string>(spec.PropertyName)
                        : selfAttributeData.GetPropertyData<string>(spec.PropertyName);
                }
                else if (spec.ClrType == typeof(int) || spec.ClrType == typeof(int?))
                {
                    value = spec.IsRecursive
                        ? selfAttributeData.GetPropertyDataRecursive<int?>(spec.PropertyName)
                        : selfAttributeData.GetPropertyData<int?>(spec.PropertyName);
                }
                else if (spec.ClrType == typeof(bool) || spec.ClrType == typeof(bool?))
                {
                    value = spec.IsRecursive
                        ? selfAttributeData.GetPropertyDataRecursive<bool?>(spec.PropertyName)
                        : selfAttributeData.GetPropertyData<bool?>(spec.PropertyName);
                }
                else
                {
                    value = spec.IsRecursive
                        ? selfAttributeData.GetPropertyDataRecursive<object>(spec.PropertyName)
                        : selfAttributeData.GetPropertyData<object>(spec.PropertyName);
                }

                builder[spec.PropertyName] = value;
            }

            foreach (var preComputed in targetAttributeInfo.PreComputedFlags)
            {
                var result = preComputed.Compute(typeSymbol, selfAttributeData);
                builder[preComputed.Key] = result;
            }

            return builder.ToImmutable();
        }

        private static TypeKindValue ConvertTypeKind(TypeKind typeKind)
        {
            return typeKind switch
            {
                TypeKind.Class => TypeKindValue.Class,
                TypeKind.Struct => TypeKindValue.Struct,
                TypeKind.Interface => TypeKindValue.Interface,
                _ => TypeKindValue.Class,
            };
        }

        private static string? ExtractBaseTypeFullName(INamedTypeSymbol symbol)
        {
            var baseType = symbol.BaseType;
            if (baseType is null
                || baseType.SpecialType == SpecialType.System_Object
                || baseType.SpecialType == SpecialType.System_ValueType)
            {
                return null;
            }

            return baseType.FullName();
        }

        private static EquatableArray<string> ExtractAllInterfaces(INamedTypeSymbol symbol)
        {
            if (symbol.AllInterfaces.Length == 0)
                return EquatableArray<string>.Empty;

            return new EquatableArray<string>(
                symbol.AllInterfaces.Select(i => i.ToDisplayString()).ToImmutableArray()
            );
        }

        private static EquatableArray<ExtractedPropertyInfo> ExtractProperties(INamedTypeSymbol symbol)
        {
            var props = symbol.GetMembers()
                .OfType<IPropertySymbol>()
                .Where(p => !p.IsImplicitlyDeclared)
                .Select(p => new ExtractedPropertyInfo(
                        name: p.Name,
                        typeFullName: p.Type.FullName(),
                        accessibilityText: AccessibilityConverter.ConvertSourceText(p.DeclaredAccessibility),
                        isStatic: p.IsStatic,
                        isInitOnly: p.SetMethod?.IsInitOnly ?? false,
                        isTypeKindClass: p.Type.TypeKind == TypeKind.Class
                    )
                )
                .ToImmutableArray();

            return new EquatableArray<ExtractedPropertyInfo>(props);
        }

        private static EquatableArray<ExtractedOuterTypeInfo> ExtractOuterTypes(
            BaseTypeDeclarationSyntax typeDecl,
            SemanticModel semanticModel
        )
        {
            var outerTypes = new List<ExtractedOuterTypeInfo>();
            var current = typeDecl.Parent;
            while (current is BaseTypeDeclarationSyntax outerDecl)
            {
                var outerSymbol = semanticModel.GetDeclaredSymbol(outerDecl);
                if (outerSymbol is INamedTypeSymbol namedOuter)
                {
                    outerTypes.Add(
                        new ExtractedOuterTypeInfo(
                            name: namedOuter.Name,
                            accessibilityText: AccessibilityConverter.ConvertSourceText(
                                namedOuter.DeclaredAccessibility
                            ),
                            isAbstract: namedOuter.IsAbstract && namedOuter.TypeKind != TypeKind.Interface,
                            isRecord: namedOuter.IsRecord,
                            typeKind: ConvertTypeKind(namedOuter.TypeKind)
                        )
                    );
                }

                current = current.Parent;
            }

            return new EquatableArray<ExtractedOuterTypeInfo>(outerTypes.ToImmutableArray());
        }
    }
}
