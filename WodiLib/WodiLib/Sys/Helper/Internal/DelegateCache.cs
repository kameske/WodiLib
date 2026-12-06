// ========================================
// Project Name : WodiLib
// File Name    : DelegateCache.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;

namespace WodiLib.Sys
{
    /// <summary>
    ///     デリゲートキャッシュ用Helperクラス
    /// </summary>
    internal static class DelegateCache
    {
        /// <summary>
        ///     構造体のデフォルト値を返す Func&lt;T&gt; を取得する。
        /// </summary>
        /// <typeparam name="T">構造体の型</typeparam>
        /// <returns>デフォルト値を返すデリゲート</returns>
        public static Func<T> DefaultGetter<T>()
            where T : struct
            => DefaultGetterCache<T>.Instance;

        /// <summary>
        ///     new() でインスタンスを生成する Func&lt;T&gt; を取得する。
        /// </summary>
        /// <typeparam name="T">クラスの型</typeparam>
        /// <returns>新しいインスタンスを返すデリゲート</returns>
        public static Func<T> NewInstanceGetter<T>()
            where T : class, new()
            => NewInstanceGetterCache<T>.Instance;

        /// <summary>
        ///     空文字列を返す Func&lt;string&gt; を取得する。
        /// </summary>
        /// <returns>空文字列を返すデリゲート</returns>
        public static Func<string> EmptyStringGetter()
            => emptyStringGetter;

        /// <summary>
        ///     何もしない Action&lt;T&gt; を取得する。
        /// </summary>
        /// <typeparam name="T">引数の型</typeparam>
        /// <returns>何もしないデリゲート</returns>
        public static Action<T> EmptySetter<T>()
            => EmptySetterCache<T>.Instance;

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Cache

        /// <summary>
        ///     構造体のデフォルト値を返すデリゲートのキャッシュ
        /// </summary>
        private static class DefaultGetterCache<T>
            where T : struct
        {
            public static readonly Func<T> Instance = () => default;
        }

        /// <summary>
        ///     new() でインスタンスを生成するデリゲートのキャッシュ
        /// </summary>
        private static class NewInstanceGetterCache<T>
            where T : class, new()
        {
            public static readonly Func<T> Instance = () => new T();
        }

        /// <summary>
        ///     何もしないデリゲートのキャッシュ
        /// </summary>
        private static class EmptySetterCache<T>
        {
            public static readonly Action<T> Instance = _ => { };
        }

        /// <summary>
        ///     空文字列を返すデリゲート
        /// </summary>
        private static readonly Func<string> emptyStringGetter = () => "";

        #endregion
    }
}
