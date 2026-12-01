using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using static BossChecklistMod.Common.UI.Common;

namespace BossChecklistMod.Common.UI;

public class UIMessageBox : UIPanel
{
    const float SmallestScale = 0.8f;
    const float BarWidth = 4;
    const float BarGap = 4;

    static readonly Color BarTrack = new(20, 28, 60, 110);
    static readonly Color BarThumb = new(200, 210, 240, 230);

    string text;
    float height;
    RichLayout? layout;
    float layoutWidth = -1;
    float layoutHeight = -1;
    float scale = 1;
    bool scrolls;
    float view;
    float? dragFrom;
    float dragView;

    public UIMessageBox(string text)
    {
        this.text = text ?? "";
        OverflowHidden = true;
    }

    float ViewPosition
    {
        get => view;
        set
        {
            float max = Math.Max(0, height - GetInnerDimensions().Height);
            view = Math.Max(0, Math.Min(max, value));
        }
    }

    RichLayout? CurrentLayout()
    {
        CalculatedStyle space = GetInnerDimensions();
        if (space.Width <= 0)
            return null;
        if (layout != null && layoutWidth == space.Width && layoutHeight == space.Height)
            return layout;

        scale = View.K;
        RichLayout built = Rich.Layout(text, space.Width, scale);
        while (built.height > space.Height && scale > SmallestScale * View.K)
        {
            scale = Math.Max(SmallestScale * View.K, scale * 0.95f);
            built = Rich.Layout(text, space.Width, scale);
        }

        scrolls = built.height > space.Height;
        if (scrolls)
            built = Rich.Layout(text, space.Width - P(BarWidth + BarGap), scale);

        layout = built;
        layoutWidth = space.Width;
        layoutHeight = space.Height;
        height = built.height;
        ViewPosition = view;
        return layout;
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (!Main.mouseLeft)
        {
            dragFrom = null;
            return;
        }
        if (dragFrom == null)
        {
            if (!Gesture.pressed || !ContainsPoint(new Vector2(Gesture.startX, Gesture.startY)))
                return;
            dragFrom = Main.mouseY;
            dragView = ViewPosition;
            return;
        }
        if (Gesture.moved)
            ViewPosition = dragView - (Main.mouseY - dragFrom.Value);
    }

    protected override void DrawChildren(SpriteBatch spriteBatch)
    {
        base.DrawChildren(spriteBatch);
        RichLayout? current = CurrentLayout();
        if (current == null)
            return;

        CalculatedStyle space = GetInnerDimensions();
        float top = space.Y - ViewPosition;
        int first = Math.Max(0, (int)Math.Floor((space.Y - top) / current.lineH) - 1);
        int count = (int)Math.Ceiling(space.Height / current.lineH) + 2;
        Rich.Draw(current, space.X, top + first * current.lineH, scale, true, first, count, space.Y, space.Y + space.Height);

        if (scrolls)
            DrawBar(space);
    }

    void DrawBar(CalculatedStyle space)
    {
        float bar = P(BarWidth);
        float x = space.X + space.Width - bar;
        D.Fill(x, space.Y, bar, space.Height, BarTrack);

        float shown = space.Height / height;
        float thumb = Math.Max(P(12), space.Height * shown);
        float range = Math.Max(1, height - space.Height);
        float y = space.Y + (space.Height - thumb) * (ViewPosition / range);
        D.Fill(x, y, bar, thumb, BarThumb);
    }
}
