package com.beyondthesilence.flutter_app

import android.app.Activity
import android.content.Intent
import android.util.Log
import io.flutter.embedding.android.FlutterActivity
import io.flutter.embedding.engine.FlutterEngine
import io.flutter.plugin.common.MethodChannel

class MainActivity : FlutterActivity() {
    private var channel: MethodChannel? = null
    private var pendingLaunch: MethodChannel.Result? = null

    override fun configureFlutterEngine(flutterEngine: FlutterEngine) {
        super.configureFlutterEngine(flutterEngine)
        channel = MethodChannel(
            flutterEngine.dartExecutor.binaryMessenger,
            "com.beyondthesilence/sandbox",
        ).also { bridge ->
            bridge.setMethodCallHandler { call, result ->
                if (call.method == "launch") {
                    launchSandbox(call.arguments as? String, result)
                } else {
                    result.notImplemented()
                }
            }
        }
    }

    private fun launchSandbox(payload: String?, result: MethodChannel.Result) {
        if (payload.isNullOrBlank() || payload.length > 1024) {
            result.error("invalid_payload", "Expected a small Sandbox start payload.", null)
            return
        }
        if (pendingLaunch != null) {
            result.error("launch_pending", "Sandbox is already opening or running.", null)
            return
        }

        pendingLaunch = result
        try {
            val launch = Intent(this, SandboxUnityActivity::class.java)
                .putExtra(SandboxUnityActivity.START_PAYLOAD, payload)
            @Suppress("DEPRECATION")
            startActivityForResult(launch, SANDBOX_REQUEST)
        } catch (error: RuntimeException) {
            pendingLaunch = null
            result.error("launch_failed", error.message, null)
        }
    }

    @Suppress("DEPRECATION", "OVERRIDE_DEPRECATION")
    override fun onActivityResult(requestCode: Int, resultCode: Int, data: Intent?) {
        super.onActivityResult(requestCode, resultCode, data)
        if (requestCode != SANDBOX_REQUEST) return

        val result = pendingLaunch ?: return
        pendingLaunch = null
        if (resultCode == Activity.RESULT_OK &&
            data?.getStringExtra(SandboxUnityActivity.SANDBOX_EVENT) == "return_to_menu"
        ) {
            Log.i("SandboxBridge", "Flutter received return_to_menu")
            result.success("returned")
        } else {
            result.error("sandbox_closed", "Sandbox closed before completing the bridge check.", null)
        }
    }

    override fun cleanUpFlutterEngine(flutterEngine: FlutterEngine) {
        pendingLaunch?.error("host_closed", "The Flutter host closed.", null)
        pendingLaunch = null
        channel?.setMethodCallHandler(null)
        channel = null
        super.cleanUpFlutterEngine(flutterEngine)
    }

    private companion object {
        const val SANDBOX_REQUEST = 6817
    }
}
