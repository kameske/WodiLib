// ========================================
// Project Name : WodiLib
// File Name    : CallCommonEventInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.Cmn;
using WodiLib.Map;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     イベントコマンド・コモンイベント呼び出し共通処理委譲クラス
    /// </summary>
    internal class CallCommonEventInternal : ModelBase
    {
        #region Constants

        #region public

        [Pure] public byte NumberVariableCountMin => 0x03;

        [Pure] public byte StringVariableCountMin => 0x00;

        #endregion

        #region private

        /// <summary>ページ最大数</summary>
        private const int PageMax = 10;

        /// <summary>ページ最小数</summary>
        private const int PageMin = 1;

        /// <summary>数値引数の数最大数</summary>
        private const int IntArgValueMax = 5;

        /// <summary>数値引数の数最小数</summary>
        private const int IntArgValueMin = 0;

        /// <summary>文字列引数の数最大数</summary>
        private const int StrArgValueMax = 5;

        /// <summary>文字列引数の数最小数</summary>
        private const int StrArgValueMin = 0;

        /// <summary>文字列引数1を文字列直接指定とする場合のフラグ（引数2の第2バイト）。文字列引数2～4は1ビットずつ上位。</summary>
        private const byte StringDirectFlagArg1 = 0x10;

        /// <summary>文字列直接指定フラグを持つ文字列引数の数（文字列引数1～4）</summary>
        private const int StringDirectFlagArgCount = 4;

        /// <summary>数値引数のプロパティ名</summary>
        private static readonly string[] IntArgPropertyNames =
        {
            nameof(IntArg1),
            nameof(IntArg2),
            nameof(IntArg3),
            nameof(IntArg4),
            nameof(IntArg5),
        };

        /// <summary>文字列引数のプロパティ名</summary>
        private static readonly string[] StrArgPropertyNames =
        {
            nameof(StringArg1),
            nameof(StringArg2),
            nameof(StringArg3),
            nameof(StringArg4),
            nameof(StringArg5),
        };

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Events

        /// <summary>
        ///     数値引数リスト変更時の処理
        /// </summary>
        /// <remarks>
        ///     値が変化した数値引数のプロパティの変更を通知する。
        /// </remarks>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        private void OnIntArgListCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            for (var i = 0; i < lastIntArgs.Length; i++)
            {
                var current = IntArgList[i];
                if (current == lastIntArgs[i]) continue;

                lastIntArgs[i] = current;
                NotifyPropertyChanged(IntArgPropertyNames[i]);
            }
        }

        /// <summary>
        ///     文字列引数リスト変更時の処理
        /// </summary>
        /// <remarks>
        ///     値が変化した文字列引数のプロパティの変更を通知する。
        ///     文字列引数の種別が変化すると文字列変数の数も変化しうるため、その変更も通知する。
        /// </remarks>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        private void OnStrArgListCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            var isChanged = false;
            for (var i = 0; i < lastStrArgs.Length; i++)
            {
                var current = StrArgList[i];
                if (current.Equals(lastStrArgs[i])) continue;

                lastStrArgs[i] = current;
                isChanged = true;
                NotifyPropertyChanged(StrArgPropertyNames[i]);
            }

            if (!isChanged) return;

            NotifyStringVariableCountIfChanged();
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Computed

        #region public

        [Pure]
        public byte NumberVariableCount
            => GetNumberVariableCount();

        [Pure]
        public byte StringVariableCount
            => GetStringVariableCount();

        #endregion

        #region internal

        /// <summary>マップイベント呼び出しフラグ</summary>
        [Pure]
        internal bool IsCallMapEventId
            => !IsOrderByString
               && (MapEventIdCheckHelper.IsMapEventId(EventIdOrName.ToInt())
                   || VariableAddressCheckHelper.IsVariableAddress(EventIdOrName.ToInt()));

        /// <summary>イベント文字列指定フラグ</summary>
        [Pure]
        internal bool IsOrderByString { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>[Range(1, 10)] マップイベントページ</summary>
        /// <exception cref="PropertyOutOfRangeException">
        ///     指定範囲外の値を設定した場合。
        /// </exception>
        public int Page
        {
            [Pure] get => page;
            set
            {
                ThrowHelper.ValidatePropertyValueRange(
                    !value.IsBetween(PageMin, PageMax),
                    nameof(Page),
                    value,
                    PageMin,
                    PageMax
                );

                SetField(ref page, value);
            }
        }

        /// <summary>戻り値を受け取る</summary>
        public bool IsGetReturnValue
        {
            [Pure] get => isGetReturnValue;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(ref isGetReturnValue, value),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>戻り値格納アドレス</summary>
        public int ResultOutputAddress
        {
            [Pure] get => resultOutputAddress;
            set => SetField(ref resultOutputAddress, value);
        }

        /// <summary>[Range(0, 3)] 数値引数の数</summary>
        /// <remarks>
        ///     隠し機能として、数値引数の数は 0～4 の範囲で指定可能。
        /// </remarks>
        /// <exception cref="PropertyOutOfRangeException">
        ///     指定範囲以外をセットした場合。
        /// </exception>
        [ImmutableProperty]
        public int IntArgValue
        {
            [Pure] get => intArgValue;
            set
            {
                ThrowHelper.ValidatePropertyValueRange(
                    !value.IsBetween(IntArgValueMin, IntArgValueMax),
                    nameof(IntArgValue),
                    value,
                    IntArgValueMin,
                    IntArgValueMax
                );

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(ref intArgValue, value),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>[Range(0, 3)] 文字列引数の数</summary>
        /// <remarks>
        ///     隠し機能として、文字列引数の数は 0～4 の範囲で指定可能。
        /// </remarks>
        /// <exception cref="PropertyOutOfRangeException">
        ///     指定範囲以外をセットした場合。
        /// </exception>
        public int StrArgValue
        {
            [Pure] get => strArgValue;
            set
            {
                ThrowHelper.ValidatePropertyValueRange(
                    !value.IsBetween(StrArgValueMin, StrArgValueMax),
                    nameof(StrArgValue),
                    value,
                    StrArgValueMin,
                    StrArgValueMax
                );

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(ref strArgValue, value),
                    NotifyPropertyChanged
                );
                NotifyStringVariableCountIfChanged();
            }
        }

        /// <summary>
        ///     数値引数リスト
        /// </summary>
        [Pure]
        public CommonEventIntArgList IntArgList { get; }
            = new();

        /// <summary>数値引数1</summary>
        [ImmutableProperty]
        public int IntArg1
        {
            [Pure] get => IntArgList[0];
            set => IntArgList[0] = value;
        }

        /// <summary>数値引数2</summary>
        [ImmutableProperty]
        public int IntArg2
        {
            [Pure] get => IntArgList[1];
            set => IntArgList[1] = value;
        }

        /// <summary>数値引数3</summary>
        [ImmutableProperty]
        public int IntArg3
        {
            [Pure] get => IntArgList[2];
            set => IntArgList[2] = value;
        }

        /// <summary>数値引数4</summary>
        [ImmutableProperty]
        public int IntArg4
        {
            [Pure] get => IntArgList[3];
            set => IntArgList[3] = value;
        }

        /// <summary>数値引数5</summary>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        public int IntArg5
        {
            [Pure] get => IntArgList[4];
            set => IntArgList[4] = value;
        }

        /// <summary>
        ///     文字列引数リスト
        /// </summary>
        [Pure]
        public CommonEventStrArgList StrArgList { get; }
            = new();

        /// <summary>文字列引数1</summary>
        /// <exception cref="PropertyNullException"><see langrowd="null"/> をセットしようとした場合。</exception>
        [ImmutableProperty]
        public IntOrStr StringArg1
        {
            [Pure] get => StrArgList[0];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(StringArg1));
                StrArgList[0] = value;
            }
        }

        /// <summary>文字列引数2</summary>
        /// <exception cref="PropertyNullException"><see langrowd="null"/> をセットしようとした場合。</exception>
        [ImmutableProperty]
        public IntOrStr StringArg2
        {
            [Pure] get => StrArgList[1];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(StringArg2));
                StrArgList[1] = value;
            }
        }

        /// <summary>文字列引数3</summary>
        /// <exception cref="PropertyNullException"><see langrowd="null"/> をセットしようとした場合。</exception>
        [ImmutableProperty]
        public IntOrStr StringArg3
        {
            [Pure] get => StrArgList[2];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(StringArg3));
                StrArgList[2] = value;
            }
        }

        /// <summary>文字列引数4</summary>
        /// <exception cref="PropertyNullException"><see langrowd="null"/> をセットしようとした場合。</exception>
        [ImmutableProperty]
        public IntOrStr StringArg4
        {
            [Pure] get => StrArgList[3];
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(StringArg4));
                StrArgList[3] = value;
            }
        }

        /// <summary>文字列引数5（変数アドレス値）</summary>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        public int StringArg5
        {
            [Pure] get => StrArgList[4].ToInt();
            set => StrArgList[4] = value;
        }

        /// <summary>イベントID、または名前</summary>
        /// <exception cref="ArgumentNullException">
        ///     <see langrowd="null"/> をセットしようとした場合。
        /// </exception>
        public IntOrStr EventIdOrName
        {
            [Pure] get => eventIdOrName;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(EventIdOrName));

                SetField(ref eventIdOrName, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private IntOrStr eventIdOrName = 0;
        private int page = 1;
        private bool isGetReturnValue;
        private int resultOutputAddress;
        private int intArgValue;
        private int strArgValue;

        private readonly EventCommandCode eventCommandCode;

        /// <summary>変更通知の判定用に保持する、直前の数値引数</summary>
        private readonly int[] lastIntArgs = new int[5];

        /// <summary>変更通知の判定用に保持する、直前の文字列引数</summary>
        private readonly IntOrStr[] lastStrArgs = new IntOrStr[5];

        /// <summary>変更通知の判定用に保持する、直前の文字列変数の数</summary>
        private byte lastStringVariableCount;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public CallCommonEventInternal(
            EventCommandCode eventCommandCode,
            bool isOrderByString
        )
        {
            this.eventCommandCode = eventCommandCode;
            IsOrderByString = isOrderByString;

            for (var i = 0; i < lastIntArgs.Length; i++) lastIntArgs[i] = IntArgList[i];
            for (var i = 0; i < lastStrArgs.Length; i++) lastStrArgs[i] = StrArgList[i];
            lastStringVariableCount = StringVariableCount;

            IntArgList.CollectionChanged += OnIntArgListCollectionChanged;
            StrArgList.CollectionChanged += OnStrArgListCollectionChanged;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        public byte GetNumberVariableCount()
        {
            byte result = 0x03;
            result += (byte)IntArgValue;
            result += (byte)StrArgValue;
            result += (byte)(IsGetReturnValue
                ? 1
                : 0);
            return result;
        }

        public byte GetStringVariableCount()
        {
            for (var i = StrArgValue - 1; i >= 0; i--)
            {
                if (StrArgList.HasStringParam(i))
                {
                    return (byte)(StrArgValue + 1);
                }
            }

            return (byte)(IsOrderByString
                ? 0x01
                : 0x00);
        }

        public int GetSafetyNumberVariable(int index)
        {
            Validator.ValidateArgumentValueRange(index, nameof(index), min: 0, max: NumberVariableCount - 1);

            switch (index)
            {
                case 0:
                    return eventCommandCode.Code;

                case 1:
                    if (!IsOrderByString)
                    {
                        return EventIdOrName.ToInt();
                    }

                    return 0;

                case 2:
                    if (!IsOrderByString
                        && (MapEventIdCheckHelper.IsMapEventId(EventIdOrName.ToInt())
                            || VariableAddressCheckHelper.IsVariableAddress(EventIdOrName.ToInt())))
                    {
                        // マップイベントID指定呼び出しの場合
                        return Page - 1;
                    }

                    // コモンイベントID指定呼び出しの場合
                    var bytes = new byte[4];
                    bytes[0] = (byte)((StrArgValue << 4) + IntArgValue);
                    bytes[1] = GetStringDirectFlags();
                    bytes[2] = 0;
                    bytes[3] = (byte)(IsGetReturnValue
                        ? 1
                        : 0);
                    return bytes.ToInt32(Endian.Little);

                default:
                    // ここから可変長引数パターン

                    // 数値引数の設定値を指すかどうかを確認する。
                    var tmpIndex = index - 3;
                    if (tmpIndex < IntArgValue)
                    {
                        // 数値引数の設定値を返す
                        return IntArgList[tmpIndex];
                    }

                    // 文字列引数の設定値を指すかどうかを確認する。
                    tmpIndex -= IntArgValue;
                    if (tmpIndex < StrArgValue)
                    {
                        // 文字列引数の設定値を返す
                        //   ただし文字列直接指定ならば 0 を返す
                        var strArg = StrArgList[tmpIndex];
                        if (strArg.InstanceIntOrStrType != IntOrStrType.Int)
                        {
                            return 0;
                        }

                        return strArg.ToInt();
                    }

                    // 残るは戻り値格納アドレスのみ
                    tmpIndex -= StrArgValue;
                    if (tmpIndex != 0 || !IsGetReturnValue)
                    {
                        // おかしい（通常来ないはず）
                        throw new InvalidOperationException();
                    }

                    return ResultOutputAddress;
            }
        }

        public string GetSafetyStringVariable(int index)
        {
            Validator.ValidateArgumentValueRange(index, nameof(index), min: 0, max: StringVariableCount - 1);

            if (index == 0)
            {
                // コモンイベント名
                return EventIdOrName.HasStr
                    ? EventIdOrName.ToStr()
                    : "";
            }

            var tmpIndex = index - 1;

            var val = StrArgList[tmpIndex];
            if (val.InstanceIntOrStrType == IntOrStrType.Int)
            {
                return "";
            }

            return val.ToStr();
        }

        public void SetSafetyNumberVariable(int index, int value)
        {
            Validator.ValidateArgumentValueRange(index, nameof(index), min: 1, max: NumberVariableCount - 1);

            switch (index)
            {
                case 1:
                    if (!IsOrderByString)
                    {
                        EventIdOrName = value;
                    }

                    return;

                case 2:
                    if (IsCallMapEventId)
                    {
                        // マップイベントの場合、ページ
                        Page = value + 1;
                        return;
                    }

                    // コモンイベントの場合、各フラグ
                    var bytes = value.ToBytes(Endian.Little);
                    StrArgValue = (byte)((bytes[0] & 0xF0) >> 4);
                    IntArgValue = (byte)(bytes[0] & 0x0F);
                    SetStringDirectFlags(bytes[1]);
                    IsGetReturnValue = bytes[3] == 0x01;
                    return;

                default:
                    // 可変長引数

                    // 数値引数の設定値を指すかどうかを確認する。
                    var tmpIndex = index - 3;
                    if (tmpIndex < IntArgValue)
                    {
                        // 数値引数の設定値を更新
                        IntArgList[tmpIndex] = value;
                        return;
                    }

                    // 文字列引数の設定値を指すかどうかを確認する。
                    tmpIndex -= IntArgValue;
                    if (tmpIndex < StrArgValue)
                    {
                        // 文字列引数の設定値を更新
                        //   ただし文字列直接指定ならば 何もしない
                        var strArg = StrArgList[tmpIndex];
                        if (strArg.InstanceIntOrStrType != IntOrStrType.Int)
                        {
                            return;
                        }

                        StrArgList[tmpIndex] = value;
                        return;
                    }

                    // 残るは戻り値格納アドレスのみ
                    tmpIndex -= StrArgValue;
                    if (tmpIndex != 0 || !IsGetReturnValue)
                    {
                        // おかしい（通常来ないはず）
                        throw new InvalidOperationException();
                    }

                    ResultOutputAddress = value;
                    return;
            }
        }

        public void SetSafetyStringVariable(int index, string value)
        {
            Validator.ValidateArgumentValueRange(index, nameof(index), min: 0, max: StringVariableCount - 1);
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            if (index == 0)
            {
                // コモンイベント名
                EventIdOrName = EventIdOrName.Merged(value);
                return;
            }

            var tmpIndex = index - 1;
            // 引数タイプが数値なら何もしない
            if (StrArgList[tmpIndex].InstanceIntOrStrType == IntOrStrType.Int) return;
            StrArgList[tmpIndex] = value;
        }

        #endregion

        #region private

        /// <summary>
        ///     文字列直接指定フラグ（引数2の第2バイト）を取得する。
        /// </summary>
        /// <remarks>
        ///     使用する文字列引数（<see cref="StrArgValue"/> 個）のうち、文字列を直接指定しているもののフラグを立てる。
        /// </remarks>
        /// <returns>文字列直接指定フラグ</returns>
        private byte GetStringDirectFlags()
        {
            byte result = 0x00;
            for (var i = 0; i < StringDirectFlagArgCount && i < StrArgValue; i++)
            {
                if (StrArgList[i].HasStr) result |= (byte)(StringDirectFlagArg1 << i);
            }

            return result;
        }

        /// <summary>
        ///     文字列直接指定フラグ（引数2の第2バイト）を設定する。
        /// </summary>
        /// <remarks>
        ///     使用する文字列引数（<see cref="StrArgValue"/> 個）について、フラグが立っていれば文字列、
        ///     立っていなければ数値変数呼び出し値の指定に切り替える。使用しない文字列引数は変更しない。
        /// </remarks>
        /// <param name="flags">文字列直接指定フラグ</param>
        private void SetStringDirectFlags(byte flags)
        {
            for (var i = 0; i < StringDirectFlagArgCount && i < StrArgValue; i++)
            {
                var isStringDirect = (flags & (StringDirectFlagArg1 << i)) != 0;
                StrArgList.SetNumberVariableReferenceFlag(i, !isStringDirect);
            }
        }

        /// <summary>
        ///     文字列変数の数が変化した場合、その変更を通知する。
        /// </summary>
        private void NotifyStringVariableCountIfChanged()
        {
            var current = StringVariableCount;
            if (current == lastStringVariableCount) return;

            lastStringVariableCount = current;
            NotifyPropertyChanged(nameof(StringVariableCount));
        }

        #endregion

        #endregion
    }
}
