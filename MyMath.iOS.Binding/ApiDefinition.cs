using System;
using Foundation;

namespace MyMath.iOS.Binding
{
    [BaseType(typeof(NSObject))]
    interface IMyMath
    {
        [Export("add:b:")]
        nint Add(nint a, nint b);

        [Export("multiplyAsync:b:completion:")]
        void MultiplyAsync(nint a, nint b, Action<nint> completion);
    }
}