using Microsoft.Maui.Controls;

namespace MauiApp1.Pages.Controls
{
    public class AnimatedBarView : BoxView
    {
        const string AnimationName = "BarHeightAnimation";

        public static readonly BindableProperty TargetHeightProperty = BindableProperty.Create(
            nameof(TargetHeight),
            typeof(double),
            typeof(AnimatedBarView),
            0d,
            propertyChanged: OnTargetHeightChanged);

        public double TargetHeight
        {
            get => (double)GetValue(TargetHeightProperty);
            set => SetValue(TargetHeightProperty, value);
        }

        static void OnTargetHeightChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is not AnimatedBarView bar)
            {
                return;
            }

            var target = (double)newValue;
            var start = bar.HeightRequest < 0 ? 0 : bar.HeightRequest;

            bar.AbortAnimation(AnimationName);

            var animation = new Animation(v => bar.HeightRequest = v, start, target, Easing.CubicOut);
            animation.Commit(bar, AnimationName, 16, 250);
        }
    }
}
