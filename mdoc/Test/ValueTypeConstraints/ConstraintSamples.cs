using System;

namespace ConstraintTests
{
    public class ConstraintSamples<TEnum> where TEnum : struct, Enum
    {
        public static ConstraintSamples<T> ConstructedType<T>() where T : struct, Enum
        {
            return null;
        }

        public static void EnumConstraint<T>() where T : struct, Enum
        {
        }

        public static void InterfaceConstraint<T>() where T : struct, IComparable<T>
        {
        }

        public static void MultipleInterfaceConstraints<T>() where T : struct, IComparable<T>, IEquatable<T>
        {
        }

        public static void StructConstraint<T>() where T : struct
        {
        }

        public static void UnmanagedConstraint<T>() where T : unmanaged
        {
        }

        public static void ReferenceConstraints<T>() where T : class, IComparable<T>, new()
        {
        }

        public static void Unconstrained<T>()
        {
        }
    }
}
