using System;

namespace Lemon
{
    public class MessageHandlerAttribute: BaseAttribute
    {
        public int SceneType { get; }

        public MessageHandlerAttribute(int sceneType)
        {
            this.SceneType = sceneType;
        }
    }
}