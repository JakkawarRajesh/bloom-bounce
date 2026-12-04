package com.bloombounce.auth;

import android.app.Activity;
import android.os.CancellationSignal;
import androidx.annotation.Keep;
import androidx.credentials.*;
import androidx.credentials.exceptions.*;
import com.google.android.libraries.identity.googleid.GetSignInWithGoogleOption;
import com.google.android.libraries.identity.googleid.GoogleIdTokenCredential;
import com.unity3d.player.UnityPlayer;
import org.json.JSONObject;

/** Button-triggered Google authorization; never logs or writes tokens to disk. */
@Keep public final class BloomGoogleSignIn {
    private static volatile CancellationSignal active;

    public static void signIn(Activity activity, String clientId, String receiver, String requestId, String nonce) {
        if (activity == null) { reply(receiver, requestId, null, "unavailable"); return; }
        activity.runOnUiThread(() -> {
            cancel();
            CancellationSignal signal = new CancellationSignal(); active = signal;
            try {
                GetSignInWithGoogleOption option = new GetSignInWithGoogleOption.Builder(clientId).setNonce(nonce).build();
                GetCredentialRequest request = new GetCredentialRequest.Builder().addCredentialOption(option).build();
                CredentialManager.create(activity).getCredentialAsync(activity, request, signal, activity::runOnUiThread,
                    new CredentialManagerCallback<GetCredentialResponse, GetCredentialException>() {
                        public void onResult(GetCredentialResponse result) {
                            if (signal != active || signal.isCanceled()) return;
                            active = null;
                            try {
                                Credential value = result.getCredential();
                                if (!(value instanceof CustomCredential) || !GoogleIdTokenCredential.TYPE_GOOGLE_ID_TOKEN_CREDENTIAL.equals(value.getType()))
                                    throw new IllegalArgumentException();
                                reply(receiver, requestId, GoogleIdTokenCredential.createFrom(value.getData()).getIdToken(), null);
                            } catch (Exception ignored) { reply(receiver, requestId, null, "invalid"); }
                        }
                        public void onError(GetCredentialException error) {
                            if (signal != active || signal.isCanceled()) return;
                            active = null;
                            reply(receiver, requestId, null, error instanceof GetCredentialCancellationException ? "cancelled" : "unavailable");
                        }
                    });
            } catch (Exception ignored) { if (active == signal) active = null; reply(receiver, requestId, null, "unavailable"); }
        });
    }
    public static void cancel() { CancellationSignal signal = active; active = null; if (signal != null) signal.cancel(); }
    public static void signOut(Activity activity) {
        cancel();
        if (activity == null) return;
        activity.runOnUiThread(() -> CredentialManager.create(activity).clearCredentialStateAsync(
            new ClearCredentialStateRequest(), null, activity::runOnUiThread,
            new CredentialManagerCallback<Void, ClearCredentialException>() {
                public void onResult(Void ignored) { }
                public void onError(ClearCredentialException ignored) { }
            }));
    }
    private static void reply(String receiver, String requestId, String token, String error) {
        try {
            JSONObject data = new JSONObject(); data.put("requestId", requestId);
            if (token != null) data.put("token", token);
            if (error != null) data.put("error", error);
            UnityPlayer.UnitySendMessage(receiver, "OnGoogleResult", data.toString());
        } catch (Exception ignored) { }
    }
}
