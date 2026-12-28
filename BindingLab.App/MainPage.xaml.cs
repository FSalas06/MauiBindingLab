namespace BindingLab.App;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		#if ANDROID
		var math = new Com.Jfsalas06.Mylibrarymath.MyMath();
		var sum = math.Add(4, 6);
		math.MultiplyAsync(4, 6, new MathCallbackImpl(res =>
			Console.WriteLine($"[Android] Suma: {sum}, Mult: {res}")));
		#elif IOS
		var math = new MyMath.iOS.Binding.MyMath();
		var sum = math.Add(4, 6);
		math.MultiplyAsync(4, 6, res =>
			Console.WriteLine($"[iOS] Suma: {sum}, Mult: {res}"));
		#endif
	}

	#if ANDROID
// En Android, toda implementación de interfaz nativa DEBE heredar de Java.Lang.Object
#if ANDROID
private class MathCallbackImpl(Action<int> onResult)
    : Java.Lang.Object, Com.Jfsalas06.Mylibrarymath.IMathCallback
{
    public void OnResult(int result) => onResult(result);
}
#endif
#endif
}
