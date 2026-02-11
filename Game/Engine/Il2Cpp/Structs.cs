using System.Runtime.InteropServices;

namespace palais.Game.Engine.Il2Cpp;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Il2CppObject
{
    public uint klass;
    public uint monitor;
}

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Il2CppArray
{
    public Il2CppObject obj;
    public uint bounds;
    public int max_length;
}

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Il2CppString
{
    public Il2CppObject obj;
    public int length;
    public char start_char;
}

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Il2CppDictionary
{
    public Il2CppObject obj;
    public uint buckets;
    public uint entries;
    public int count;
    public int version;
    public int freeList;
    public int freeCount;
    public uint comparer;
    public uint keys;
    public uint values;
    public uint _syncRoot;
}

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Il2CppDictionaryEntry
{
    public int hashCode;
    public int next;
    public uint key;
    public uint value;
}

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Il2CppList
{
    public Il2CppObject obj;
    public uint items;
    public int size;
    public int version;
    public uint _syncRoot;
}

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Il2CppClass
{
    public uint image;
    public uint gc_desc;
    public uint name;
    public uint namespaze;
    public uint byval_arg_data;
    public uint byval_arg_bits;
    public uint this_arg_data;
    public uint this_arg_bits;
    public uint element_class;
    public uint castClass;
    public uint declaringType;
    public uint parent;
    public uint generic_class;
    public uint typeMetadataHandle;
    public uint interopData;
    public uint klass;
    public uint fields;
    public uint events;
    public uint properties;
    public uint methods;
    public uint nestedTypes;
    public uint implementedInterfaces;
    public uint interfaceOffsets;
    public uint static_fields;
}