using System;
using UILayout;

namespace ExampleBrowser
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            SkiaLayout layout = new SkiaLayout();

            using var window = new LayoutWindow("Generative Examples", 800, 800, layout);

            layout.RootUIElement = new MainInterface();

            window.Run();
        }
    }
}
