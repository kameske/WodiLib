// ========================================
// Project Name : WodiLib
// File Name    : SetStringInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    internal record SetStringInternalSettings
    {
        /// <summary>左辺（代入先）</summary>
        public int LeftSide { get; init; } = 2000000;

        /// <summary>代入先を変数で指定フラグ</summary>
        public bool IsIndicateNumberVariable { get; init; } = false;

        /// <summary>代入演算子</summary>
        public StringAssignmentOperator AssignmentOperator { get; init; } = StringAssignmentOperator.Assign;

        /// <summary>右辺設定コード値</summary>
        public byte RightSidePropertyCode { get; init; } = 0x00;

        /// <summary>右辺特殊設定コード値</summary>
        public Func<byte> RightSideSpecialSettingsCodeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>右辺特殊設定コード値</summary>
        public Action<byte> RightSideSpecialSettingsCodeSetter { get; init; } = DelegateCache.EmptySetter<byte>();

        /// <summary>右辺オプション</summary>
        public Func<int> RightSideOptionGetter { get; init; } = DelegateCache.DefaultGetter<int>();

        /// <summary>右辺オプション</summary>
        public Action<int> RightSideOptionSetter { get; init; } = DelegateCache.EmptySetter<int>();

        /// <summary>右辺文字列</summary>
        public Func<string> RightSideStringGetter { get; init; } = DelegateCache.EmptyStringGetter();

        /// <summary>右辺文字列</summary>
        public Action<string> RightSideStringSetter { get; init; } = DelegateCache.EmptySetter<string>();

        /// <summary>右辺置換文字列</summary>
        public Func<string> RightSideReplaceStringGetter { get; init; } = DelegateCache.EmptyStringGetter();

        /// <summary>右辺置換文字列</summary>
        public Action<string> RightSideReplaceStringSetter { get; init; } = DelegateCache.EmptySetter<string>();

        /// <summary>数値変数個数</summary>
        public Func<byte> NumberVariableCountGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>文字列変数個数</summary>
        public Func<byte> StringVariableCountGetter { get; init; } = DelegateCache.DefaultGetter<byte>();
    }

    /// <summary>
    ///     イベントコマンド・文字列操作共通処理委譲クラス
    /// </summary>
    internal class SetStringInternal : ModelBase
    {
        #region Constants

        private const byte FlgIndicateNumberVariable = 0x10;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>イベントコマンドコード</summary>
        [Pure]
        public EventCommandCode EventCommandCode => EventCommandCode.SetString;

        /// <summary>数値変数個数</summary>
        [Pure]
        public byte NumberVariableCount => numberVariableCountGetter.Invoke();

        /// <summary>文字列変数個数</summary>
        [Pure]
        public byte StringVariableCount => stringVariableCountGetter.Invoke();

        /// <summary>左辺（代入先）</summary>
        public int LeftSide
        {
            [Pure] get => leftSide;
            set => SetField(ref leftSide, value);
        }

        /// <summary>代入先を変数で指定フラグ</summary>
        public bool IsIndicateNumberVariable
        {
            [Pure] get => isIndicateNumberVariable;
            set => SetField(ref isIndicateNumberVariable, value);
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public StringAssignmentOperator AssignmentOperator
        {
            [Pure] get => assignmentOperator;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AssignmentOperator));

                SetField(ref assignmentOperator, value);
            }
        }

        /// <summary>右辺設定コード値</summary>
        public byte RightSidePropertyCode { get; }

        /// <summary>右辺特殊設定コード値</summary>
        public byte RightSideSpecialSettingsCode
        {
            [Pure] get => rightSideSpecialSettingsCodeGetter.Invoke();
            set => rightSideSpecialSettingsCodeSetter.Invoke(value);
        }

        /// <summary>右辺オプション</summary>
        public int RightSideOption
        {
            [Pure] get => rightSideOptionGetter.Invoke();
            set => rightSideOptionSetter.Invoke(value);
        }

        /// <summary>右辺文字列</summary>
        public string RightSideString
        {
            [Pure] get => rightSideStringGetter.Invoke();
            set => rightSideStringSetter.Invoke(value);
        }

        /// <summary>右辺置換文字列</summary>
        public string RightSideReplaceString
        {
            [Pure] get => rightSideReplaceStringGetter.Invoke();
            set => rightSideReplaceStringSetter.Invoke(value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int leftSide;
        private bool isIndicateNumberVariable;
        private StringAssignmentOperator assignmentOperator = StringAssignmentOperator.Assign;

        private readonly Func<byte> rightSideSpecialSettingsCodeGetter;
        private readonly Action<byte> rightSideSpecialSettingsCodeSetter;
        private readonly Func<int> rightSideOptionGetter;
        private readonly Action<int> rightSideOptionSetter;
        private readonly Func<string> rightSideStringGetter;
        private readonly Action<string> rightSideStringSetter;
        private readonly Func<string> rightSideReplaceStringGetter;
        private readonly Action<string> rightSideReplaceStringSetter;
        private readonly Func<byte> numberVariableCountGetter;
        private readonly Func<byte> stringVariableCountGetter;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SetStringInternal(SetStringInternalSettings settings)
        {
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AssignmentOperator is null,
                nameof(settings),
                nameof(settings.AssignmentOperator)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideSpecialSettingsCodeGetter is null,
                nameof(settings),
                nameof(settings.RightSideSpecialSettingsCodeGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideSpecialSettingsCodeSetter is null,
                nameof(settings),
                nameof(settings.RightSideSpecialSettingsCodeSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideOptionGetter is null,
                nameof(settings),
                nameof(settings.RightSideOptionGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideOptionSetter is null,
                nameof(settings),
                nameof(settings.RightSideOptionSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideStringGetter is null,
                nameof(settings),
                nameof(settings.RightSideStringGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideStringSetter is null,
                nameof(settings),
                nameof(settings.RightSideStringSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideReplaceStringGetter is null,
                nameof(settings),
                nameof(settings.RightSideReplaceStringGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideReplaceStringSetter is null,
                nameof(settings),
                nameof(settings.RightSideReplaceStringSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.NumberVariableCountGetter is null,
                nameof(settings),
                nameof(settings.NumberVariableCountGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.StringVariableCountGetter is null,
                nameof(settings),
                nameof(settings.StringVariableCountGetter)
            );

            LeftSide = settings.LeftSide;
            IsIndicateNumberVariable = settings.IsIndicateNumberVariable;
            AssignmentOperator = settings.AssignmentOperator;
            RightSidePropertyCode = settings.RightSidePropertyCode;
            rightSideSpecialSettingsCodeGetter = settings.RightSideSpecialSettingsCodeGetter;
            rightSideSpecialSettingsCodeSetter = settings.RightSideSpecialSettingsCodeSetter;
            rightSideOptionGetter = settings.RightSideOptionGetter;
            rightSideOptionSetter = settings.RightSideOptionSetter;
            rightSideStringGetter = settings.RightSideStringGetter;
            rightSideStringSetter = settings.RightSideStringSetter;
            rightSideReplaceStringGetter = settings.RightSideReplaceStringGetter;
            rightSideReplaceStringSetter = settings.RightSideReplaceStringSetter;
            numberVariableCountGetter = settings.NumberVariableCountGetter;
            stringVariableCountGetter = settings.StringVariableCountGetter;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 2～3)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            if (index < 0 || NumberVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount, index)
                );
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                    return LeftSide;

                case 2:
                {
                    byte byte0 = 0x00;
                    if (IsIndicateNumberVariable) byte0 += FlgIndicateNumberVariable;
                    byte0 += RightSidePropertyCode;
                    var byte1 = (byte)(AssignmentOperator.Code + RightSideSpecialSettingsCode);
                    return new byte[] { byte0, byte1, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                case 3:
                    return RightSideOption;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount, index)
                    );
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, -1～1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            if (index < 0 || StringVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 0, StringVariableCount, index)
                );
            switch (index)
            {
                case 0:
                    return RightSideString;

                case 1:
                    return RightSideReplaceString;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, StringVariableCount, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 2～3)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            if (index < 1 || NumberVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 1, NumberVariableCount, index)
                );
            switch (index)
            {
                case 1:
                    LeftSide = value;
                    return;

                case 2:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    IsIndicateNumberVariable = (bytes[0] & 0xF0) != 0;
                    RightSideSpecialSettingsCode = (byte)(bytes[1] & 0xF0);
                    AssignmentOperator = StringAssignmentOperator.FromByte((byte)(bytes[1] & 0x0F));
                    return;
                }

                case 3:
                    RightSideOption = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(
                            nameof(index),
                            1,
                            NumberVariableCount,
                            index
                        )
                    );
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, -1～0)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            if (index < 0 || StringVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 0, StringVariableCount - 1, index)
                );
            switch (index)
            {
                case 0:
                    RightSideString = value;
                    return;

                case 1:
                    RightSideReplaceString = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        ///     VersionConfigにセットされたバージョンとイベントコマンドの内容を確認し、
        ///     イベントコマンドの内容が設定バージョンに対応していないものであれば警告ログを出力する。
        /// </summary>
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_02))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_02();
            }
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.02未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_02()
        {
            if (AssignmentOperator == StringAssignmentOperator.CutUp)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetStringInternal)}.{nameof(AssignmentOperator)}",
                            $"{StringAssignmentOperator.CutUp}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_02
                        )
                    );
            }

            if (AssignmentOperator == StringAssignmentOperator.CutAfter)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetStringInternal)}.{nameof(AssignmentOperator)}",
                            $"{StringAssignmentOperator.CutAfter}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_02
                        )
                    );
            }
        }

        #endregion

        #endregion
    }
}
