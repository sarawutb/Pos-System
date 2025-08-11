using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.Maui.Handlers;

namespace App_Pos_System;

public static class BlazorWebViewCustomizations
{
    public static void DisableZoom()
    {
        BlazorWebViewHandler.BlazorWebViewMapper.AppendToMapping("DisableZoom", (handler, view) =>
        {
#if WINDOWS
            handler.PlatformView.CoreWebView2Initialized += (s, e) =>
            {
                handler.PlatformView.CoreWebView2.Settings.IsZoomControlEnabled = false;
            };
#endif
        });
    }
}
