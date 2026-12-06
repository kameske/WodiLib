// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : IMainSourceAddable.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using WodiLib.SourceGenerator.Core.Dtos;

namespace WodiLib.SourceGenerator.Core
{
    internal interface IMainSourceAddable
    {
        /// <summary>SourceGenerator 対象に付与する Attribute のフルネーム</summary>
        public string TargetAttributeFullName { get; }

        /// <summary>
        ///     属性から抽出すべきプロパティ仕様の一覧。
        /// </summary>
        IReadOnlyList<AttributePropertySpec> AttributePropertySpecs { get; }

        /// <summary>
        ///     transform フェーズで事前計算するフラグの一覧。
        /// </summary>
        IReadOnlyList<PreComputedFlag> PreComputedFlags { get; }

        /// <summary>
        ///     自動生成したソースファイル出力処理
        /// </summary>
        public void EmitGeneratedSource(
            SourceProductionContext context,
            ExtractedTypeInfo typeInfo,
            ILogger logger
        );
    }
}
