// ========================================
// Project Name : WodiLib
// File Name    : ChangeMapChipConfig.cs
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
    [Model(Description = "イベントコマンド・マップチップ通行設定")]
    public partial class ChangeMapChipConfig
    {
        #region Constants

        #region private

        private const int InitializeChipId = -1000000;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region Public

        /// <summary>全初期化</summary>
        [ImmutableProperty]
        public bool IsReset
        {
            [Pure] get => isReset;
            set
            {
                SetField(ref isReset, value);

                if (value)
                {
                    SetField(ref changeChipId, InitializeChipId, nameof(ChangeChipId));
                }
            }
        }

        /// <summary>変更チップID</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int ChangeChipId
        {
            [Pure] get => changeChipId;
            set
            {
                SetField(ref changeChipId, value);

                var afterResetFlag = changeChipId == InitializeChipId;
                if (IsReset != afterResetFlag)
                {
                    SetField(ref isReset, afterResetFlag, nameof(IsReset));
                }
            }
        }

        /// <summary>↑不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoUp
        {
            [Pure] get => config.IsNoUp;
            set => config.IsNoUp = value;
        }

        /// <summary>←不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoLeft
        {
            [Pure] get => config.IsNoLeft;
            set => config.IsNoLeft = value;
        }

        /// <summary>→不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoRight
        {
            [Pure] get => config.IsNoRight;
            set => config.IsNoRight = value;
        }

        /// <summary>↓不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoDown
        {
            [Pure] get => config.IsNoDown;
            set => config.IsNoDown = value;
        }

        /// <summary>主人公の上</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsAboveHero
        {
            [Pure] get => config.IsAboveHero;
            set => config.IsAboveHero = value;
        }

        /// <summary>下半身透過</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsHalfTrans
        {
            [Pure] get => config.IsHalfTrans;
            set => config.IsHalfTrans = value;
        }

        /// <summary>下レイヤー依存</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsMatchLowerLayer
        {
            [Pure] get => config.IsMatchLowerLayer;
            set => config.IsMatchLowerLayer = value;
        }

        /// <summary>カウンター</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsCounter
        {
            [Pure] get => config.IsCounter;
            set => config.IsCounter = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isReset;
        private int changeChipId;
        private readonly MapChipConfig config;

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
        public ChangeMapChipConfig(IChangeMapChipConfigSettings settings)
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

            changeChipId = settings.ChangeChipId;
            isReset = changeChipId == InitializeChipId;

            config = new MapChipConfig(
                new MapChipConfigSettings
                {
                    IsAboveHero = settings.IsAboveHero,
                    IsCounter = settings.IsCounter,
                    IsHalfTrans = settings.IsHalfTrans,
                    IsMatchLowerLayer = settings.IsMatchLowerLayer,
                    IsNoDown = settings.IsNoDown,
                    IsNoLeft = settings.IsNoLeft,
                    IsNoRight = settings.IsNoRight,
                    IsNoUp = settings.IsNoUp,
                }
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
            PropagatePropertyChangeEvent(impl);
            PropagatePropertyChangeEvent(config);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChangeMapChipConfig() : this(new ChangeMapChipConfigSettings())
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
                    return ChangeChipId;

                case 2:
                    return config.ToInt();

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 2, index)
                    );
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [ImmutableMethod]
        public string GetSafetyStringVariable(int index)
        {
            throw new ArgumentOutOfRangeException();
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
                    ChangeChipId = value;
                    return;

                case 2:
                    config.Reset(new MapChipConfigSettings(value));
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 2, index)
                    );
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChangeMapChipConfigSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && ChangeChipId == other.ChangeChipId
                   && IsNoUp == other.IsNoUp
                   && IsNoLeft == other.IsNoLeft
                   && IsNoRight == other.IsNoRight
                   && IsNoDown == other.IsNoDown
                   && IsAboveHero == other.IsAboveHero
                   && IsHalfTrans == other.IsHalfTrans
                   && IsMatchLowerLayer == other.IsMatchLowerLayer
                   && IsCounter == other.IsCounter
                ;
        }

        #endregion

        #endregion
    }
}
