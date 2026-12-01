package com.beyondthesilence.flutter_app

import android.app.Activity
import android.content.Intent
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.os.ResultReceiver
import android.util.Log
import io.flutter.embedding.android.FlutterActivity
import io.flutter.embedding.engine.FlutterEngine
import io.flutter.plugin.common.MethodChannel

class MainActivity : FlutterActivity() {
    private class Session {
        var commands: ResultReceiver? = null
    }

    private var channel: MethodChannel? = null
    private var active: Session? = null

    override fun configureFlutterEngine(flutterEngine: FlutterEngine) {
        super.configureFlutterEngine(flutterEngine)
        channel = MethodChannel(
            flutterEngine.dartExecutor.binaryMessenger,
            "com.beyondthesilence/sandbox",
        ).also { bridge ->
            bridge.setMethodCallHandler { call, result ->
                when (call.method) {
                    "storageDirectory" -> result.success(filesDir.resolve("bridge-data").absolutePath)
                    "launch" -> launchSandbox(result)
                    "send" -> sendToUnity(call.arguments as? String, result)
                    "close" -> {
                        closeSandbox()
                        result.success(null)
                    }
                    else -> result.notImplemented()
                }
            }
        }
    }

    private fun launchSandbox(result: MethodChannel.Result) {
        if (active != null) {
            result.error("launch_pending", "Sandbox is already opening or running.", null)
            return
        }
        val session = Session()
        val callbacks = object : ResultReceiver(Handler(Looper.getMainLooper())) {
            override fun onReceiveResult(resultCode: Int, data: Bundle?) {
                if (active !== session || resultCode != BridgeTransport.MESSAGE) return
                val wire = data?.getString(BridgeTransport.WIRE) ?: return
                val endpoint = BridgeTransport.receiver(data, BridgeTransport.COMMANDS)
                if (endpoint != null) {
                    if (session.commands != null) return
                    session.commands = endpoint
                }
                if (session.commands != null) channel?.invokeMethod("message", wire)
            }
        }
        active = session
        try {
            val launch = Intent(this, SandboxUnityActivity::class.java)
                .putExtra(BridgeTransport.HOST, BridgeTransport.proxy(callbacks))
            @Suppress("DEPRECATION")
            startActivityForResult(launch, SANDBOX_REQUEST)
            result.success(null)
        } catch (error: RuntimeException) {
            active = null
            result.error("launch_failed", error.message, null)
        }
    }

    private fun sendToUnity(wire: String?, result: MethodChannel.Result) {
        val commands = active?.commands
        when {
            commands == null -> result.error("not_ready", "Unity has not signaled readiness.", null)
            wire.isNullOrEmpty() || wire.length > BridgeTransport.MAX_CHARACTERS ->
                result.error("invalid_message", "Invalid message size.", null)
            else -> {
                commands.send(BridgeTransport.MESSAGE, Bundle().apply {
                    putString(BridgeTransport.WIRE, wire)
                })
                result.success(null)
            }
        }
    }

    private fun closeSandbox() {
        if (active == null) return
        val commands = active?.commands
        if (commands == null) finishActivity(SANDBOX_REQUEST)
        else commands.send(BridgeTransport.CLOSE, null)
    }

    @Suppress("DEPRECATION", "OVERRIDE_DEPRECATION")
    override fun onActivityResult(requestCode: Int, resultCode: Int, data: Intent?) {
        super.onActivityResult(requestCode, resultCode, data)
        if (requestCode != SANDBOX_REQUEST || active == null) return

        active = null
        val returned = resultCode == Activity.RESULT_OK &&
            data?.getStringExtra(BridgeTransport.EVENT) == "returnToMenu"
        Log.i("SandboxBridge", "Flutter activity result returned=$returned")
        channel?.invokeMethod("closed", returned)
    }

    override fun cleanUpFlutterEngine(flutterEngine: FlutterEngine) {
        closeSandbox()
        active = null
        channel?.setMethodCallHandler(null)
        channel = null
        super.cleanUpFlutterEngine(flutterEngine)
    }

    private companion object {
        const val SANDBOX_REQUEST = 6817
    }
}
