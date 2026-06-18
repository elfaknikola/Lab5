package com.example.lab5.data.remote.dto

data class CreateStudentDto(
    val studentNumber: String,
    val firstName: String,
    val lastName: String,
    val yearOfAdmission: Int
)