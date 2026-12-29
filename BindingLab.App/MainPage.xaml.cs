namespace BindingLab.App;

public partial class MainPage : ContentPage
{
#if ANDROID
    private Facebook.Shimmer.ShimmerFrameLayout? _shimmerView;
    private Android.Views.ViewGroup? _shimmerContainer;
#endif

    public MainPage()
    {
        InitializeComponent();
    }

    // --- Nivel 1: Librería nativa propia (MyMath) ---
    private void OnTestBindingClicked(object? sender, EventArgs e)
    {
#if ANDROID
        var math = new Com.Jfsalas06.Mylibrarymath.MyMath();
        var sum = math.Add(4, 6);
        math.MultiplyAsync(4, 6, new MathCallbackImpl(res =>
            Console.WriteLine($"[Android] Suma: {sum}, Mult: {res}")));
#endif
        // Aquí irá el bloque #elif IOS cuando agregues el binding en Swift.
    }

    // --- Nivel 2: Librería externa (Facebook Shimmer) ---
    private void OnShimmerHostHandlerChanged(object? sender, EventArgs e)
    {
#if ANDROID
        if (_shimmerContainer is not null)
        {
            _shimmerContainer.LayoutChange -= OnContainerLayoutChange;
            _shimmerContainer = null;
        }

        _shimmerView?.StopShimmer();
        _shimmerView = null;

        if (ShimmerHost.Handler?.PlatformView is not Android.Views.ViewGroup container || container.Context is null)
            return;

        container.RemoveAllViews();

        var shimmer = new Facebook.Shimmer.ShimmerFrameLayout(container.Context)
        {
            LayoutParameters = new Android.Views.ViewGroup.LayoutParams(
                Android.Views.ViewGroup.LayoutParams.MatchParent,
                Android.Views.ViewGroup.LayoutParams.MatchParent)
        };

        var builder = new Facebook.Shimmer.Shimmer.AlphaHighlightBuilder();
        builder.SetDuration(1200);
        builder.SetBaseAlpha(0.35f);
        builder.SetHighlightAlpha(1.0f);
        shimmer.SetShimmer(builder.Build());

        var placeholder = new Android.Views.View(container.Context)
        {
            LayoutParameters = new Android.Views.ViewGroup.LayoutParams(
                Android.Views.ViewGroup.LayoutParams.MatchParent,
                Android.Views.ViewGroup.LayoutParams.MatchParent)
        };
        placeholder.SetBackgroundColor(Android.Graphics.Color.ParseColor("#9E9E9E"));

        shimmer.AddView(placeholder);
        container.AddView(shimmer);

        _shimmerView = shimmer;
        _shimmerContainer = container;
        container.LayoutChange += OnContainerLayoutChange;

        LayoutShimmer(container.Width, container.Height);
        shimmer.StartShimmer();
#endif
    }

    private void OnToggleShimmerClicked(object? sender, EventArgs e)
    {
#if ANDROID
        if (_shimmerView is null)
            return;

        if (_shimmerView.IsShimmerStarted)
            _shimmerView.StopShimmer();
        else
            _shimmerView.StartShimmer();
#endif
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
#if ANDROID
        _shimmerView?.StopShimmer();
#endif
    }

#if ANDROID
    private void LayoutShimmer(int width, int height)
    {
        if (_shimmerView is null || width <= 0 || height <= 0)
            return;

        var wSpec = Android.Views.View.MeasureSpec.MakeMeasureSpec(width, Android.Views.MeasureSpecMode.Exactly);
        var hSpec = Android.Views.View.MeasureSpec.MakeMeasureSpec(height, Android.Views.MeasureSpecMode.Exactly);
        _shimmerView.Measure(wSpec, hSpec);
        _shimmerView.Layout(0, 0, width, height);
    }

    private void OnContainerLayoutChange(object? sender, Android.Views.View.LayoutChangeEventArgs e)
        => LayoutShimmer(e.Right - e.Left, e.Bottom - e.Top);

    // En Android, toda implementación de interfaz nativa debe heredar de Java.Lang.Object
    private sealed class MathCallbackImpl(Action<int> onResult)
        : Java.Lang.Object, Com.Jfsalas06.Mylibrarymath.IMathCallback
    {
        public void OnResult(int result) => onResult(result);
    }
#endif
}