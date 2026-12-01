package com.beyondthesilence.flutter_app

import android.os.Bundle
import android.os.Parcel
import android.os.ResultReceiver

internal object BridgeTransport {
    const val HOST = "com.beyondthesilence.BRIDGE_HOST"
    const val COMMANDS = "sandbox.commands"
    const val WIRE = "sandbox.wire"
    const val EVENT = "sandbox.event"
    const val MESSAGE = 1
    const val CLOSE = 2
    const val MAX_CHARACTERS = 4096

    @Suppress("DEPRECATION")
    fun receiver(bundle: Bundle?, key: String): ResultReceiver? = bundle?.getParcelable(key)

    // Send the base Parcelable so the other process receives a binder proxy.
    fun proxy(receiver: ResultReceiver): ResultReceiver {
        val parcel = Parcel.obtain()
        return try {
            receiver.writeToParcel(parcel, 0)
            parcel.setDataPosition(0)
            ResultReceiver.CREATOR.createFromParcel(parcel)
        } finally {
            parcel.recycle()
        }
    }
}
