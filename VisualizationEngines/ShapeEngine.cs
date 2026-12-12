using FontStashSharp;
using InputVisualizer.Config;
using InputVisualizer.Layouts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

// Tldr this file helps determine shape size, and the line size.
namespace InputVisualizer.VisualizationEngines
{
    public class ShapeEngine : VisualizerEngine
    {
        protected const int MIN_DIM_DELAY = 0;
        protected const int MAX_DIM_DELAY = 5000;

        protected const int TOP_LEFT_X = 15;
        protected const int TOP_LEFT_Y = 30;
        protected const int CONTAINER_WIDTH = 17;
        protected int _containerWidth = CONTAINER_WIDTH;
        protected const int DEFAULT_LINE_THICKNESS = 5;
        protected const int RECT_OFFSET = 2;
        protected int RECT_HEIGHT = DEFAULT_LINE_THICKNESS;
        protected int _rectOffset = RECT_OFFSET;
        protected int _activeLineLeftMargin = 0;
        protected int _inactiveLineLeftMargin = 0;
        protected int _buttonSquareSize = 13;

        protected ShapeOrientation _orientation = ShapeOrientation.Right;
        protected int _maxContainers = -1;
        private Color _illegalInputColor;

        private Dictionary<string, ShapeContainer> _buttonContainers = new Dictionary<string, ShapeContainer>();
        private List<ShapeContainer> _emptyContainers = new List<ShapeContainer>();
        private List<ShapeContainer> _visibleContainers = new List<ShapeContainer>();
        private List<ShapeContainer> _visibleCompactButtons = new List<ShapeContainer>();

        public void SetOrientation(ShapeOrientation orientation)
        {
            _orientation = orientation;
        }

        public void UpdateContainerSettings(int maxContainers, Color emptyContainercolor, Color illegalInputColor)
        {
            _illegalInputColor = illegalInputColor;
            _maxContainers = maxContainers;
            _emptyContainers.Clear();
            for (var i = 0; i < _maxContainers; i++)
            {
                var emptyContainer = new ShapeContainer
                {
                    ButtonName = "NONE",
                    UnmappedButtonName = "NONE",
                    IsEmptyContainer = true,
                    Color = emptyContainercolor
                };
                _emptyContainers.Add(emptyContainer);
            }
            InitVisibleContainers();
        }

        public override void Clear(GameState gameState)
        {
            _buttonContainers.Clear();
            foreach (var button in gameState.ButtonStates)
            {
                _buttonContainers.Add(button.Key, new ShapeContainer
                {
                    ButtonName = button.Key,
                    Color = button.Value.Color,
                    UnmappedButtonName = button.Value.UnmappedButtonType.ToString(),
                    MaxFrameCount = button.Value.MaxFrameDisplay
                });
            }
            InitVisibleContainers();
        }

        public override void Update(ViewerConfig config, GameState gameState, GameTime gameTime)
        {
            // Line thickness adjustment. still needs work but is kinda there. doesn't stay centered on even values atm which makes sense I guess given that we're using pixels.
            RECT_HEIGHT = Math.Max(1, config.DisplayConfig.LineThickness);
            _rectOffset = (RECT_HEIGHT - 1) / 2;

            // margins from the shape the line is coming from
            _activeLineLeftMargin = config.DisplayConfig.ActiveLineLeftMargin;
            _inactiveLineLeftMargin = config.DisplayConfig.InactiveLineLeftMargin;

            // Change size of squares. again issues staying centered on even pixel ammounts.
            _buttonSquareSize = Math.Max(3, config.DisplayConfig.ButtonSquareSize);

            // margins between each button/line for aesthetics.
            _containerWidth = Math.Max(RECT_HEIGHT, config.DisplayConfig.LineSpacing);

            var lineLength = config.DisplayConfig.LineLength;
            var dimSpeed = config.DisplayConfig.TurnOffLineSpeed;
            var pixelAdvance = (float)gameTime.ElapsedGameTime.TotalMilliseconds * gameState.PixelsPerMs;

            foreach (var container in _buttonContainers.Values)
            {
                var stateHistory = gameState.ButtonStates[container.ButtonName];
                BuildContainerPressedVectors(container, gameState.ButtonStates[container.ButtonName], lineLength, gameState, pixelAdvance);
                container.State = container.IsContainerActive(stateHistory, dimSpeed) ? ShapeContainerState.Active : ShapeContainerState.Dim;
                container.ButtonIsCurrentlyPressed = stateHistory.IsPressed();
                if (container.ButtonIsCurrentlyPressed)
                {
                    container.ButtonPressedElapsedTime = stateHistory.PressedElapsed();
                }
                container.LastPressFrameCount = stateHistory.LastActiveFrameCount;
            }

            var compactMode = config.DisplayConfig.MaxContainers > 0;
            if (!compactMode)
            {
                BuildFullControllerVisibleContainers(gameState);
            }
            else
            {
                BuildCompactModeVisibleContainers(gameState);
            }

            switch (_orientation)
            {
                case ShapeOrientation.Right:
                    {
                        UpdateHorizontalContainerDrawData(lineLength, gameState.DisplayIllegalInputs);
                        break;
                    }
                case ShapeOrientation.Down:
                    {
                        UpdateVerticalDownContainerDrawData(lineLength, gameState.DisplayIllegalInputs);
                        break;
                    }
                case ShapeOrientation.Up:
                    {
                        UpdateVerticalUpContainerDrawData(lineLength, gameState.DisplayIllegalInputs);
                        break;
                    }
            }

            foreach (var container in _visibleContainers)
            {
                if (container.State == ShapeContainerState.FadingIn)
                {
                    container.IncrementFadeIn();
                }
                else if (container.State == ShapeContainerState.Repositioning)
                {
                    container.DecrementRepositioningPixels();
                }
            }
        }

        public override void Draw(SpriteBatch spriteBatch, ViewerConfig config, GameState gameState, GameTime gameTime, CommonTextures textures)
        {
            foreach (var container in _visibleContainers)
            {
                var dimFactor = container.GetDimFactor();
                var squareInnerFactor = 0.75f;
                var buttonFactor = 1.0f;

                if (container.State == ShapeContainerState.FadingIn)
                {
                    var fadeInAmount = container.FadeInAmount;
                    dimFactor = fadeInAmount < 0.3f ? fadeInAmount : dimFactor;
                    squareInnerFactor = fadeInAmount < 0.75f ? fadeInAmount : squareInnerFactor;
                    buttonFactor = fadeInAmount < 1.0f ? fadeInAmount : buttonFactor;
                }

                var bType = container.UnmappedButtonName;
                if (textures.ButtonImages.ContainsKey(bType) && textures.ButtonImages[bType] != null)
                {
                    spriteBatch.Draw(textures.ButtonImages[bType], container.ButtonVector, container.Color * buttonFactor);
                }

                spriteBatch.Draw(textures.Pixel, container.SquareOuterRect, null, container.Color * dimFactor, 0, Vector2.Zero, SpriteEffects.None, 0);
                spriteBatch.Draw(textures.Pixel, container.SquareInnerRect, null, Color.Black * squareInnerFactor, 0, Vector2.Zero, SpriteEffects.None, 0);

                if (config.DisplayConfig.DrawIdleLines)
                {
                    spriteBatch.Draw(textures.Pixel, container.OffLineRect, null, container.Color * dimFactor, 0.0f, Vector2.Zero, SpriteEffects.None, 0);
                }

                if (container.IsEmptyContainer)
                {
                    continue;
                }

                foreach (var rect in container.DrawRects)
                {
                    var radius = config.DisplayConfig.LineCapRadius;
                    if (radius > 0f && textures.RoundCap != null)
                    {
                        var capDiameter = textures.RoundCap.Width;
                        var capRadius = capDiameter / 2;

                        if (_orientation == ShapeOrientation.Right)
                        {
                            var bodyRect = new Rectangle(
                                rect.Left + capRadius,
                                rect.Top,
                                Math.Max(0, rect.Width - capRadius * 2),
                                rect.Height
                            );
                            spriteBatch.Draw(textures.Pixel, bodyRect, null, container.Color, 0, Vector2.Zero, SpriteEffects.None, 0);

                            var capY = rect.Top + (rect.Height - capDiameter) / 2;
                            var leftCap = new Rectangle(rect.Left, capY, capDiameter, capDiameter);
                            spriteBatch.Draw(textures.RoundCap, leftCap, null, container.Color, 0, Vector2.Zero, SpriteEffects.None, 0);
                            var rightCap = new Rectangle(rect.Right - capDiameter, capY, capDiameter, capDiameter);
                            spriteBatch.Draw(textures.RoundCap, rightCap, null, container.Color, 0, Vector2.Zero, SpriteEffects.None, 0);
                        }
                        else
                        {

                            var bodyRect = new Rectangle(
                                rect.Left,
                                rect.Top + capRadius,
                                rect.Width,
                                Math.Max(0, rect.Height - capRadius * 2)
                            );
                            spriteBatch.Draw(textures.Pixel, bodyRect, null, container.Color, 0, Vector2.Zero, SpriteEffects.None, 0);

                            var capX = rect.Left + (rect.Width - capDiameter) / 2;
                            var topCap = new Rectangle(capX, rect.Top, capDiameter, capDiameter);
                            spriteBatch.Draw(textures.RoundCap, topCap, null, container.Color, 0, Vector2.Zero, SpriteEffects.None, 0);
                            var bottomCap = new Rectangle(capX, rect.Bottom - capDiameter, capDiameter, capDiameter);
                            spriteBatch.Draw(textures.RoundCap, bottomCap, null, container.Color, 0, Vector2.Zero, SpriteEffects.None, 0);
                        }
                    }
                    else
                    {
                        spriteBatch.Draw(textures.Pixel, rect, null, container.Color, 0, Vector2.Zero, SpriteEffects.None, 0);
                    }
                }
                if (gameState.DisplayIllegalInputs)
                {
                    foreach (var rect in container.IllegalInputDrawRects)
                    {
                        spriteBatch.Draw(textures.Pixel, rect, null, _illegalInputColor, 0, Vector2.Zero, SpriteEffects.None, 0);
                    }
                }

                if (gameState.DisplayIllegalInputs && container.IllegalInputDrawRects.Count > 0)
                {
                    spriteBatch.Draw(textures.IllegalInput, container.IllegalInputVector, Color.White);
                }
                else
                {
                    if (container.ButtonIsCurrentlyPressed)
                    {
                        spriteBatch.Draw(textures.Pixel, container.SquareOuterRect, null, container.Color * 0.75f, 0, Vector2.Zero, SpriteEffects.None, 0);

                        if (config.DisplayConfig.DisplayDuration && _orientation == ShapeOrientation.Right)
                        {
                            var elapsed = container.ButtonPressedElapsedTime;
                            if (elapsed.TotalSeconds > config.DisplayConfig.MinDisplayDuration)
                            {
                                spriteBatch.DrawString(textures.Font18, elapsed.ToString("ss':'f"), container.InfoVector, container.Color);
                            }
                        }
                    }

                    var displayingFrequency = false;
                    if (config.DisplayConfig.DisplayFrequency)
                    {
                        if (gameState.FrequencyDict[container.ButtonName] >= config.DisplayConfig.MinDisplayFrequency)
                        {
                            displayingFrequency = true;
                            spriteBatch.DrawString(textures.Font18, $"x{gameState.FrequencyDict[container.ButtonName]}", container.InfoVector, container.Color);
                        }
                    }

                    if (!displayingFrequency && container.LastPressFrameCount > 0 && container.LastPressFrameCount <= container.MaxFrameCount)
                    {
                        spriteBatch.DrawString(textures.Font18, $"{container.LastPressFrameCount}f", container.InfoVector, container.Color);
                    }
                }
            }

            var lineLength = config.DisplayConfig.LineLength;
            for (var i = 0; i < _visibleCompactButtons.Count; i++)
            {
                DrawCompactButton(spriteBatch, textures, _visibleCompactButtons[i], i, lineLength);
            }
        }

        private void DrawCompactButton(SpriteBatch spriteBatch, CommonTextures textures, ShapeContainer container, int position, int lineLength)
        {
            int currX;
            int currY;
            var bType = container.UnmappedButtonName;
            var buttonVector = new Vector2();

            switch (_orientation)
            {
                case ShapeOrientation.Right:
                    {
                        currX = TOP_LEFT_X + (9 * position);
                        currY = TOP_LEFT_Y + 3 + (_containerWidth * _maxContainers);
                        buttonVector = new Vector2(currX, currY);
                        break;
                    }
                case ShapeOrientation.Down:
                    {
                        currX = TOP_LEFT_X + 3 + (_containerWidth * _maxContainers);
                        currY = TOP_LEFT_Y + (9 * position);
                        buttonVector = new Vector2(currX, currY);
                        break;
                    }
                case ShapeOrientation.Up:
                    {
                        currX = TOP_LEFT_X + 3 + (_containerWidth * _maxContainers);
                        currY = TOP_LEFT_Y + lineLength + 36 - (9 * position);
                        buttonVector = new Vector2(currX, currY);
                        break;
                    }
            }

            if (textures.ButtonImages.ContainsKey(bType) && textures.ButtonImages[bType] != null)
            {
                var semiTransFactor = container.ButtonIsCurrentlyPressed ? 1.0f : 0.3f;
                spriteBatch.Draw(textures.ButtonImages[bType], buttonVector, container.Color * semiTransFactor);
            }
        }

        private void InitVisibleContainers()
        {
            _visibleContainers.Clear();
            for (var i = 0; i < _maxContainers; i++)
            {
                _emptyContainers[i].State = ShapeContainerState.Dim;
                _visibleContainers.Add(_emptyContainers[i]);
            }
        }

        private void UpdateHorizontalContainerDrawData(int lineLength, bool processIllegalInputs)
        {
            var currX = TOP_LEFT_X;
            var currY = TOP_LEFT_Y;

            for (var i = 0; i < _visibleContainers.Count; i++)
            {
                var container = _visibleContainers[i];

                var offset = _containerWidth * i;
                var targetY = TOP_LEFT_Y + offset;
                currY = targetY;
                if (container.State == ShapeContainerState.Repositioning)
                {
                    currY = TOP_LEFT_Y + offset + (int)container.RepositionRemainingPixels;
                    if (currY < targetY)
                    {
                        currY = targetY;
                    }
                }

                container.ButtonVector = new Vector2(TOP_LEFT_X, currY);
                container.SquareOuterRect = new Rectangle(
                    currX + 31 - _buttonSquareSize,
                    currY + 8 - (_buttonSquareSize + 1) / 2,
                    _buttonSquareSize,
                    _buttonSquareSize);
                container.SquareInnerRect = new Rectangle(
                    container.SquareOuterRect.X + 1,
                    container.SquareOuterRect.Y + 1,
                    _buttonSquareSize - 2,
                    _buttonSquareSize - 2);
                container.OffLineRect.X = currX + 31 + _inactiveLineLeftMargin;
                container.OffLineRect.Y = currY + 7;
                container.OffLineRect.Width = lineLength;
                container.OffLineRect.Height = 1;
                container.InfoVector = new Vector2(currX + 31 + _activeLineLeftMargin + lineLength + 5, currY - 1);
                container.IllegalInputVector = new Vector2(currX + 31 + _activeLineLeftMargin + lineLength + 5, currY + 1);

                foreach (var vector in container.PressedVectors.Values)
                {
                    container.DrawRects.Add(new Rectangle(currX + 31 + _activeLineLeftMargin + vector.RectStartPoint, currY + 8 - _rectOffset - 1, vector.RectLength, RECT_HEIGHT));
                }
                if (processIllegalInputs)
                {
                    if (container.UnmappedButtonName == "UP" || container.UnmappedButtonName == "DOWN")
                    {
                        foreach (var vector in _buttonContainers["updown_violation"].PressedVectors.Values)
                        {
                            container.IllegalInputDrawRects.Add(new Rectangle(currX + 31 + _activeLineLeftMargin + vector.RectStartPoint, currY + 8 - _rectOffset - 1, vector.RectLength, RECT_HEIGHT));
                        }
                    }
                    else if (container.UnmappedButtonName == "LEFT" || container.UnmappedButtonName == "RIGHT")
                    {
                        foreach (var vector in _buttonContainers["leftright_violation"].PressedVectors.Values)
                        {
                            container.IllegalInputDrawRects.Add(new Rectangle(currX + 31 + _activeLineLeftMargin + vector.RectStartPoint, currY + 8 - _rectOffset - 1, vector.RectLength, RECT_HEIGHT));
                        }
                    }
                }
            }
        }

        private void UpdateVerticalDownContainerDrawData(int lineLength, bool processIllegalInputs)
        {
            var currX = TOP_LEFT_X;
            var currY = TOP_LEFT_Y;

            for (var i = 0; i < _visibleContainers.Count; i++)
            {
                var container = _visibleContainers[i];

                var offset = _containerWidth * i;
                var targetX = TOP_LEFT_X + offset;
                currX = targetX;
                if (container.State == ShapeContainerState.Repositioning)
                {
                    currX = TOP_LEFT_X + offset + (int)container.RepositionRemainingPixels;
                    if (currX < targetX)
                    {
                        currX = targetX;
                    }
                }

                container.ButtonVector = new Vector2(currX, TOP_LEFT_Y);
                container.SquareOuterRect = new Rectangle(
                    currX + 8 - (_buttonSquareSize + 1) / 2,
                    currY + 31 - _buttonSquareSize,
                    _buttonSquareSize,
                    _buttonSquareSize);
                container.SquareInnerRect = new Rectangle(
                    container.SquareOuterRect.X + 1,
                    container.SquareOuterRect.Y + 1,
                    _buttonSquareSize - 2,
                    _buttonSquareSize - 2);
                container.OffLineRect.X = currX + 7;
                container.OffLineRect.Y = currY + 31 + _inactiveLineLeftMargin;
                container.OffLineRect.Width = 1;
                container.OffLineRect.Height = lineLength;
                container.InfoVector = new Vector2(currX - 1, currY + 31 + _activeLineLeftMargin + lineLength + 5);
                container.IllegalInputVector = new Vector2(currX + 1, currY + 31 + _activeLineLeftMargin + lineLength + 7);

                foreach (var vector in container.PressedVectors.Values)
                {
                    container.DrawRects.Add(new Rectangle(currX + 8 - _rectOffset - 1, currY + 31 + _activeLineLeftMargin + (int)vector.RectStartPoint, RECT_HEIGHT, (int)vector.RectLength));
                }
                if (processIllegalInputs)
                {
                    if (container.UnmappedButtonName == "UP" || container.UnmappedButtonName == "DOWN")
                    {
                        foreach (var vector in _buttonContainers["updown_violation"].PressedVectors.Values)
                        {
                            container.IllegalInputDrawRects.Add(new Rectangle(currX + 8 - _rectOffset - 1, currY + 31 + _activeLineLeftMargin + (int)vector.RectStartPoint, RECT_HEIGHT, (int)vector.RectLength));
                        }
                    }
                    else if (container.UnmappedButtonName == "LEFT" || container.UnmappedButtonName == "RIGHT")
                    {
                        foreach (var vector in _buttonContainers["leftright_violation"].PressedVectors.Values)
                        {
                            container.IllegalInputDrawRects.Add(new Rectangle(currX + 8 - _rectOffset - 1, currY + 31 + _activeLineLeftMargin + (int)vector.RectStartPoint, RECT_HEIGHT, (int)vector.RectLength));
                        }
                    }
                }
            }
        }

        private void UpdateVerticalUpContainerDrawData(int lineLength, bool processIllegalInputs)
        {
            var currX = TOP_LEFT_X;
            var currY = TOP_LEFT_Y + lineLength + 31 + 5;

            for (var i = 0; i < _visibleContainers.Count; i++)
            {
                var container = _visibleContainers[i];

                var offset = _containerWidth * i;
                var targetX = TOP_LEFT_X + offset;
                currX = targetX;
                if (container.State == ShapeContainerState.Repositioning)
                {
                    currX = TOP_LEFT_X + offset + (int)container.RepositionRemainingPixels;
                    if (currX < targetX)
                    {
                        currX = targetX;
                    }
                }

                container.ButtonVector = new Vector2(currX, currY);
                container.SquareOuterRect = new Rectangle(
                    currX + 8 - (_buttonSquareSize + 1) / 2,
                    currY - 15,
                    _buttonSquareSize,
                    _buttonSquareSize);
                container.SquareInnerRect = new Rectangle(
                    container.SquareOuterRect.X + 1,
                    container.SquareOuterRect.Y + 1,
                    _buttonSquareSize - 2,
                    _buttonSquareSize - 2);
                container.OffLineRect.X = currX + 7;
                container.OffLineRect.Y = currY - 15 - _inactiveLineLeftMargin - lineLength;
                container.OffLineRect.Width = 1;
                container.OffLineRect.Height = lineLength;
                container.InfoVector = new Vector2(currX - 1, currY - 31 - _activeLineLeftMargin - lineLength - 5);
                container.IllegalInputVector = new Vector2(currX + 1, currY - 31 - _activeLineLeftMargin - lineLength - 3);

                foreach (var vector in container.PressedVectors.Values)
                {
                    container.DrawRects.Add(new Rectangle(currX + 8 - _rectOffset - 1, currY - 15 - _activeLineLeftMargin - (int)vector.RectStartPoint - (int)vector.RectLength, RECT_HEIGHT, (int)vector.RectLength));
                }
                if (processIllegalInputs)
                {
                    if (container.UnmappedButtonName == "UP" || container.UnmappedButtonName == "DOWN")
                    {
                        foreach (var vector in _buttonContainers["updown_violation"].PressedVectors.Values)
                        {
                            container.IllegalInputDrawRects.Add(new Rectangle(currX + 8 - _rectOffset - 1, currY - 15 - _activeLineLeftMargin - (int)vector.RectStartPoint - (int)vector.RectLength, RECT_HEIGHT, (int)vector.RectLength));
                        }
                    }
                    else if (container.UnmappedButtonName == "LEFT" || container.UnmappedButtonName == "RIGHT")
                    {
                        foreach (var vector in _buttonContainers["leftright_violation"].PressedVectors.Values)
                        {
                            container.IllegalInputDrawRects.Add(new Rectangle(currX + 8 - _rectOffset - 1, currY - 15 - _activeLineLeftMargin - (int)vector.RectStartPoint - (int)vector.RectLength, RECT_HEIGHT, (int)vector.RectLength));
                        }
                    }
                }
            }
        }

        private void BuildFullControllerVisibleContainers(GameState gameState)
        {
            _visibleContainers.Clear();
            foreach (var kvp in gameState.ButtonStates)
            {
                if (kvp.Value.IsViolationStateHistory)
                {
                    continue;
                }
                var container = _buttonContainers[kvp.Key];
                if (container == null)
                {
                    continue;
                }
                _visibleContainers.Add(container);
            }
        }

        private void BuildCompactModeVisibleContainers(GameState gameState)
        {
            var transitionAmount = 0;
            var originalVisibleButtonCount = 0;
            var activeButtonCount = 0;
            var bumpCount = 0;
            _visibleCompactButtons.Clear();

            for (var i = 0; i < _maxContainers; i++)
            {
                var container = _visibleContainers[i];

                if (container.IsEmptyContainer)
                {
                    continue;
                }
                originalVisibleButtonCount++;

                var stateHistory = gameState.ButtonStates[container.ButtonName];
                var isActive = container.IsContainerActive(stateHistory, 0.0f);

                if (isActive)
                {
                    container.IncrementRepositioningPixels(transitionAmount);
                    _visibleContainers[i - bumpCount] = container;
                    activeButtonCount++;
                }
                else
                {
                    bumpCount++;
                    transitionAmount += _containerWidth;
                }
            }

            if (bumpCount > 0)
            {
                var remaining = originalVisibleButtonCount - bumpCount;
                for (var i = remaining; i < remaining + bumpCount; i++)
                {
                    var container = _emptyContainers[i];
                    _visibleContainers[i] = container;
                    container.State = ShapeContainerState.FadingIn;
                    container.FadeInAmount = 0.0f;
                }
            }

            foreach (var kvp in gameState.ButtonStates)
            {
                if (kvp.Value.IsViolationStateHistory)
                {
                    continue;
                }
                var container = _buttonContainers[kvp.Key];
                if (_visibleContainers.Contains(container))
                {
                    continue;
                }

                var stateHistory = kvp.Value;
                var shouldShow = container.IsContainerActive(stateHistory, 0.0f);

                if (shouldShow)
                {
                    if (activeButtonCount < _maxContainers)
                    {
                        container.State = ShapeContainerState.Active;
                        container.RepositionRemainingPixels = 0.0f;
                        _visibleContainers[activeButtonCount] = container;
                        activeButtonCount++;
                    }
                    else
                    {
                        _visibleCompactButtons.Add(container);
                    }
                }
            }
        }

        private void BuildContainerPressedVectors(ShapeContainer container, ButtonStateHistory stateHistory, int lineLength, GameState gameState, float pixelAdvance)
        {
            var minAge = gameState.MinAge;

            container.IllegalInputDrawRects.Clear();
            container.DrawRects.Clear();

            var changes = stateHistory.GetCurrentStateHistory();
            if (changes.Length < 1)
            {
                container.PressedVectors.Clear();
                return;
            }

            for (var i = changes.Length - 1; i >= 0; i--)
            {
                if (!changes[i].IsPressed)
                {
                    continue;
                }

                var vectorKey = changes[i].StartTime.Ticks;
                var isActivelyPressed = changes[i].EndTime == DateTime.MinValue;

                if (!isActivelyPressed && changes[i].EndTime <= minAge)
                {
                    if (container.PressedVectors.ContainsKey(vectorKey))
                    {
                        container.PressedVectors.Remove(vectorKey);
                    }
                    continue;
                }

                if (!container.PressedVectors.ContainsKey(vectorKey))
                {
                    container.PressedVectors[vectorKey] = new PressedVector
                    {
                        StartPoint = 0,
                        Length = pixelAdvance
                    };
                    continue;
                }

                var pressedVector = container.PressedVectors[vectorKey];

                if (isActivelyPressed)
                {
                    pressedVector.Length += pixelAdvance;
                }
                else
                {
                    pressedVector.StartPoint += pixelAdvance;
                }

                pressedVector.RectStartPoint = (int)Math.Round(pressedVector.StartPoint);
                pressedVector.RectLength = (int)Math.Round(pressedVector.Length);

                var overflow = pressedVector.RectStartPoint + pressedVector.RectLength - lineLength;
                if (overflow > 0)
                {
                    pressedVector.RectLength -= overflow;
                }
            }
        }
    }
}
