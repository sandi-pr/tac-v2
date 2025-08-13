using System;

using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using MoltenCore.Mobile.UI;
using MoltenCore.Mobile.Session;

namespace MoltenCore.Mobile.Droid
{
    public class CoreMainActivity : Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            ScreenshotManager.Activity = this;
        }

        public override bool DispatchTouchEvent(MotionEvent ev)
        {
            if (ev.Action == MotionEventActions.Up)
            {
                BasePage.CurrentPage?.OnTouch();
            }
            return base.DispatchTouchEvent(ev);
        }
    }
}