using System;
using System.Collections.Generic;
using System.Numerics;



namespace AVcontrol
{
    static public partial class Utils
    {
        /// <summary>
        /// Fast integer -> integer conversion via .NET 7+ generic math.
        /// Every method JIT-compiles to a single <c>conv.*</c> IL instruction:
        /// no boxing, reflection, or <c>Convert.ChangeType</c>.
        ///
        /// <para>
        /// Supported types (<see cref="IBinaryInteger{TSelf}"/>):
        /// <c>SByte, Byte, Int16, UInt16, Int32, UInt32, Int64, UInt64, nint, nuint, Int128, UInt128, BigInteger</c>.
        /// </para>
        ///
        /// <para>
        /// Both <typeparamref name="T_From"/> and <typeparamref name="T_To"/> can be one of the above.
        /// NOT required to be known at compile time.
        /// Do consider semantics for <typeparamref name="T_From"/> relative range compared to <typeparamref name="T_To"/>
        /// </para>
        /// </summary>
        static public class FastIntegerTypeConvert<T_From, T_To>
            where T_From : IBinaryInteger<T_From>
            where T_To : IBinaryInteger<T_To>
        {
            /// <summary>
            /// Unchecked (wrapping) conversion. Equivalent to <c>(T_To)value</c>
            /// Fastest — no overflow checks emitted.
            /// </summary>
            /// <example>
            /// <c>FastIntegerTypeConvert&lt;Int32, byte&gt;.Truncate(33) == 33</c><br/>
            /// <c>FastIntegerTypeConvert&lt;Int32, byte&gt;.Truncate(-1) == 255</c>
            static public T_To Truncate(T_From value) => T_To.CreateTruncating(value);

            /// <summary>
            /// Checked conversion. Throws <see cref="OverflowException"/> when
            /// <paramref name="value"/> does not fit in <typeparamref name="T_To"/>.
            /// Equivalent to <c>checked((T_To)value)</c>
            /// </summary>
            /// <example>
            /// <c>FastIntegerTypeConvert&lt;Int32, byte&gt;.Checked(33) == 33</c><br/>
            /// <c>FastIntegerTypeConvert&lt;Int32, byte&gt;.Checked(333)</c> throws OverflowException
            /// </example>
            static public T_To Checked(T_From value) => T_To.CreateChecked(value);

            /// <summary>
            /// Saturating conversion. Clamps out-of-range values to
            /// <c>T_To.MinValue</c> / <c>T_To.MaxValue</c>
            /// </summary>
            /// <example>
            /// <c>FastIntegerTypeConvert&lt;Int32, byte&gt;.Saturate(333) == 255</c><br/>
            /// <c>FastIntegerTypeConvert&lt;Int32, byte&gt;.Saturate(-1) == 0</c>
            /// </example>
            static public T_To Saturate(T_From value) => T_To.CreateSaturating(value);



            /// <summary>
            /// Dispatch by runtime-selected <paramref name="mode"/>
            /// One branch — JIT folds when <paramref name="mode"/> is a compile constant.
            /// Use direct methods for static mode
            /// </summary>
            static public T_To Convert(T_From value, IntegerConversionMode mode) => mode switch
            {
                IntegerConversionMode.Truncate => T_To.CreateTruncating(value),
                IntegerConversionMode.Checked  => T_To.CreateChecked(value),
                IntegerConversionMode.Saturate => T_To.CreateSaturating(value),
                _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported conversion mode."),
            };


            static public Func<T_From, T_To> TruncateFunc { get; } = static x => T_To.CreateTruncating(x);
            static public Func<T_From, T_To> CheckedFunc  { get; } = static x => T_To.CreateChecked(x);
            static public Func<T_From, T_To> SaturateFunc { get; } = static x => T_To.CreateSaturating(x);
        }

        /// <summary>
        /// Conversion mode for <see cref="FastIntegerTypeConvert{T_From, T_To}.Convert"/>.
        /// </summary>
        public enum IntegerConversionMode
        {
            /// <summary>Wrap on overflow</summary>
            Truncate,
            /// <summary>Throw <see cref="OverflowException"/> on overflow</summary>
            Checked,
            /// <summary>Clamp to <c>MinValue</c> / <c>MaxValue</c></summary>
            Saturate,
        }

        /// <summary>
        /// ALIASES for common Integer conversions
        /// </summary>
        static public class FastIntegerTypeConvert<T>
            where T : IBinaryInteger<T>
        {
            static public T TruncateFromInt32(Int32 value) => T.CreateTruncating(value);
            static public T CheckedFromInt32 (Int32 value) => T.CreateChecked(value);
            static public T SaturateFromInt32(Int32 value) => T.CreateSaturating(value);

            static public T TruncateFromInt64(Int64 value) => T.CreateTruncating(value);
            static public T CheckedFromInt64 (Int64 value) => T.CreateChecked(value);
            static public T SaturateFromInt64(Int64 value) => T.CreateSaturating(value);

            static public T TruncateFromUInt64(UInt64 value) => T.CreateTruncating(value);
            static public T CheckedFromUInt64 (UInt64 value) => T.CreateChecked(value);
            static public T SaturateFromUInt64(UInt64 value) => T.CreateSaturating(value);



            static public Int32 TruncateToInt32(T value) => Int32.CreateTruncating(value);
            static public Int32 CheckedToInt32 (T value) => Int32.CreateChecked(value);
            static public Int32 SaturateToInt32(T value) => Int32.CreateSaturating(value);

            static public Int64 TruncateToInt64(T value) => Int64.CreateTruncating(value);
            static public Int64 CheckedToInt64 (T value) => Int64.CreateChecked(value);
            static public Int64 SaturateToInt64(T value) => Int64.CreateSaturating(value);

            static public UInt64 TruncateToUInt64(T value) => UInt64.CreateTruncating(value);
            static public UInt64 CheckedToUInt64 (T value) => UInt64.CreateChecked(value);
            static public UInt64 SaturateToUInt64(T value) => UInt64.CreateSaturating(value);
        }



        static internal void TypeArgumentCheck<T>()
        {
            Type type = typeof(T);
            TypeArgumentCheck(type);
        }
        static internal void TypeArgumentCheck(Type type)
        {
            if (type != typeof(Byte) &&
                type != typeof(SByte) &&

                type != typeof(Int16) &&
                type != typeof(UInt16) &&

                type != typeof(Int32) &&
                type != typeof(UInt32) &&

                type != typeof(Int64) &&
                type != typeof(UInt64))
                throw new InvalidOperationException("Type T must be (S)Byte, (U)Int16, (U)Int32, or (U)Int64");
        }


        static internal readonly Dictionary<Type, UInt64> maxValues = new()
        {
            { typeof(Byte),      Byte.MaxValue},
            { typeof(SByte),  (UInt64) SByte.MaxValue},

            { typeof(Int16),  (UInt64) Int16.MaxValue},
            { typeof(UInt16),  UInt16.MaxValue},

            { typeof(Int32),    Int32.MaxValue},
            { typeof(UInt32),  UInt32.MaxValue},

            { typeof(Int64),    Int64.MaxValue},
            { typeof(UInt64),  UInt64.MaxValue}
        };
        static internal UInt64 GetMaxValue(Type type) => maxValues[type];


        static public List<T_To> ConvertType<T_From, T_To>(List<T_From> initial) where T_From : unmanaged
        {
            TypeArgumentCheck<T_From>();
            TypeArgumentCheck<T_To>();

            ArgumentNullException.ThrowIfNull(initial);

            var result = new List<T_To>(initial.Count);

            for (var i = 0; i < initial.Count; i++)
                result.Add((T_To)Convert.ChangeType(initial[i], typeof(T_To)));

            return result;
        }
        static public T_To[] ConvertType<T_From, T_To>(T_From[] initial) where T_From : unmanaged
        {
            TypeArgumentCheck<T_From>();
            TypeArgumentCheck<T_To>();

            ArgumentNullException.ThrowIfNull(initial);

            var result = new T_To[initial.Length];

            for (var i = 0; i < initial.Length; i++)
                result[i] = (T_To)Convert.ChangeType(initial[i], typeof(T_To));

            return result;
        }
    }
}