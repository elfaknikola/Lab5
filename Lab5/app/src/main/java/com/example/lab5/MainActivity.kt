package com.example.lab5

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.lifecycle.viewmodel.compose.viewModel
import com.example.lab5.navigation.StudentNavHost
import com.example.lab5.ui.theme.Lab5Theme

class MainActivity : ComponentActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val app = application as StudentApplication

        setContent {
            Lab5Theme {
                val studentViewModel: StudentViewModel = viewModel(
                    factory = StudentViewModelFactory(
                        repository = app.repository
                    )
                )

                StudentNavHost(
                    studentViewModel = studentViewModel
                )
            }
        }
    }
}