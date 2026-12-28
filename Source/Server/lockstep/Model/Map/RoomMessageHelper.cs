namespace Lemon.Server
{
    public static class RoomMessageHelper
    {
        public static void BroadCast(Room room, IMessage message)
        {
            // 广播的消息不能被池回收
            (message as MessageObject).IsFromPool = false;

            RoomServerNode roomServerNode = room.GetNode<RoomServerNode>();

            MessageLocationSenderNode messageLocationSenderNode = room.Root().GetNode<MessageLocationSenderNode>();
            foreach (var kv in roomServerNode.Children)
            {
                RoomPlayer roomPlayer = kv.Value as RoomPlayer;

                if (!roomPlayer.IsOnline)
                {
                    continue;
                }

                messageLocationSenderNode.Get(LocationType.GateSession).Send(roomPlayer.Id, message);
            }
        }
    }
}
