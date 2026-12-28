using System;
using System.IO;

namespace Lemon.Server
{
    [Invoke]
    public class RecastFileReader: AInvokeHandler<NavmeshNode.RecastFileLoader, byte[]>
    {
        public override byte[] Handle(NavmeshNode.RecastFileLoader args)
        {
            return File.ReadAllBytes(Path.Combine("Source/Cfg/Config/Recast", args.Name));
        }
    }
}