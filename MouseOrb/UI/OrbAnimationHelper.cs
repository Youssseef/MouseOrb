using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using Point = System.Windows.Point;

namespace MouseOrb.UI
{
    public static class OrbAnimationHelper
    {
        public static bool IsReducedMotion => !SystemParameters.ClientAreaAnimation;

        public static void PlayBloomOpen(ScaleTransform centerScale, ScaleTransform wheelScale, Canvas wheelCanvas)
        {
            if (IsReducedMotion)
            {
                centerScale.ScaleX = 1.0; centerScale.ScaleY = 1.0;
                wheelScale.ScaleX = 1.0; wheelScale.ScaleY = 1.0;
                wheelCanvas.BeginAnimation(UIElement.OpacityProperty,
                    new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(110)));
                return;
            }

            var easeCenter = new CubicEase { EasingMode = EasingMode.EaseOut };
            var easeWheel = new QuarticEase { EasingMode = EasingMode.EaseOut };

            centerScale.BeginAnimation(ScaleTransform.ScaleXProperty,
                new DoubleAnimation(0.4, 1.0, TimeSpan.FromMilliseconds(200)) { EasingFunction = easeCenter });
            centerScale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.4, 1.0, TimeSpan.FromMilliseconds(200)) { EasingFunction = easeCenter });

            wheelScale.BeginAnimation(ScaleTransform.ScaleXProperty,
                new DoubleAnimation(0.35, 1.0, TimeSpan.FromMilliseconds(270)) { EasingFunction = easeWheel });
            wheelScale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.35, 1.0, TimeSpan.FromMilliseconds(270)) { EasingFunction = easeWheel });

            wheelCanvas.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(0, 1.0, TimeSpan.FromMilliseconds(180)) { EasingFunction = easeCenter });
        }

        public static void PlayBloomClose(ScaleTransform centerScale, Canvas wheelCanvas, Action? onComplete = null)
        {
            if (IsReducedMotion)
            {
                wheelCanvas.Opacity = 0;
                onComplete?.Invoke();
                return;
            }

            var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
            var anim = new DoubleAnimation(wheelCanvas.Opacity, 0, TimeSpan.FromMilliseconds(100)) { EasingFunction = ease };
            if (onComplete != null) anim.Completed += (_, _) => onComplete();

            wheelCanvas.BeginAnimation(UIElement.OpacityProperty, anim);
            centerScale.BeginAnimation(ScaleTransform.ScaleXProperty,
                new DoubleAnimation(centerScale.ScaleX, 0.7, TimeSpan.FromMilliseconds(90)) { EasingFunction = ease });
            centerScale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(centerScale.ScaleY, 0.7, TimeSpan.FromMilliseconds(90)) { EasingFunction = ease });
        }

        public static void AnimateHoverScale(Border disc, bool isHovered)
        {
            if (disc.RenderTransform is not ScaleTransform st)
            {
                st = new ScaleTransform(1.0, 1.0);
                disc.RenderTransformOrigin = new Point(0.5, 0.5);
                disc.RenderTransform = st;
            }

            double targetScale = isHovered ? 1.15 : 1.0;
            if (IsReducedMotion)
            {
                st.ScaleX = targetScale;
                st.ScaleY = targetScale;
                return;
            }

            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            var anim = new DoubleAnimation(targetScale, TimeSpan.FromMilliseconds(140)) { EasingFunction = ease };

            st.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
            st.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }

        public static void AnimateSheetOpen(FrameworkElement sheet, TranslateTransform translate, bool isRtl)
        {
            sheet.Visibility = Visibility.Visible;
            if (IsReducedMotion)
            {
                translate.X = 0;
                sheet.Opacity = 1.0;
                return;
            }

            double offset = isRtl ? -45.0 : 45.0;
            var ease = new QuarticEase { EasingMode = EasingMode.EaseOut };
            translate.BeginAnimation(TranslateTransform.XProperty,
                new DoubleAnimation(offset, 0, TimeSpan.FromMilliseconds(260)) { EasingFunction = ease });
            sheet.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(0, 1.0, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });
        }

        public static void AnimateSheetClose(FrameworkElement sheet, TranslateTransform translate, bool isRtl, Action? onComplete = null)
        {
            if (IsReducedMotion)
            {
                sheet.Visibility = Visibility.Collapsed;
                onComplete?.Invoke();
                return;
            }

            double offset = isRtl ? -40.0 : 40.0;
            var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
            var animX = new DoubleAnimation(0, offset, TimeSpan.FromMilliseconds(170)) { EasingFunction = ease };
            var animFade = new DoubleAnimation(sheet.Opacity, 0, TimeSpan.FromMilliseconds(150)) { EasingFunction = ease };

            animFade.Completed += (_, _) =>
            {
                sheet.Visibility = Visibility.Collapsed;
                translate.X = 0;
                sheet.Opacity = 1.0;
                onComplete?.Invoke();
            };

            translate.BeginAnimation(TranslateTransform.XProperty, animX);
            sheet.BeginAnimation(UIElement.OpacityProperty, animFade);
        }

        public static void AnimateReturnToOrigin(FrameworkElement element, double targetLeft, double targetTop, Action? onComplete = null)
        {
            double curLeft = Canvas.GetLeft(element);
            double curTop = Canvas.GetTop(element);
            if (IsReducedMotion || (Math.Abs(curLeft - targetLeft) < 1 && Math.Abs(curTop - targetTop) < 1))
            {
                Canvas.SetLeft(element, targetLeft);
                Canvas.SetTop(element, targetTop);
                onComplete?.Invoke();
                return;
            }

            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            var animX = new DoubleAnimation(curLeft, targetLeft, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease };
            var animY = new DoubleAnimation(curTop, targetTop, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease };
            if (onComplete != null) animX.Completed += (_, _) => onComplete();

            element.BeginAnimation(Canvas.LeftProperty, animX);
            element.BeginAnimation(Canvas.TopProperty, animY);
        }

        public static void AnimateSprout(FrameworkElement disc, FrameworkElement label, double fromX, double fromY, double toX, double toY)
        {
            Canvas.SetLeft(disc, toX);
            Canvas.SetTop(disc, toY);
            Canvas.SetLeft(label, toX - (label.Width / 2.0) + (disc.Width / 2.0));
            Canvas.SetTop(label, toY + disc.Height + 3);

            if (IsReducedMotion) return;

            var st = new ScaleTransform(0.2, 0.2);
            var tt = new TranslateTransform(fromX - toX, fromY - toY);
            var tg = new TransformGroup();
            tg.Children.Add(st);
            tg.Children.Add(tt);
            disc.RenderTransformOrigin = new Point(0.5, 0.5);
            disc.RenderTransform = tg;

            var ease = new QuarticEase { EasingMode = EasingMode.EaseOut };
            var dur = TimeSpan.FromMilliseconds(220);

            st.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.2, 1.0, dur) { EasingFunction = ease });
            st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.2, 1.0, dur) { EasingFunction = ease });
            tt.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(fromX - toX, 0, dur) { EasingFunction = ease });
            tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(fromY - toY, 0, dur) { EasingFunction = ease });

            disc.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1.0, TimeSpan.FromMilliseconds(150)));
            label.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1.0, TimeSpan.FromMilliseconds(200)));
        }

        public static void AnimateModalBackdrop(Border backdrop, FrameworkElement contentGrid, bool active)
        {
            if (IsReducedMotion)
            {
                backdrop.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
                backdrop.Opacity = active ? 1.0 : 0.0;
                contentGrid.Effect = active ? new BlurEffect { Radius = 16, RenderingBias = RenderingBias.Performance } : null;
                return;
            }

            if (active)
            {
                backdrop.Visibility = Visibility.Visible;
                var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
                backdrop.BeginAnimation(UIElement.OpacityProperty,
                    new DoubleAnimation(0, 1.0, TimeSpan.FromMilliseconds(190)) { EasingFunction = ease });
                contentGrid.Effect = new BlurEffect { Radius = 16, RenderingBias = RenderingBias.Performance };
            }
            else
            {
                var fadeOut = new DoubleAnimation(backdrop.Opacity, 0, TimeSpan.FromMilliseconds(150))
                { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn } };
                fadeOut.Completed += (_, _) =>
                {
                    backdrop.Visibility = Visibility.Collapsed;
                    contentGrid.Effect = null;
                };
                backdrop.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            }
        }
    }
}
