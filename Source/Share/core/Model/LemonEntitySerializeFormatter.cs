#nullable enable
#pragma warning disable CS0108 // hides inherited member
#pragma warning disable CS0162 // Unreachable code
#pragma warning disable CS0164 // This label has not been referenced
#pragma warning disable CS0219 // Variable assigned but never used
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8601 // Possible null reference assignment
#pragma warning disable CS8602
#pragma warning disable CS8604 // Possible null reference argument for parameter
#pragma warning disable CS8619
#pragma warning disable CS8620
#pragma warning disable CS8631 // The type cannot be used as type parameter in the generic type or method
#pragma warning disable CS8765 // Nullability of type of parameter
#pragma warning disable CS9074 // The 'scoped' modifier of parameter doesn't match overridden or implemented member
#pragma warning disable CA1050 // Declare types in namespaces.

using System;
using MemoryPack;

/// <summary>
/// Entity 的 MemoryPack 联合序列化格式化器。
/// 目前只登记 <see cref="AA"/>、<see cref="BB"/>、<see cref="CC"/> 三个测试实体，
/// 新增可序列化实体时需要同时在 __typeToTag、Serialize、Deserialize 三处补一个分支。
/// </summary>
[global::MemoryPack.Internal.Preserve]
public class LemonEntitySerializeFormatter : MemoryPackFormatter<global::Lemon.Entity>
{
    private static readonly System.Collections.Generic.Dictionary<Type, long> __typeToTag = new(3)
    {
        { typeof(global::Lemon.AA), 7386006995977364105 },
        { typeof(global::Lemon.BB), 7386006995979088075 },
        { typeof(global::Lemon.CC), 7386006995980812045 },
    };

#if DOTNET
    [global::MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref global::Lemon.Entity? value)
#else
    [global::MemoryPack.Internal.Preserve]
    public override void Serialize(ref MemoryPackWriter writer, ref global::Lemon.Entity? value)
#endif
    {
        if (value == null)
        {
            writer.WriteNullUnionHeader();
            return;
        }

        if (__typeToTag.TryGetValue(value.GetType(), out long tag))
        {
            writer.WriteValue<byte>(global::MemoryPack.MemoryPackCode.WideTag);
            writer.WriteValue<long>(tag);
            switch (tag)
            {
                case 7386006995977364105:
                    writer.WritePackable(System.Runtime.CompilerServices.Unsafe.As<global::Lemon.Entity?, global::Lemon.AA>(ref value));
                    break;
                case 7386006995979088075:
                    writer.WritePackable(System.Runtime.CompilerServices.Unsafe.As<global::Lemon.Entity?, global::Lemon.BB>(ref value));
                    break;
                case 7386006995980812045:
                    writer.WritePackable(System.Runtime.CompilerServices.Unsafe.As<global::Lemon.Entity?, global::Lemon.CC>(ref value));
                    break;
                default:
                    break;
            }
        }
        else
        {
            MemoryPackSerializationException.ThrowNotFoundInUnionType(value.GetType(), typeof(global::Lemon.Entity));
        }
    }

#if DOTNET
    [global::MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, scoped ref global::Lemon.Entity? value)
#else
    [global::MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref global::Lemon.Entity? value)
#endif
    {
        bool isNull = reader.ReadValue<byte>() == global::MemoryPack.MemoryPackCode.NullObject;
        if (isNull)
        {
            value = default;
            return;
        }

        long tag = reader.ReadValue<long>();

        switch (tag)
        {
            case 7386006995977364105:
                if (value == null)
                {
                    value = global::Lemon.AA.Fetch<global::Lemon.AA>();
                }
                if (value is global::Lemon.AA)
                {
                    reader.ReadPackable(ref System.Runtime.CompilerServices.Unsafe.As<global::Lemon.Entity?, global::Lemon.AA>(ref value));
                }
                else
                {
                    value = (global::Lemon.AA)reader.ReadPackable<global::Lemon.AA>();
                }
                break;
            case 7386006995979088075:
                if (value == null)
                {
                    value = global::Lemon.BB.Fetch<global::Lemon.BB>();
                }
                if (value is global::Lemon.BB)
                {
                    reader.ReadPackable(ref System.Runtime.CompilerServices.Unsafe.As<global::Lemon.Entity?, global::Lemon.BB>(ref value));
                }
                else
                {
                    value = (global::Lemon.BB)reader.ReadPackable<global::Lemon.BB>();
                }
                break;
            case 7386006995980812045:
                if (value == null)
                {
                    value = global::Lemon.CC.Fetch<global::Lemon.CC>();
                }
                if (value is global::Lemon.CC)
                {
                    reader.ReadPackable(ref System.Runtime.CompilerServices.Unsafe.As<global::Lemon.Entity?, global::Lemon.CC>(ref value));
                }
                else
                {
                    value = (global::Lemon.CC)reader.ReadPackable<global::Lemon.CC>();
                }
                break;
            default:
                break;
        }
    }
}

namespace Lemon
{
    public static partial class EntitySerializeRegister
    {
        static partial void Register()
        {
            if (!global::MemoryPack.MemoryPackFormatterProvider.IsRegistered<global::Lemon.Entity>())
            {
                global::MemoryPack.MemoryPackFormatterProvider.Register(new LemonEntitySerializeFormatter());
            }
        }
    }
}
