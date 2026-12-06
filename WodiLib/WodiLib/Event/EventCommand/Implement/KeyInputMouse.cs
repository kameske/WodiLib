// ========================================
// Project Name : WodiLib
// File Name    : KeyInputMouse.cs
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
    [Model(Description = "イベントコマンド・キー入力（マウス）")]
    public partial class KeyInputMouse
    {
        #region Constants

        #region private

        /// <summary>キー入力種別フラグ値</summary>
        private readonly byte FlgKeyInputType = EventCommandConstant.KeyInput.Type.Mouse;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>読み込み対象</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "KeyInputMouseTarget.ClickState")]
        public KeyInputMouseTarget Target
        {
            [Pure] get => AcceptStatus.Target;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Target));

                AcceptStatus.Target = value;
            }
        }

        /// <summary>左クリック</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsAcceptLeftClick
        {
            [Pure] get => AcceptStatus.IsAcceptLeftClick;
            set => AcceptStatus.IsAcceptLeftClick = value;
        }

        /// <summary>右クリック</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsAcceptRightClick
        {
            [Pure] get => AcceptStatus.IsAcceptRightClick;
            set => AcceptStatus.IsAcceptRightClick = value;
        }

        /// <summary>中クリック</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsAcceptCenterClick
        {
            [Pure] get => AcceptStatus.IsAcceptCenterClick;
            set => AcceptStatus.IsAcceptCenterClick = value;
        }

        #endregion

        #region internal

        [ImmutableProperty(Accessibility = "internal")]
        internal KeyInputMouseAcceptStatus AcceptStatus { get; }

        #endregion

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
        public KeyInputMouse(IKeyInputMouseSettings settings)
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
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Target is null,
                nameof(settings),
                nameof(settings.Target)
            );

            AcceptStatus = new KeyInputMouseAcceptStatus
            {
                Target = settings.Target,
                IsAcceptLeftClick = settings.IsAcceptLeftClick,
                IsAcceptRightClick = settings.IsAcceptRightClick,
                IsAcceptCenterClick = settings.IsAcceptCenterClick,
            };

            KeyInputImpl = new KeyInputInternal(
                settings.LeftSide,
                settings.IsWaitForInput
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x03,
                stringVariableCountGetter: () => 0x00,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(AcceptStatus);
            PropagatePropertyChangeEvent(KeyInputImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public KeyInputMouse() : this(new KeyInputMouseSettings())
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
        /// <param name="index">[Range(0, 2)] インデックス</param>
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
                {
                    var byte0 = AcceptStatus.ToByte();
                    if (IsWaitForInput) byte0 += KeyInputInternal.FlgWaitForInput;
                    return new byte[] { byte0, FlgKeyInputType, 0x00, 0x00 }.ToInt32(Endian.Little);
                }

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 2, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 2)] インデックス</param>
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
                    LeftSide = value;
                    return;

                case 2:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    var acceptStatus = new KeyInputMouseAcceptStatus(bytes[0]);
                    Target = acceptStatus.Target;
                    IsAcceptLeftClick = acceptStatus.IsAcceptLeftClick;
                    IsAcceptRightClick = acceptStatus.IsAcceptRightClick;
                    IsAcceptCenterClick = acceptStatus.IsAcceptCenterClick;
                    IsWaitForInput = (bytes[0] & KeyInputInternal.FlgWaitForInput) != 0;
                    return;
                }

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 2, index)
                    );
            }
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IKeyInputMouseSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && Target == other.Target
                   && IsAcceptLeftClick == other.IsAcceptLeftClick
                   && IsAcceptRightClick == other.IsAcceptRightClick
                   && IsAcceptCenterClick == other.IsAcceptCenterClick
                   && LeftSide == other.LeftSide
                   && IsWaitForInput == other.IsWaitForInput
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(KeyInputMouse)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_00
                    )
                );
        }

        #endregion

        #endregion
    }
}
