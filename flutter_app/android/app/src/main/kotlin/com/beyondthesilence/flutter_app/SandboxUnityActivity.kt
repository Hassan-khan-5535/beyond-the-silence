package com.beyondthesilence.flutter_app

import android.app.Activity
import android.content.Intent
import android.media.AudioAttributes
import android.media.AudioFocusRequest
import android.media.AudioManager
import android.os.Build
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.os.ResultReceiver
import android.util.Log
import android.view.KeyEvent
import com.unity3d.player.UnityPlayer
import com.unity3d.player.UnityPlayerActivity
import org.json.JSONException
import org.json.JSONObject

class SandboxUnityActivity : UnityPlayerActivity() {
    private val handler = Handler(Looper.getMainLooper())
    private var host: ResultReceiver? = null
    private var ready = false
    private var returning = false
    private var focused = false
    private var resumed = false
    private var focusRequest: AudioFocusRequest? = null
    private val deadline = Runnable {
        Log.e("SandboxBridge", "Unity bridge startup or return timed out")
        finish()
    }
    private val focusListener = AudioManager.OnAudioFocusChangeListener { change ->
        runOnUiThread {
            focused = resumed && change == AudioManager.AUDIOFOCUS_GAIN
            updateUnityAudio()
        }
    }
    private val commands = object : ResultReceiver(handler) {
        override fun onReceiveResult(resultCode: Int, data: Bundle?) {
            if (resultCode == BridgeTransport.CLOSE) {
                finish()
                return
            }
            if (resultCode != BridgeTransport.MESSAGE || !ready || returning || isFinishing) return
            val wire = data?.getString(BridgeTransport.WIRE) ?: return
            if (wire.length <= BridgeTransport.MAX_CHARACTERS) sendToUnity("Receive", wire)
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        host = BridgeTransport.receiver(intent.extras, BridgeTransport.HOST)
        super.onCreate(savedInstanceState)
        startDeadline(45_000)
    }

    fun onUnityMessage(wire: String) {
        runOnUiThread {
            if (isFinishing || returning || wire.length > BridgeTransport.MAX_CHARACTERS) return@runOnUiThread
            val type = try { JSONObject(wire).getString("type") } catch (_: JSONException) {
                Log.w("SandboxBridge", "Rejected malformed Unity callback")
                return@runOnUiThread
            }
            if (type == "ready") {
                if (ready) return@runOnUiThread
                ready = true
                handler.removeCallbacks(deadline)
                forward(wire, commands)
                updateUnityAudio()
            } else if (ready) {
                if (type == "returnToMenu") beginReturn(wire)
                else forward(wire)
            }
        }
    }

    private fun forward(wire: String, endpoint: ResultReceiver? = null) {
        host?.send(BridgeTransport.MESSAGE, Bundle().apply {
            putString(BridgeTransport.WIRE, wire)
            if (endpoint != null) putParcelable(BridgeTransport.COMMANDS, BridgeTransport.proxy(endpoint))
        })
    }

    private fun startDeadline(milliseconds: Long) {
        handler.removeCallbacks(deadline)
        handler.postDelayed(deadline, milliseconds)
    }

    private fun beginReturn(wire: String) {
        if (returning || isFinishing) return
        returning = true
        forward(wire)
        startDeadline(8_000)
        mUnityPlayer.unload()
    }

    override fun dispatchKeyEvent(event: KeyEvent): Boolean {
        if (event.keyCode == KeyEvent.KEYCODE_BACK) {
            if (event.action == KeyEvent.ACTION_UP && !event.isCanceled) onBackPressed()
            // Unity's view can consume Back before Activity.onBackPressed.
            return true
        }
        return super.dispatchKeyEvent(event)
    }

    @Suppress("DEPRECATION", "OVERRIDE_DEPRECATION")
    override fun onBackPressed() {
        if (returning || isFinishing) return
        if (!ready) {
            finish()
            return
        }
        Log.i("SandboxBridge", "Android Back requested returnToMenu")
        beginReturn(JSONObject().apply {
            put("version", 1)
            put("requestId", "android_back")
            put("type", "returnToMenu")
            put("payload", JSONObject().put("reason", "back"))
        }.toString())
    }

    override fun onUnityPlayerUnloaded() {
        runOnUiThread {
            if (returning && !isFinishing) {
                setResult(Activity.RESULT_OK, Intent().putExtra(BridgeTransport.EVENT, "returnToMenu"))
            }
            finish()
        }
    }

    @Suppress("DEPRECATION")
    override fun onResume() {
        super.onResume()
        resumed = true
        val audio = getSystemService(AudioManager::class.java)
        val granted = if (Build.VERSION.SDK_INT >= 26) {
            val request = AudioFocusRequest.Builder(AudioManager.AUDIOFOCUS_GAIN)
                .setAudioAttributes(AudioAttributes.Builder().setUsage(AudioAttributes.USAGE_GAME).build())
                .setOnAudioFocusChangeListener(focusListener, handler)
                .build()
            focusRequest = request
            audio.requestAudioFocus(request)
        } else {
            audio.requestAudioFocus(focusListener, AudioManager.STREAM_MUSIC, AudioManager.AUDIOFOCUS_GAIN)
        }
        focused = granted == AudioManager.AUDIOFOCUS_REQUEST_GRANTED
        updateUnityAudio()
        Log.i("SandboxBridge", "Unity Activity resumed, audio focus=$focused")
    }

    @Suppress("DEPRECATION")
    override fun onPause() {
        resumed = false
        focused = false
        updateUnityAudio()
        val audio = getSystemService(AudioManager::class.java)
        if (Build.VERSION.SDK_INT >= 26) {
            focusRequest?.let { audio.abandonAudioFocusRequest(it) }
            focusRequest = null
        } else {
            audio.abandonAudioFocus(focusListener)
        }
        Log.i("SandboxBridge", "Unity Activity paused")
        super.onPause()
    }

    private fun updateUnityAudio() {
        if (ready && !returning && !isFinishing) sendToUnity("SetAudioFocus", if (focused) "on" else "off")
    }

    private fun sendToUnity(method: String, value: String) =
        UnityPlayer.UnitySendMessage("UnityFlutterBridge", method, value)

    override fun onDestroy() {
        handler.removeCallbacks(deadline)
        host = null
        super.onDestroy()
    }
}
