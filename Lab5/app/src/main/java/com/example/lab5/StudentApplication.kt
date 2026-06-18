package com.example.lab5

import android.app.Application
import com.example.lab5.data.remote.RetrofitInstance
import com.example.lab5.data.repository.StudentRepository

class StudentApplication : Application() {

    val repository: StudentRepository by lazy {
        StudentRepository(
            api = RetrofitInstance.api
        )
    }
}