using System;

namespace Lemon
{
    public static class MessageInitHelper
    {
        public static T With<T>(this T self, Action<T> action)
        {
            action(self);
            return self;
        }
    }
}
