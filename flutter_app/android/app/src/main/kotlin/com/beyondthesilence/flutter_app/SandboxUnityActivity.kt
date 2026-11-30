package com.beyondthesilence.flutter_app

import android.app.Activity
import android.content.Intent
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.util.Log
import com.unity3d.player.UnityPlayerActivity

class SandboxUnityActivity : UnityPlayerActivity() {
    private val handler = Handler(Looper.getMainLooper())
    private val readyDeadline = Runnable {
        Log.e("SandboxBridge", "Unity Sandbox did not signal readiness")
        finish()
    }
    private var ready = false
    private var returning = false

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        handler.postDelayed(readyDeadline, 45_000)
    }

    // Unity calls this after the Sandbox scene starts. The payload waits in the
    // Activity intent until this handshake, including across the process boundary.
    fun sandboxReady(): String {
        val payload = checkNotNull(intent.getStringExtra(START_PAYLOAD))
        runOnUiThread {
            ready = true
            handler.removeCallbacks(readyDeadline)
            Log.i("SandboxBridge", "Unity Sandbox ready")
        }
        return payload
    }

    fun returnToMenu() {
        runOnUiThread {
            if (returning) return@runOnUiThread
            if (!ready) {
                finish()
                return@runOnUiThread
            }
            returning = true
            Log.i("SandboxBridge", "Unity requested return_to_menu")
            mUnityPlayer.unload()
        }
    }

    @Suppress("DEPRECATION", "OVERRIDE_DEPRECATION")
    override fun onBackPressed() = returnToMenu()

    override fun onUnityPlayerUnloaded() {
        // Finish this activity and deliver its result to Flutter.
        runOnUiThread {
            if (returning) {
                setResult(Activity.RESULT_OK, Intent().putExtra(SANDBOX_EVENT, "return_to_menu"))
            }
            finish()
        }
    }

    override fun onDestroy() {
        handler.removeCallbacks(readyDeadline)
        super.onDestroy()
    }

    companion object {
        const val START_PAYLOAD = "com.beyondthesilence.SANDBOX_START"
        const val SANDBOX_EVENT = "com.beyondthesilence.SANDBOX_EVENT"
    }
}
