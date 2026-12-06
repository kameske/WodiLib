// ========================================
// Project Name : WodiLib
// File Name    : SetVariableChangeableDB.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・変数操作（可変DB）")]
    public partial class SetVariableChangeableDB
    {
        #region Constants

        #region public

        /// <summary>左辺（代入先）</summary>
        public static readonly int LeftSide = 1100000000;

        #endregion

        #region private

        private const byte FlgRoundMillion = 0x01;
        private const byte FlgCalcReal = 0x02;
        private const byte FlgUseVariableXLeft = 0x10;
        private const byte FlgNotReferRight1 = 0x04;
        private const byte FlgUseVariableXRight1 = 0x20;
        private const byte FlgNotReferRight2 = 0x08;
        private const byte FlgUseVariableXRight2 = 0x40;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <summary>可変DBタイプ番号</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int CDBTypeNumber
        {
            [Pure] get => cDBTypeNumber;
            set => SetField(ref cDBTypeNumber, value);
        }

        /// <summary>可変DBデータ番号</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int CDBDataNumber
        {
            [Pure] get => cDBDataNumber;
            set => SetField(ref cDBDataNumber, value);
        }

        /// <summary>可変DB項目番号</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int CDBFieldNumber
        {
            [Pure] get => cDBFieldNumber;
            set => SetField(ref cDBFieldNumber, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int cDBTypeNumber;
        private int cDBDataNumber;
        private int cDBFieldNumber;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public SetVariableChangeableDB(ISetVariableChangeableDBSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Indent is null,
                nameof(settings),
                nameof(settings.Indent)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ExpansionString is null,
                nameof(settings),
                nameof(settings.ExpansionString)
            );

            cDBTypeNumber = settings.CDBTypeNumber;
            cDBDataNumber = settings.CDBDataNumber;
            cDBFieldNumber = settings.CDBFieldNumber;

            SetVariableImpl = new SetVariableInternal(
                new SetVariableInternalSettings
                {
                    LeftSide = LeftSide,
                    AssignmentOperator = settings.AssignmentOperator,
                    RightSide1 = settings.RightSide1,
                    CalculateOperator = settings.CalculateOperator,
                    RightSide2 = settings.RightSide2,
                    IsRoundMillion = settings.IsRoundMillion,
                    IsCalcReal = settings.IsCalcReal,
                    IsUseVariableXLeft = settings.IsUseVariableXLeft,
                    IsNotReferRight1 = settings.IsNotReferRight1,
                    IsUseVariableXRight1 = settings.IsUseVariableXRight1,
                    IsNotReferRight2 = settings.IsNotReferRight2,
                    IsUseVariableXRight2 = settings.IsUseVariableXRight2,
                    IsMultiTarget = settings.IsMultiTarget,
                    OperationSeqValue = settings.OperationSeqValue,
                }
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x08,
                stringVariableCountGetter: () => SetVariableImpl.StringVariableCount,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: SetVariableImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetVariableImpl.SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(SetVariableImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SetVariableChangeableDB() : this(new SetVariableChangeableDBSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 7)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                    return LeftSide;

                case 2:
                    return RightSide1;

                case 3:
                    return RightSide2;

                case 4:
                {
                    byte byte0 = 0x00;
                    {
                        // byte0
                        if (IsRoundMillion) byte0 += FlgRoundMillion;
                        if (IsCalcReal) byte0 += FlgCalcReal;
                        if (IsUseVariableXLeft) byte0 += FlgUseVariableXLeft;
                        if (IsNotReferRight1) byte0 += FlgNotReferRight1;
                        if (IsUseVariableXRight1) byte0 += FlgUseVariableXRight1;
                        if (IsNotReferRight2) byte0 += FlgNotReferRight2;
                        if (IsUseVariableXRight2) byte0 += FlgUseVariableXRight2;
                    }
                    var byte1 = (byte)(CalculateOperator.Code + AssignmentOperator.Code);
                    return new byte[] { byte0, byte1, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                case 5:
                    return CDBTypeNumber;

                case 6:
                    return CDBDataNumber;

                case 7:
                    return CDBFieldNumber;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 7, index)
                    );
            }
        }


        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 7)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            switch (index)
            {
                case 1:
                    return;

                case 2:
                    RightSide1 = value;
                    return;

                case 3:
                    RightSide2 = value;
                    return;

                case 4:
                {
                    var bytes = value.ToBytes(Endian.Little);

                    IsRoundMillion = (bytes[0] & FlgRoundMillion) != 0;
                    IsCalcReal = (bytes[0] & FlgCalcReal) != 0;
                    IsUseVariableXLeft = (bytes[0] & FlgUseVariableXLeft) != 0;
                    IsNotReferRight1 = (bytes[0] & FlgNotReferRight1) != 0;
                    IsUseVariableXRight1 = (bytes[0] & FlgUseVariableXRight1) != 0;
                    IsNotReferRight2 = (bytes[0] & FlgNotReferRight2) != 0;
                    IsUseVariableXRight2 = (bytes[0] & FlgUseVariableXRight2) != 0;

                    CalculateOperator = CalculateOperator.FromByte((byte)(bytes[1] & 0xF0));
                    AssignmentOperator = NumberAssignmentOperator.FromByte((byte)(bytes[1] & 0x0F));
                    return;
                }

                case 5:
                    CDBTypeNumber = value;
                    return;

                case 6:
                    CDBDataNumber = value;
                    return;

                case 7:
                    CDBFieldNumber = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 7, index)
                    );
            }
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetVariableChangeableDBSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && AssignmentOperator == other.AssignmentOperator
                   && RightSide1 == other.RightSide1
                   && CalculateOperator == other.CalculateOperator
                   && RightSide2 == other.RightSide2
                   && IsRoundMillion == other.IsRoundMillion
                   && IsCalcReal == other.IsCalcReal
                   && IsUseVariableXLeft == other.IsUseVariableXLeft
                   && IsNotReferRight1 == other.IsNotReferRight1
                   && IsUseVariableXRight1 == other.IsUseVariableXRight1
                   && IsNotReferRight2 == other.IsNotReferRight2
                   && IsUseVariableXRight2 == other.IsUseVariableXRight2
                   && IsMultiTarget == other.IsMultiTarget
                   && OperationSeqValue == other.OperationSeqValue
                   && CDBTypeNumber == other.CDBTypeNumber
                   && CDBDataNumber == other.CDBDataNumber
                   && CDBFieldNumber == other.CDBFieldNumber
                ;
        }

        #endregion

        #endregion
    }
}
