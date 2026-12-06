// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : PreComputedFlag.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using Microsoft.CodeAnalysis;

namespace WodiLib.SourceGenerator.Core.Dtos
{
    /// <summary>
    ///     ソースコード出力処理の transform フェーズで事前計算するフラグ。
    ///     output フェーズで SemanticModel にアクセスしないようにするため、
    ///     必要な計算を transform フェーズで行いその結果を保持する。
    /// </summary>
    internal sealed class PreComputedFlag
    {
        public string Key { get; }
        private readonly Func<INamedTypeSymbol, AttributeData, object?> compute;

        public PreComputedFlag(string key, Func<INamedTypeSymbol, AttributeData, object?> compute)
        {
            Key = key;
            this.compute = compute;
        }

        public object? Compute(INamedTypeSymbol typeSymbol, AttributeData attributeData)
            => compute(typeSymbol, attributeData);
    }
}
