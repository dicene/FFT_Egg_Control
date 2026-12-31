using FFT_Egg_Control.Configuration;
using NenTools.ImGui.Interfaces;
using NenTools.ImGui.Interfaces.Shell;
using System.Drawing;
using System.Numerics;

namespace FFT_Egg_Control
{
    /// <summary>
    /// For displaying toasts from auto-poaches while walking around the World Map.
    /// </summary>
    public class ToastOverlay : IImGuiComponent
    {
        private readonly Config _configuration;

        public ToastOverlay(Config configuration)
        {
            _configuration = configuration;
        }

        public IImGui imGui { get; set; }

        public bool IsOverlay => true;

        public bool WindowOpen = true;

        public ImGuiWindowFlags WindowFlags =
            ImGuiWindowFlags.ImGuiWindowFlags_NoTitleBar |
            ImGuiWindowFlags.ImGuiWindowFlags_NoResize |
            ImGuiWindowFlags.ImGuiWindowFlags_NoScrollbar |
            ImGuiWindowFlags.ImGuiWindowFlags_NoCollapse |
            ImGuiWindowFlags.ImGuiWindowFlags_NoInputs |
            ImGuiWindowFlags.ImGuiWindowFlags_AlwaysAutoResize;

        private sealed class ToastMessage
        {
            public string Text = string.Empty;
            public Color Color;
            public DateTime CreatedAt;
            public DateTime ExpiresAt;
        }

        private readonly List<ToastMessage> _messages = new();
        private readonly object _lock = new();

        /// <summary>
        /// Adds a transient message. Safe to call from the game thread.
        /// </summary>
        public void AddMessage(string text, Color color)
        {
            if (!_configuration.Walking_Poach_Toast_Enabled)
            {
                return;
            }

            var duration = Math.Max(1, _configuration.Walking_Poach_Toast_Duration);
            var now = DateTime.Now;

            lock (_lock)
            {
                _messages.Add(new ToastMessage
                {
                    Text = text,
                    Color = color,
                    CreatedAt = now,
                    ExpiresAt = now.AddSeconds(duration),
                });
            }
        }

        public void RenderMenu(IImGuiShell imGuiShell)
        {
            
        }

        public void Render(IImGuiShell imGuiShell)
        {
            if (!_configuration.Walking_Poach_Toast_Enabled)
            {
                lock (_lock)
                {
                    _messages.Clear();
                }

                return;
            }

            List<(string Text, Color Color, DateTime CreatedAt)> snapshot = new();

            lock (_lock)
            {
                var now = DateTime.Now;
                _messages.RemoveAll(m => m.ExpiresAt <= now);

                if (_messages.Count == 0)
                {
                    return;
                }

                foreach (var message in _messages)
                {
                    snapshot.Add((message.Text, message.Color, message.CreatedAt));
                }
            }

            var viewportSize = imGui.GetMainViewport().Size;

            imGui.SetNextWindowPos(new Vector2(20, 120), ImGuiCond.ImGuiCond_Always);
            imGui.PushStyleColorImVec4(ImGuiCol.ImGuiCol_WindowBg, Color.FromArgb(140, 0, 0, 0).ToV4());

            imGui.Begin("WalkingAutoPoach", ref WindowOpen, WindowFlags);

            imGui.PushFontFloat(null, 16f);

            foreach ((var text, var color, var createdAt) in snapshot)
            {
                imGui.TextColored(Color.DarkGray.ToV4(), createdAt.ToString("HH:mm:ss"));
                imGui.SameLine();
                imGui.TextColored(color.ToV4(), text);
            }

            imGui.PopFont();
            imGui.End();
            imGui.PopStyleColor();
        }
    }
}
