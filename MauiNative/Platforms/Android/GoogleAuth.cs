using System.Text;
using System.Text.Json;
using Android.App;
using Android.Content;
using Android.Gms.Auth.Api.Identity;
using Microsoft.Maui.ApplicationModel;
using GmsTask = Android.Gms.Tasks.Task;

namespace ShopMobileMaui.Services;

/// <summary>
/// Real Google sign-in through Google Play Services (Google Identity Services).
/// It activates automatically when a valid Firebase google-services.json is
/// present. Without it, SignInAsync returns null and the caller reports a
/// configuration error (there is no simulated sign-in path).
/// </summary>
public static class GoogleAuth
{
    private const int RequestSignIn = 9001;
    private static TaskCompletionSource<GoogleAccount?>? _pending;

    public sealed record GoogleAccount(string Email, string Name);

    public static bool IsConfigured
    {
        get
        {
            try
            {
                var context = Android.App.Application.Context;
                var res = context.Resources;
                if (res is null) return false;
                var appId = res.GetIdentifier("google_app_id", "string", context.PackageName);
                var webId = res.GetIdentifier("default_web_client_id", "string", context.PackageName);
                if (appId == 0 || webId == 0) return false;
                var server = res.GetString(webId);
                return !string.IsNullOrWhiteSpace(server) &&
                       !server.Contains("placeholder", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }

    public static async Task<GoogleAccount?> SignInAsync()
    {
        if (!IsConfigured) return null;
        var activity = Platform.CurrentActivity;
        if (activity is null) return null;

        try
        {
            var res = Android.App.Application.Context.Resources!;
            var webId = res.GetIdentifier("default_web_client_id", "string", Android.App.Application.Context.PackageName);
            var serverClientId = res.GetString(webId);

            var idOptions = new BeginSignInRequest.GoogleIdTokenRequestOptions.Builder()
                .SetSupported(true)
                .SetServerClientId(serverClientId)
                .SetFilterByAuthorizedAccounts(false)
                .Build();
            var request = new BeginSignInRequest.Builder()
                .SetGoogleIdTokenRequestOptions(idOptions)
                .SetAutoSelectEnabled(false)
                .Build();

            var gmsTask = Identity.GetSignInClient(activity).BeginSignIn(request);
            var result = await AwaitGms<BeginSignInResult>(gmsTask);
            if (result?.PendingIntent is null) return null;

            _pending = new TaskCompletionSource<GoogleAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
            activity.StartIntentSenderForResult(result.PendingIntent.IntentSender, RequestSignIn, null, 0, 0, 0);
            return await _pending.Task.ConfigureAwait(false);
        }
        catch
        {
            _pending = null;
            return null;
        }
    }

    public static void HandleResult(int requestCode, Result resultCode, Intent? data)
    {
        if (requestCode != RequestSignIn || _pending is null) return;
        var pending = _pending;
        _pending = null;

        if (resultCode != Result.Ok || data is null)
        {
            pending.TrySetResult(null);
            return;
        }

        try
        {
            var activity = Platform.CurrentActivity!;
            var credential = Identity.GetSignInClient(activity).GetSignInCredentialFromIntent(data);
            var email = EmailFromIdToken(credential.GoogleIdToken) ?? credential.Id;
            var name = string.IsNullOrWhiteSpace(credential.DisplayName) ? "Utilisateur Google" : credential.DisplayName!;
            pending.TrySetResult(string.IsNullOrWhiteSpace(email) ? null : new GoogleAccount(email!, name));
        }
        catch
        {
            pending.TrySetResult(null);
        }
    }

    public static void SignOut()
    {
        try
        {
            var activity = Platform.CurrentActivity;
            if (activity is null || !IsConfigured) return;
            Identity.GetSignInClient(activity).SignOut();
        }
        catch
        {
            // Best effort.
        }
    }

    private static async System.Threading.Tasks.Task<T?> AwaitGms<T>(GmsTask task) where T : Java.Lang.Object
    {
        var guard = 0;
        while (!task.IsComplete && guard++ < 200)
            await Task.Delay(25).ConfigureAwait(false);
        if (!task.IsSuccessful) return null;
        return task.GetResult(Java.Lang.Class.FromType(typeof(T))) as T;
    }

    private static string? EmailFromIdToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        try
        {
            var parts = token.Split('.');
            if (parts.Length < 2) return null;
            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("email", out var email) ? email.GetString() : null;
        }
        catch
        {
            return null;
        }
    }
}
