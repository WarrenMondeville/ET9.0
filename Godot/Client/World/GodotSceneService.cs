using Cysharp.Threading.Tasks;
using System;
using Godot;

namespace Lemon.Client
{
    public static class GodotSceneService
    {
        public static async UniTask ChangeSceneAsync(ResourcesLoaderNode loader, string sceneName)
        {
            GlobalNode global = GlobalNode.Instance;
            if (global == null)
            {
                Log.Error("GlobalNode is null when changing godot scene");
                return;
            }

            string path = $"res://Assets/Scenes/{sceneName}.tscn";
            Node3D sceneNode = null;
            if (ResourceLoader.Exists(path))
            {
                PackedScene scene = await loader.LoadPackedSceneAsync(path);
                if (scene != null)
                {
                    sceneNode = scene.Instantiate<Node3D>();
                }
            }

            if (sceneNode == null)
            {
                Log.Warning($"godot scene not found or invalid: {path}, using fallback map root");
                sceneNode = CreateFallbackScene(sceneName);
            }

            if (global.CurrentSceneNode != null && GodotObject.IsInstanceValid(global.CurrentSceneNode))
            {
                global.CurrentSceneNode.QueueFree();
            }
            sceneNode.Name = sceneName;
            global.SceneRoot.AddChild(sceneNode);
            global.CurrentSceneNode = sceneNode;
        }

        public static Node3D CreateFallbackScene(string sceneName)
        {
            Node3D root = new Node3D();
            MeshInstance3D ground = new MeshInstance3D
            {
                Name = "Ground",
                Mesh = new PlaneMesh { Size = new Vector2(60, 60) },
                MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.32f, 0.45f, 0.34f) },
            };
            root.AddChild(ground);

            Camera3D camera = new Camera3D
            {
                Name = "MainCamera",
                Position = new Vector3(0, 16, 16),
                Current = true,
            };
            root.AddChild(camera);
            camera.LookAt(new Vector3(0, 0, 0), Vector3.Up);

            DirectionalLight3D light = new DirectionalLight3D
            {
                Name = "Sun",
                RotationDegrees = new Vector3(-55, -35, 0),
                ShadowEnabled = true,
            };
            root.AddChild(light);

            Log.Info($"[Godot] fallback map created for {sceneName}");
            return root;
        }
    }
}
