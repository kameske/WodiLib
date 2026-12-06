// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : Diagnostics.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using Microsoft.CodeAnalysis;

namespace WodiLib.SourceGenerator.Core.Constants
{
    /// <summary>
    ///     <see cref="DiagnosticDescriptor"/> の定義を集めたクラス
    /// </summary>
    internal static class Diagnostics
    {
        private static readonly DiagnosticDescriptor WLSG0001_EmitFailed = new(
            id: "WLSG0001",
            title: "WodiLib SourceGenerator Error",
            messageFormat: "{0} のソース生成中に例外が発生しました: {1}",
            category: "WodiLib.SourceGenerator",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        /// <summary>
        ///     Emit 失敗時の <see cref="Diagnostic"/>
        /// </summary>
        public static Diagnostic CreateWLSG0001_EmitFailed(
            Location location,
            string targetAttributeFullName,
            string exMessage
        )
            => Diagnostic.Create(
                WLSG0001_EmitFailed,
                location,
                targetAttributeFullName,
                exMessage
            );
    }
}
