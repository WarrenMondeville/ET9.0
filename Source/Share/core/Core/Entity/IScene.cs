namespace Lemon
{
    public interface IScene
    {
        Fiber Fiber { get; set; }
        int SceneType { get; set; }
    }
}