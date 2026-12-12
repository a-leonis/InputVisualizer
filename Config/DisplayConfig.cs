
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

        /// <summary>
        /// Radius (in pixels) of the rounded caps drawn on each end of an ActiveLine.
        /// Set to 0 for square ends (no caps).
        /// </summary>
        public float LineCapRadius { get; set; } = 2.0f;

        /// <summary>
        /// Distance (in pixels) between the centers of adjacent active lines.
        /// Larger values spread the lines further apart; smaller values pack them tighter.
        /// </summary>
        public int LineSpacing { get; set; } = 17;

        /// <summary>
        /// Thickness (in pixels) of the active line body.
        /// Defaults to 5, matching the original hard-coded line height.
        /// </summary>
        public int LineThickness { get; set; } = 5;

        /// <summary>
        /// Enables linear filtering (anti-aliasing) when the visualization is scaled.
        /// When disabled, point sampling is used (crisp, blocky pixels).
        /// </summary>
        public bool AntiAliasing { get; set; } = true;

        /// <summary>
        /// Size (in pixels) of the square drawn next to each button.
        /// The black inner square is this size minus 2 (a 1px border).
        /// Defaults to 13, matching the original hard-coded square.
        /// </summary>
        public int ButtonSquareSize { get; set; } = 13;

        /// <summary>
        /// When enabled, the window background is made transparent using the
        /// configured BackgroundColor as the transparency key (Windows only).
        /// </summary>
        public bool TransparentBackground { get; set; } = false;

        /// <summary>
        /// Distance (in pixels) from the button square to the start of active (pressed) line segments.
        /// Defaults to 0, matching the original 31px gap.
        /// </summary>
        public int ActiveLineLeftMargin { get; set; } = 0;

        /// <summary>
        /// Distance (in pixels) from the button square to the start of the dim inactive (idle) line.
        /// Defaults to 0, matching the original 31px gap.
        /// </summary>
        public int InactiveLineLeftMargin { get; set; } = 0;
    }
}
