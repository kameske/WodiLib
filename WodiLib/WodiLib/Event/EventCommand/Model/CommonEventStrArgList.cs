// ========================================
// Project Name : WodiLib
// File Name    : CommonEventStrArgList.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Collection.Attributes;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Collections;

namespace WodiLib.Event
{
    public partial record CommonEventStrArgListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public CommonEventStrArgListSettings() : this(
            new List<IntOrStr> { "", "", "", "", 0 }
        )
        {
        }
    }

    [FixedLengthListImplementTemplate(
        Description = "コモンイベント・文字列引数リストオブジェクト",
        ClassRemarks = "要素4は必ず数値形式で使用する必要がある。",
        DtoRemarks = "要素4は必ず数値形式で使用する必要がある。",
        ElementType = typeof(IntOrStr),
        MaxCapacity = 5,
        MinCapacity = 5
    )]
    public partial class CommonEventStrArgList
    {
        #region Constants

        #region private

        /// <summary>数値変数参照に切り替えた場合の文字列引数の既定値</summary>
        private const int DefaultVariableAddress = 3000000;

        /// <summary>文字列に切り替えた場合の文字列引数の既定値</summary>
        private const string DefaultString = "";

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Events

        #region private

        /// <summary>
        ///     要素変更時の処理
        /// </summary>
        /// <remarks>
        ///     文字列引数1～4の種別（数値／文字列）が変化した場合、
        ///     対応する数値変数参照フラグの変更を通知する。
        /// </remarks>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            for (var i = 0; i < lastNumberVariableReferenceFlags.Length; i++)
            {
                var current = this[i].HasInt;
                if (current == lastNumberVariableReferenceFlags[i]) continue;

                lastNumberVariableReferenceFlags[i] = current;
                NotifyPropertyChanged(NumberVariableReferenceFlagPropertyNames[i]);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>
        ///     数値変数参照フラグ（文字列引数1）
        /// </summary>
        /// <remarks>
        ///     文字列引数1が数値（変数呼び出し値）の場合 <see langword="true"/>、文字列の場合 <see langword="false"/>。<br/>
        ///     値を変更した場合、文字列引数1を変更後の種別の既定値（数値：3000000、文字列：空文字）に戻す。
        /// </remarks>
        [ImmutableProperty]
        public bool NumberVariableReferenceFlagArg1
        {
            get => this[0].HasInt;
            set => SetNumberVariableReferenceFlag(0, value);
        }

        /// <summary>
        ///     数値変数参照フラグ（文字列引数2）
        /// </summary>
        /// <remarks>
        ///     文字列引数2が数値（変数呼び出し値）の場合 <see langword="true"/>、文字列の場合 <see langword="false"/>。<br/>
        ///     値を変更した場合、文字列引数2を変更後の種別の既定値（数値：3000000、文字列：空文字）に戻す。
        /// </remarks>
        [ImmutableProperty]
        public bool NumberVariableReferenceFlagArg2
        {
            get => this[1].HasInt;
            set => SetNumberVariableReferenceFlag(1, value);
        }

        /// <summary>
        ///     数値変数参照フラグ（文字列引数3）
        /// </summary>
        /// <remarks>
        ///     文字列引数3が数値（変数呼び出し値）の場合 <see langword="true"/>、文字列の場合 <see langword="false"/>。<br/>
        ///     値を変更した場合、文字列引数3を変更後の種別の既定値（数値：3000000、文字列：空文字）に戻す。
        /// </remarks>
        [ImmutableProperty]
        public bool NumberVariableReferenceFlagArg3
        {
            get => this[2].HasInt;
            set => SetNumberVariableReferenceFlag(2, value);
        }

        /// <summary>
        ///     数値変数参照フラグ（文字列引数4）
        /// </summary>
        /// <remarks>
        ///     文字列引数4が数値（変数呼び出し値）の場合 <see langword="true"/>、文字列の場合 <see langword="false"/>。<br/>
        ///     値を変更した場合、文字列引数4を変更後の種別の既定値（数値：3000000、文字列：空文字）に戻す。
        /// </remarks>
        [ImmutableProperty]
        public bool NumberVariableReferenceFlagArg4
        {
            get => this[3].HasInt;
            set => SetNumberVariableReferenceFlag(3, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        /// <summary>
        ///     変更通知の判定用に保持する、直前の文字列引数1～4の数値変数参照フラグ
        /// </summary>
        private readonly bool[] lastNumberVariableReferenceFlags = new bool[4];

        /// <summary>
        ///     文字列引数1～4の数値変数参照フラグのプロパティ名
        /// </summary>
        private static readonly string[] NumberVariableReferenceFlagPropertyNames =
        {
            nameof(NumberVariableReferenceFlagArg1),
            nameof(NumberVariableReferenceFlagArg2),
            nameof(NumberVariableReferenceFlagArg3),
            nameof(NumberVariableReferenceFlagArg4),
        };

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
        ///     <paramref name="settings"/> に不適切な <see langword="null"/> 要素が含まれる場合、
        ///     または0番目の要素～3番目の要素のうちいずれかの種別が <see cref="IntOrStrType.None"/>
        ///     または <see cref="IntOrStrType.IntAndStr"/> の場合、
        ///     または 4番目の要素の種別が <see cref="IntOrStrType.Int"/> 以外の場合。
        /// </exception>
        public CommonEventStrArgList(ICommonEventStrArgListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                BuildItemFromSettings
            )
        {
            for (var i = 0; i < lastNumberVariableReferenceFlags.Length; i++)
            {
                lastNumberVariableReferenceFlags[i] = this[i].HasInt;
            }

            CollectionChanged += OnCollectionChanged;
        }

        private static ICommonEventStrArgListSettings ValidateInitSettings(ICommonEventStrArgListSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Settings is null,
                nameof(settings),
                nameof(settings.Settings)
            );
            ThrowHelper.ValidateArgumentPropertyItemsHasNotNull(
                settings.Settings.HasNullItem(),
                nameof(settings),
                nameof(settings.Settings)
            );

            // 要素数の検証は基底の処理で行うため、ここでは存在する要素のみ種別を検証する
            // 引数1～4は数値、文字列のみ許可
            for (var i = 0; i < 4 && i < settings.Settings.Count; i++)
            {
                ThrowHelper.ValidateArgumentNotMatch(
                    settings.Settings[i].InstanceIntOrStrType != IntOrStrType.Int
                    && settings.Settings[i].InstanceIntOrStrType != IntOrStrType.Str,
                    $"{nameof(settings)}.{nameof(settings.Settings)}.{i}",
                    new IntOrStr[]
                    {
                        nameof(IntOrStrType.None),
                        nameof(IntOrStrType.IntAndStr),
                    }
                );
            }

            // 引数5は数値のみ許可
            ThrowHelper.ValidateArgumentNotMatch(
                settings.Settings.Count > 4 && settings.Settings[4].InstanceIntOrStrType != IntOrStrType.Int,
                $"{nameof(settings)}.{nameof(settings.Settings)}.{4}",
                new IntOrStr[]
                {
                    nameof(IntOrStrType.Int),
                }
            );

            return settings;
        }

        private static SimpleList<IntOrStr> BuildSimpleList(IEnumerable<IntOrStr> settings)
        {
            return new SimpleList<IntOrStr>(
                valueBuilder: new SimpleListValueBuilder<IntOrStr>(index =>
                    {
                        if (index == 4) return new IntOrStr(0);
                        return new IntOrStr("");
                    }
                ),
                initValues: settings
            );
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private static IntOrStr BuildItemFromSettings(int index, IntOrStr settings)
        {
            return settings;
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private IWodiLibListValidator<ICommonEventStrArgListSettings, IntOrStr> BuildValidator(
            ICommonEventStrArgListSettings _
        )
        {
            return new FixedLengthListValidator<ICommonEventStrArgListSettings, IntOrStr>(
                countGetter: () => Count,
                minCapacityGetter: GetCapacity,
                maxCapacityGetter: GetCapacity
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public CommonEventStrArgList() : this(new CommonEventStrArgListSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     指定した要素が文字列かどうかを返す。
        /// </summary>
        /// <param name="index">[Range(0, 4)] 要素</param>
        /// <returns>文字列の場合、<see langword="true"/></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [ImmutableMethod]
        public bool HasStringParam(int index)
        {
            ThrowHelper.ValidateArgumentValueRange(
                index < 0 || Capacity <= index,
                nameof(index),
                index,
                0,
                Capacity
            );

            return this[index].HasStr;
        }

        /// <inheritdoc/>
        public bool ItemEquals(ICommonEventStrArgListSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Settings.SequenceEqual(other.Settings);
        }

        #endregion

        #region private

        /// <summary>
        ///     数値変数参照フラグを設定する。
        /// </summary>
        /// <remarks>
        ///     フラグが変化する場合、対象の文字列引数を変更後の種別の既定値に置き換える。
        /// </remarks>
        /// <param name="index">[Range(0, 3)] 文字列引数インデックス</param>
        /// <param name="isNumberVariableReference">数値変数参照フラグ</param>
        internal void SetNumberVariableReferenceFlag(int index, bool isNumberVariableReference)
        {
            if (this[index].HasInt == isNumberVariableReference) return;

            this[index] = isNumberVariableReference
                ? new IntOrStr(DefaultVariableAddress)
                : new IntOrStr(DefaultString);
        }

        #endregion

        #endregion
    }
}
