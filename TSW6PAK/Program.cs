using System;
using NetPack;

namespace TSW6PAK
{
    class Program
    {
        static void Main(string[] args)
        {
            string pakPath =
                @"C:\Program Files (x86)\Steam\steamapps\common\Train Sim World 6\WindowsNoEditor\TS2Prototype\Content\DLC\TS2Prototype-WindowsNoEditor-LondonFaversham.pak";
            
            using PakFile file = PakFile.Mount(pakPath);
        }
    }
};
