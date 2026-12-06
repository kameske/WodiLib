// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ImmutableModelGenerator.ModelSettingsPropertyDefinition.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

namespace WodiLib.SourceGenerator.Domain.Model.Generation.Main
{
    internal partial class ModelGenerator
    {
        /// <summary>
        ///     設定DTOプロパティ定義情報クラス
        /// </summary>
        public class ModelSettingsPropertyDefinition
        {
            /// <summary>
            ///     実装クラスと設定DTOで戻り値が異なるか
            /// </summary>
            public bool IsOverrideReturnType { get; }

            public string[] InterfaceDefinitionCode => new StringList()
                .AppendLine($"/// <inheritdoc cref=\"{immutableModelClassName}.{Name}\" />")
                .AppendLine(PreservedAttributes)
                .AppendLine($"{ReturnTypeName}{NullableMark} {Name} {{ get; }}")
                .ToArray();

            public string[] ImplementationRecordCode => isAbstract || forceAbstract
                ? new[]
                {
                    $"/// <inheritdoc cref=\"{interfaceName}.{Name}\" />",
                    $"public {ExtendKeyword}{ReturnTypeName}{NullableMark} {Name} {{ get; {SetterKeyword} }}",
                }
                : SetterKeyword is not null
                    ? new[]
                    {
                        $"/// <inheritdoc cref=\"{interfaceName}.{Name}\" path=\"summary|remarks\" />",
                        $"public {ExtendKeyword}{ReturnTypeName}{NullableMark} {Name} {{ get; {SetterKeyword} }} = {defaultValue};",
                    }
                    : new[]
                    {
                        $"/// <inheritdoc cref=\"{interfaceName}.{Name}\" path=\"summary|remarks\" />",
                        $"public {ExtendKeyword}{ReturnTypeName}{NullableMark} {Name} => {defaultValue};",
                    };

            public string GetInterfaceImplementCode =>
                $"{ReturnTypeName} {interfaceName}.{Name} => {Name};";

            private string? SetterKeyword =>
                setterAccessibility == "public"
                    ? "set;"
                    : setterAccessibility != "NONE"
                        ? $"{setterAccessibility}  set;"
                        : null;

            /// <summary>元のメソッドから保持する属性の配列</summary>
            private string[] PreservedAttributes { get; }

            private readonly string immutableModelClassName;
            private readonly string interfaceName;
            private readonly string defaultValue;
            private readonly bool isAbstract;
            private readonly bool isVirtual;
            private readonly bool isOverride;
            private readonly bool forceAbstract;
            private readonly bool forceVirtual;
            private readonly string setterAccessibility;

            private string Name { get; }

            private string ReturnTypeName { get; }

            private string ExtendKeyword => isVirtual || forceVirtual
                ? "virtual "
                : forceAbstract
                    ? "abstract "
                    : isOverride
                        ? "override "
                        : "";

            private string NullableMark { get; }

            public ModelSettingsPropertyDefinition(
                SettingsPropertyData data,
                string immutableModelClassName,
                string interfaceName
            )
            {
                Name = data.Name;
                ReturnTypeName = data.ReturnTypeFullName;
                IsOverrideReturnType = data.IsOverrideReturnType;
                NullableMark = data.IsNullable
                    ? "?"
                    : "";
                isAbstract = data.IsAbstract;
                isVirtual = data.IsVirtual;
                isOverride = data.IsOverride;
                this.immutableModelClassName = immutableModelClassName;
                this.interfaceName = interfaceName;
                defaultValue = data.DefaultValue;
                forceAbstract = data.ForceAbstract;
                forceVirtual = data.ForceVirtual;
                setterAccessibility = data.SetterAccessibility;
                PreservedAttributes = data.PreservedAttributes;
            }
        }
    }
}
