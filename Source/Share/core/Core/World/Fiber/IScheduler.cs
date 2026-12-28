using System;

namespace Lemon
{
    public interface IScheduler: IDisposable
    {
        void Add(int fiberId);
    }
}