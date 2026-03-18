using SFML.Graphics;
using SFML.Window;
using SFML.System;
using static Fobic_Engine.Net.FobicObjects;
using static Fobic_Engine.Net.FobicMath;
using static Fobic_Engine.Net.FobicConfigContext;

namespace Fobic_Engine.Net
{
    internal class FobicEngine(uint width, uint height, string title)
    {
        public RenderWindow window = new(new VideoMode(new(width, height)), title);
        public uint width  = width;
        public uint height = height;

        public Clock clock = new();
        public double delta_time = 0.0;
        public double time = 0.0;

        public Vector2i mouse_rel = new();

        public Camera camera = new();

        Scene scene;

        int triangles_rendered;

        private void Start()
        {
            scene = new([
                Mash.CreatePyramid(),
                Mash.LoadObj("../../../SubdivCube.obj"),
                Mash.LoadObj("../../../teapot.obj")
            ]);

            scene.mashes[0].transform.position = new(0, 0, 3);
            scene.mashes[0].color = Color.Red;

            scene.mashes[1].transform.position = new(0, 3, 6);

            scene.mashes[2].transform.position = new(-3, 1, 10);
            scene.mashes[2].color = Color.Blue;
        }

        private void Update()
        {
            time += delta_time;

            scene.mashes[0].transform.position.x = Math.Cos(time) * 4;
            scene.mashes[0].transform.rotation.y = time % 6.28;

            scene.mashes[2].transform.position.x = -Math.Sin(time / 3) * 4;
            scene.mashes[2].transform.rotation.y = -time % 6.28;

            if (Keyboard.IsScancodePressed(Keyboard.Scancode.LControl) && Keyboard.IsScancodePressed(Keyboard.Scancode.Left))
            {
                camera.transform.rotation.z -= delta_time;
                camera.UpdateUnits();
            }

            if (Keyboard.IsScancodePressed(Keyboard.Scancode.LControl) && Keyboard.IsScancodePressed(Keyboard.Scancode.Right))
            {
                camera.transform.rotation.z += delta_time;
                camera.UpdateUnits();
            }

            if (!Keyboard.IsScancodePressed(Keyboard.Scancode.LControl) && Keyboard.IsScancodePressed(Keyboard.Scancode.Left))
            {
                camera.transform.rotation.y -= delta_time;
                camera.UpdateUnits();
            }

            if (!Keyboard.IsScancodePressed(Keyboard.Scancode.LControl) && Keyboard.IsScancodePressed(Keyboard.Scancode.Right))
            {
                camera.transform.rotation.y += delta_time;
                camera.UpdateUnits();
            }

            if (!Keyboard.IsScancodePressed(Keyboard.Scancode.LControl) && Keyboard.IsScancodePressed(Keyboard.Scancode.Up))
            {
                camera.transform.rotation.x -= delta_time;
                camera.UpdateUnits();
            }

            if (!Keyboard.IsScancodePressed(Keyboard.Scancode.LControl) && Keyboard.IsScancodePressed(Keyboard.Scancode.Down))
            {
                camera.transform.rotation.x += delta_time;
                camera.UpdateUnits();
            }
        }

        private void Render()
        {
            triangles_rendered = RenderScene(ref window, scene, camera);
        }

        public void Run()
        {
            window.Closed += (_, _) => window.Close();
            window.MouseMovedRaw += MouseMovedRawEvent;
            window.KeyPressed += KeyPressedEvent;

            window.SetMouseCursorVisible(false);
            window.SetMouseCursorGrabbed(true);
            window.SetFramerateLimit(MaxFPS);

            Start();

            while (window.IsOpen)
            {
                mouse_rel = new();

                delta_time = clock.Restart().AsSeconds();
                window.SetTitle($"Hello, SFML! (Triangles: {triangles_rendered}, FPS: {Math.Round(1.0 / delta_time, 1)})");

                window.DispatchEvents();
                Update();
                camera.Update(delta_time, mouse_rel);

                window.Clear();
                Render();
                window.Display();
            }
        }

        private void KeyPressedEvent(object? sender, KeyEventArgs e)
        {
            if (e.Scancode == Keyboard.Scancode.Escape)
                (sender as RenderWindow).Close();
        }

        private void MouseMovedRawEvent(object? sender, MouseMoveRawEventArgs e)
        {
            mouse_rel = e.Delta;
        }
    }
}
