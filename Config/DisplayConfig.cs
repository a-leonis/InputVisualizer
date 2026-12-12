
using Microsoft.Xna.Framework;

namespace InputVisualizer.Config
{
    public class DisplayConfig
    {
        public Color BackgroundColor { get; set; } = new Color(32, 32, 32, 0);
        public bool DisplayDuration { get; set; } = true;
        public int MinDisplayDuration { get; set; } = 2;
        public bool DisplayFrequency { get; set; } = true;
        public int MinDisplayFrequency { get; set; } = 5;
        public DisplayLayoutStyle Layout { get; set; } = DisplayLayoutStyle.Horizontal;
        public bool DrawIdleLines { get; set; } = true;
        public float Speed { get; set; } = 4;
        public int LineLength { get; set; } = 150;
        public float TurnOffLineSpeed { get; set; } = 200;
        public int MaxContainers { get; set; } = 0;
        public Color EmptyContainerColor { get; set; } = Color.PapayaWhip;
        public Color IllegalInputColor {  get; set; } = Color.Red;
        public bool DisplayIllegalInputs { get; set; } = false;
        public float Scale { get; set; } = 1.0f;
        
        // Radius (in pixels) of the rounded caps drawn on each end of an ActiveLine.
        public float LineCapRadius { get; set; } = 2.0f;

        // Distance (in pixels) between the centers of adjacent active lines.
        
        public int LineSpacing { get; set; } = 17;


        // Thickness (in pixels) of the active line
        public int LineThickness { get; set; } = 5;

        // Enables Anti Aliasing
        public bool AntiAliasing { get; set; } = true;

        // Size (in pixels) of the square drawn next to each button.
        public int ButtonSquareSize { get; set; } = 13;

        // Transparent background toggle
        public bool TransparentBackground { get; set; } = false;

        // Distance (in pixels) from the button square
        public int ActiveLineLeftMargin { get; set; } = 0;

        // Distance (in pixels) from the button square to the start of the idle line.
        public int InactiveLineLeftMargin { get; set; } = 0;
    }
}
