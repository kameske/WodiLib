// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : GeneratorBase.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using WodiLib.SourceGenerator.Core.Constants;
using WodiLib.SourceGenerator.Core.Extensions;
using WodiLib.SourceGenerator.Core.Extraction;

namespace WodiLib.SourceGenerator.Core
{
    /// <summary>
    ///     各種Generator基底クラス
    /// </summary>
    public abstract class GeneratorBase : IIncrementalGenerator
    {
        /// <summary>ログファイルに付与するキー名</summary>
        private protected abstract string Key { get; }

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            try
            {
                /*
                    必要な Attribute, Enum などの初期登録を行う
                */
                context.RegisterPostInitializationOutput(ctx =>
                    {
                        var logger = new DefaultLogger();
                        logger.AppendLine($"{Key} Start");

                        var cnt = 0;
                        foreach (var info in PostInitializationRegisterInfoList)
                        {
                            cnt++;
                            try
                            {
                                logger.AppendLine(info.ToString());
                                info.Emit(ctx, logger);
                            }
                            catch (Exception ex)
                            {
                                logger.AppendLine(
                                    $"        {cnt}{StringConstants.NewLine}{info}{StringConstants.NewLine}{ex}{StringConstants.NewLine}"
                                );
                            }
                        }

                        if (logger.HasLog)
                        {
                            ctx.AddSource($"{Key}_RegisterForPostInitialization.log", logger.ToOutputText());
                        }
                    }
                );

                /*
                    Provider 作成・出力処理登録
                */
                foreach (var targetAttributeInfo in TargetAttributeInfoList)
                {
                    var provider = context.SyntaxProvider.CreateSyntaxProvider(
                            predicate: static (syntaxNode, _) =>
                                // クラス・レコード・構造体のみ対象
                                (syntaxNode is ClassDeclarationSyntax cls && cls.AttributeLists.Count > 0)
                                || (syntaxNode is RecordDeclarationSyntax rec && rec.AttributeLists.Count > 0)
                                || (syntaxNode is StructDeclarationSyntax str && str.AttributeLists.Count > 0),
                            transform: (ctx, _) =>
                            {
                                // 対象ノードをキャスト
                                var typeDecl = ctx.Node as BaseTypeDeclarationSyntax;
                                if (typeDecl is null) return null;

                                // 属性ごとに確認
                                foreach (var attrList in typeDecl.AttributeLists)
                                {
                                    foreach (var attrSyntax in attrList.Attributes)
                                    {
                                        var symbolInfo = ctx.SemanticModel.GetSymbolInfo(attrSyntax);
                                        var ctorSymbol = symbolInfo.Symbol as IMethodSymbol;
                                        if (ctorSymbol is null) continue;

                                        var attrClassSymbol = ctorSymbol.ContainingType;

                                        if (attrClassSymbol.IsSameOrExtended(
                                                targetAttributeInfo.TargetAttributeFullName
                                            ))
                                        {
                                            var typeSymbol =
                                                ctx.SemanticModel.GetDeclaredSymbol(typeDecl) as INamedTypeSymbol;
                                            if (typeSymbol is null) return null;

                                            var selfAttributeData = typeSymbol.GetAttributes()
                                                .FirstOrDefault(a =>
                                                    a.AttributeClass is not null
                                                    && a.AttributeClass.IsSameOrExtended(
                                                        targetAttributeInfo.TargetAttributeFullName
                                                    )
                                                );
                                            if (selfAttributeData is null) return null;

                                            return TypeInfoExtractor.Extract(
                                                ctx.SemanticModel,
                                                typeDecl,
                                                typeSymbol,
                                                selfAttributeData,
                                                targetAttributeInfo
                                            );
                                        }
                                    }
                                }

                                return null;
                            }
                        )
                        .Where(static x => x != null);

                    var key = Key;
                    context.RegisterSourceOutput(
                        provider,
                        (ctx, typeInfo) =>
                        {
                            if (typeInfo is null) return;
                            var logger = new DefaultLogger();
                            try
                            {
                                logger.AppendLine($"start Emit {targetAttributeInfo.TargetAttributeFullName}.");
                                targetAttributeInfo.EmitGeneratedSource(ctx, typeInfo, logger);
                            }
                            catch (Exception ex)
                            {
                                logger.AppendLine(ex.ToString());
                                ctx.AddSource($"{key}_EmitGeneratedSourceError.log", ex.ToString());
                                ctx.ReportDiagnostic(
                                    Diagnostics.CreateWLSG0001_EmitFailed(
                                        Location.None,
                                        targetAttributeInfo.TargetAttributeFullName,
                                        ex.ToString()
                                    )
                                );
                            }
                        }
                    );
                }
            }
            catch (Exception ex)
            {
                context.RegisterPostInitializationOutput(ctx =>
                    ctx.AddSource(
                        $"{Key}_InitializeError.log",
                        $"// {ex.Message}{StringConstants.NewLine}// {ex.StackTrace}"
                    )
                );
            }
        }

        /// <summary>
        ///     初期登録に必要な Attribute や Enum などの情報一覧
        /// </summary>
        private protected abstract IInitializeSourceAddable[] PostInitializationRegisterInfoList { get; }

        /// <summary>SourceGenerator で自動生成する対象の属性情報とその出力処理</summary>
        private protected abstract IMainSourceAddable[] TargetAttributeInfoList { get; }
    }
}
