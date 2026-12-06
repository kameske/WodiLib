// ========================================
// Project Name : WodiLib.SourceGenerator
// File Name    : EquatableArray.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace WodiLib.SourceGenerator.Core.Dtos
{
    /// <summary>
    ///     要素一つ一つを比較して等価性を判定するためのArrayラッパー。
    /// </summary>
    internal readonly struct EquatableArray<T> : IEquatable<EquatableArray<T>>,
        IEnumerable<T>
        where T : IEquatable<T>
    {
        public static EquatableArray<T> Empty => new(ImmutableArray<T>.Empty);

        private readonly ImmutableArray<T> array;

        public EquatableArray(ImmutableArray<T> array) => this.array = array;

        public bool IsDefaultOrEmpty => array.IsDefaultOrEmpty;

        public bool Equals(EquatableArray<T> other)
        {
            if (array.IsDefault && other.array.IsDefault) return true;
            if (array.IsDefault || other.array.IsDefault) return false;
            if (array.Length != other.array.Length) return false;

            return !array.Where((t, i) => !t.Equals(other.array[i])).Any();
        }

        public override bool Equals(object? obj)
            => obj is EquatableArray<T> other && Equals(other);

        public override int GetHashCode()
        {
            if (array.IsDefault) return 0;

            unchecked
            {
                var hash = 17;
                foreach (var item in array)
                    hash = hash * 31 + item.GetHashCode();
                return hash;
            }
        }

        public ImmutableArray<T>.Enumerator GetEnumerator()
            => array.IsDefault
                ? ImmutableArray<T>.Empty.GetEnumerator()
                : array.GetEnumerator();

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
            => array.IsDefault
                ? ((IEnumerable<T>)ImmutableArray<T>.Empty).GetEnumerator()
                : ((IEnumerable<T>)array).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator()
            => array.IsDefault
                ? ((IEnumerable)ImmutableArray<T>.Empty).GetEnumerator()
                : ((IEnumerable)array).GetEnumerator();
    }
}
