// ========================================
// Project Name : WodiLib
// File Name    : ChangeScreenColor.cs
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
    [Model(Description = "イベントコマンド・色調変更")]
    public partial class ChangeScreenColor
    {
        #region Events

        #region private

        /// <summary>
        ///     タイプ設定プロパティ変更通知
        /// </summary>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        private void OnColorPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            numberVariableCountPublisher.Publish(NumberVariableCount);
        }

        /// <summary>
        ///     <see cref="NumberVariableCount"/> 変化通知
        /// </summary>
        /// <param name="newValue">変化後の値</param>
        private void SubscribeChangeNumberVariableCount(int newValue)
        {
            NotifyPropertyChanged(nameof(NumberVariableCount));
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region Public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => 0x03;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <summary>カラー</summary>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyColor))]
        [SettingsProperty(
            ReturnType = typeof(IColorSettings),
            DefaultValue = "new ColorSettings()"
        )]
        [Pure]
        public Color Color => color;

        /// <summary>フラッシュにする</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsFlush
        {
            [Pure] get => isFlush;
            set => SetField(ref isFlush, value);
        }

        /// <summary>処理時間</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int ProcessTime
        {
            [Pure] get => processTime;
            set => SetField(ref processTime, value);
        }

        #endregion

        #region private

        /// <summary>数値引数の数最大値</summary>
        private byte NumberVariableCountMax => 0x06;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private readonly Color color;

        private bool isFlush;
        private int processTime;

        /// <summary><see cref="color"/> の値変更を検知し通知する。</summary>
        private readonly Publisher<int> numberVariableCountPublisher;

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
        public ChangeScreenColor(IChangeScreenColorSettings settings)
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
                settings.Color is null,
                nameof(settings),
                nameof(settings.Color)
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: GetNumberVariableCount,
                stringVariableCountGetter: () => 0x00,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable,
                isNormalNumberArgIndex: IsNormalNumberArgIndex
            );
            color = new Color(settings.Color);
            isFlush = settings.IsFlush;
            processTime = settings.ProcessTime;

            numberVariableCountPublisher = new Publisher<int>(NumberVariableCount);

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            color.PropertyChanged += OnColorPropertyChanged;
            numberVariableCountPublisher
                .Subscribe(SubscribeChangeNumberVariableCount);

            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChangeScreenColor() : this(new ChangeScreenColorSettings())
        {
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 2～5)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/>が指定範囲以外の場合。</exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            Validator.ValidateArgumentValueRange(index, nameof(index), min: 0, max: NumberVariableCount - 1);

            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                    if (NeedExpandNumberArg())
                    {
                        byte[] flushBytes =
                        {
                            0,
                            0,
                            0,
                            (byte)(IsFlush
                                ? 1
                                : 0),
                        };
                        return flushBytes.ToInt32(Endian.Little);
                    }

                    byte[] bytes =
                    {
                        Color.ByteR,
                        Color.ByteG,
                        Color.ByteB,
                        (byte)(IsFlush
                            ? 1
                            : 0),
                    };
                    return bytes.ToInt32(Endian.Little);

                case 2:
                    return ProcessTime;

                case 3:
                    return Color.R;

                case 4:
                    return Color.G;

                case 5:
                    return Color.B;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount - 1, index)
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
        /// <param name="index">[Range(1, 5)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/>が指定範囲以外の場合。</exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            // 引数3～5の使用フラグを引数0～2で管理していないため、他とは異なる処理
            //   引数3～5は取得できない場合があるが、設定は無条件で可能
            switch (index)
            {
                case 1:
                    var bytes = value.ToBytes(Endian.Little);
                    Color.ByteR = bytes[0];
                    Color.ByteG = bytes[1];
                    Color.ByteB = bytes[2];
                    IsFlush = bytes[3] == 0x01;
                    return;

                case 2:
                    ProcessTime = value;
                    return;

                case 3:
                    Color.R = value;
                    return;

                case 4:
                    Color.G = value;
                    return;

                case 5:
                    Color.B = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, NumberVariableCountMax - 1, index)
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
        public bool ItemEquals(IChangeScreenColorSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && Color.ItemEquals(other.Color)
                   && IsFlush == other.IsFlush
                   && ProcessTime == other.ProcessTime
                ;
        }

        #endregion

        #region private

        private bool IsNormalNumberArgIndex(int index) => index < NumberVariableCountMax;

        private bool NeedExpandNumberArg()
        {
            return Color.IsAnyOver200();
        }


        private byte GetNumberVariableCount()
        {
            if (NeedExpandNumberArg()) return NumberVariableCountMax;
            return 0x03;
        }

        #endregion

        #endregion
    }
}
