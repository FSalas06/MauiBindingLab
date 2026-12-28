package com.jfsalas06.mylibrarymath

interface MathCallback {
    fun onResult(result: Int)
}

class MyMath {
    fun add(a: Int, b: Int): Int = a + b

    fun multiplyAsync(a: Int, b: Int, callback: MathCallback) {
        callback.onResult(a * b)
    }
}