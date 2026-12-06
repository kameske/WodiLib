// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : ListMembers.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;

namespace WodiLib.SourceGenerator.Domain.Collection.Generation.Main.Common
{
    internal class ListMembers
    {
        public readonly List<MethodDefinition> ReadOnlyListMethods = new();
        public readonly List<ModelPropertyDefinition> ReadOnlyListProperties = new();

        public readonly List<MethodDefinition> FixedLengthListMethods = new();
        public readonly List<ModelPropertyDefinition> FixedLengthListProperties = new();

        public readonly List<ModelSettingsPropertyDefinition> SettingsProperties = new();

        public void InitializeFromData(
            IEnumerable<ListMemberData> memberDataArray,
            string listClassNameWithoutInOutKeyword,
            string settingsInterfaceNameWithoutInOutKeyword
        )
        {
            ReadOnlyListMethods.Clear();
            ReadOnlyListProperties.Clear();
            FixedLengthListMethods.Clear();
            FixedLengthListProperties.Clear();
            SettingsProperties.Clear();

            foreach (var memberData in memberDataArray)
            {
                switch (memberData.Kind)
                {
                    case ListMemberKind.ReadOnlyListMethod:
                        ReadOnlyListMethods.Add(new MethodDefinition(memberData.MethodData!));
                        break;

                    case ListMemberKind.FixedLengthListMethod:
                        FixedLengthListMethods.Add(new MethodDefinition(memberData.MethodData!));
                        break;

                    case ListMemberKind.ReadOnlyListProperty:
                        ReadOnlyListProperties.Add(new ModelPropertyDefinition(memberData.PropertyData!));
                        break;

                    case ListMemberKind.FixedLengthListProperty:
                        FixedLengthListProperties.Add(new ModelPropertyDefinition(memberData.PropertyData!));
                        break;

                    case ListMemberKind.SettingsProperty:
                        SettingsProperties.Add(
                            new ModelSettingsPropertyDefinition(
                                memberData.SettingsPropertyData!,
                                listClassNameWithoutInOutKeyword,
                                settingsInterfaceNameWithoutInOutKeyword
                            )
                        );
                        break;
                }
            }
        }
    }

    /// <summary>
    ///     <see cref="ListMembers"/> に情報を詰めるためのDTO。
    /// </summary>
    internal class ListMemberData
    {
        public ListMemberKind Kind { get; }
        public MethodData? MethodData { get; }
        public PropertyData? PropertyData { get; }
        public SettingsPropertyData? SettingsPropertyData { get; }

        public ListMemberData(
            ListMemberKind kind,
            MethodData? methodData,
            PropertyData? propertyData,
            SettingsPropertyData? settingsPropertyData = null
        )
        {
            Kind = kind;
            MethodData = methodData;
            PropertyData = propertyData;
            SettingsPropertyData = settingsPropertyData;
        }
    }

    internal class SettingsPropertyData
    {
        public string Name { get; }
        public string ReturnTypeFullName { get; }
        public bool IsOverrideReturnType { get; }
        public bool IsNullable { get; }
        public bool IsAbstract { get; }
        public bool IsVirtual { get; }
        public bool IsOverride { get; }
        public string DefaultValue { get; }
        public bool ForceAbstract { get; }
        public bool ForceVirtual { get; }
        public string SetterAccessibility { get; }
        public string[] PreservedAttributes { get; }

        public SettingsPropertyData(
            string name,
            string returnTypeFullName,
            bool isOverrideReturnType,
            bool isNullable,
            bool isAbstract,
            bool isVirtual,
            bool isOverride,
            string defaultValue,
            bool forceAbstract,
            bool forceVirtual,
            string setterAccessibility,
            string[] preservedAttributes
        )
        {
            Name = name;
            ReturnTypeFullName = returnTypeFullName;
            IsOverrideReturnType = isOverrideReturnType;
            IsNullable = isNullable;
            IsAbstract = isAbstract;
            IsVirtual = isVirtual;
            IsOverride = isOverride;
            DefaultValue = defaultValue;
            ForceAbstract = forceAbstract;
            ForceVirtual = forceVirtual;
            SetterAccessibility = setterAccessibility;
            PreservedAttributes = preservedAttributes;
        }
    }

    internal class PropertyData
    {
        public string Name { get; }
        public string Accessibility { get; }
        public string ReturnTypeFullName { get; }
        public string SetterAccessibility { get; }
        public string[] PreservedAttributes { get; }
        public string MutableClassName { get; }

        public PropertyData(
            string name,
            string accessibility,
            string returnTypeFullName,
            string setterAccessibility,
            string[] preservedAttributes,
            string mutableClassName
        )
        {
            Name = name;
            Accessibility = accessibility;
            ReturnTypeFullName = returnTypeFullName;
            SetterAccessibility = setterAccessibility;
            PreservedAttributes = preservedAttributes;
            MutableClassName = mutableClassName;
        }
    }

    internal class MethodData
    {
        public string Name { get; }
        public string Accessibility { get; }
        public string ReturnTypeFullName { get; }
        public bool IsNullableReturn { get; }
        public bool IsAbstract { get; }
        public string[] TypeParams { get; }
        public MethodParamData[] Params { get; }
        public string[] PreservedAttributes { get; }

        public MethodData(
            string name,
            string accessibility,
            string returnTypeFullName,
            bool isNullableReturn,
            bool isAbstract,
            string[] typeParams,
            MethodParamData[] paramInfos,
            string[] preservedAttributes
        )
        {
            Name = name;
            Accessibility = accessibility;
            ReturnTypeFullName = returnTypeFullName;
            IsNullableReturn = isNullableReturn;
            IsAbstract = isAbstract;
            TypeParams = typeParams;
            Params = paramInfos;
            PreservedAttributes = preservedAttributes;
        }
    }

    internal class MethodParamData
    {
        public string Name { get; }
        public string TypeName { get; }
        public string RefKindPrefix { get; }

        public MethodParamData(string name, string typeName, string refKindPrefix)
        {
            Name = name;
            TypeName = typeName;
            RefKindPrefix = refKindPrefix;
        }
    }

    internal enum ListMemberKind
    {
        ReadOnlyListMethod,
        FixedLengthListMethod,
        ReadOnlyListProperty,
        FixedLengthListProperty,
        SettingsProperty,
    }
}
