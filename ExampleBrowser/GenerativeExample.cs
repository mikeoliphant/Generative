using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Generative;
using UILayout;

namespace ExampleBrowser
{
    public class GenerativeExample : Lazy<BoundsPainter>
    {
        public Type PainterType { get; private set; }

        public static IEnumerable<GenerativeExample> ExampleList { get; private set; }

        static GenerativeExample()
        {
            ExampleList = new List<GenerativeExample>
            {
                new GenerativeExample(typeof(Ribbons)),
                new GenerativeExample(typeof(Impressionist)),
                new GenerativeExample(typeof(Threads)),
                new GenerativeExample(typeof(Hair)),
                new GenerativeExample(typeof(Tendrils)),
                new GenerativeExample(typeof(FlowPainter)),
                new GenerativeExample(typeof(ColorSubdivisions)),
                new GenerativeExample(typeof(Canvasify)),
                new GenerativeExample(typeof(Noodling)),
                new GenerativeExample(typeof(TieDye)),
                new GenerativeExample(typeof(StainedGlass)),
                new GenerativeExample(typeof(SolarCorruption)),
                new GenerativeExample(typeof(Clifford)),
                new GenerativeExample(typeof(FractalFlow)),
                new GenerativeExample(typeof(PlantLSystem)),
            };
        }

        public GenerativeExample(Type painterType)
            : base(() => CreateBoundsPainter(painterType))
        {
            this.PainterType = painterType;
        }

        static BoundsPainter CreateBoundsPainter(Type painterType)
        {
            BoundsPainter painter = null;

            try
            {
                painter = Activator.CreateInstance(painterType) as BoundsPainter;
            }
            catch (Exception ex)
            {
                painter = new BoundsPainter();

                ShowError("Error Creating Example", (ex is TargetInvocationException) ? ex.InnerException : ex);
            }

            return painter;
        }

        /// <summary>The exception's message in a popup (on the UI thread), all of it on the console.</summary>
        public static void ShowError(string title, Exception ex)
        {
            Console.Error.WriteLine(title + ": " + ex);

            Layout.Current.ShowContinuePopup(title + ": " + ex.Message);
        }
    }
}
