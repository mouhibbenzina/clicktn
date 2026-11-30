using Android.App;
using Firebase;
using Firebase.Auth;
using Java.Util.Concurrent;
using Microsoft.Maui.ApplicationModel;

namespace ShopMobileMaui.Services;

/// <summary>
/// Real Firebase phone/SMS verification using Google Play Services.
/// Requires the Phone provider enabled and google-services.json present.
/// </summary>
public static class PhoneAuth
{
    private static string? _verificationId;
    private static TaskCompletionSource<PhoneResult>? _pending;
    private static PhoneAuthProvider.ForceResendingToken? _resendToken;

    public sealed record PhoneResult(bool Success, string? Phone, string? Error);

    public static bool IsAvailable
    {
        get
        {
            try
            {
                var context = Android.App.Application.Context;
                var res = context.Resources;
                return res is not null && res.GetIdentifier("google_app_id", "string", context.PackageName) != 0;
            }
            catch { return false; }
        }
    }

    public static async Task<PhoneResult> SendCodeAsync(string phone)
    {
        if (!IsAvailable) return new PhoneResult(false, null, "Firebase non configuré");
        var activity = Platform.CurrentActivity;
        if (activity is null) return new PhoneResult(false, null, "Activité indisponible");
        if (string.IsNullOrWhiteSpace(phone)) return new PhoneResult(false, null, "Numéro requis");

        try
        {
            _pending = new TaskCompletionSource<PhoneResult>(TaskCreationOptions.RunContinuationsAsynchronously);
            var callbacks = new Callbacks();
            var options = PhoneAuthOptions.NewBuilder(FirebaseAuth.Instance)
                .SetPhoneNumber(phone.Trim())
                .SetTimeout(new Java.Lang.Long(60L), TimeUnit.Seconds)
                .SetActivity(activity)
                .SetCallbacks(callbacks)
                .Build();
            PhoneAuthProvider.VerifyPhoneNumber(options);
            return await _pending.Task.ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _pending = null;
            return new PhoneResult(false, null, ex.Message);
        }
    }

    public static async Task<PhoneResult> VerifyAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(_verificationId)) return new PhoneResult(false, null, "Envoyez d'abord le code");
        if (string.IsNullOrWhiteSpace(code)) return new PhoneResult(false, null, "Code requis");

        try
        {
            var credential = PhoneAuthProvider.GetCredential(_verificationId, code.Trim());
            var result = await FirebaseAuth.Instance.SignInWithCredentialAsync(credential).ConfigureAwait(false);
            var phone = result.User?.PhoneNumber;
            if (string.IsNullOrWhiteSpace(phone))
                return new PhoneResult(false, null, "Numéro introuvable");
            return new PhoneResult(true, phone, null);
        }
        catch (Exception ex)
        {
            return new PhoneResult(false, null, ex.Message);
        }
    }

    private sealed class Callbacks : PhoneAuthProvider.OnVerificationStateChangedCallbacks
    {
        public override void OnVerificationCompleted(PhoneAuthCredential credential)
        {
            _ = FirebaseAuth.Instance.SignInWithCredentialAsync(credential).ContinueWith(task =>
            {
                if (!task.IsCompletedSuccessfully)
                {
                    _pending?.TrySetResult(new PhoneResult(false, null, task.Exception?.Message));
                    return;
                }
                var phone = task.Result.User?.PhoneNumber;
                _pending?.TrySetResult(new PhoneResult(true, phone, null));
            });
        }

        public override void OnVerificationFailed(FirebaseException e)
        {
            _pending?.TrySetResult(new PhoneResult(false, null, e.Message));
        }

        public override void OnCodeSent(string verificationId, PhoneAuthProvider.ForceResendingToken token)
        {
            _verificationId = verificationId;
            _resendToken = token;
            _pending?.TrySetResult(new PhoneResult(true, null, "code_sent"));
        }

        public override void OnCodeAutoRetrievalTimeOut(string verificationId)
        {
            _verificationId = verificationId;
        }
    }
}
