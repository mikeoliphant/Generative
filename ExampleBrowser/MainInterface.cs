using System;
using System.Linq;
using Generative;
using UILayout;

namespace ExampleBrowser
{
    /// <summary>
    /// The example browser: a bar with the example picker and the ReDraw and Save buttons, the example below it.
    /// F5 draws the example again.
    /// </summary>
    public class MainInterface : Dock
    {
        const int SaveHeight = 1440;

        DropDown<GenerativeExample> exampleDropDown;
        GenerativeElement generativeElement;

        public MainInterface()
        {
            UITheme theme = Layout.Current.Theme;

            BackgroundColor = theme.Background;

            VerticalStack stack = new VerticalStack()
            {
                HorizontalAlignment = EHorizontalAlignment.Stretch,
                VerticalAlignment = EVerticalAlignment.Stretch
            };
            Children.Add(stack);

            HorizontalStack bar = new HorizontalStack()
            {
                HorizontalAlignment = EHorizontalAlignment.Stretch,
                Padding = 4,
                ChildSpacing = 4
            };
            stack.Children.Add(bar);

            exampleDropDown = new DropDown<GenerativeExample>()
            {
                HorizontalAlignment = EHorizontalAlignment.Stretch,
                VerticalAlignment = EVerticalAlignment.Stretch,
                MaxVisibleItems = 16
            };
            bar.Children.Add(exampleDropDown);

            bar.Children.Add(new TextButton("ReDraw", ReDraw));
            bar.Children.Add(new TextButton("Save", Save));

            generativeElement = new GenerativeElement()
            {
                HorizontalAlignment = EHorizontalAlignment.Stretch,
                VerticalAlignment = EVerticalAlignment.Stretch
            };
            stack.Children.Add(generativeElement);

            exampleDropDown.SetItems(GenerativeExample.ExampleList.Select(e => (e.PainterType.Name, e)));
            exampleDropDown.SelectAction = () => generativeElement.Example = exampleDropDown.Value;

            generativeElement.Example = exampleDropDown.Value;
        }

        public override void HandleInput(InputManager inputManager)
        {
            base.HandleInput(inputManager);

            if (inputManager.WasPressed(InputKey.F5))
                ReDraw();

            generativeElement.Update();
        }

        void ReDraw()
        {
            generativeElement.RePaint();
        }

        void Save()
        {
            GenerativeExample example = generativeElement.Example;

            if (example == null)
                return;

            BoundsPainter drawer = example.Value;

            string path = Layout.Current.GetSaveFile(null, example.PainterType.Name + ".png", "Png Images", "png");

            if (path == null)
                return;

            float saveWidth = drawer.DesiredAspectRatio * SaveHeight;

            drawer.SavePng(path, (int)saveWidth, SaveHeight);
        }
    }
}
